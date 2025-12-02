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
    public partial class FormBaiTapTuan1Bai4 : Form
    {
        public FormBaiTapTuan1Bai4()
        {
            InitializeComponent();

            txtSo1.KeyPress += TextBox_KeyPress_ChiNhapSo;
            txtSo2.KeyPress += TextBox_KeyPress_ChiNhapSo;
        }

        private void TextBox_KeyPress_ChiNhapSo(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            double so1 = LayGiaTri(txtSo1);
            double so2 = LayGiaTri(txtSo2);
            txtKetQua.Text = (so1 + so2).ToString();
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            double so1 = LayGiaTri(txtSo1);
            double so2 = LayGiaTri(txtSo2);
            txtKetQua.Text = (so1 - so2).ToString();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            double so1 = LayGiaTri(txtSo1);
            double so2 = LayGiaTri(txtSo2);
            txtKetQua.Text = (so1 * so2).ToString();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            double so1 = LayGiaTri(txtSo1);
            double so2 = LayGiaTri(txtSo2);

            if (so2 == 0)
            {
                MessageBox.Show(
                    "Không thể chia cho 0!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            txtKetQua.Text = (so1 / so2).ToString();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            txtSo1.Clear();
            txtSo2.Clear();
            txtKetQua.Clear();
        }

        private double LayGiaTri(TextBox txt)
        {
            if (double.TryParse(txt.Text, out double value))
                return value;
            return 0;
        }
    }
}
