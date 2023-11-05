using System;
using System.Linq;
using System.Windows.Forms;

namespace NewPingTool
{
    public partial class IntSetValueForm : Form
    {
        int Old_Value;
        public IntSetValueForm(string info ,string co, int value)
        {
            InitializeComponent();
            label1.Text = info;
            label2.Text = co;
            textBox1.Text = value.ToString();
            Old_Value = value;
        }


        private void CancelBotton_Click(object sender, EventArgs e)
        {
            MainForm lForm1 = (MainForm)this.Owner;//把Form2的父窗口指針賦給lForm1  
            lForm1.NewValue = Convert.ToInt32(textBox1.Text);//使用父窗口指針賦值  
            lForm1.NewValue = Old_Value;
            Close();//關閉表單
        }

        private void SetButton_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(textBox1.Text) || !textBox1.Text.All(char.IsDigit) || Convert.ToInt32(textBox1.Text) <= 0)
            {
                MessageBox.Show("值只能為正整數且大於0", "格式錯誤", MessageBoxButtons.OK, MessageBoxIcon.Question);
                textBox1.Text = Old_Value.ToString();
                return;
            }
            else
            {
                MainForm lForm1 = (MainForm)this.Owner;//把Form2的父窗口指針賦給lForm1  
                lForm1.NewValue = Convert.ToInt32(textBox1.Text);//使用父窗口指針賦值  
                Close();
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
