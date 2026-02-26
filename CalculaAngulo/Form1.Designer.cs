namespace CalculaAngulo
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.ÂNGULO = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_seno = new System.Windows.Forms.TextBox();
            this.txt_cosseno = new System.Windows.Forms.TextBox();
            this.txt_tangente = new System.Windows.Forms.TextBox();
            this.txt_angulo = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txt_secante = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ÂNGULO
            // 
            this.ÂNGULO.AutoSize = true;
            this.ÂNGULO.Location = new System.Drawing.Point(44, 104);
            this.ÂNGULO.Name = "ÂNGULO";
            this.ÂNGULO.Size = new System.Drawing.Size(63, 16);
            this.ÂNGULO.TabIndex = 0;
            this.ÂNGULO.Text = "ÂNGULO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(286, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "SENO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(286, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "COSSENO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(286, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "TANGENTE";
            // 
            // txt_seno
            // 
            this.txt_seno.Location = new System.Drawing.Point(270, 92);
            this.txt_seno.Name = "txt_seno";
            this.txt_seno.Size = new System.Drawing.Size(100, 22);
            this.txt_seno.TabIndex = 4;
            // 
            // txt_cosseno
            // 
            this.txt_cosseno.Location = new System.Drawing.Point(270, 144);
            this.txt_cosseno.Name = "txt_cosseno";
            this.txt_cosseno.Size = new System.Drawing.Size(100, 22);
            this.txt_cosseno.TabIndex = 5;
            // 
            // txt_tangente
            // 
            this.txt_tangente.Location = new System.Drawing.Point(270, 188);
            this.txt_tangente.Name = "txt_tangente";
            this.txt_tangente.Size = new System.Drawing.Size(100, 22);
            this.txt_tangente.TabIndex = 6;
            // 
            // txt_angulo
            // 
            this.txt_angulo.Location = new System.Drawing.Point(23, 125);
            this.txt_angulo.Name = "txt_angulo";
            this.txt_angulo.Size = new System.Drawing.Size(100, 22);
            this.txt_angulo.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(33, 166);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_secante
            // 
            this.txt_secante.Location = new System.Drawing.Point(270, 245);
            this.txt_secante.Name = "txt_secante";
            this.txt_secante.Size = new System.Drawing.Size(100, 22);
            this.txt_secante.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(286, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "SECANTE";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_secante);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_angulo);
            this.Controls.Add(this.txt_tangente);
            this.Controls.Add(this.txt_cosseno);
            this.Controls.Add(this.txt_seno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ÂNGULO);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ÂNGULO;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_seno;
        private System.Windows.Forms.TextBox txt_cosseno;
        private System.Windows.Forms.TextBox txt_tangente;
        private System.Windows.Forms.TextBox txt_angulo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_secante;
        private System.Windows.Forms.Label label5;
    }
}

