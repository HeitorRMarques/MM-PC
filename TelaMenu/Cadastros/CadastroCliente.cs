using AssistenciaApp.Base;
using AssistenciaDomain;
using AssistenciaService.Base;
using AssistenciaService.Validators;
using System.Windows.Forms;

namespace AssistenciaApp.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _clienteService;
        private int _idSelecionado;

        public CadastroCliente(IBaseService<Cliente> clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
            CarregarGrid();
        }

        protected override void LimparCampos()
        {
            _idSelecionado = 0;
            txtNome.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtCpfCnpj.Clear();
            txtNome.Focus();
        }

        protected override void CarregarGrid()
        {
            dgvDados.DataSource = _clienteService.SelecionarTodos();
        }

        protected override void SalvarRegistro()
        {
            var cliente = new Cliente
            {
                Id = IsNovo ? 0 : _idSelecionado,
                Nome = txtNome.Text.Trim(),
                Telefone = txtTelefone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                CpfCnpj = txtCpfCnpj.Text.Trim()
            };

            if (cliente.Id == 0)
                _clienteService.Inserir<ClienteValidator>(cliente);
            else
                _clienteService.Alterar<ClienteValidator>(cliente);
        }

        protected override void ExcluirRegistro(int id)
        {
            _clienteService.Excluir(id);
        }

        private void dgvDados_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDados.Rows[e.RowIndex].DataBoundItem is Cliente cliente)
            {
                IsNovo = false;
                _idSelecionado = cliente.Id;
                txtNome.Text = cliente.Nome;
                txtTelefone.Text = cliente.Telefone;
                txtEmail.Text = cliente.Email;
                txtCpfCnpj.Text = cliente.CpfCnpj;
            }
        }
    }
}