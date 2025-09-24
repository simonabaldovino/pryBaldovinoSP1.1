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
            lblUsuario.Location = new Point(57, 58);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(59, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario";
            // 
            // lblModulo
            // 
            lblModulo.AutoSize = true;
            lblModulo.Location = new Point(57, 174);
            lblModulo.Name = "lblModulo";
            lblModulo.Size = new Size(61, 20);
            lblModulo.TabIndex = 1;
            lblModulo.Text = "Módulo";
            // 
            // lblContrasenia
            // 
            lblContrasenia.AutoSize = true;
            lblContrasenia.Location = new Point(57, 113);
            lblContrasenia.Name = "lblContrasenia";
            lblContrasenia.Size = new Size(83, 20);
            lblContrasenia.TabIndex = 2;
            lblContrasenia.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            txtUsuario.ForeColor = Color.Blue;
            txtUsuario.Location = new Point(172, 55);
            txtUsuario.MaxLength = 10;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(170, 27);
            txtUsuario.TabIndex = 3;
            // 
            // txtContrasenia
            // 
            txtContrasenia.Location = new Point(172, 113);
            txtContrasenia.MaxLength = 10;
            txtContrasenia.Name = "txtContrasenia";
            txtContrasenia.PasswordChar = '#';
            txtContrasenia.Size = new Size(170, 27);
            txtContrasenia.TabIndex = 4;
            // 
            // cboModulo
            // 
            cboModulo.FormattingEnabled = true;
            cboModulo.Items.AddRange(new object[] { "ADM -> Administración", "SIST -> Sistemas ", "COM -> Compras", "VTA -> Ventas " });
            cboModulo.Location = new Point(172, 166);
            cboModulo.Name = "cboModulo";
            cboModulo.Size = new Size(170, 28);
            cboModulo.TabIndex = 5;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(413, 54);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(121, 29);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(413, 113);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(121, 29);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmFabricaSintepart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(590, 266);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(cboModulo);
            Controls.Add(txtContrasenia);
            Controls.Add(txtUsuario);
            Controls.Add(lblContrasenia);
            Controls.Add(lblModulo);
            Controls.Add(lblUsuario);
            Name = "frmFabricaSintepart";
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