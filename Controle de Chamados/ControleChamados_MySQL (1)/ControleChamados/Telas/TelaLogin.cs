using System.Drawing;
using System.Windows.Forms;
using ControleChamados.Dados;

namespace ControleChamados.Telas;

internal sealed class TelaLogin : Form
{
    private readonly TextBox txtEmail = Estilo.Campo();
    private readonly TextBox txtSenha = Estilo.Campo(true);

    internal TelaLogin()
    {
        Estilo.Configurar(this, "Controle de Chamados - Entrar");
        var painel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(40), BackColor = Color.White };
        painel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        painel.Controls.Add(new Label { Text = "CONTROLE DE CHAMADOS", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(13, 110, 100), AutoSize = true, Margin = new Padding(3, 15, 3, 25) });
        painel.Controls.Add(Estilo.Rotulo("E-mail")); painel.Controls.Add(txtEmail);
        painel.Controls.Add(Estilo.Rotulo("Senha")); painel.Controls.Add(txtSenha);
        var entrar = Estilo.Botao("Entrar"); entrar.Click += Entrar_Click; painel.Controls.Add(entrar);
        var cadastrar = new LinkLabel { Text = "Ainda não tem conta? Cadastre-se", AutoSize = true, Margin = new Padding(5, 15, 3, 3) };
        cadastrar.Click += (_, _) => { using var tela = new TelaCadastro(); tela.ShowDialog(this); };
        painel.Controls.Add(cadastrar); Controls.Add(painel); AcceptButton = entrar;
    }

    private void Entrar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtSenha.Text)) { MessageBox.Show("Informe e-mail e senha."); return; }
        try
        {
            var usuario = UsuarioRepositorio.Autenticar(txtEmail.Text.Trim(), txtSenha.Text);
            if (usuario is null) { MessageBox.Show("E-mail ou senha inválidos."); return; }
            Hide();
            using (var painel = new TelaPrincipal(usuario)) painel.ShowDialog();
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Erro ao entrar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
