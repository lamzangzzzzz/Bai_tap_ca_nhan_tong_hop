using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_tập_cá_nhân_tổng_hợp.BaiTapTuan1
{
    public partial class FormBaiTapTuan1Bai5 : Form
    {
        public FormBaiTapTuan1Bai5()
        {
            InitializeComponent();
        }

        // ✅ Hàm tính Ước số chung lớn nhất (USCLN)
        private int UocSoChungLonNhat(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // ✅ Hàm tính Bội số chung nhỏ nhất (BSCNN)
        private int BoiSoChungNhoNhat(int a, int b)
        {
            if (a == 0 || b == 0) return 0;
            return Math.Abs(a * b) / UocSoChungLonNhat(a, b);
        }

        // ✅ Nút TÌM
        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoA.Text, out int a) ||
                !int.TryParse(txtSoB.Text, out int b))
            {
                MessageBox.Show(
                    "Vui lòng nhập hai số nguyên hợp lệ!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (rdoUSCLN.Checked)
            {
                txtKetQua.Text = UocSoChungLonNhat(a, b).ToString();
            }
            else if (rdoBSCNN.Checked)
            {
                txtKetQua.Text = BoiSoChungNhoNhat(a, b).ToString();
            }
            else
            {
                MessageBox.Show(
                    "Vui lòng chọn phép tính!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // ✅ Nút BỎ QUA
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            txtSoA.Clear();
            txtSoB.Clear();
            txtKetQua.Clear();

            rdoUSCLN.Checked = false;
            rdoBSCNN.Checked = false;

            txtSoA.Focus();
        }

        // ✅ Nút THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

