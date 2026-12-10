using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.ComponentModel;
using AssistenciaDomain;
using AssistenciaService.Base;
using AssistenciaService.Validators;


namespace TelaMenu.Cadastros
{
    public partial class CadastroClientes : Form
    {
        private readonly IBaseService<Cliente> _clienteService;
        private readonly BindingList<Cliente> _clientes = new();

        public CadastroClientes(IBaseService<Cliente> clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
            ConfigurarGrid();
            CarregarClientes();
        }

        private void ConfigurarGrid()
        {
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Mapeia as colunas existentes na grelha (Nome, Telefone, CPF, Endereço, Column1 -> Bairro)
            if (dgvClientes.Columns.Count >= 5)
            {
                dgvClientes.Columns[0].DataPropertyName = nameof(Cliente.Nome);
                dgvClientes.Columns[1].DataPropertyName = nameof(Cliente.Telefone);
                dgvClientes.Columns[2].DataPropertyName = nameof(Cliente.CpfCnpj);
                dgvClientes.Columns[3].DataPropertyName = nameof(Cliente.Endereco);
                dgvClientes.Columns[4].DataPropertyName = nameof(Cliente.Bairro);
                dgvClientes.Columns[4].HeaderText = "Bairro";
            }

            dgvClientes.DataSource = _clientes;
        }

        private void CarregarClientes()
        {
            _clientes.Clear();
            foreach (var cliente in _clienteService.SelecionarTodos())
            {
                _clientes.Add(cliente);
            }
        }

        private void LimparCampos()
        {
            txtNomeCompleto.Clear();
            txtTelefone.Clear();
            txtCpf.Clear();
            txtEndereco.Clear();
            txtBairro.Clear();
            txtNomeCompleto.Focus();
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            try
            {
                var novoCliente = new Cliente
                {
                    Nome = txtNomeCompleto.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    CpfCnpj = txtCpf.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim(),
                    Bairro = txtBairro.Text.Trim()
                };

                var salvo = _clienteService.Inserir<ClienteValidator>(novoCliente);
                _clientes.Add(salvo);
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not Cliente selecionado)
            {
                MessageBox.Show("Seleciona um cliente na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resposta = MessageBox.Show(
                $"Desejas mesmo excluir o cliente '{selecionado.Nome}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                try
                {
                    _clienteService.Excluir(selecionado.Id);
                    _clientes.Remove(selecionado);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}