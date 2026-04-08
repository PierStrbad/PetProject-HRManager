using System.Security.Cryptography;
using System;

class Class
{
    private static RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
    private static readonly int SaltSize = 16;
    private static readonly int HashSize = 20;
    private static readonly int Iterations = 10000;

    static void Main(string[] args)
    {
        Console.WriteLine(HashPassword("User@123"));
    }
    static string HashPassword(string password)
    {

        byte[] salt;
        rng.GetBytes(salt = new byte[SaltSize]);
        var key = new Rfc2898DeriveBytes(password, salt, Iterations);
        var hash = key.GetBytes(HashSize);

        var HashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, HashBytes, 0, SaltSize);
        Array.Copy(hash, 0, HashBytes, SaltSize, HashSize);

        var base64Hash = Convert.ToBase64String(HashBytes);
        return base64Hash;
    }
}