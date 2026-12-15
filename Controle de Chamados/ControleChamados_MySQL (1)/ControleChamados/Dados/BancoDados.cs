using MySqlConnector;

namespace ControleChamados.Dados;

internal static class BancoDados
{
    // Altere usuário e senha conforme a configuração do seu MySQL.
    private const string StringConexao =
        "Server=localhost;Port=3306;Database=controle_chamados;User ID=root;Password=;";

    internal static MySqlConnection ObterConexao() => new(StringConexao);

    internal static void TestarConexao()
    {
        using var conexao = ObterConexao();
        conexao.Open();
        using var cmd = new MySqlCommand("SELECT 1", conexao);
        cmd.ExecuteScalar();
    }
}
