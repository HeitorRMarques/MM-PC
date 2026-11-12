using ReaLTaiizor.Forms;
using ReaLTaiizor.Controls;
using System.Windows.Forms;
using TelaMenu.Cadastros;
using System;

namespace App
{
    public partial class Forms_Menu : MaterialForm
    {
        public Forms_Menu()
        {
            InitializeComponent();
        }

        private void btn_Cliente_Click(object sender, System.EventArgs e)
        {
            ExibeFormulario<Forms_CadastroClientes>();
        }

        private void materialButton3_Click(object sender, System.EventArgs e)
        {
            ExibeFormulario<Forms_CadastroClientes>();
        }

        private void materialButton2_Click(object sender, System.EventArgs e)
        {
            ExibeFormulario<Forms_CadastroClientes>();
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var cad = ConfigureDI.ServiceProvider!.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
