namespace TelaMenu.Cadastros
{
    partial class Forms_CadastroClientes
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
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.CPF = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.ClientedataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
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
            this.btn_Excluir.Location = new System.Drawing.Point(561, 395);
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
            this.btn_Cancelar.Location = new System.Drawing.Point(685, 395);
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
            this.btn_AdicionarCliente.Location = new System.Drawing.Point(437, 395);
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
            this.ClientedataGridView.Location = new System.Drawing.Point(15, 71);
            this.ClientedataGridView.Margin = new System.Windows.Forms.Padding(12);
            this.ClientedataGridView.Name = "ClientedataGridView";
            this.ClientedataGridView.Size = new System.Drawing.Size(770, 300);
            this.ClientedataGridView.TabIndex = 3;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(370, 406);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(8, 8);
            this.dataGridView2.TabIndex = 4;
            // 
            // CPF
            // 
            this.CPF.Location = new System.Drawing.Point(831, 96);
            this.CPF.Margin = new System.Windows.Forms.Padding(12);
            this.CPF.Name = "CPF";
            this.CPF.Size = new System.Drawing.Size(100, 20);
            this.CPF.TabIndex = 5;
            // 
            // Forms_CadastroClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 450);
            this.Controls.Add(this.CPF);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.ClientedataGridView);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Excluir);
            this.Controls.Add(this.btn_AdicionarCliente);
            this.Name = "Forms_CadastroClientes";
            this.Text = "Cadastro de Clientes";
            this.Load += new System.EventHandler(this.CadastroClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClientedataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ReaLTaiizor.Controls.MaterialButton btn_Excluir;
        private ReaLTaiizor.Controls.MaterialButton btn_Cancelar;
        private ReaLTaiizor.Controls.MaterialButton btn_AdicionarCliente;
        private System.Windows.Forms.DataGridView ClientedataGridView;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox CPF;
    }
}