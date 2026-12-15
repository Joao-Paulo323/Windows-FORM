using System.Data;
using MySqlConnector;

namespace ControleChamados.Dados;

internal static class ChamadoRepositorio
{
    internal static void Criar(int usuarioId, string titulo, string categoria, string prioridade, string descricao)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        const string sql = @"INSERT INTO chamados (usuario_id, titulo, categoria, prioridade, descricao, status)
                             VALUES (@usuario, @titulo, @categoria, @prioridade, @descricao, 'Em andamento')";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@usuario", usuarioId);
        cmd.Parameters.AddWithValue("@titulo", titulo);
        cmd.Parameters.AddWithValue("@categoria", categoria);
        cmd.Parameters.AddWithValue("@prioridade", prioridade);
        cmd.Parameters.AddWithValue("@descricao", descricao);
        cmd.ExecuteNonQuery();
    }

    internal static DataTable Listar(int usuarioId, string filtro)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        string sql = @"SELECT id AS 'Nº', titulo AS 'Assunto', categoria AS 'Categoria',
                              prioridade AS 'Prioridade', status AS 'Status',
                              DATE_FORMAT(data_abertura, '%d/%m/%Y %H:%i') AS 'Abertura'
                       FROM chamados WHERE usuario_id=@usuario";
        if (filtro == "Em andamento" || filtro == "Concluído") sql += " AND status=@status";
        sql += " ORDER BY data_abertura DESC";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@usuario", usuarioId);
        if (filtro == "Em andamento" || filtro == "Concluído") cmd.Parameters.AddWithValue("@status", filtro);
        using var reader = cmd.ExecuteReader();
        var tabela = new DataTable();
        tabela.Load(reader);
        return tabela;
    }

    internal static bool Concluir(int usuarioId, int chamadoId)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        const string sql = "UPDATE chamados SET status='Concluído' WHERE id=@id AND usuario_id=@usuario AND status='Em andamento'";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@id", chamadoId);
        cmd.Parameters.AddWithValue("@usuario", usuarioId);
        return cmd.ExecuteNonQuery() > 0;
    }

    internal static (int Total, int Andamento, int Concluidos) ObterResumo(int usuarioId)
    {
        using var conexao = BancoDados.ObterConexao();
        conexao.Open();
        const string sql = @"SELECT COUNT(*) AS total,
            COALESCE(SUM(CASE WHEN status='Em andamento' THEN 1 ELSE 0 END), 0) AS andamento,
            COALESCE(SUM(CASE WHEN status='Concluído' THEN 1 ELSE 0 END), 0) AS concluidos
            FROM chamados WHERE usuario_id=@usuario";
        using var cmd = new MySqlCommand(sql, conexao);
        cmd.Parameters.AddWithValue("@usuario", usuarioId);
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetInt32(r.GetOrdinal("total")), Convert.ToInt32(r["andamento"]), Convert.ToInt32(r["concluidos"]));
    }
}
