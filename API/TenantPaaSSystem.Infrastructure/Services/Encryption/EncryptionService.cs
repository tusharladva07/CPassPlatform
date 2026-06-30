using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using TenantPaaSSystem.Application.Interfaces.Encryption;

namespace TenantPaaSSystem.Infrastructure.Services.Encryption;

public class EncryptionService
    : IEncryptionService
{
    private readonly IConfiguration _configuration;

    public EncryptionService(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string Encrypt(
        string plainText)
    {
        if (string.IsNullOrWhiteSpace(
            plainText))
        {
            return plainText;
        }

        byte[] key =
            Encoding.UTF8.GetBytes(
                _configuration["Encryption:Key"]!);

        using Aes aes =
            Aes.Create();

        aes.Key = key;

        aes.GenerateIV();

        using var encryptor =
            aes.CreateEncryptor();

        byte[] plainBytes =
            Encoding.UTF8.GetBytes(
                plainText);

        byte[] encryptedBytes =
            encryptor.TransformFinalBlock(
                plainBytes,
                0,
                plainBytes.Length);

        return Convert.ToBase64String(
            aes.IV
            .Concat(encryptedBytes)
            .ToArray());
    }

    public string Decrypt(
        string cipherText)
    {
        if (string.IsNullOrWhiteSpace(
            cipherText))
        {
            return cipherText;
        }

        byte[] fullCipher =
            Convert.FromBase64String(
                cipherText);

        byte[] key =
            Encoding.UTF8.GetBytes(
                _configuration["Encryption:Key"]!);

        using Aes aes =
            Aes.Create();

        aes.Key = key;

        byte[] iv =
            fullCipher
                .Take(16)
                .ToArray();

        byte[] cipher =
            fullCipher
                .Skip(16)
                .ToArray();

        aes.IV = iv;

        using var decryptor =
            aes.CreateDecryptor();

        byte[] plainBytes =
            decryptor.TransformFinalBlock(
                cipher,
                0,
                cipher.Length);

        return Encoding.UTF8.GetString(
            plainBytes);
    }
}