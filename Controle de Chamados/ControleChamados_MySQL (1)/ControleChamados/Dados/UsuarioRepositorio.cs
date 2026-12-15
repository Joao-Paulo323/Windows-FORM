using MySqlConnector;

namespace ControleChamados.Dados;

internal static class UsuarioRepositorio
{
    internal static void Cadastrar(string nome, string email, string senha)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        const string sql = "INSERT INTO usuarios (nome, email, senha_hash) VALUES (@nome, @email, @hash)";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@nome", nome);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@hash", SegurancaSenha.GerarHash(senha));
        cmd.ExecuteNonQuery();
    }

    internal static Usuario? Autenticar(string email, string senha)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        const string sql = "SELECT id, nome, email, senha_hash FROM usuarios WHERE email=@email LIMIT 1";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@email", email);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;
        string hash = reader.GetString(reader.GetOrdinal("senha_hash"));
        if (!SegurancaSenha.Verificar(senha, hash)) return null;
        return new Usuario(reader.GetInt32(reader.GetOrdinal("id")), reader.GetString(reader.GetOrdinal("nome")), reader.GetString(reader.GetOrdinal("email")));
    }
}

internal sealed record Usuario(int Id, string Nome, string Email);
