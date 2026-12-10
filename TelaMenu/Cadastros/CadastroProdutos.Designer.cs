namespace TelaMenu.Cadastros
{
    partial class Forms_CadastroProdutos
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
            this.btn_AdicionarProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_ExcluirProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_CancelarProduto = new ReaLTaiizor.Controls.MaterialButton();
            this.ProdutosdataGridView = new System.Windows.Forms.DataGridView();
            this.TxtEstoque = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtTelefone = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.TxtPreco = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            this.materialComboBox1 = new ReaLTaiizor.Controls.MaterialComboBox();
            this.Tipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descricao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Preco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estoque = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ProdutosdataGridView)).BeginInit();
            this.SuspendLayout();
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
            this.btn_AdicionarProduto.Location = new System.Drawing.Point(113, 395);
            this.btn_AdicionarProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_AdicionarProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_AdicionarProduto.Name = "btn_AdicionarProduto";
            this.btn_AdicionarProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_AdicionarProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_AdicionarProduto.TabIndex = 0;
            this.btn_AdicionarProduto.Text = "Adicionar";
            this.btn_AdicionarProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_AdicionarProduto.UseAccentColor = false;
            this.btn_AdicionarProduto.UseVisualStyleBackColor = true;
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
            this.btn_ExcluirProduto.Location = new System.Drawing.Point(237, 395);
            this.btn_ExcluirProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_ExcluirProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_ExcluirProduto.Name = "btn_ExcluirProduto";
            this.btn_ExcluirProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_ExcluirProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_ExcluirProduto.TabIndex = 1;
            this.btn_ExcluirProduto.Text = "Excluir";
            this.btn_ExcluirProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_ExcluirProduto.UseAccentColor = false;
            this.btn_ExcluirProduto.UseVisualStyleBackColor = true;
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
            this.btn_CancelarProduto.Location = new System.Drawing.Point(361, 395);
            this.btn_CancelarProduto.Margin = new System.Windows.Forms.Padding(12);
            this.btn_CancelarProduto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_CancelarProduto.Name = "btn_CancelarProduto";
            this.btn_CancelarProduto.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_CancelarProduto.Size = new System.Drawing.Size(100, 40);
            this.btn_CancelarProduto.TabIndex = 2;
            this.btn_CancelarProduto.Text = "Cancelar";
            this.btn_CancelarProduto.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_CancelarProduto.UseAccentColor = false;
            this.btn_CancelarProduto.UseVisualStyleBackColor = true;
            // 
            // ProdutosdataGridView
            // 
            this.ProdutosdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ProdutosdataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Tipo,
            this.Descricao,
            this.Preco,
            this.Estoque});
            this.ProdutosdataGridView.Location = new System.Drawing.Point(15, 71);
            this.ProdutosdataGridView.Margin = new System.Windows.Forms.Padding(12);
            this.ProdutosdataGridView.Name = "ProdutosdataGridView";
            this.ProdutosdataGridView.Size = new System.Drawing.Size(446, 300);
            this.ProdutosdataGridView.TabIndex = 3;
            // 
            // TxtEstoque
            // 
            this.TxtEstoque.AnimateReadOnly = false;
            this.TxtEstoque.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtEstoque.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtEstoque.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtEstoque.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtEstoque.Depth = 0;
            this.TxtEstoque.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtEstoque.HideSelection = true;
            this.TxtEstoque.LeadingIcon = null;
            this.TxtEstoque.Location = new System.Drawing.Point(485, 288);
            this.TxtEstoque.Margin = new System.Windows.Forms.Padding(12);
            this.TxtEstoque.MaxLength = 32767;
            this.TxtEstoque.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtEstoque.Name = "TxtEstoque";
            this.TxtEstoque.PasswordChar = '\0';
            this.TxtEstoque.PrefixSuffixText = null;
            this.TxtEstoque.ReadOnly = false;
            this.TxtEstoque.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtEstoque.SelectedText = "";
            this.TxtEstoque.SelectionLength = 0;
            this.TxtEstoque.SelectionStart = 0;
            this.TxtEstoque.ShortcutsEnabled = true;
            this.TxtEstoque.Size = new System.Drawing.Size(250, 48);
            this.TxtEstoque.TabIndex = 14;
            this.TxtEstoque.TabStop = false;
            this.TxtEstoque.Text = "Estoque";
            this.TxtEstoque.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtEstoque.TrailingIcon = null;
            this.TxtEstoque.UseSystemPasswordChar = false;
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
            this.TxtTelefone.Location = new System.Drawing.Point(485, 144);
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
            this.TxtTelefone.TabIndex = 11;
            this.TxtTelefone.TabStop = false;
            this.TxtTelefone.Text = "Descrição";
            this.TxtTelefone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtTelefone.TrailingIcon = null;
            this.TxtTelefone.UseSystemPasswordChar = false;
            // 
            // TxtPreco
            // 
            this.TxtPreco.AnimateReadOnly = false;
            this.TxtPreco.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.TxtPreco.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.TxtPreco.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TxtPreco.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.TxtPreco.Depth = 0;
            this.TxtPreco.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TxtPreco.HideSelection = true;
            this.TxtPreco.LeadingIcon = null;
            this.TxtPreco.Location = new System.Drawing.Point(485, 216);
            this.TxtPreco.Margin = new System.Windows.Forms.Padding(12);
            this.TxtPreco.MaxLength = 32767;
            this.TxtPreco.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.TxtPreco.Name = "TxtPreco";
            this.TxtPreco.PasswordChar = '\0';
            this.TxtPreco.PrefixSuffixText = null;
            this.TxtPreco.ReadOnly = false;
            this.TxtPreco.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TxtPreco.SelectedText = "";
            this.TxtPreco.SelectionLength = 0;
            this.TxtPreco.SelectionStart = 0;
            this.TxtPreco.ShortcutsEnabled = true;
            this.TxtPreco.Size = new System.Drawing.Size(250, 48);
            this.TxtPreco.TabIndex = 10;
            this.TxtPreco.TabStop = false;
            this.TxtPreco.Text = "R$";
            this.TxtPreco.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtPreco.TrailingIcon = null;
            this.TxtPreco.UseSystemPasswordChar = false;
            // 
            // materialComboBox1
            // 
            this.materialComboBox1.AutoResize = false;
            this.materialComboBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialComboBox1.Depth = 0;
            this.materialComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.materialComboBox1.DropDownHeight = 174;
            this.materialComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.materialComboBox1.DropDownWidth = 121;
            this.materialComboBox1.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.materialComboBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialComboBox1.FormattingEnabled = true;
            this.materialComboBox1.IntegralHeight = false;
            this.materialComboBox1.ItemHeight = 43;
            this.materialComboBox1.Items.AddRange(new object[] {
            "CPU",
            "MOBO",
            "RAM",
            "SSD",
            "HDD",
            "GPU",
            "PSU",
            "Gabinete",
            "FANs"});
            this.materialComboBox1.Location = new System.Drawing.Point(485, 71);
            this.materialComboBox1.Margin = new System.Windows.Forms.Padding(12);
            this.materialComboBox1.MaxDropDownItems = 4;
            this.materialComboBox1.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            this.materialComboBox1.Name = "materialComboBox1";
            this.materialComboBox1.Size = new System.Drawing.Size(121, 49);
            this.materialComboBox1.StartIndex = 0;
            this.materialComboBox1.TabIndex = 15;
            // 
            // Tipo
            // 
            this.Tipo.HeaderText = "Tipo";
            this.Tipo.Name = "Tipo";
            // 
            // Descricao
            // 
            this.Descricao.HeaderText = "Descrição";
            this.Descricao.Name = "Descricao";
            // 
            // Preco
            // 
            this.Preco.HeaderText = "R$";
            this.Preco.Name = "Preco";
            // 
            // Estoque
            // 
            this.Estoque.HeaderText = "Estoque";
            this.Estoque.Name = "Estoque";
            // 
            // Forms_CadastroProdutos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.materialComboBox1);
            this.Controls.Add(this.TxtEstoque);
            this.Controls.Add(this.TxtTelefone);
            this.Controls.Add(this.TxtPreco);
            this.Controls.Add(this.ProdutosdataGridView);
            this.Controls.Add(this.btn_CancelarProduto);
            this.Controls.Add(this.btn_ExcluirProduto);
            this.Controls.Add(this.btn_AdicionarProduto);
            this.Name = "Forms_CadastroProdutos";
            this.Text = "Cadastro de Produtos";
            ((System.ComponentModel.ISupportInitialize)(this.ProdutosdataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btn_AdicionarProduto;
        private ReaLTaiizor.Controls.MaterialButton btn_ExcluirProduto;
        private ReaLTaiizor.Controls.MaterialButton btn_CancelarProduto;
        private System.Windows.Forms.DataGridView ProdutosdataGridView;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtEstoque;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtTelefone;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit TxtPreco;
        private ReaLTaiizor.Controls.MaterialComboBox materialComboBox1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descricao;
        private System.Windows.Forms.DataGridViewTextBoxColumn Preco;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estoque;
    }
}