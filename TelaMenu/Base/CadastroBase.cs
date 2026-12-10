using System;
using System.Windows.Forms;

namespace AssistenciaApp.Base
{
    public partial class CadastroBase : Form
    {
        protected bool IsNovo { get; set; }

        public CadastroBase()
        {
            InitializeComponent();
        }

        protected virtual void LimparCampos() { }
        protected virtual void CarregarGrid() { }
        protected virtual void SalvarRegistro() { }
        protected virtual void ExcluirRegistro(int id) { }

        protected virtual void btnNovo_Click(object? sender, EventArgs e)
        {
            IsNovo = true;
            LimparCampos();
        }

        protected virtual void btnSalvar_Click(object? sender, EventArgs e)
        {
            try
            {
                SalvarRegistro();
                CarregarGrid();
                LimparCampos();
                MessageBox.Show("Registro salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected virtual void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (dgvDados.CurrentRow?.Cells["Id"].Value is int id)
            {
                ExcluirRegistro(id);
                CarregarGrid();
                LimparCampos();
                MessageBox.Show("Registro excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}