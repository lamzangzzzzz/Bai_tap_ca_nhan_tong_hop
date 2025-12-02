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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            //this.IsMdiContainer = true;
        }

        private void btnBaiTapTuan1_Click(object sender, EventArgs e)
        {
            FormBaiTapTuan1 form = new FormBaiTapTuan1();
            form.Show();
            this.Hide();
        }

    }
}
