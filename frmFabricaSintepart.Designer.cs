namespace pryBaldovinoSP1._1
{
    partial class frmFabricaSintepart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFabricaSintepart));
            lblUsuario = new Label();
            lblModulo = new Label();
            lblContrasenia = new Label();
            txtUsuario = new TextBox();
            txtContrasenia = new TextBox();
            cboModulo = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(50, 44);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(50, 130);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(49, 15);
            lblModulo.TabIndex = 1;
            lblModulo.Text = "Módulo";
            // 
            // lblContrasenia
            // 
            lblContrasenia.AutoSize = true;
            lblContrasenia.Location = new Point(50, 85);
            lblContrasenia.Name = "lblContrasenia";
            lblContrasenia.Size = new Size(67, 15);
            lblContrasenia.TabIndex = 2;
            lblContrasenia.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.ForeColor = Color.Blue;
            txtUsuario.Location = new Point(150, 41);
            txtUsuario.Margin = new Padding(3, 2, 3, 2);
            txtUsuario.MaxLength = 10;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(149, 23);
            txtUsuario.TabIndex = 3;
            // 
            // txtContrasenia
            // 
            txtContrasenia.Location = new Point(150, 85);
            txtContrasenia.Margin = new Padding(3, 2, 3, 2);
            txtContrasenia.MaxLength = 10;
            txtContrasenia.Name = "txtContrasenia";
            txtContrasenia.PasswordChar = '#';
            txtContrasenia.Size = new Size(149, 23);
            txtContrasenia.TabIndex = 4;
            // 
            // cboModulo
            // 
            cboModulo.FormattingEnabled = true;
            cboModulo.Items.AddRange(new object[] { "ADM -> Administración", "SIST -> Sistemas ", "COM -> Compras", "VTA -> Ventas " });
            cboModulo.Location = new Point(150, 124);
            cboModulo.Margin = new Padding(3, 2, 3, 2);
            cboModulo.Name = "cboModulo";
            cboModulo.Size = new Size(149, 23);
            cboModulo.TabIndex = 5;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(361, 40);
            btnAceptar.Margin = new Padding(3, 2, 3, 2);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(106, 22);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(361, 85);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 22);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmFabricaSintepart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(516, 200);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(cboModulo);
            Controls.Add(txtContrasenia);
            Controls.Add(txtUsuario);
            Controls.Add(lblContrasenia);
            Controls.Add(lblModulo);
            Controls.Add(lblUsuario);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "frmFabricaSintepart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblModulo;
        private Label lblContrasenia;
        private TextBox txtUsuario;
        private TextBox txtContrasenia;
        private ComboBox cboModulo;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}