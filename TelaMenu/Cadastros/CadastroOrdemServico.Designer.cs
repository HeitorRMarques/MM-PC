namespace TelaMenu.Cadastros
{
    partial class Forms_CadastroOrdemServico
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
            this.btn_CancelarProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_ExcluirProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_AdicionarProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.ProdutosdataGridView = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataAbertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClienteNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProdutoNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DefitoRelatado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ValorTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TxtDefeito = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.ClienteComboBox = new ReaLTaiizor.Controls.MaterialComboBox();
            this.PecaComboBox = new ReaLTaiizor.Controls.MaterialComboBox();
            this.StatusComboBox = new ReaLTaiizor.Controls.MaterialComboBox();
            this.TxtValor = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtDataEntrada = new ReaLTaiizor.Controls.MaterialMaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.ProdutosdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_CancelarProduto
            // 
            this.btn_CancelarProduto.AutoSize = false;
            this.btn_CancelarProduto.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_CancelarProduto.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_CancelarProduto.Depth = 0;
            this.btn_CancelarProduto.HighEmphasis = true;
            this.btn_CancelarProduto.Icon = null;
            this.btn_CancelarProduto.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_CancelarProduto.Location = new System.Drawing.Point(660, 395);
            this.btn_CancelarProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_CancelarProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_CancelarProduto.Name = "btn_CancelarProduto";
            this.btn_CancelarProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_CancelarProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_CancelarProduto.TabIndex = 5;
            this.btn_CancelarProduto.Text = "Cancelar";
            this.btn_CancelarProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_CancelarProduto.UseAccentColor = false;
            this.btn_CancelarProduto.UseVisualStyleBackColor = true;
            // 
            // btn_ExcluirProduto
            // 
            this.btn_ExcluirProduto.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btn_ExcluirProduto.AutoSize = false;
            this.btn_ExcluirProduto.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_ExcluirProduto.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_ExcluirProduto.Depth = 0;
            this.btn_ExcluirProduto.HighEmphasis = true;
            this.btn_ExcluirProduto.Icon = null;
            this.btn_ExcluirProduto.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_ExcluirProduto.Location = new System.Drawing.Point(536, 395);
            this.btn_ExcluirProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_ExcluirProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_ExcluirProduto.Name = "btn_ExcluirProduto";
            this.btn_ExcluirProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_ExcluirProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_ExcluirProduto.TabIndex = 4;
            this.btn_ExcluirProduto.Text = "Excluir";
            this.btn_ExcluirProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_ExcluirProduto.UseAccentColor = false;
            this.btn_ExcluirProduto.UseVisualStyleBackColor = true;
            // 
            // btn_AdicionarProduto
            // 
            this.btn_AdicionarProduto.AutoSize = false;
            this.btn_AdicionarProduto.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_AdicionarProduto.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_AdicionarProduto.Depth = 0;
            this.btn_AdicionarProduto.HighEmphasis = true;
            this.btn_AdicionarProduto.Icon = null;
            this.btn_AdicionarProduto.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_AdicionarProduto.Location = new System.Drawing.Point(412, 395);
            this.btn_AdicionarProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_AdicionarProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_AdicionarProduto.Name = "btn_AdicionarProduto";
            this.btn_AdicionarProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_AdicionarProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_AdicionarProduto.TabIndex = 3;
            this.btn_AdicionarProduto.Text = "Adicionar";
            this.btn_AdicionarProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_AdicionarProduto.UseAccentColor = false;
            this.btn_AdicionarProduto.UseVisualStyleBackColor = true;
            // 
            // ProdutosdataGridView
            // 
            this.ProdutosdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProdutosdataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.DataAbertura,
            this.ClienteNome,
            this.ProdutoNome,
            this.DefitoRelatado,
            this.ValorTotal,
            this.Status});
            this.ProdutosdataGridView.Location = new System.Drawing.Point(15, 71);
            this.ProdutosdataGridView.Margin = new System.Windows.Forms.Padding(12);
            this.ProdutosdataGridView.Name = "ProdutosdataGridView";
            this.ProdutosdataGridView.Size = new System.Drawing.Size(745, 300);
            this.ProdutosdataGridView.TabIndex = 6;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            // 
            // DataAbertura
            // 
            this.DataAbertura.HeaderText = "Data";
            this.DataAbertura.Name = "DataAbertura";
            // 
            // ClienteNome
            // 
            this.ClienteNome.HeaderText = "Cliente";
            this.ClienteNome.Name = "ClienteNome";
            // 
            // ProdutoNome
            // 
            this.ProdutoNome.HeaderText = "ProdutoNome";
            this.ProdutoNome.Name = "ProdutoNome";
            // 
            // DefitoRelatado
            // 
            this.DefitoRelatado.HeaderText = "Defeito";
            this.DefitoRelatado.Name = "DefitoRelatado";
            // 
            // ValorTotal
            // 
            this.ValorTotal.HeaderText = "Valor Total";
            this.ValorTotal.Name = "ValorTotal";
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            // 
            // TxtDefeito
            // 
            this.TxtDefeito.AnimateReadOnly = false;
            this.TxtDefeito.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtDefeito.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtDefeito.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtDefeito.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtDefeito.Depth = 0;
            this.TxtDefeito.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtDefeito.HideSelection = true;
            this.TxtDefeito.LeadingIcon = null;
            this.TxtDefeito.Location = new System.Drawing.Point(929, 71);
            this.TxtDefeito.Margin = new System.Windows.Forms.Padding(12);
            this.TxtDefeito.MaxLength = 32767;
            this.TxtDefeito.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtDefeito.Name = "TxtDefeito";
            this.TxtDefeito.PasswordChar = '\0';
            this.TxtDefeito.PrefixSuffixText = null;
            this.TxtDefeito.ReadOnly = false;
            this.TxtDefeito.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtDefeito.SelectedText = "";
            this.TxtDefeito.SelectionLength = 0;
            this.TxtDefeito.SelectionStart = 0;
            this.TxtDefeito.ShortcutsEnabled = true;
            this.TxtDefeito.Size = new System.Drawing.Size(250, 48);
            this.TxtDefeito.TabIndex = 10;
            this.TxtDefeito.TabStop = false;
            this.TxtDefeito.Text = "Defeito Relatado";
            this.TxtDefeito.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtDefeito.TrailingIcon = null;
            this.TxtDefeito.UseSystemPasswordChar = false;
            // 
            // ClienteComboBox
            // 
            this.ClienteComboBox.AutoResize = false;
            this.ClienteComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClienteComboBox.Depth = 0;
            this.ClienteComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.ClienteComboBox.DropDownHeight = 174;
            this.ClienteComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ClienteComboBox.DropDownWidth = 121;
            this.ClienteComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.ClienteComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClienteComboBox.FormattingEnabled = true;
            this.ClienteComboBox.Hint = "Cliente";
            this.ClienteComboBox.IntegralHeight = false;
            this.ClienteComboBox.ItemHeight = 43;
            this.ClienteComboBox.Location = new System.Drawing.Point(784, 71);
            this.ClienteComboBox.Margin = new System.Windows.Forms.Padding(12);
            this.ClienteComboBox.MaxDropDownItems = 4;
            this.ClienteComboBox.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.ClienteComboBox.Name = "ClienteComboBox";
            this.ClienteComboBox.Size = new System.Drawing.Size(121, 49);
            this.ClienteComboBox.StartIndex = 0;
            this.ClienteComboBox.TabIndex = 15;
            this.ClienteComboBox.Tag = "Cliente";
            // 
            // PecaComboBox
            // 
            this.PecaComboBox.AutoResize = false;
            this.PecaComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.PecaComboBox.Depth = 0;
            this.PecaComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.PecaComboBox.DropDownHeight = 174;
            this.PecaComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PecaComboBox.DropDownWidth = 121;
            this.PecaComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.PecaComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.PecaComboBox.FormattingEnabled = true;
            this.PecaComboBox.Hint = "Peça";
            this.PecaComboBox.IntegralHeight = false;
            this.PecaComboBox.ItemHeight = 43;
            this.PecaComboBox.Location = new System.Drawing.Point(784, 144);
            this.PecaComboBox.Margin = new System.Windows.Forms.Padding(12);
            this.PecaComboBox.MaxDropDownItems = 4;
            this.PecaComboBox.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.PecaComboBox.Name = "PecaComboBox";
            this.PecaComboBox.Size = new System.Drawing.Size(121, 49);
            this.PecaComboBox.StartIndex = 0;
            this.PecaComboBox.TabIndex = 16;
            this.PecaComboBox.Tag = "Peça";
            // 
            // StatusComboBox
            // 
            this.StatusComboBox.AutoResize = false;
            this.StatusComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.StatusComboBox.Depth = 0;
            this.StatusComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.StatusComboBox.DropDownHeight = 174;
            this.StatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.StatusComboBox.DropDownWidth = 121;
            this.StatusComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.StatusComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.StatusComboBox.FormattingEnabled = true;
            this.StatusComboBox.Hint = "Status";
            this.StatusComboBox.IntegralHeight = false;
            this.StatusComboBox.ItemHeight = 43;
            this.StatusComboBox.Items.AddRange(new object[] {
            "Aberta ",
            "Em análise",
            "Aguardando peça ",
            "Concluída"});
            this.StatusComboBox.Location = new System.Drawing.Point(784, 217);
            this.StatusComboBox.Margin = new System.Windows.Forms.Padding(12);
            this.StatusComboBox.MaxDropDownItems = 4;
            this.StatusComboBox.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.StatusComboBox.Name = "StatusComboBox";
            this.StatusComboBox.Size = new System.Drawing.Size(121, 49);
            this.StatusComboBox.StartIndex = 0;
            this.StatusComboBox.TabIndex = 17;
            this.StatusComboBox.Tag = "Status";
            // 
            // TxtValor
            // 
            this.TxtValor.AnimateReadOnly = false;
            this.TxtValor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtValor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtValor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtValor.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtValor.Depth = 0;
            this.TxtValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtValor.HideSelection = true;
            this.TxtValor.LeadingIcon = null;
            this.TxtValor.Location = new System.Drawing.Point(929, 143);
            this.TxtValor.Margin = new System.Windows.Forms.Padding(12);
            this.TxtValor.MaxLength = 32767;
            this.TxtValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtValor.Name = "TxtValor";
            this.TxtValor.PasswordChar = '\0';
            this.TxtValor.PrefixSuffixText = null;
            this.TxtValor.ReadOnly = false;
            this.TxtValor.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtValor.SelectedText = "";
            this.TxtValor.SelectionLength = 0;
            this.TxtValor.SelectionStart = 0;
            this.TxtValor.ShortcutsEnabled = true;
            this.TxtValor.Size = new System.Drawing.Size(250, 48);
            this.TxtValor.TabIndex = 18;
            this.TxtValor.TabStop = false;
            this.TxtValor.Text = "Valor";
            this.TxtValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtValor.TrailingIcon = null;
            this.TxtValor.UseSystemPasswordChar = false;
            // 
            // TxtDataEntrada
            // 
            this.TxtDataEntrada.AllowPromptAsInput = true;
            this.TxtDataEntrada.AnimateReadOnly = false;
            this.TxtDataEntrada.AsciiOnly = false;
            this.TxtDataEntrada.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtDataEntrada.BeepOnError = false;
            this.TxtDataEntrada.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.TxtDataEntrada.Depth = 0;
            this.TxtDataEntrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtDataEntrada.HidePromptOnLeave = false;
            this.TxtDataEntrada.HideSelection = true;
            this.TxtDataEntrada.Hint = "Data de Entrada";
            this.TxtDataEntrada.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.TxtDataEntrada.LeadingIcon = null;
            this.TxtDataEntrada.Location = new System.Drawing.Point(784, 290);
            this.TxtDataEntrada.Margin = new System.Windows.Forms.Padding(12);
            this.TxtDataEntrada.Mask = "99/99/9999";
            this.TxtDataEntrada.MaxLength = 32767;
            this.TxtDataEntrada.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtDataEntrada.Name = "TxtDataEntrada";
            this.TxtDataEntrada.PasswordChar = '\0';
            this.TxtDataEntrada.PrefixSuffixText = null;
            this.TxtDataEntrada.PromptChar = '_';
            this.TxtDataEntrada.ReadOnly = false;
            this.TxtDataEntrada.RejectInputOnFirstFailure = false;
            this.TxtDataEntrada.ResetOnPrompt = true;
            this.TxtDataEntrada.ResetOnSpace = true;
            this.TxtDataEntrada.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtDataEntrada.SelectedText = "";
            this.TxtDataEntrada.SelectionLength = 0;
            this.TxtDataEntrada.SelectionStart = 0;
            this.TxtDataEntrada.ShortcutsEnabled = true;
            this.TxtDataEntrada.Size = new System.Drawing.Size(121, 48);
            this.TxtDataEntrada.SkipLiterals = true;
            this.TxtDataEntrada.TabIndex = 19;
            this.TxtDataEntrada.TabStop = false;
            this.TxtDataEntrada.Tag = "Data de Entrada";
            this.TxtDataEntrada.Text = "  /  /";
            this.TxtDataEntrada.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtDataEntrada.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.TxtDataEntrada.TrailingIcon = null;
            this.TxtDataEntrada.UseSystemPasswordChar = false;
            this.TxtDataEntrada.ValidatingType = null;
            // 
            // Forms_CadastroOrdemServico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 450);
            this.Controls.Add(this.TxtDataEntrada);
            this.Controls.Add(this.TxtValor);
            this.Controls.Add(this.StatusComboBox);
            this.Controls.Add(this.PecaComboBox);
            this.Controls.Add(this.ClienteComboBox);
            this.Controls.Add(this.TxtDefeito);
            this.Controls.Add(this.ProdutosdataGridView);
            this.Controls.Add(this.btn_CancelarProduto);
            this.Controls.Add(this.btn_ExcluirProduto);
            this.Controls.Add(this.btn_AdicionarProduto);
            this.Name = "Forms_CadastroOrdemServico";
            this.Text = "Cadastro de Ordem de Serviço";
            ((System.ComponentModel.ISupportInitialize)(this.ProdutosdataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btn_CancelarProduto;
        private ReaLTaiizor.Controls.MaterialButton btn_ExcluirProduto;
        private ReaLTaiizor.Controls.MaterialButton btn_AdicionarProduto;
        private System.Windows.Forms.DataGridView ProdutosdataGridView;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtDefeito;
        private ReaLTaiizor.Controls.MaterialComboBox ClienteComboBox;
        private ReaLTaiizor.Controls.MaterialComboBox PecaComboBox;
        private ReaLTaiizor.Controls.MaterialComboBox StatusComboBox;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataAbertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClienteNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProdutoNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn DefitoRelatado;
        private System.Windows.Forms.DataGridViewTextBoxColumn ValorTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private ReaLTaiizor.Controls.MaterialMaskedTextBox TxtDataEntrada;
    }
}