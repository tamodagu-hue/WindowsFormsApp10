using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp10
{
    public partial class Form2 : Form
    {
        public Form2(string text)
        {
            InitializeComponent();
            txtInput.Text = text;
        }

        // 分割ボタン
        private void btnSplit_Click(object sender, EventArgs e)
        {
            string[] data = txtInput.Text
                .Split(',')
                .Select(s => s.Trim())
                .ToArray();

            if (data.Length >= 4)
            {
                txt1.Text = data[0];
                txt2.Text = data[1];
                txt3.Text = data[2];
                txt4.Text = data[3];
            }
            else
            {
                MessageBox.Show("カンマ区切りで4つ以上入力してください");
            }
        }

        // 結合ボタン
        private void btnJoin_Click(object sender, EventArgs e)
        {
            string result = string.Join(", ",
                txt1.Text,
                txt2.Text,
                txt3.Text,
                txt4.Text);

            MessageBox.Show(result);
        }

        // Close
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}