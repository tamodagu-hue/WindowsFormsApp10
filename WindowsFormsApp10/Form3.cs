using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp10
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            btnExec.Enabled = false;
        }

        // チェックボックス判定
        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            btnExec.Enabled =
                chk1.Checked &&
                chk2.Checked &&
                chk3.Checked;
        }

        // マウスが乗った時
        private void btnExec_MouseEnter(object sender, EventArgs e)
        {
            btnExec.BackColor = Color.Black;
            btnExec.ForeColor = Color.Yellow;
        }

        // マウスが離れた時
        private void btnExec_MouseLeave(object sender, EventArgs e)
        {
            btnExec.BackColor = SystemColors.Control;
            btnExec.ForeColor = SystemColors.ControlText;
        }

        // 画像表示モード切替
        private void rdoZoom_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoZoom.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void rdoStretch_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoStretch.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void rdoCenter_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoCenter.Checked)
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
        }
    }
}