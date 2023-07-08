using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace NewPingTool
{
    public partial class Form2 : Form
    {
        public Form2(string IPaddRess)// Form2建構子
        {
            InitializeComponent();
            IPtextBox.Text = IPaddRess; //將IPtextBox.Text設定為從From1傳過來的資料
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) //單端口如果打勾的時候
        {
            //控制readonly屬性
            if (checkBox1.Checked == true)
            {
                SinglePorttextBox.ReadOnly = false;
            }
            if (checkBox1.Checked == false)
            {
                SinglePorttextBox.ReadOnly = true;
            }

            //檢查另一個
            if (checkBox2.Checked == true) //如果多端口勾著
            {
                checkBox2.Checked = false;
                MultipleTextBox1.ReadOnly = true;//使多端口的文字框唯讀
                MultipleTextBox2.ReadOnly = true;//使多端口的文字框唯讀
                return;
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) //多端口如果打勾的時候
        {
            //控制readonly屬性
            if (checkBox2.Checked == true)
            {
                MultipleTextBox1.ReadOnly = false;
                MultipleTextBox2.ReadOnly = false;
            }
            if (checkBox2.Checked == false)
            {
                MultipleTextBox1.ReadOnly = true;
                MultipleTextBox2.ReadOnly = true;

            }


            if (checkBox1.Checked == true) //如果單端口勾著
            {
                checkBox1.Checked = false; //取消勾選
                SinglePorttextBox.ReadOnly = true;
                return;
            }

        }
        private void StartButton_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                if (string.IsNullOrWhiteSpace(SinglePorttextBox.Text) || !SinglePorttextBox.Text.All(char.IsDigit) || Convert.ToInt32(SinglePorttextBox.Text) <= 1)
                {
                    MessageBox.Show("間格不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                if (PingHost(IPtextBox.Text, Convert.ToInt32(SinglePorttextBox.Text)) == true)
                {
                    MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "可以連通", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "不可連通\n", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        public static bool PingHost(string OrIPAddress, int Port) //port測試函式 (用法參考於網路)
        {
            IPAddress ipHost;
            if (IPAddress.TryParse(OrIPAddress,out ipHost) == true)
            {
                
            }
            else
            {
                try
                {
                    ipHost = DoGetHostEntry(OrIPAddress);
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            TcpClient tcpScanner = new TcpClient();
            try
            {
                tcpScanner.SendTimeout = 3000;
                tcpScanner.ReceiveTimeout = 3000;
                tcpScanner.Connect(ipHost, Port);

                if (tcpScanner.Connected)
                {
                    MessageBox.Show("位置: " + OrIPAddress + "(" + ipHost + ")" + "\n" + "端口: " + Port + "狀態: 成功", "結果: ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("位置: " + OrIPAddress + "(" + ipHost + ")" + "\n" + "端口: " + Port + "狀態: 失敗", "結果: ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            //try
            //{
            //    using (var client = new TcpClient(OrIPAddress, Port))
            //        client.ReceiveTimeout = 1000;
            //        return true;
            //}
            //catch (SocketException ex)
            //{
            //    MessageBox.Show("Error pinging host:\n" + ex.Message + OrIPAddress + ":" + Port.ToString() + "");
            //    return false;
            //}
            //catch (Exception ex2)
            //{
            //    MessageBox.Show(ex2.Message, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return false;
            //}

        }
        public static IPAddress DoGetHostEntry(string hostname)
        {
            IPAddress GetEdIp = null;
            IPHostEntry host = Dns.GetHostEntry(hostname);

            Console.WriteLine($"GetHostEntry({hostname}) returns:");

            foreach (IPAddress address in host.AddressList)
            {
                GetEdIp = address;
                return address;
            }
            
            return GetEdIp;
        }
    }
}
