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
            btninicio = new Button();
            txtCifrado1 = new TextBox();
            txtDecifrado2 = new TextBox();
            btnDecifrado = new Button();
            txtDecifrado = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(65, 53);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(587, 23);
            textBox1.TabIndex = 1;
            // 
            // btninicio
            // 
            btninicio.Location = new Point(461, 95);
            btninicio.Name = "btninicio";
            btninicio.Size = new Size(75, 23);
            btninicio.TabIndex = 3;
            btninicio.Text = "Cifrado";
            btninicio.UseVisualStyleBackColor = true;
            btninicio.Click += btninicio_Click;
            // 
            // txtCifrado1
            // 
            txtCifrado1.Location = new Point(85, 125);
            txtCifrado1.Name = "txtCifrado1";
            txtCifrado1.Size = new Size(204, 23);
            txtCifrado1.TabIndex = 4;
            // 
            // txtDecifrado2
            // 
            txtDecifrado2.Location = new Point(124, 362);
            txtDecifrado2.Name = "txtDecifrado2";
            txtDecifrado2.Size = new Size(176, 23);
            txtDecifrado2.TabIndex = 8;
            // 
            // btnDecifrado
            // 
            btnDecifrado.Location = new Point(500, 332);
            btnDecifrado.Name = "btnDecifrado";
            btnDecifrado.Size = new Size(75, 23);
            btnDecifrado.TabIndex = 7;
            btnDecifrado.Text = "Decifrado";
            btnDecifrado.UseVisualStyleBackColor = true;
            btnDecifrado.Click += btnDecifrado_Click;
            // 
            // txtDecifrado
            // 
            txtDecifrado.Location = new Point(104, 290);
            txtDecifrado.Name = "txtDecifrado";
            txtDecifrado.Size = new Size(587, 23);
            txtDecifrado.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1106, 466);
            Controls.Add(txtDecifrado2);
            Controls.Add(btnDecifrado);
            Controls.Add(txtDecifrado);
            Controls.Add(txtCifrado1);
            Controls.Add(btninicio);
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
        private Button btninicio;
        private TextBox txtCifrado1;
        private TextBox txtDecifrado2;
        private Button btnDecifrado;
        private TextBox txtDecifrado;
    }
}
