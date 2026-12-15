using System.Drawing;
using System.Windows.Forms;
using ControleChamados.Dados;
using MySqlConnector;

namespace ControleChamados.Telas;

internal sealed class TelaCadastro : Form
{
    private readonly TextBox txtNome = Estilo.Campo();
    private readonly TextBox txtEmail = Estilo.Campo();
    private readonly TextBox txtSenha = Estilo.Campo(true);
    private readonly TextBox txtConfirmar = Estilo.Campo(true);

    internal TelaCadastro()
    {
        Estilo.Configurar(this, "Cadastro de usuário"); Size = new Size(520, 520);
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(35), AutoScroll = true, BackColor = Color.White };
        layout.Controls.Add(new Label { Text = "Criar conta", Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, Margin = new Padding(3, 5, 3, 15) });
        Add("Nome completo", txtNome); Add("E-mail", txtEmail); Add("Senha (mínimo 6 caracteres)", txtSenha); Add("Confirmar senha", txtConfirmar);
        var salvar = Estilo.Botao("Cadastrar"); salvar.Click += Salvar_Click; layout.Controls.Add(salvar); Controls.Add(layout);
        void Add(string label, Control control) { layout.Controls.Add(Estilo.Rotulo(label)); layout.Controls.Add(control); }
    }

    private void Salvar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || txtSenha.Text.Length < 6) { MessageBox.Show("Preencha os campos e use uma senha com pelo menos 6 caracteres."); return; }
        if (txtSenha.Text != txtConfirmar.Text) { MessageBox.Show("As senhas não conferem."); return; }
        try { UsuarioRepositorio.Cadastrar(txtNome.Text.Trim(), txtEmail.Text.Trim(), txtSenha.Text); MessageBox.Show("Cadastro realizado!"); Close(); }
        catch (MySqlException ex) when (ex.Number == 1062) { MessageBox.Show("Este e-mail já está cadastrado."); }
        catch (Exception ex) { MessageBox.Show("Não foi possível cadastrar: " + ex.Message); }
    }
}
