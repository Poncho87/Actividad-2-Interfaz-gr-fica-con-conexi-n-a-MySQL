namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            txtHost = new TextBox();
            txtBaseDeDatos = new TextBox();
            txtPuerto = new TextBox();
            dataGridView1 = new DataGridView();
            conectar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(106, 77);
            label1.Name = "label1";
            label1.Size = new Size(55, 17);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(95, 115);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 1;
            label2.Text = "Contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(118, 158);
            label3.Name = "label3";
            label3.Size = new Size(37, 17);
            label3.TabIndex = 2;
            label3.Text = "Host";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(95, 193);
            label4.Name = "label4";
            label4.Size = new Size(93, 17);
            label4.TabIndex = 3;
            label4.Text = "Base de datos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(112, 231);
            label5.Name = "label5";
            label5.Size = new Size(49, 17);
            label5.TabIndex = 4;
            label5.Text = "Puerto";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(230, 77);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(149, 23);
            txtUsuario.TabIndex = 5;
            txtUsuario.TextChanged += txUsuario_TextChanged;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(230, 115);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '*';
            txtContraseña.Size = new Size(149, 23);
            txtContraseña.TabIndex = 6;
            txtContraseña.TextChanged += txtContraseña_TextChanged;
            // 
            // txtHost
            // 
            txtHost.Location = new Point(230, 157);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(149, 23);
            txtHost.TabIndex = 7;
            txtHost.TextChanged += txtHost_TextChanged;
            // 
            // txtBaseDeDatos
            // 
            txtBaseDeDatos.Location = new Point(230, 193);
            txtBaseDeDatos.Name = "txtBaseDeDatos";
            txtBaseDeDatos.Size = new Size(149, 23);
            txtBaseDeDatos.TabIndex = 8;
            txtBaseDeDatos.TextChanged += txtBaseDeDatos_TextChanged;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(230, 231);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(149, 23);
            txtPuerto.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(434, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(310, 242);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // conectar
            // 
            conectar.Location = new Point(259, 271);
            conectar.Name = "conectar";
            conectar.Size = new Size(88, 29);
            conectar.TabIndex = 11;
            conectar.Text = "Conectar";
            conectar.UseVisualStyleBackColor = true;
            conectar.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Orange;
            ClientSize = new Size(800, 450);
            Controls.Add(conectar);
            Controls.Add(dataGridView1);
            Controls.Add(txtPuerto);
            Controls.Add(txtBaseDeDatos);
            Controls.Add(txtHost);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuario);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private TextBox txtHost;
        private TextBox txtBaseDeDatos;
        private TextBox txtPuerto;
        private DataGridView dataGridView1;
        private Button conectar;
    }
}
