using System.Drawing;
using System.Windows.Forms;
namespace ControleChamados.Telas;

internal static class Estilo
{
    internal static void Configurar(Form form, string titulo)
    {
        form.Text = titulo;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.Size = new Size(1000, 650);
        form.MinimumSize = new Size(850, 550);
        form.BackColor = Color.FromArgb(245, 247, 250);
        form.Font = new Font("Segoe UI", 10F);
    }

    internal static Label Rotulo(string texto) => new() { Text = texto, AutoSize = true, ForeColor = Color.FromArgb(45, 55, 72), Margin = new Padding(3, 8, 3, 4) };
    internal static Button Botao(string texto) => new() { Text = texto, AutoSize = true, Height = 42, MinimumSize = new Size(130, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(13, 148, 136), ForeColor = Color.White, Cursor = Cursors.Hand, Margin = new Padding(5) };
    internal static TextBox Campo(bool senha = false) => new() { Width = 300, UseSystemPasswordChar = senha, Margin = new Padding(3, 4, 3, 10) };
}
