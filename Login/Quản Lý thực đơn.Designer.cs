namespace Login
{
    partial class frm_ThucDon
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
            this.pnl_ThongTin = new Guna.UI2.WinForms.Guna2Panel();
            this.pnl_danhsach = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_ThongTin.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_ThongTin
            // 
            this.pnl_ThongTin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(215)))), ((int)(((byte)(200)))));
            this.pnl_ThongTin.BorderRadius = 16;
            this.pnl_ThongTin.BorderThickness = 1;
            this.pnl_ThongTin.Controls.Add(this.label2);
            this.pnl_ThongTin.Controls.Add(this.label1);
            this.pnl_ThongTin.FillColor = System.Drawing.Color.White;
            this.pnl_ThongTin.Location = new System.Drawing.Point(20, 20);
            this.pnl_ThongTin.Name = "pnl_ThongTin";
            this.pnl_ThongTin.Size = new System.Drawing.Size(360, 635);
            this.pnl_ThongTin.TabIndex = 1;
            // 
            // pnl_danhsach
            // 
            this.pnl_danhsach.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(215)))), ((int)(((byte)(200)))));
            this.pnl_danhsach.BorderRadius = 16;
            this.pnl_danhsach.BorderThickness = 1;
            this.pnl_danhsach.FillColor = System.Drawing.Color.White;
            this.pnl_danhsach.Location = new System.Drawing.Point(400, 20);
            this.pnl_danhsach.Name = "pnl_danhsach";
            this.pnl_danhsach.Size = new System.Drawing.Size(690, 635);
            this.pnl_danhsach.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(44)))), ((int)(((byte)(24)))));
            this.label1.Location = new System.Drawing.Point(67, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông tin món ăn";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(30, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã món";
            // 
            // frm_ThucDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 693);
            this.Controls.Add(this.pnl_danhsach);
            this.Controls.Add(this.pnl_ThongTin);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Name = "frm_ThucDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản_Lý_thực_đơn";
            this.pnl_ThongTin.ResumeLayout(false);
            this.pnl_ThongTin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnl_ThongTin;
        private Guna.UI2.WinForms.Guna2Panel pnl_danhsach;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}