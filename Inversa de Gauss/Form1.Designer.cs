namespace Inversa_de_Gauss
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnEnviar = new System.Windows.Forms.Button();
            this.rbtn2x2 = new System.Windows.Forms.RadioButton();
            this.rbtnMatriz3x3 = new System.Windows.Forms.RadioButton();
            this.img2x2 = new System.Windows.Forms.PictureBox();
            this.img3x3 = new System.Windows.Forms.PictureBox();
            this.lblMenu4 = new System.Windows.Forms.Label();
            this.lblMenu3 = new System.Windows.Forms.Label();
            this.lblMenu2 = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.img2x2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img3x3)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEnviar
            // 
            this.btnEnviar.BackColor = System.Drawing.Color.Brown;
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnEnviar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.ForeColor = System.Drawing.Color.Black;
            this.btnEnviar.Location = new System.Drawing.Point(447, 601);
            this.btnEnviar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(140, 55);
            this.btnEnviar.TabIndex = 21;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = false;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // rbtn2x2
            // 
            this.rbtn2x2.AutoSize = true;
            this.rbtn2x2.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn2x2.Location = new System.Drawing.Point(753, 525);
            this.rbtn2x2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbtn2x2.Name = "rbtn2x2";
            this.rbtn2x2.Size = new System.Drawing.Size(179, 37);
            this.rbtn2x2.TabIndex = 20;
            this.rbtn2x2.TabStop = true;
            this.rbtn2x2.Text = "Matriz 2x2";
            this.rbtn2x2.UseVisualStyleBackColor = true;
            // 
            // rbtnMatriz3x3
            // 
            this.rbtnMatriz3x3.AutoSize = true;
            this.rbtnMatriz3x3.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMatriz3x3.Location = new System.Drawing.Point(123, 525);
            this.rbtnMatriz3x3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbtnMatriz3x3.Name = "rbtnMatriz3x3";
            this.rbtnMatriz3x3.Size = new System.Drawing.Size(179, 37);
            this.rbtnMatriz3x3.TabIndex = 19;
            this.rbtnMatriz3x3.TabStop = true;
            this.rbtnMatriz3x3.Text = "Matriz 3x3";
            this.rbtnMatriz3x3.UseVisualStyleBackColor = true;
            // 
            // img2x2
            // 
            this.img2x2.Image = ((System.Drawing.Image)(resources.GetObject("img2x2.Image")));
            this.img2x2.Location = new System.Drawing.Point(627, 327);
            this.img2x2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.img2x2.Name = "img2x2";
            this.img2x2.Size = new System.Drawing.Size(389, 244);
            this.img2x2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img2x2.TabIndex = 18;
            this.img2x2.TabStop = false;
            this.img2x2.Click += new System.EventHandler(this.img2x2_Click);
            // 
            // img3x3
            // 
            this.img3x3.Image = ((System.Drawing.Image)(resources.GetObject("img3x3.Image")));
            this.img3x3.Location = new System.Drawing.Point(83, 388);
            this.img3x3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.img3x3.Name = "img3x3";
            this.img3x3.Size = new System.Drawing.Size(256, 145);
            this.img3x3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.img3x3.TabIndex = 17;
            this.img3x3.TabStop = false;
            this.img3x3.Click += new System.EventHandler(this.img3x3_Click);
            // 
            // lblMenu4
            // 
            this.lblMenu4.AutoSize = true;
            this.lblMenu4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu4.Location = new System.Drawing.Point(55, 284);
            this.lblMenu4.Name = "lblMenu4";
            this.lblMenu4.Size = new System.Drawing.Size(962, 38);
            this.lblMenu4.TabIndex = 16;
            this.lblMenu4.Text = "Elija su opción preferida y posteriormente, presione Enviar";
            // 
            // lblMenu3
            // 
            this.lblMenu3.AutoSize = true;
            this.lblMenu3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu3.Location = new System.Drawing.Point(276, 211);
            this.lblMenu3.Name = "lblMenu3";
            this.lblMenu3.Size = new System.Drawing.Size(478, 38);
            this.lblMenu3.TabIndex = 15;
            this.lblMenu3.Text = "¿Qué matriz desea resolver?";
            // 
            // lblMenu2
            // 
            this.lblMenu2.AutoSize = true;
            this.lblMenu2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu2.Location = new System.Drawing.Point(212, 114);
            this.lblMenu2.Name = "lblMenu2";
            this.lblMenu2.Size = new System.Drawing.Size(656, 46);
            this.lblMenu2.TabIndex = 14;
            this.lblMenu2.Text = "siga las siguientes instrucciones";
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.Location = new System.Drawing.Point(115, 38);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(904, 46);
            this.lblMenu.TabIndex = 13;
            this.lblMenu.Text = "Bienvenido al programa de matrices inversas";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1074, 695);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.rbtn2x2);
            this.Controls.Add(this.rbtnMatriz3x3);
            this.Controls.Add(this.img2x2);
            this.Controls.Add(this.img3x3);
            this.Controls.Add(this.lblMenu4);
            this.Controls.Add(this.lblMenu3);
            this.Controls.Add(this.lblMenu2);
            this.Controls.Add(this.lblMenu);
            this.Name = "Form1";
            this.Text = "Menu";
            ((System.ComponentModel.ISupportInitialize)(this.img2x2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img3x3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.RadioButton rbtn2x2;
        private System.Windows.Forms.RadioButton rbtnMatriz3x3;
        private System.Windows.Forms.PictureBox img2x2;
        private System.Windows.Forms.PictureBox img3x3;
        private System.Windows.Forms.Label lblMenu4;
        private System.Windows.Forms.Label lblMenu3;
        private System.Windows.Forms.Label lblMenu2;
        private System.Windows.Forms.Label lblMenu;
    }
}

