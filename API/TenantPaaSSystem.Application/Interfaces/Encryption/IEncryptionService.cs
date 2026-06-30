namespace TenantPaaSSystem.Application.Interfaces.Encryption
{
    public interface IEncryptionService
    {
        string Encrypt(string plainText);

        string Decrypt(string cipherText);
    }
}
