using FluentValidation;
using TenantPaaSSystem.Application.Constants;
using TenantPaaSSystem.Application.DTOs.Applications;
using TenantPaaSSystem.Application.DTOs.Auth;

namespace TenantPaaSSystem.Application.Validators
{
    public class CreateApplicationRequestValidator: AbstractValidator<CreateApplicationRequest>
    {
        public CreateApplicationRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleForEach(x => x.Scopes)
                .Must(scope =>
                    ApplicationScopes.All.Contains(scope))
                .WithMessage("Invalid scope.");
        }
    }
}
