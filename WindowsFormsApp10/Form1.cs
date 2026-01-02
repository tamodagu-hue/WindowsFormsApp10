using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WinFormsApp10;

namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // フォーム起動時
        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Enabled = true;
        }

        // ファイル選択ボタン
        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofd.FileName;
            }
        }

        // 表示ボタン
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtPath.Text))
            {
                MessageBox.Show("ファイルまたはフォルダが存在しません");
                return;
            }

            txtContent.Text = File.ReadAllText(txtPath.Text);

            DialogResult result = MessageBox.Show(
                "画面遷移してよろしいですか？",
                "確認",
                MessageBoxButtons.OKCancel);

            if (result == DialogResult.OK)
            {
                Form2 f2 = new Form2(txtContent.Text);
                f2.ShowDialog();
            }
        }

        // 背景色変更
        private void btnYellow_Click(object sender, EventArgs e)
        {
            BackColor = Color.Yellow;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            BackColor = Color.Green;
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            BackColor = Color.Blue;
        }

        // 時計表示
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}