using App.Cadastros;
using App.Infra;
using AssistenciaApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System;
using System.Windows.Forms;
using TelaMenu.Cadastros;

namespace App
{
    public partial class Forms_Menu : MaterialForm
    {
        public Forms_Menu()
        {
            InitializeComponent();
        }

        private void AbrirTela<TForm>() where TForm : Form
        {
            var provider = ConfigureDI.ServiceProvider;
            if (provider == null)
            {
                MessageBox.Show("Serviços não inicializados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var scope = provider.CreateScope();
            var form = scope.ServiceProvider.GetRequiredService<TForm>();
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btn_Cliente_Click(object? sender, EventArgs e)
        {
            AbrirTela<Forms_CadastroClientes>();
        }

        private void btn_OrdemServico_Click(object? sender, EventArgs e)
        {
            AbrirTela<Forms_CadastroOrdemServico>();
        }

        private void btn_Produto_Click(object? sender, EventArgs e)
        {
            AbrirTela<Forms_CadastroProdutos>();
        }

        private void btn_TipoProduto_Click(object? sender, EventArgs e)
        {
            AbrirTela<Forms_CadastroTipoProduto>();
        }
    }
}