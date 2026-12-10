using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.ComponentModel;
using AssistenciaDomain;
using AssistenciaService.Base;
using AssistenciaService.Validators;

namespace 
{
    public partial class Forms_CadastroClientes : MaterialForm
    {
        public Forms_CadastroClientes()
        {
            InitializeComponent();
        }

        private void CadastroClientes_Load(object sender, System.EventArgs e)
        {

        }

        private void btn_Adicionar_Click(object sender, System.EventArgs e)
        {

        }

        private void btn_Excluir_Click(object sender, System.EventArgs e)
        {

        }

        private void btn_Cancelar_Click(object sender, System.EventArgs e)
        {

        }
    }
}


namespace TelaMenu.Cadastros
{
    public partial class CadastroClientes : MaterialForm
    {
        private readonly IBaseService<Cliente> _clienteService;
        private readonly BindingList<Cliente> _listaClientes = new();

        public CadastroClientes(IBaseService<Cliente> clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
            ConfigurarGrid();
            CarregarClientes();
        }

        private void ConfigurarGrid()
        {
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.DataSource = _listaClientes;
        }

        private void CarregarClientes()
        {
            _listaClientes.Clear();
            foreach (var cliente in _clienteService.SelecionarTodos())
            {
                _listaClientes.Add(cliente);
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

        private void btn_Adicionar_Click(object? sender, EventArgs e)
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

                var clienteSalvo = _clienteService.Inserir<ClienteValidator>(novoCliente);
                _listaClientes.Add(clienteSalvo);
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Excluir_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow?.DataBoundItem is not Cliente selecionado)
            {
                MessageBox.Show("Selecione um cliente na tabela para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir '{selecionado.Nome}'?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    _clienteService.Excluir(selecionado.Id);
                    _listaClientes.Remove(selecionado);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erro ao excluir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btn_Cancelar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}