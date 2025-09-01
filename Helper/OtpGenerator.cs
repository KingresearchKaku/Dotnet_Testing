using System.Security.Cryptography;

public static class OtpGenerator
{
    public static int Generate()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        return (int)(BitConverter.ToUInt32(bytes, 0) % 900000 + 100000);
    }
}