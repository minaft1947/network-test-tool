using System;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewPingTool
{
    public partial class Form2 : Form
    {
        int Form ;
        int To ;
        int StartPort;
        int RunAmount;
        int i = 0;
        public Form2(string IPaddRess)// Form2建構子
        {
            InitializeComponent();
            IPtextBox.Text = IPaddRess; //將IPtextBox.Text設定為從From1傳過來的資料
            SetListView();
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
                Multiple_Form_textbox.ReadOnly = true;//使多端口的文字框唯讀
                Multiple_To_textbox.ReadOnly = true;//使多端口的文字框唯讀
                return;
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) //多端口如果打勾的時候
        {
            //控制readonly屬性
            if (checkBox2.Checked == true)
            {
                Multiple_Form_textbox.ReadOnly = false;
                Multiple_To_textbox.ReadOnly = false;
            }
            if (checkBox2.Checked == false)
            {
                Multiple_Form_textbox.ReadOnly = true;
                Multiple_To_textbox.ReadOnly = true;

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
            if (checkBox1.Checked == true && checkBox2.Checked == true) //如果兩個選項同時勾選，則預設勾選單port。
            {
                checkBox2.Checked = false;
                MessageBox.Show("兩種端口範圍一次只能選擇一種", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                label_state.Text = "請先確認範圍格式!";
                return;
            }
            if (checkBox1.Checked == false && checkBox2.Checked == false) //如果兩個選項同時勾選，則預設勾選單port。
            {
                checkBox2.Checked = false;
                MessageBox.Show("兩種端口範圍一次只能選擇一種", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                label_state.Text = "請先確認範圍格式!";
                return;
            }
            if (checkBox1.Checked == true)
            {
                //檢查單一端口號的文字框
                if (string.IsNullOrWhiteSpace(SinglePorttextBox.Text) || !SinglePorttextBox.Text.All(char.IsDigit) || Convert.ToInt32(SinglePorttextBox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    SinglePorttextBox.Text = "格式錯誤!";
                    label_state.Text = "請修正端口號碼錯誤!";
                    return;
                }

                //檢查延遲變數的值
                if (string.IsNullOrWhiteSpace(Delay_textBox.Text) || !Delay_textBox.Text.All(char.IsDigit) || Convert.ToInt32(Delay_textBox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    label_state.Text = "請修正延遲格式錯誤!";
                    return;
                }

                //修改狀態
                label_state.Text = "正在執行單端口測試...";
                label_state.Refresh();

                //執行作業
                if (SinglePingHost(IPtextBox.Text, Convert.ToInt32(SinglePorttextBox.Text), Convert.ToInt32(Delay_textBox.Text)) == true)
                {
                    //debug
                    //MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "可以連通", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label_state.Text = "執行完成(成功!)";

                }
                else
                {
                    //debug
                    //MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "不可連通\n" + "原因: ", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    label_state.Text = "執行完成(失敗!)";
                }
            }
            else if (checkBox2.Checked == true)//如果多端口
            {
                //檢查form textbox的端口號的文字框
                if (string.IsNullOrWhiteSpace(Multiple_Form_textbox.Text) || !Multiple_Form_textbox.Text.All(char.IsDigit) || Convert.ToInt32(Multiple_Form_textbox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    Multiple_Form_textbox.Text = "格式錯誤!"; //提示使用者哪一個文字盒錯誤
                    label_state.Text = "請修正起始端口號碼錯誤!";
                    return;
                }
                //檢查to textbox的端口號的文字框
                if (string.IsNullOrWhiteSpace(Multiple_To_textbox.Text) || !Multiple_To_textbox.Text.All(char.IsDigit) || Convert.ToInt32(Multiple_To_textbox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    Multiple_To_textbox.Text = "格式錯誤!";//提示使用者哪一個文字盒錯誤
                    label_state.Text = "請修正結束端口號碼錯誤!";
                    return;
                }
                //檢查延遲變數的值
                if (string.IsNullOrWhiteSpace(Delay_textBox.Text) || !Delay_textBox.Text.All(char.IsDigit) || Convert.ToInt32(Delay_textBox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    label_state.Text = "請修正延遲格式錯誤!";
                    return;
                }
                label_state.Text = "準備執行多端口測試...";
                label_state.Refresh();

                //檢查完成，開始判斷form與to大小在執行，避免造成無法停止的錯誤。
                Form = Convert.ToInt32(Multiple_Form_textbox.Text);
                To = Convert.ToInt32(Multiple_To_textbox.Text);
                MuitTimer.Interval = Convert.ToInt32(Delay_textBox.Text);
                if (Form <= To && checkBox2.Checked == true)
                {
                    RunAmount = Convert.ToInt32(Multiple_To_textbox.Text) - Convert.ToInt32(Multiple_Form_textbox.Text); //當form比to低時 to減form=執行次數
                    StartPort = Convert.ToInt32(Multiple_Form_textbox.Text); //起始端口
                    i = 0;
                    MuitTimer.Start();
                }
                else if (Form >= To && checkBox2.Checked == true)
                {
                    RunAmount = Convert.ToInt32(Multiple_Form_textbox.Text) - Convert.ToInt32(Multiple_To_textbox.Text); //當to比form低時 to減form=執行次數
                    StartPort = Convert.ToInt32(Multiple_To_textbox.Text); //起始端口
                    i = 0;
                    MuitTimerRef.Start();
                }
            }
        }
        public bool SinglePingHost(string OrIPAddress, int Port, int Delay) //單一port測試函式 (用法參考於網路) v202307029
        {
            //儲存ip位置
            IPAddress ipHost;

            if (IPAddress.TryParse(OrIPAddress, out ipHost) == true)
            {
                try
                {
                    ipHost = DoGetHostEntry(OrIPAddress);
                    if (ipHost == IPAddress.None)
                    {
                        ipHost = IPAddress.None;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("在解析主機時發生意外:\n" + ex.Message);
                }
            }
            TcpClient tcpScanner = new TcpClient();
            try
            {
                if (!tcpScanner.ConnectAsync(OrIPAddress, Port).Wait(Delay))
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), Port, false, "等待回應超時");//紀錄
                    MessageBox.Show("目標: " + OrIPAddress + "(" + ipHost + ")" + "\n端口: " + Port + "\n結果: 不可連通\n", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return false;
                }
                else
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), Port, true, "有服務正在監聽該端口");//紀錄
                    MessageBox.Show("目標: " + OrIPAddress + "(" + ipHost + ")" + "\n端口: " + Port + "\n結果: 可以連通", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("目標: " + OrIPAddress + "(" + ipHost + ")" + "\n端口: " + Port + "\n結果: 測試過程中存在意外\n" + "原因: " + ex.Message, "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AddSubItems(OrIPAddress.ToString(), Port, false, ex.Message);//紀錄
                tcpScanner.Close();
                tcpScanner.Dispose();
                return false;
            }
        }
        public void MultPingHost(string OrIPAddress, int Port, int Delay) //範圍port測試函式 (用法參考於網路) v202307029
        {
            //儲存ip位置
            IPAddress ipHost;

            if (IPAddress.TryParse(OrIPAddress, out ipHost) == true)//解析主機位置(如果今天填入的是網域)
            {
                try
                {
                    ipHost = DoGetHostEntry(OrIPAddress);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            TcpClient tcpScanner = new TcpClient();
            try
            {
                if (!tcpScanner.ConnectAsync(OrIPAddress, Port).Wait(Delay))
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), Port, false, "等待回應超時");//紀錄
                    return;
                }
                else
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), Port, true, "該端口有服務正在監聽");//紀錄
                    return;
                }
            }
            catch (Exception ex)
            {
                tcpScanner.Close();
                tcpScanner.Dispose();
                AddSubItems(OrIPAddress.ToString(), Port, false, ex.Message);//紀錄
                return;
            }
        }
        public void AddSubItems(string IpaddressData, int port, bool result, string reason)
        {
            string ResultRepleace;
            if (result == false)
            {
                ResultRepleace = result.ToString().Replace("False", "失敗");
                
            }
            else
            {
                ResultRepleace = result.ToString().Replace("True", "成功");
            }

            
            //宣告新的物件
            var Data_MainItem_Time = new ListViewItem();//時間
            var Data_Item_Ipaddress = new ListViewItem.ListViewSubItem();//目標
            var Data_Item_Port = new ListViewItem.ListViewSubItem();//端口
            var Data_Item_Result = new ListViewItem.ListViewSubItem();//成敗
            var Data_Item_reason = new ListViewItem.ListViewSubItem();//原因

            //設定物件內容
            Data_MainItem_Time.Text = (DateTime.Now.ToString("HH:mm:ss.ff"));
            Data_Item_Ipaddress.Text = IpaddressData;//端口
            Data_Item_Port.Text = port.ToString();//端口
            Data_Item_Result.Text = ResultRepleace;//成敗
            Data_Item_reason.Text = reason.ToString();//原因

            //設定顏色與判斷
            Data_MainItem_Time.UseItemStyleForSubItems = false;//取消強制所有子項目的顏色
            Data_MainItem_Time.ForeColor = Color.Black;

            if (Data_Item_Result.Text == "失敗")//如果成敗的string=失敗
            {
                Data_Item_Result.ForeColor = Color.Red; //將文字變成紅色
            }
            else if (Data_Item_Result.Text == "成功")
            {
                Data_Item_Result.ForeColor = Color.Lime;
            }

            //新增物品
            MultData_listView.Items.Add(Data_MainItem_Time);//新增主要物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Ipaddress);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Port);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Result);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_reason);//子物品

            //設置焦點
            MultData_listView.EnsureVisible(MultData_listView.Items.Count - 1);

        }
        public static IPAddress DoGetHostEntry(string hostname)//取得主機位置
        {
            IPAddress GetEdIp = null;
            try
            {
                IPHostEntry host = Dns.GetHostEntry(hostname);

                //Console.WriteLine($"GetHostEntry({hostname}) returns:");

                foreach (IPAddress address in host.AddressList)
                {
                    GetEdIp = address;
                }
                return GetEdIp;
            }
            catch
            {
            return GetEdIp;
            }
        }
        public void SetListView() //list view設定建立
        {
            //MultData_listView.UseItemStyleForSubItems = false;
        }

        private void MuitTimer_Tick(object sender, EventArgs e)//計時器
        {
            MultPingHost(IPtextBox.Text, StartPort, Convert.ToInt32(Delay_textBox.Text));
            //label_state.Text = "(" + StartPort + ")count:" + RunAmount + "(" + i + ")";
            label_state.Text = "多端口測試中(" + StartPort + ")";
            label_state.Refresh();
            if (i == RunAmount)
            {
                MuitTimer.Stop();
                label_state.Text = "多端口測試結束(" + StartPort + ")";
                label_state.Refresh();
            }
            StartPort++; //每執行一次就將端口+1
            i++; //每執行一次就將次數+1
        }

        private void MuitTimerRef_Tick(object sender, EventArgs e)
        {
            MultPingHost(IPtextBox.Text, StartPort, Convert.ToInt32(Delay_textBox.Text));
            //label_state.Text = "(" + StartPort + ")count:" + RunAmount + "(" + i + ")";
            label_state.Text = "多端口測試中(" + StartPort + ")";
            label_state.Refresh();
            if (i == RunAmount)
            {
                MuitTimerRef.Stop();
                label_state.Text = "多端口測試結束(" + StartPort + ")";
                label_state.Refresh();
            }
            StartPort++; //每執行一次就將端口+1
            i++; //每執行一次就將次數+1
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            MultData_listView.Items.Clear();//清除所有item並不包含標頭行。
        }
    }
}

