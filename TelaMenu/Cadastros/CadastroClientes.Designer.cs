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
            this.btn_Adicionar = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_Excluir = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_Cancelar = new ReaLTaiizor.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // btn_Adicionar
            // 
            this.btn_Adicionar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Adicionar.AutoSize = false;
            this.btn_Adicionar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Adicionar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Adicionar.Depth = 0;
            this.btn_Adicionar.HighEmphasis = true;
            this.btn_Adicionar.Icon = null;
            this.btn_Adicionar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_Adicionar.Location = new System.Drawing.Point(437, 395);
            this.btn_Adicionar.Margin = new System.Windows.Forms.Padding(12);
            this.btn_Adicionar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_Adicionar.Name = "btn_Adicionar";
            this.btn_Adicionar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Adicionar.Size = new System.Drawing.Size(100, 40);
            this.btn_Adicionar.TabIndex = 0;
            this.btn_Adicionar.Text = "Adicionar";
            this.btn_Adicionar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Adicionar.UseAccentColor = false;
            this.btn_Adicionar.UseVisualStyleBackColor = true;
            this.btn_Adicionar.Click += new System.EventHandler(this.btn_Adicionar_Click);
            // 
            // btn_Excluir
            // 
            this.btn_Excluir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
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
            this.btn_Cancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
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
            // Forms_CadastroClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Excluir);
            this.Controls.Add(this.btn_Adicionar);
            this.Name = "Forms_CadastroClientes";
            this.Text = "Cadastro Clientes";
            this.Load += new System.EventHandler(this.CadastroClientes_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialButton btn_Adicionar;
        private ReaLTaiizor.Controls.MaterialButton btn_Excluir;
        private ReaLTaiizor.Controls.MaterialButton btn_Cancelar;
    }
}