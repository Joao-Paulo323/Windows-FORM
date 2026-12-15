using System.Security.Cryptography;

namespace ControleChamados.Dados;

internal static class SegurancaSenha
{
    // PBKDF2: guarda somente hash + salt; nunca a senha em texto puro.
    private const int Iteracoes = 210_000;
    private const int TamanhoSalt = 16;
    private const int TamanhoHash = 32;

    internal static string GerarHash(string senha)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(TamanhoSalt);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, Iteracoes,
            HashAlgorithmName.SHA256, TamanhoHash);
        return $"{Iteracoes}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    internal static bool Verificar(string senha, string armazenado)
    {
        string[] partes = armazenado.Split('.');
        if (partes.Length != 3 || !int.TryParse(partes[0], out int iteracoes)) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(partes[1]);
            byte[] hashEsperado = Convert.FromBase64String(partes[2]);
            byte[] hashAtual = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes,
                HashAlgorithmName.SHA256, hashEsperado.Length);
            return CryptographicOperations.FixedTimeEquals(hashAtual, hashEsperado);
        }
        catch (FormatException) { return false; }
    }
}
