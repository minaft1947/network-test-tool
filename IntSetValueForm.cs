using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewPingTool
{
    public partial class IntSetValueForm : Form
    {
        public IntSetValueForm(string info, int value)
        {
            InitializeComponent();
            label1.Text = info;
            textBox1.Text = value.ToString();
        }

        private void CancelBotton_Click(object sender, EventArgs e)
        {
            Close();//關閉表單
        }

        private void SetButton_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(textBox1.Text) || !textBox1.Text.All(char.IsDigit) || Convert.ToInt32(textBox1.Text) <= 0)
            {
                MessageBox.Show("值只能為正整數且大於0", "格式錯誤", MessageBoxButtons.OK, MessageBoxIcon.Question);
                return;
            }
            else
            {
                MainForm lForm1 = (MainForm)this.Owner;//把Form2的父窗口指針賦給lForm1  
                lForm1.NewValue = Convert.ToInt32(textBox1.Text);//使用父窗口指針賦值  
                Close();
            }
        }
    }
}
