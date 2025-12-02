using Bài_tập_cá_nhân_tổng_hợp.BaiTapTuan1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_tập_cá_nhân_tổng_hợp
{
    public partial class FormBaiTapTuan1 : Form
    {
        public FormBaiTapTuan1()
        {
            InitializeComponent();
        }

        private void btnBaiTap3_Click(object sender, EventArgs e)
        {
            MoForm<FormBaiTapTuan1Bai3>();
        }

        private void btnBaiTap4_Click(object sender, EventArgs e)
        {
            MoForm<FormBaiTapTuan1Bai4>();
        }

        private void btnBaiTap5_Click(object sender, EventArgs e)
        {
            MoForm<FormBaiTapTuan1Bai5>();
        }

        // ✅ Mở form riêng + đóng form bài tập cũ
        private void MoForm<T>() where T : Form, new()
        {
            DongTatCaFormBaiTap();

            T form = new T();
            form.StartPosition = FormStartPosition.CenterScreen; // ✅ giữa màn hình
            form.Show();
        }

        // ✅ Đóng các form bài tập đang mở
        private void DongTatCaFormBaiTap()
        {
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f != this && f.GetType().Name.StartsWith("FormBaiTapTuan1Bai"))
                {
                    f.Close();
                }
            }
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            DongTatCaFormBaiTap();

            foreach (Form f in Application.OpenForms)
            {
                if (f is MainForm)
                {
                    f.Show();
                    f.Activate();
                    this.Close();
                    return;
                }
            }

            MainForm main = new MainForm();
            main.StartPosition = FormStartPosition.CenterScreen;
            main.Show();
            this.Close();
        }
    }
}