using System.Drawing;
using System.Windows.Forms;
using ControleChamados.Dados;

namespace ControleChamados.Telas;

internal sealed class TelaNovoChamado : Form
{
    private readonly int usuarioId;
    private readonly TextBox titulo = Estilo.Campo();
    private readonly ComboBox categoria = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox prioridade = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox descricao = new() { Width = 300, Height = 130, Multiline = true, ScrollBars = ScrollBars.Vertical };

    internal TelaNovoChamado(int usuarioId)
    {
        this.usuarioId = usuarioId; Estilo.Configurar(this, "Abrir novo chamado"); Size = new Size(560, 600);
        categoria.Items.AddRange(new object[] { "Hardware", "Software", "Rede/Internet", "Acesso", "Outro" }); categoria.SelectedIndex = 0;
        prioridade.Items.AddRange(new object[] { "Baixa", "Média", "Alta", "Urgente" }); prioridade.SelectedIndex = 1;
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(30), AutoScroll = true, BackColor = Color.White };
        layout.Controls.Add(new Label { Text = "Novo chamado", Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, Margin = new Padding(3, 5, 3, 15) });
        Add("Assunto", titulo); Add("Categoria", categoria); Add("Prioridade", prioridade); Add("Descrição", descricao);
        var salvar = Estilo.Botao("Enviar chamado"); salvar.Click += Salvar_Click; layout.Controls.Add(salvar); Controls.Add(layout);
        void Add(string label, Control control) { layout.Controls.Add(Estilo.Rotulo(label)); layout.Controls.Add(control); }
    }

    private void Salvar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titulo.Text) || string.IsNullOrWhiteSpace(descricao.Text)) { MessageBox.Show("Informe o assunto e a descrição."); return; }
        try { ChamadoRepositorio.Criar(usuarioId, titulo.Text.Trim(), categoria.Text, prioridade.Text, descricao.Text.Trim()); MessageBox.Show("Chamado registrado com sucesso!"); DialogResult = DialogResult.OK; Close(); }
        catch (Exception ex) { MessageBox.Show("Erro ao registrar chamado: " + ex.Message); }
    }
}
