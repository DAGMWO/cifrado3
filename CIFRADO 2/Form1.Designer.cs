namespace CIFRADO_2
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
            textBox1 = new TextBox();
            lblRegistro = new Label();
            btninicio = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(257, 105);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(587, 23);
            textBox1.TabIndex = 1;
            // 
            // lblRegistro
            // 
            lblRegistro.AutoSize = true;
            lblRegistro.Location = new Point(425, 214);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.Size = new Size(50, 15);
            lblRegistro.TabIndex = 2;
            lblRegistro.Text = "Registro";
            // 
            // btninicio
            // 
            btninicio.Location = new Point(553, 214);
            btninicio.Name = "btninicio";
            btninicio.Size = new Size(75, 23);
            btninicio.TabIndex = 3;
            btninicio.Text = "Inicio";
            btninicio.UseVisualStyleBackColor = true;
            btninicio.Click += btninicio_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 466);
            Controls.Add(btninicio);
            Controls.Add(lblRegistro);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Inicio;
        private TextBox textBox1;
        private Label lblRegistro;
        private Button btninicio;
    }
}
