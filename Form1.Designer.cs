namespace misi_its_1
{
    partial class Form1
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
            this.btnText = new System.Windows.Forms.Button();
            this.lblSapaan = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSapaan1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnText
            // 
            this.btnText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnText.Location = new System.Drawing.Point(284, 230);
            this.btnText.Name = "btnText";
            this.btnText.Size = new System.Drawing.Size(202, 35);
            this.btnText.TabIndex = 0;
            this.btnText.Text = "Tampil Sapaan";
            this.btnText.UseVisualStyleBackColor = true;
            this.btnText.Click += new System.EventHandler(this.btnText_Click);
            // 
            // lblSapaan
            // 
            this.lblSapaan.AutoSize = true;
            this.lblSapaan.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.lblSapaan.Location = new System.Drawing.Point(278, 64);
            this.lblSapaan.Name = "lblSapaan";
            this.lblSapaan.Size = new System.Drawing.Size(0, 32);
            this.lblSapaan.TabIndex = 1;
            this.lblSapaan.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(284, 187);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(206, 26);
            this.txtNama.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(320, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "Masukan Nama";
            // 
            // lblSapaan1
            // 
            this.lblSapaan1.AutoSize = true;
            this.lblSapaan1.Font = new System.Drawing.Font("Mistral", 16F, System.Drawing.FontStyle.Bold);
            this.lblSapaan1.Location = new System.Drawing.Point(287, 316);
            this.lblSapaan1.Name = "lblSapaan1";
            this.lblSapaan1.Size = new System.Drawing.Size(0, 38);
            this.lblSapaan1.TabIndex = 4;
            this.lblSapaan1.Click += new System.EventHandler(this.lblSapaan1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblSapaan1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.lblSapaan);
            this.Controls.Add(this.btnText);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnText;
        private System.Windows.Forms.Label lblSapaan;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSapaan1;
    }
}

