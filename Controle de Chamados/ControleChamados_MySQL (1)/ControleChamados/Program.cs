using System.Drawing;
using System.Windows.Forms;
using ControleChamados.Dados;
using ControleChamados.Telas;

namespace ControleChamados;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            BancoDados.TestarConexao();
            Application.Run(new TelaLogin());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Não foi possível conectar ao MySQL. Confira se o servidor está iniciado, se o banco foi criado e se a conexão em Dados/BancoDados.cs está correta.\n\nDetalhes: " + ex.Message,
                "Falha na conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
