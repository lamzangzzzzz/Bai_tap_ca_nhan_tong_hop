using System.Windows.Forms;
using System;

namespace Bài_tập_cá_nhân_tổng_hợp
{
    public partial class FormBaiTapTuan1Bai3 : Form
    {
        public FormBaiTapTuan1Bai3()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }
        private void FormBaiTapTuan1Bai3_Load(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có muốn mở ứng dụng không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                this.Close();
            }
        }
        private void buttonHienThi_Click(object sender, EventArgs e)
        {
            string noiDung = txtNoiDung.Text;

            if (string.IsNullOrWhiteSpace(noiDung))
            {
                MessageBox.Show("Vui lòng nhập nội dung!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(noiDung, "Nội dung bạn nhập là:");
        }
        private void FormBaiTapTuan1Bai3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt && e.KeyCode == Keys.H)
            {
                txtNoiDung.Text = "Xin chào Khoa CNTTKD";
            }
        }
        private void FormBaiTapTuan1Bai3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MessageBox.Show("Bạn vừa nhấp chuột trái!", "Thông báo");
            }
            else if (e.Button == MouseButtons.Right)
            {
                MessageBox.Show("Bạn vừa nhấp chuột phải!", "Thông báo");
            }
            else if (e.Button == MouseButtons.Middle)
            {
                MessageBox.Show("Bạn vừa nhấp chuột giữa!", "Thông báo");
            }
        }
        private void buttonThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}