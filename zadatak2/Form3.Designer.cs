namespace zadatak2
{
    partial class Form3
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
            this.lstBox1 = new System.Windows.Forms.ListBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnZatvori3 = new System.Windows.Forms.Button();
            this.btnObrisi3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstBox1
            // 
            this.lstBox1.FormattingEnabled = true;
            this.lstBox1.Location = new System.Drawing.Point(12, 34);
            this.lstBox1.Name = "lstBox1";
            this.lstBox1.Size = new System.Drawing.Size(305, 225);
            this.lstBox1.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "1. A",
            "1. B",
            "1. C",
            "1. D",
            "1. E",
            "1. F",
            "2. A",
            "2. B",
            "2. C",
            "2. D",
            "2. E",
            "2. F",
            ""});
            this.comboBox1.Location = new System.Drawing.Point(340, 34);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(139, 21);
            this.comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Svi učenici";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(337, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Odaberi razred";
            // 
            // btnZatvori3
            // 
            this.btnZatvori3.Location = new System.Drawing.Point(26, 284);
            this.btnZatvori3.Name = "btnZatvori3";
            this.btnZatvori3.Size = new System.Drawing.Size(81, 23);
            this.btnZatvori3.TabIndex = 4;
            this.btnZatvori3.Text = "Zatvori";
            this.btnZatvori3.UseVisualStyleBackColor = true;
            this.btnZatvori3.Click += new System.EventHandler(this.btnZatvori3_Click);
            // 
            // btnObrisi3
            // 
            this.btnObrisi3.Location = new System.Drawing.Point(146, 284);
            this.btnObrisi3.Name = "btnObrisi3";
            this.btnObrisi3.Size = new System.Drawing.Size(81, 23);
            this.btnObrisi3.TabIndex = 5;
            this.btnObrisi3.Text = "Obriši";
            this.btnObrisi3.UseVisualStyleBackColor = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnObrisi3);
            this.Controls.Add(this.btnZatvori3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lstBox1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnZatvori3;
        private System.Windows.Forms.Button btnObrisi3;
    }
}