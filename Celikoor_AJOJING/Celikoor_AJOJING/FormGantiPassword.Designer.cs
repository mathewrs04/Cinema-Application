
namespace Celikoor_AJOJING
{
    partial class FormGantiPassword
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
            this.label1 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxPassLama = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonKeluar = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelUlangPass = new System.Windows.Forms.Label();
            this.labelPassCek = new System.Windows.Forms.Label();
            this.textBoxUlangiPass = new System.Windows.Forms.TextBox();
            this.textBoxPassBaru = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Tan;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(571, 56);
            this.label1.TabIndex = 24;
            this.label1.Text = "Ganti Password";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(8, 104);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(144, 17);
            this.label10.TabIndex = 13;
            this.label10.Text = "Ulangi Passworrd :";
            // 
            // textBoxPassLama
            // 
            this.textBoxPassLama.Location = new System.Drawing.Point(158, 21);
            this.textBoxPassLama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassLama.Name = "textBoxPassLama";
            this.textBoxPassLama.Size = new System.Drawing.Size(399, 22);
            this.textBoxPassLama.TabIndex = 5;
            this.textBoxPassLama.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxPassLama.TextChanged += new System.EventHandler(this.textBoxPassLama_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(26, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "Password Baru :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "Password Lama :";
            // 
            // buttonKeluar
            // 
            this.buttonKeluar.BackColor = System.Drawing.Color.Tan;
            this.buttonKeluar.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonKeluar.ForeColor = System.Drawing.Color.White;
            this.buttonKeluar.Location = new System.Drawing.Point(448, 242);
            this.buttonKeluar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonKeluar.Name = "buttonKeluar";
            this.buttonKeluar.Size = new System.Drawing.Size(136, 37);
            this.buttonKeluar.TabIndex = 28;
            this.buttonKeluar.Text = "&Keluar";
            this.buttonKeluar.UseVisualStyleBackColor = false;
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.BackColor = System.Drawing.Color.Tan;
            this.buttonSimpan.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSimpan.ForeColor = System.Drawing.Color.White;
            this.buttonSimpan.Location = new System.Drawing.Point(13, 242);
            this.buttonSimpan.Margin = new System.Windows.Forms.Padding(4);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(136, 37);
            this.buttonSimpan.TabIndex = 26;
            this.buttonSimpan.Text = "&Simpan";
            this.buttonSimpan.UseVisualStyleBackColor = false;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Bisque;
            this.panel1.Controls.Add(this.labelUlangPass);
            this.panel1.Controls.Add(this.labelPassCek);
            this.panel1.Controls.Add(this.textBoxUlangiPass);
            this.panel1.Controls.Add(this.textBoxPassBaru);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.textBoxPassLama);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(12, 75);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(572, 149);
            this.panel1.TabIndex = 25;
            // 
            // labelUlangPass
            // 
            this.labelUlangPass.AutoSize = true;
            this.labelUlangPass.ForeColor = System.Drawing.Color.Red;
            this.labelUlangPass.Location = new System.Drawing.Point(158, 128);
            this.labelUlangPass.Name = "labelUlangPass";
            this.labelUlangPass.Size = new System.Drawing.Size(178, 17);
            this.labelUlangPass.TabIndex = 30;
            this.labelUlangPass.Text = "Pengulangan Tidak Sesuai";
            this.labelUlangPass.Visible = false;
            // 
            // labelPassCek
            // 
            this.labelPassCek.AutoSize = true;
            this.labelPassCek.ForeColor = System.Drawing.Color.Red;
            this.labelPassCek.Location = new System.Drawing.Point(155, 43);
            this.labelPassCek.Name = "labelPassCek";
            this.labelPassCek.Size = new System.Drawing.Size(155, 17);
            this.labelPassCek.TabIndex = 29;
            this.labelPassCek.Text = "Password Tidak Sesuai";
            this.labelPassCek.Visible = false;
            // 
            // textBoxUlangiPass
            // 
            this.textBoxUlangiPass.Location = new System.Drawing.Point(158, 104);
            this.textBoxUlangiPass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxUlangiPass.Name = "textBoxUlangiPass";
            this.textBoxUlangiPass.Size = new System.Drawing.Size(399, 22);
            this.textBoxUlangiPass.TabIndex = 19;
            this.textBoxUlangiPass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxUlangiPass.TextChanged += new System.EventHandler(this.textBoxUlangiPass_TextChanged);
            // 
            // textBoxPassBaru
            // 
            this.textBoxPassBaru.Location = new System.Drawing.Point(158, 62);
            this.textBoxPassBaru.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxPassBaru.Name = "textBoxPassBaru";
            this.textBoxPassBaru.Size = new System.Drawing.Size(399, 22);
            this.textBoxPassBaru.TabIndex = 18;
            this.textBoxPassBaru.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxPassBaru.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // FormGantiPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(600, 285);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonKeluar);
            this.Controls.Add(this.buttonSimpan);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormGantiPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormGantiPassword";
            this.Load += new System.EventHandler(this.FormGantiPassword_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBoxPassLama;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonKeluar;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBoxPassBaru;
        private System.Windows.Forms.TextBox textBoxUlangiPass;
        private System.Windows.Forms.Label labelUlangPass;
        private System.Windows.Forms.Label labelPassCek;
    }
}