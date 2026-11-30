namespace Ders3
{
    partial class DigemBank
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DigemBank));
            label1 = new Label();
            label2 = new Label();
            lblBakiye = new Label();
            btnParaCek = new Button();
            btnParaYatir = new Button();
            ımageList1 = new ImageList(components);
            panel1 = new Panel();
            panel2 = new Panel();
            btnCikis = new Button();
            txtTutar = new TextBox();
            panel3 = new Panel();
            label4 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(486, 31);
            label1.Name = "label1";
            label1.Size = new Size(569, 65);
            label1.TabIndex = 1;
            label1.Text = "Digem Banka Hoşgeldiniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(98, 33);
            label2.Name = "label2";
            label2.Size = new Size(332, 86);
            label2.TabIndex = 2;
            label2.Text = "Bakiyeniz: ";
            // 
            // lblBakiye
            // 
            lblBakiye.AutoSize = true;
            lblBakiye.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBakiye.Location = new Point(455, 33);
            lblBakiye.Name = "lblBakiye";
            lblBakiye.Size = new Size(0, 86);
            lblBakiye.TabIndex = 3;
            // 
            // btnParaCek
            // 
            btnParaCek.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnParaCek.Location = new Point(21, 642);
            btnParaCek.Name = "btnParaCek";
            btnParaCek.Size = new Size(724, 198);
            btnParaCek.TabIndex = 4;
            btnParaCek.Text = "Para Çek";
            btnParaCek.UseVisualStyleBackColor = true;
            btnParaCek.Click += btnParaCek_Click;
            // 
            // btnParaYatir
            // 
            btnParaYatir.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnParaYatir.Location = new Point(763, 642);
            btnParaYatir.Name = "btnParaYatir";
            btnParaYatir.Size = new Size(811, 198);
            btnParaYatir.TabIndex = 5;
            btnParaYatir.Text = "Para Yatır";
            btnParaYatir.UseVisualStyleBackColor = true;
            btnParaYatir.Click += btnParaYatir_Click;
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageSize = new Size(16, 16);
            ımageList1.TransparentColor = Color.Transparent;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MintCream;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblBakiye);
            panel1.Location = new Point(12, 239);
            panel1.Name = "panel1";
            panel1.Size = new Size(1553, 158);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(139, 164);
            panel2.Name = "panel2";
            panel2.Size = new Size(551, 200);
            panel2.TabIndex = 7;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Red;
            btnCikis.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(21, 856);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(1553, 198);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // txtTutar
            // 
            txtTutar.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTutar.Location = new Point(455, 39);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(1079, 135);
            txtTutar.TabIndex = 7;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.GradientActiveCaption;
            panel3.Controls.Add(label4);
            panel3.Controls.Add(txtTutar);
            panel3.Location = new Point(12, 416);
            panel3.Name = "panel3";
            panel3.Size = new Size(1553, 200);
            panel3.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 39);
            label4.Name = "label4";
            label4.Size = new Size(294, 128);
            label4.TabIndex = 9;
            label4.Text = "Tutar:";
            // 
            // DigemBank
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1609, 1075);
            Controls.Add(panel3);
            Controls.Add(btnCikis);
            Controls.Add(panel1);
            Controls.Add(btnParaYatir);
            Controls.Add(btnParaCek);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "DigemBank";
            Text = "DigemBank";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label lblBakiye;
        private Button btnParaCek;
        private Button btnParaYatir;
        private ImageList ımageList1;
        private Panel panel1;
        private Button btnCikis;
        private Panel panel2;
        private TextBox txtTutar;
        private Panel panel3;
        private Label label4;
    }
}
