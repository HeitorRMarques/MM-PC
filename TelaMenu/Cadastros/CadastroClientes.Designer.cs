namespace TelaMenu.Cadastros
{
    partial class CadastroClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_Excluir = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_Cancelar = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_AdicionarCliente = new ReaLTaiizor.Controls.MaterialButton();
            this.ClientedataGridView = new System.Windows.Forms.DataGridView();
            this.TxtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtTelefone = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtCPF = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtEndereco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtBairro = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Telefone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Endereco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bairro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ClientedataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Excluir
            // 
            this.btn_Excluir.AutoSize = false;
            this.btn_Excluir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Excluir.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Excluir.Depth = 0;
            this.btn_Excluir.HighEmphasis = true;
            this.btn_Excluir.Icon = null;
            this.btn_Excluir.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_Excluir.Location = new System.Drawing.Point(335, 395);
            this.btn_Excluir.Margin = new System.Windows.Forms.Padding(12);
            this.btn_Excluir.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_Excluir.Name = "btn_Excluir";
            this.btn_Excluir.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Excluir.Size = new System.Drawing.Size(100, 40);
            this.btn_Excluir.TabIndex = 1;
            this.btn_Excluir.Text = "Excluir";
            this.btn_Excluir.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Excluir.UseAccentColor = false;
            this.btn_Excluir.UseVisualStyleBackColor = true;
            this.btn_Excluir.Click += new System.EventHandler(this.btn_Excluir_Click);
            // 
            // btn_Cancelar
            // 
            this.btn_Cancelar.AutoSize = false;
            this.btn_Cancelar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Cancelar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Cancelar.Depth = 0;
            this.btn_Cancelar.HighEmphasis = true;
            this.btn_Cancelar.Icon = null;
            this.btn_Cancelar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_Cancelar.Location = new System.Drawing.Point(459, 395);
            this.btn_Cancelar.Margin = new System.Windows.Forms.Padding(12);
            this.btn_Cancelar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Cancelar.Size = new System.Drawing.Size(100, 40);
            this.btn_Cancelar.TabIndex = 2;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Cancelar.UseAccentColor = false;
            this.btn_Cancelar.UseVisualStyleBackColor = true;
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // btn_AdicionarCliente
            // 
            this.btn_AdicionarCliente.AutoSize = false;
            this.btn_AdicionarCliente.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_AdicionarCliente.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_AdicionarCliente.Depth = 0;
            this.btn_AdicionarCliente.HighEmphasis = true;
            this.btn_AdicionarCliente.Icon = null;
            this.btn_AdicionarCliente.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_AdicionarCliente.Location = new System.Drawing.Point(211, 395);
            this.btn_AdicionarCliente.Margin = new System.Windows.Forms.Padding(12);
            this.btn_AdicionarCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_AdicionarCliente.Name = "btn_AdicionarCliente";
            this.btn_AdicionarCliente.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_AdicionarCliente.Size = new System.Drawing.Size(100, 40);
            this.btn_AdicionarCliente.TabIndex = 0;
            this.btn_AdicionarCliente.Text = "Adicionar";
            this.btn_AdicionarCliente.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_AdicionarCliente.UseAccentColor = false;
            this.btn_AdicionarCliente.UseVisualStyleBackColor = true;
            this.btn_AdicionarCliente.Click += new System.EventHandler(this.btn_Adicionar_Click);
            // 
            // ClientedataGridView
            // 
            this.ClientedataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ClientedataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Nome,
            this.Telefone,
            this.CPF,
            this.Endereco,
            this.Bairro});
            this.ClientedataGridView.Location = new System.Drawing.Point(15, 71);
            this.ClientedataGridView.Margin = new System.Windows.Forms.Padding(12);
            this.ClientedataGridView.Name = "ClientedataGridView";
            this.ClientedataGridView.Size = new System.Drawing.Size(544, 300);
            this.ClientedataGridView.TabIndex = 3;
            this.ClientedataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClientedataGridView_CellContentClick);
            // 
            // TxtNome
            // 
            this.TxtNome.AnimateReadOnly = false;
            this.TxtNome.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtNome.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtNome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtNome.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtNome.Depth = 0;
            this.TxtNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtNome.HideSelection = true;
            this.TxtNome.LeadingIcon = null;
            this.TxtNome.Location = new System.Drawing.Point(583, 71);
            this.TxtNome.Margin = new System.Windows.Forms.Padding(12);
            this.TxtNome.MaxLength = 32767;
            this.TxtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtNome.Name = "TxtNome";
            this.TxtNome.PasswordChar = '\0';
            this.TxtNome.PrefixSuffixText = null;
            this.TxtNome.ReadOnly = false;
            this.TxtNome.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtNome.SelectedText = "";
            this.TxtNome.SelectionLength = 0;
            this.TxtNome.SelectionStart = 0;
            this.TxtNome.ShortcutsEnabled = true;
            this.TxtNome.Size = new System.Drawing.Size(250, 48);
            this.TxtNome.TabIndex = 5;
            this.TxtNome.TabStop = false;
            this.TxtNome.Text = "Nome Completo";
            this.TxtNome.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtNome.TrailingIcon = null;
            this.TxtNome.UseSystemPasswordChar = false;
            // 
            // TxtTelefone
            // 
            this.TxtTelefone.AnimateReadOnly = false;
            this.TxtTelefone.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtTelefone.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtTelefone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtTelefone.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtTelefone.Depth = 0;
            this.TxtTelefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtTelefone.HideSelection = true;
            this.TxtTelefone.LeadingIcon = null;
            this.TxtTelefone.Location = new System.Drawing.Point(583, 143);
            this.TxtTelefone.Margin = new System.Windows.Forms.Padding(12);
            this.TxtTelefone.MaxLength = 32767;
            this.TxtTelefone.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtTelefone.Name = "TxtTelefone";
            this.TxtTelefone.PasswordChar = '\0';
            this.TxtTelefone.PrefixSuffixText = null;
            this.TxtTelefone.ReadOnly = false;
            this.TxtTelefone.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtTelefone.SelectedText = "";
            this.TxtTelefone.SelectionLength = 0;
            this.TxtTelefone.SelectionStart = 0;
            this.TxtTelefone.ShortcutsEnabled = true;
            this.TxtTelefone.Size = new System.Drawing.Size(250, 48);
            this.TxtTelefone.TabIndex = 6;
            this.TxtTelefone.TabStop = false;
            this.TxtTelefone.Text = "Telefone";
            this.TxtTelefone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtTelefone.TrailingIcon = null;
            this.TxtTelefone.UseSystemPasswordChar = false;
            // 
            // TxtCPF
            // 
            this.TxtCPF.AnimateReadOnly = false;
            this.TxtCPF.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtCPF.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtCPF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtCPF.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtCPF.Depth = 0;
            this.TxtCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtCPF.HideSelection = true;
            this.TxtCPF.LeadingIcon = null;
            this.TxtCPF.Location = new System.Drawing.Point(583, 215);
            this.TxtCPF.Margin = new System.Windows.Forms.Padding(12);
            this.TxtCPF.MaxLength = 32767;
            this.TxtCPF.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtCPF.Name = "TxtCPF";
            this.TxtCPF.PasswordChar = '\0';
            this.TxtCPF.PrefixSuffixText = null;
            this.TxtCPF.ReadOnly = false;
            this.TxtCPF.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtCPF.SelectedText = "";
            this.TxtCPF.SelectionLength = 0;
            this.TxtCPF.SelectionStart = 0;
            this.TxtCPF.ShortcutsEnabled = true;
            this.TxtCPF.Size = new System.Drawing.Size(250, 48);
            this.TxtCPF.TabIndex = 7;
            this.TxtCPF.TabStop = false;
            this.TxtCPF.Text = "CPF";
            this.TxtCPF.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtCPF.TrailingIcon = null;
            this.TxtCPF.UseSystemPasswordChar = false;
            // 
            // TxtEndereco
            // 
            this.TxtEndereco.AnimateReadOnly = false;
            this.TxtEndereco.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtEndereco.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtEndereco.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtEndereco.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtEndereco.Depth = 0;
            this.TxtEndereco.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtEndereco.HideSelection = true;
            this.TxtEndereco.LeadingIcon = null;
            this.TxtEndereco.Location = new System.Drawing.Point(583, 287);
            this.TxtEndereco.Margin = new System.Windows.Forms.Padding(12);
            this.TxtEndereco.MaxLength = 32767;
            this.TxtEndereco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtEndereco.Name = "TxtEndereco";
            this.TxtEndereco.PasswordChar = '\0';
            this.TxtEndereco.PrefixSuffixText = null;
            this.TxtEndereco.ReadOnly = false;
            this.TxtEndereco.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtEndereco.SelectedText = "";
            this.TxtEndereco.SelectionLength = 0;
            this.TxtEndereco.SelectionStart = 0;
            this.TxtEndereco.ShortcutsEnabled = true;
            this.TxtEndereco.Size = new System.Drawing.Size(250, 48);
            this.TxtEndereco.TabIndex = 8;
            this.TxtEndereco.TabStop = false;
            this.TxtEndereco.Text = "Endereço";
            this.TxtEndereco.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtEndereco.TrailingIcon = null;
            this.TxtEndereco.UseSystemPasswordChar = false;
            // 
            // TxtBairro
            // 
            this.TxtBairro.AnimateReadOnly = false;
            this.TxtBairro.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtBairro.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtBairro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtBairro.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtBairro.Depth = 0;
            this.TxtBairro.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtBairro.HideSelection = true;
            this.TxtBairro.LeadingIcon = null;
            this.TxtBairro.Location = new System.Drawing.Point(583, 359);
            this.TxtBairro.Margin = new System.Windows.Forms.Padding(12);
            this.TxtBairro.MaxLength = 32767;
            this.TxtBairro.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtBairro.Name = "TxtBairro";
            this.TxtBairro.PasswordChar = '\0';
            this.TxtBairro.PrefixSuffixText = null;
            this.TxtBairro.ReadOnly = false;
            this.TxtBairro.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtBairro.SelectedText = "";
            this.TxtBairro.SelectionLength = 0;
            this.TxtBairro.SelectionStart = 0;
            this.TxtBairro.ShortcutsEnabled = true;
            this.TxtBairro.Size = new System.Drawing.Size(250, 48);
            this.TxtBairro.TabIndex = 9;
            this.TxtBairro.TabStop = false;
            this.TxtBairro.Text = "Bairro";
            this.TxtBairro.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtBairro.TrailingIcon = null;
            this.TxtBairro.UseSystemPasswordChar = false;
            // 
            // Nome
            // 
            this.Nome.HeaderText = "Nome";
            this.Nome.Name = "Nome";
            // 
            // Telefone
            // 
            this.Telefone.HeaderText = "Telefone";
            this.Telefone.Name = "Telefone";
            // 
            // CPF
            // 
            this.CPF.HeaderText = "CPF";
            this.CPF.Name = "CPF";
            // 
            // Endereco
            // 
            this.Endereco.HeaderText = "Endereço";
            this.Endereco.Name = "Endereco";
            // 
            // Bairro
            // 
            this.Bairro.HeaderText = "Column1";
            this.Bairro.Name = "Bairro";
            // 
            // CadastroClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 450);
            this.Controls.Add(this.TxtBairro);
            this.Controls.Add(this.TxtEndereco);
            this.Controls.Add(this.TxtCPF);
            this.Controls.Add(this.TxtTelefone);
            this.Controls.Add(this.TxtNome);
            this.Controls.Add(this.ClientedataGridView);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Excluir);
            this.Controls.Add(this.btn_AdicionarCliente);
            this.Name = "CadastroClientes";
            this.Text = "Cadastro de Clientes";
            ((System.ComponentModel.ISupportInitialize)(this.ClientedataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ReaLTaiizor.Controls.MaterialButton btn_Excluir;
        private ReaLTaiizor.Controls.MaterialButton btn_Cancelar;
        private ReaLTaiizor.Controls.MaterialButton btn_AdicionarCliente;
        private System.Windows.Forms.DataGridView ClientedataGridView;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtTelefone;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtCPF;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtEndereco;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtBairro;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn Telefone;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPF;
        private System.Windows.Forms.DataGridViewTextBoxColumn Endereco;
        private System.Windows.Forms.DataGridViewTextBoxColumn Bairro;
    }
}