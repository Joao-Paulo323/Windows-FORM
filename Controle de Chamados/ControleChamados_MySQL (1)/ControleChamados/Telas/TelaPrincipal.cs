using System.Drawing;
using System.Windows.Forms;
using ControleChamados.Dados;

namespace ControleChamados.Telas;

internal sealed class TelaPrincipal : Form
{
    private readonly Usuario usuario;
    private readonly DataGridView grade = new();
    private readonly Label resumo = new();
    private readonly ComboBox cmbFiltro = new();

    internal TelaPrincipal(Usuario usuario)
    {
        this.usuario = usuario;
        Estilo.Configurar(this, "Controle de Chamados - " + usuario.Nome);
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(20) };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65)); raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.Controls.Add(new Label { Text = "Olá, " + usuario.Nome, Font = new Font("Segoe UI", 20, FontStyle.Bold), AutoSize = true, ForeColor = Color.FromArgb(35, 55, 65) }, 0, 0);
        var acoes = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var novo = Estilo.Botao("+ Novo chamado"); novo.Click += (_, _) => AbrirNovoChamado(); acoes.Controls.Add(novo);
        var atualizar = Estilo.Botao("Atualizar"); atualizar.Click += (_, _) => CarregarDados(); acoes.Controls.Add(atualizar);
        var concluir = Estilo.Botao("Concluir selecionado"); concluir.Click += (_, _) => ConcluirSelecionado(); acoes.Controls.Add(concluir);
        var sair = Estilo.Botao("Sair"); sair.BackColor = Color.FromArgb(71, 85, 105); sair.Click += (_, _) => Close(); acoes.Controls.Add(sair);
        raiz.Controls.Add(acoes, 0, 1);
        var filtros = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        filtros.Controls.Add(Estilo.Rotulo("Filtrar:")); cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList; cmbFiltro.Width = 180; cmbFiltro.Items.AddRange(new object[] { "Todos", "Em andamento", "Concluído" }); cmbFiltro.SelectedIndex = 0; cmbFiltro.SelectedIndexChanged += (_, _) => CarregarDados(); filtros.Controls.Add(cmbFiltro); filtros.Controls.Add(resumo); raiz.Controls.Add(filtros, 0, 2);
        grade.Dock = DockStyle.Fill; grade.ReadOnly = true; grade.AllowUserToAddRows = false; grade.AllowUserToDeleteRows = false; grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grade.MultiSelect = false; grade.BackgroundColor = Color.White; grade.RowHeadersVisible = false; raiz.Controls.Add(grade, 0, 3);
        Controls.Add(raiz); Shown += (_, _) => CarregarDados();
    }

    private void AbrirNovoChamado()
    {
        using var tela = new TelaNovoChamado(usuario.Id);
        if (tela.ShowDialog(this) == DialogResult.OK) CarregarDados();
    }

    private void ConcluirSelecionado()
    {
        if (grade.CurrentRow is null || grade.CurrentRow.Cells[0].Value is null)
        {
            MessageBox.Show("Selecione um chamado na tabela.");
            return;
        }
        if (!int.TryParse(Convert.ToString(grade.CurrentRow.Cells[0].Value), out int chamadoId))
        {
            MessageBox.Show("Não foi possível identificar o chamado selecionado.");
            return;
        }
        try
        {
            if (ChamadoRepositorio.Concluir(usuario.Id, chamadoId))
                MessageBox.Show("Chamado marcado como concluído.");
            else
                MessageBox.Show("Esse chamado já foi concluído ou não pertence à sua conta.");
            CarregarDados();
        }
        catch (Exception ex) { MessageBox.Show("Erro ao atualizar o chamado: " + ex.Message); }
    }

    private void CarregarDados()
    {
        try
        {
            string filtro = cmbFiltro.SelectedItem?.ToString() ?? "Todos";
            grade.DataSource = ChamadoRepositorio.Listar(usuario.Id, filtro);
            var r = ChamadoRepositorio.ObterResumo(usuario.Id);
            resumo.Text = $"Total: {r.Total}   |   Em andamento: {r.Andamento}   |   Concluídos: {r.Concluidos}";
        }
        catch (Exception ex) { MessageBox.Show("Erro ao carregar chamados: " + ex.Message); }
    }
}
