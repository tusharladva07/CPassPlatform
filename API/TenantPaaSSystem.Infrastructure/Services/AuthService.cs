using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TenantPaasSSystem.Api.Middleware;
using TenantPaaSSystem.Application.Configurations;
using TenantPaaSSystem.Application.DTOs.Auth;
using TenantPaaSSystem.Application.Exceptions;
using TenantPaaSSystem.Application.Interfaces;
using TenantPaaSSystem.Domain.Entities;
using TenantPaaSSystem.Infrastructure.Persistence;

namespace TenantPaaSSystem.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly JwtOptions _jwtOptions;
        private readonly ILogger<AuthService> _logger;


        public AuthService(ApplicationDbContext context, IJwtService jwtService, JwtOptions jwtOptions, ILogger<AuthService> logger)
        {
            _context = context;
            _jwtService = jwtService;
            _jwtOptions = jwtOptions;
            _logger = logger;
        }
        public async Task<LoginResponse> LoginAsync(
            LoginRequest request)
        {
            _logger.LogInformation("Login attempt for email {Email}", request.Email);

            var user = await _context.Users
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x =>
                    x.Email == request.Email);

            if (user == null)
            {
                _logger.LogWarning("Login failed - user not found for email {Email}", request.Email);
                throw new UnauthorizedException(
                    "Invalid credentials");
            }

            if (user.LockedUntil.HasValue &&
                user.LockedUntil > DateTime.UtcNow)
            {
                _logger.LogWarning("Login attempt on locked account for email {Email}, locked until {LockedUntil}", request.Email, user.LockedUntil);
                throw new TooManyRequestsException(
                    "Too many failed attempts. Try again later.");
            }

            var isValidPassword =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!isValidPassword)
            {
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockedUntil =
                        DateTime.UtcNow.AddMinutes(15);
                }

                await _context.SaveChangesAsync();

                if (user.FailedLoginAttempts >= 5)
                {
                    _logger.LogWarning("Login failed - account locked for email {Email} after {FailedAttempts} attempts", request.Email, user.FailedLoginAttempts);
                    throw new TooManyRequestsException("Too many failed attempts");
                }
                _logger.LogWarning("Login failed - invalid credentials for email {Email}. Attempt {FailedAttempts}/5", request.Email, user.FailedLoginAttempts);
                throw new UnauthorizedException("Invalid credentials");
            }

            user.FailedLoginAttempts = 0;
            user.LockedUntil = null;

            var roles =await GetUserRolesAsync(user.Id);
            var accessToken =
                _jwtService.GenerateAccessToken(user, roles);

            var refreshToken =
                _jwtService.GenerateRefreshToken();

            var refreshTokenHash =
                BCrypt.Net.BCrypt.HashPassword(
                    refreshToken);

            _context.RefreshTokens.Add(
                new RefreshTokens
                {
                    UserId = user.Id,
                    TokenHash = refreshTokenHash,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt =
                        DateTime.UtcNow.AddDays(
                            _jwtOptions.RefreshTokenDays)
                });

            await _context.SaveChangesAsync();

            _logger.LogInformation("User {Email} logged in successfully", request.Email);

            return new LoginResponse
            {
                AccessToken = accessToken,

                RefreshToken = refreshToken,

                ExpiresIn =
                    _jwtOptions.ExpiryMinutes * 60,

                User = new UserDto
                {
                    Id = user.Id,

                    Email = user.Email,

                    Roles = user.UserRoles
                        .Select(x => x.Role.Name)
                        .ToList()
                }
            };
        }

        public async Task LogoutAsync(LogoutRequest request)
        {
            _logger.LogInformation("Logout request received");

            var existingToken =
        await GetByRefreshTokenAsync(
            request.RefreshToken);

            if (existingToken == null)
            {
                _logger.LogWarning("Logout failed - invalid refresh token");

                throw new UnauthorizedException("Invalid refresh token");
            }

            if (existingToken.IsRevoked)
            {
                _logger.LogInformation("Logout - refresh token already revoked for User ID {UserId}", existingToken.UserId);
                return;
            }

            existingToken.IsRevoked = true;
            existingToken.RevokedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("User logged out successfully - User ID {UserId}", existingToken.UserId);
        }

        public async Task<RefreshTokenResponse> RefreshTokenAsync(
     RefreshTokenRequest request)
        {
            _logger.LogInformation("Refresh token request received");

            var existingToken =
                await GetByRefreshTokenAsync(
                    request.RefreshToken);

            if (existingToken == null)
            {
             _logger.LogWarning("Refresh token refresh failed - invalid token");
            throw new UnauthorizedException("Invalid refresh token");
            }

            if (existingToken.IsRevoked ||
                existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                _logger.LogWarning("Refresh token refresh failed - token expired or revoked for User ID {UserId}", existingToken.UserId);
                throw new UnauthorizedException("Refresh token expired or revoked");
            }

            // Replay attack detection
            if (existingToken.IsUsed)
            {
                var allUserTokens = await _context.RefreshTokens
                    .Where(x => x.UserId == existingToken.UserId)
                    .ToListAsync();

                foreach (var token in allUserTokens)
                {
                    token.IsRevoked = true;
                    token.RevokedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                _logger.LogError("Refresh token replay attack detected for User ID {UserId}. All sessions revoked.", existingToken.UserId);
                throw new UnauthorizedException(
                    "Token replay detected. All sessions revoked.");
            }

            existingToken.IsUsed = true;
            existingToken.IsRevoked = true;
            existingToken.RevokedAt = DateTime.UtcNow;

            var roles =
                await GetUserRolesAsync(existingToken.UserId);

            var newAccessToken =
                _jwtService.GenerateAccessToken(
                    existingToken.User,
                    roles);

            var newRefreshToken =
                _jwtService.GenerateRefreshToken();

            var newRefreshTokenHash =
                _jwtService.HashRefreshToken(
                    newRefreshToken);

            existingToken.ReplacedByTokenHash =
                newRefreshTokenHash;

            _context.RefreshTokens.Add(
                new RefreshTokens
                {
                    UserId = existingToken.UserId,
                    TokenHash = newRefreshTokenHash,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt =DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
                });

            await _context.SaveChangesAsync();

            _logger.LogInformation("Refresh token refreshed successfully for User ID {UserId}", existingToken.UserId);

            return new RefreshTokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresIn = 900
            };
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            _logger.LogInformation("Registration attempt for email {Email} with Tenant ID {TenantId}", request.Email, request.TenantId);

            var exists = await _context.Users
                  .AnyAsync(x => x.Email == request.Email);

            if (exists)
            {
                _logger.LogWarning("Registration failed - email already exists {Email}", request.Email);
                throw new BadRequestException(
                    "Email already exists.");
            }

            var tenant = await _context.Tenants
                .FindAsync(request.TenantId);

            if (tenant == null)
            {
                _logger.LogWarning("Registration failed - tenant not found for ID {TenantId}", request.TenantId);
                throw new NotFoundException(
                    "Tenant not found.");
            }

            var role = await _context.Roles
                .FindAsync(request.RoleId);

            if (role == null)
            {
                _logger.LogWarning("Registration failed - role not found for ID {RoleId}", request.RoleId);
                throw new NotFoundException(
                    "Role not found.");
            }

            var user = new Users
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                TenantId = request.TenantId,
                IsActive = true,
                FailedLoginAttempts = 0
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            _context.UserRoles.Add(new UserRoles
            {
                UserId = user.Id,
                RoleId = role.Id
            });

            await _context.SaveChangesAsync();

            _logger.LogInformation("User registered successfully - Email {Email}, User ID {UserId}, Role {Role}", request.Email, user.Id, role.Name);

            return new RegisterResponse
            {
                Id = user.Id,
                Email = user.Email,
                Role = role.Name
            };

        }
        public async Task<RefreshTokens?>
GetByRefreshTokenAsync(
    string refreshToken)
        {
            var tokens =
                await _context.RefreshTokens
                    .Include(x => x.User)
                    .Where(x =>
                        !x.IsRevoked &&
                        x.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync();

            return tokens.FirstOrDefault(x =>
                _jwtService.VerifyRefreshToken(
                    refreshToken,
                    x.TokenHash));
        }

        private async Task<List<string>> GetUserRolesAsync(int userId)
        {
            return await _context.UserRoles
                .Where(x => x.UserId == userId)
                .Join(
                    _context.Roles,
                    ur => ur.RoleId,
                    r => r.Id,
                    (ur, r) => r.Name)
                .ToListAsync();
        }
    }
}
