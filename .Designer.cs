namespace cadastroprofessor
{
    partial class frnprincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frnprincipal));
            this.texttelefone = new System.Windows.Forms.TextBox();
            this.ldlnome = new System.Windows.Forms.Label();
            this.lbltelefone = new System.Windows.Forms.Label();
            this.lblnascimento = new System.Windows.Forms.Label();
            this.btncadastrar = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.login = new System.Windows.Forms.Button();
            this.textnascimento = new System.Windows.Forms.MaskedTextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // texttelefone
            // 
            this.texttelefone.Location = new System.Drawing.Point(12, 161);
            this.texttelefone.Multiline = true;
            this.texttelefone.Name = "texttelefone";
            this.texttelefone.Size = new System.Drawing.Size(138, 20);
            this.texttelefone.TabIndex = 0;
            this.texttelefone.TextChanged += new System.EventHandler(this.texttelefone_TextChanged);
            // 
            // ldlnome
            // 
            this.ldlnome.AutoSize = true;
            this.ldlnome.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldlnome.Location = new System.Drawing.Point(3, 31);
            this.ldlnome.Name = "ldlnome";
            this.ldlnome.Size = new System.Drawing.Size(217, 18);
            this.ldlnome.TabIndex = 3;
            this.ldlnome.Text = "digite o nome do professor:";
            // 
            // lbltelefone
            // 
            this.lbltelefone.AutoSize = true;
            this.lbltelefone.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltelefone.Location = new System.Drawing.Point(30, 145);
            this.lbltelefone.Name = "lbltelefone";
            this.lbltelefone.Size = new System.Drawing.Size(128, 18);
            this.lbltelefone.TabIndex = 4;
            this.lbltelefone.Text = "digite o telefone";
            this.lbltelefone.Click += new System.EventHandler(this.lbltelefone_Click);
            // 
            // lblnascimento
            // 
            this.lblnascimento.AutoSize = true;
            this.lblnascimento.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnascimento.Location = new System.Drawing.Point(9, 224);
            this.lblnascimento.Name = "lblnascimento";
            this.lblnascimento.Size = new System.Drawing.Size(224, 18);
            this.lblnascimento.TabIndex = 5;
            this.lblnascimento.Text = "digite a  data  de nascimento";
            // 
            // btncadastrar
            // 
            this.btncadastrar.Location = new System.Drawing.Point(6, 347);
            this.btncadastrar.Name = "btncadastrar";
            this.btncadastrar.Size = new System.Drawing.Size(75, 23);
            this.btncadastrar.TabIndex = 6;
            this.btncadastrar.Text = "CADASTRAR\r\n";
            this.btncadastrar.UseVisualStyleBackColor = true;
            this.btncadastrar.Click += new System.EventHandler(this.btncadastrar_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.ErrorImage")));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(567, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(301, 135);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.WaitOnLoad = true;
            // 
            // login
            // 
            this.login.Location = new System.Drawing.Point(114, 347);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(75, 23);
            this.login.TabIndex = 9;
            this.login.Text = "login";
            this.login.UseVisualStyleBackColor = true;
            // 
            // textnascimento
            // 
            this.textnascimento.Location = new System.Drawing.Point(6, 255);
            this.textnascimento.Mask = "00/00/0000";
            this.textnascimento.Name = "textnascimento";
            this.textnascimento.Size = new System.Drawing.Size(122, 20);
            this.textnascimento.TabIndex = 12;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(6, 60);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 17;
            // 
            // frnprincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.ClientSize = new System.Drawing.Size(880, 450);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textnascimento);
            this.Controls.Add(this.login);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btncadastrar);
            this.Controls.Add(this.lblnascimento);
            this.Controls.Add(this.lbltelefone);
            this.Controls.Add(this.ldlnome);
            this.Controls.Add(this.texttelefone);
            this.Name = "frnprincipal";
            this.Text = "cadastroprofessor";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox texttelefone;
        private System.Windows.Forms.Label ldlnome;
        private System.Windows.Forms.Label lbltelefone;
        private System.Windows.Forms.Label lblnascimento;
        private System.Windows.Forms.Button btncadastrar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button login;
        private System.Windows.Forms.MaskedTextBox textnascimento;
        private System.Windows.Forms.TextBox textBox2;
    }
}

