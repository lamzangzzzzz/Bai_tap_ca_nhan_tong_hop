namespace Bài_tập_cá_nhân_tổng_hợp
{
    partial class FormBaiTapTuan1Bai3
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
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.buttonHienThi = new System.Windows.Forms.Button();
            this.buttonThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(450, 80);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(220, 22);
            this.txtNoiDung.TabIndex = 0;
            // 
            // buttonHienThi
            // 
            this.buttonHienThi.Location = new System.Drawing.Point(450, 160);
            this.buttonHienThi.Name = "buttonHienThi";
            this.buttonHienThi.Size = new System.Drawing.Size(100, 35);
            this.buttonHienThi.TabIndex = 1;
            this.buttonHienThi.Text = "Hiển thị";
            this.buttonHienThi.UseVisualStyleBackColor = true;
            this.buttonHienThi.Click += new System.EventHandler(this.buttonHienThi_Click);
            // 
            // buttonThoat
            // 
            this.buttonThoat.Location = new System.Drawing.Point(570, 160);
            this.buttonThoat.Name = "buttonThoat";
            this.buttonThoat.Size = new System.Drawing.Size(100, 35);
            this.buttonThoat.TabIndex = 2;
            this.buttonThoat.Text = "Thoát";
            this.buttonThoat.UseVisualStyleBackColor = true;
            this.buttonThoat.Click += new System.EventHandler(this.buttonThoat_Click);
            // 
            // FormBaiTapTuan1Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 480);
            this.Controls.Add(this.buttonThoat);
            this.Controls.Add(this.buttonHienThi);
            this.Controls.Add(this.txtNoiDung);
            this.KeyPreview = true;
            this.Name = "FormBaiTapTuan1Bai3";
            this.Text = "Bài tập tuần 1 - Bài 3";
            this.Load += new System.EventHandler(this.FormBaiTapTuan1Bai3_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormBaiTapTuan1Bai3_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FormBaiTapTuan1Bai3_MouseDown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Button buttonHienThi;
        private System.Windows.Forms.Button buttonThoat;
    }
}
