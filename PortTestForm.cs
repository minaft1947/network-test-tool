using System;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Windows.Forms;

namespace NewPingTool
{
    public partial class PortTestForm : Form
    {
        int Form ;
        int To ;
        int StartPort;
        int RunAmount;
        int i = 0;
        string ConvertipHost;
        public PortTestForm(string IPaddRess)// Form2建構子
        {
            InitializeComponent();
            IPtextBox.Text = IPaddRess; //將IPtextBox.Text設定為從From1傳過來的資料
            SetListView();
            Status_Bar_Button.Text = "當前沒有作業正在被執行...";
            Status_Bar_FunctionReturn.Text = "沒有執行意外...";
            Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
            Status_Bar_RunStatus.Text = "當前沒有正在執行的階段...";
            StatusStrip.Refresh();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) //單端口如果打勾的時候
        {
            //控制readonly屬性
            if (checkBox1.Checked == true)
            {
                SinglePorttextBox.ReadOnly = false;
                //檢查另一個
                if (checkBox2.Checked == true) //如果多端口勾著
                {
                    checkBox2.Checked = false;
                    Multiple_Form_textbox.ReadOnly = true;//使多端口的文字框唯讀
                    Multiple_To_textbox.ReadOnly = true;//使多端口的文字框唯讀
                }
                return;
            }
            if (checkBox1.Checked == false)
            {
                SinglePorttextBox.ReadOnly = true;
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) //多端口如果打勾的時候
        {
            //控制readonly屬性
            if (checkBox2.Checked == true)
            {
                Multiple_Form_textbox.ReadOnly = false;
                Multiple_To_textbox.ReadOnly = false;
                if (checkBox1.Checked == true) //如果單端口勾著
                {
                    checkBox1.Checked = false; //取消勾選
                    SinglePorttextBox.ReadOnly = true;
                }
                return;
            }
            if (checkBox2.Checked == false)
            {
                Multiple_Form_textbox.ReadOnly = true;
                Multiple_To_textbox.ReadOnly = true;

            }

        }
        private void StartButton_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true && checkBox2.Checked == true) //如果兩個選項同時勾選，則預設勾選單port。
            {
                checkBox2.Checked = false;
                Status_Bar_FunctionReturn.Text = "錯誤: 請先確認範圍格式!";
                Status_Bar_FunctionReturn.ForeColor = Color.Red;
                Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                StatusStrip.Refresh();
                MessageBox.Show("兩種端口範圍一次只能選擇一種", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            if (checkBox1.Checked == false && checkBox2.Checked == false) //如果兩個選項同時勾選，則預設勾選單port。
            {
                Status_Bar_FunctionReturn.Text = "錯誤: 請先確認範圍格式!";
                Status_Bar_FunctionReturn.ForeColor = Color.Red;
                Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                StatusStrip.Refresh();
                checkBox1.Checked = true;
                MessageBox.Show("請選擇其中一種範圍", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            if (checkBox1.Checked == true)
            {
                //檢查單一端口號的文字框
                if (string.IsNullOrWhiteSpace(SinglePorttextBox.Text) || !SinglePorttextBox.Text.All(char.IsDigit) || Convert.ToInt32(SinglePorttextBox.Text) < 1)
                {
                    SinglePorttextBox.Text = "格式錯誤!";
                    Status_Bar_FunctionReturn.Text = "錯誤: 請修正端口號碼錯誤!";
                    Status_Bar_FunctionReturn.ForeColor = Color.Red;
                    Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                    Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                    StatusStrip.Refresh();
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                //檢查延遲變數的值
                if (string.IsNullOrWhiteSpace(Delay_textBox.Text) || !Delay_textBox.Text.All(char.IsDigit) || Convert.ToInt32(Delay_textBox.Text) < 1)
                {
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    Status_Bar_FunctionReturn.Text = "錯誤: 請修正延遲格式錯誤!";
                    Status_Bar_FunctionReturn.ForeColor = Color.Red;
                    Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                    Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                    StatusStrip.Refresh();
                    return;
                }

                //修改狀態
                Status_Bar_FunctionReturn.Text = "結果: 等待中...";
                Status_Bar_Button.Text = "動作: 開始按鈕作用中!";
                Status_Bar_RunStatus.Text = "執行狀態: 初始化執行中...";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                StatusStrip.Refresh();

                //執行作業
                if (SinglePingHost(IPtextBox.Text, Convert.ToInt32(SinglePorttextBox.Text), Convert.ToInt32(Delay_textBox.Text)) == true)
                {
                    //debug
                    //MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "可以連通", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Status_Bar_FunctionReturn.Text = "結果: 執行完成(成功!)";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                    Status_Bar_RunStatus.Text = "執行狀態: 結束!";
                    StatusStrip.Refresh();

                }
                else
                {
                    //debug
                    //MessageBox.Show("目標:" + IPtextBox.Text + "\n端口: " + SinglePorttextBox.Text + "不可連通\n" + "原因: ", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Status_Bar_FunctionReturn.Text = "執行完成(失敗!)";
                    Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    Status_Bar_RunStatus.Text = "執行狀態: 結束!";
                    StatusStrip.Refresh();
                }
            }
            else if (checkBox2.Checked == true)//如果多端口
            {
                //檢查form textbox的端口號的文字框
                if (string.IsNullOrWhiteSpace(Multiple_Form_textbox.Text) || !Multiple_Form_textbox.Text.All(char.IsDigit) || Convert.ToInt32(Multiple_Form_textbox.Text) < 1)
                {
                    Multiple_Form_textbox.Text = "格式錯誤!"; //提示使用者哪一個文字盒錯誤
                    Status_Bar_FunctionReturn.Text = "錯誤: 請修正起始端口號碼錯誤!";
                    Status_Bar_FunctionReturn.ForeColor = Color.Red;
                    Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                    Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                //檢查to textbox的端口號的文字框
                if (string.IsNullOrWhiteSpace(Multiple_To_textbox.Text) || !Multiple_To_textbox.Text.All(char.IsDigit) || Convert.ToInt32(Multiple_To_textbox.Text) < 1)
                {
                    Multiple_To_textbox.Text = "格式錯誤!";//提示使用者哪一個文字盒錯誤
                    Status_Bar_FunctionReturn.Text = "錯誤: 請修正結束端口號碼錯誤!";
                    Status_Bar_FunctionReturn.ForeColor = Color.Red;
                    Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                    Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                //檢查延遲變數的值
                if (string.IsNullOrWhiteSpace(Delay_textBox.Text) || !Delay_textBox.Text.All(char.IsDigit) || Convert.ToInt32(Delay_textBox.Text) < 1)
                {
                    Status_Bar_FunctionReturn.Text = "錯誤: 請修正延遲格式錯誤!";
                    Status_Bar_FunctionReturn.ForeColor = Color.Red;
                    Status_Bar_Button.Text = "動作: 開始按鈕已停止作用!";
                    Status_Bar_RunStatus.Text = "執行狀態: 執行被中斷!";
                    MessageBox.Show("端口號碼不可以留空或者非數字或者小於1", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                Status_Bar_FunctionReturn.Text = "結果: 正在執行多端口測試...";
                Status_Bar_Button.Text = "動作: 開始按鈕作用中!";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                Status_Bar_RunStatus.Text = "執行狀態: 執行中...";
                StatusStrip.Refresh();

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
            //檢查ip位置
            if (IPAddress.TryParse(OrIPAddress, out _) == true || IPAddress.TryParse(OrIPAddress, out _) == false)
            {
                ipHost = DoGetHostEntry(OrIPAddress);
                Status_Bar_RunStatus.Text = "執行狀態: 正在解析目標主機位置...";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                if (ipHost == IPAddress.None)
                {
                    ConvertipHost = "解析不能";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                }
                else if (Convert.ToString(ipHost) == "0.0.0.0" || Convert.ToString(ipHost) == "127.0.0.1")
                {
                    ConvertipHost = "本機位置";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                }
                else if(ipHost == null)
                {
                    ConvertipHost = "該主機不可解析";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                }
                else
                {
                    ConvertipHost = Convert.ToString(ipHost);
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                }
            }
            else
            {
                AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, false, "目標位置無效");//紀錄
                Status_Bar_FunctionReturn.Text = "執行未完成(失敗!)";
                Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                Status_Bar_RunStatus.Text = "執行狀態: 因為意外而結束!";
                Status_Bar_FunctionReturn.ForeColor = Color.Red;
                MessageBox.Show("目標: " + OrIPAddress + "(" + ConvertipHost + ")" + "\n端口: " + Port + "\n結果: 目標位置無效!\n", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            //檢查通過，開始執行
            TcpClient tcpScanner = new TcpClient();
            Status_Bar_RunStatus.Text = "執行狀態: 正在建立TCP連線....";
            try
            {
                if (!tcpScanner.ConnectAsync(OrIPAddress, Port).Wait(Delay))
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, false, "等待回應超時");//紀錄
                    Status_Bar_RunStatus.Text = "執行狀態: 本次測試完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    MessageBox.Show("目標: " + OrIPAddress + "(" + ConvertipHost + ")" + "\n端口: " + Port + "\n結果: 不可連通\n", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    return false;
                }
                else
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, true, "有服務正在監聽該端口");//紀錄
                    Status_Bar_RunStatus.Text = "執行狀態: 本次測試完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    MessageBox.Show("目標: " + OrIPAddress + "(" + ConvertipHost + ")" + "\n端口: " + Port + "\n結果: 可以連通", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                tcpScanner.Close();
                tcpScanner.Dispose();
                Status_Bar_FunctionReturn.Text = "執行未完成(失敗!)";
                Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                Status_Bar_RunStatus.Text = "執行狀態: 因為意外而結束!";
                AddSubItems(OrIPAddress.ToString(), ConvertipHost , Port, false, ex.Message);//紀錄
                MessageBox.Show("目標: " + OrIPAddress + "(" + ConvertipHost + ")" + "\n端口: " + Port + "\n結果: 測試過程中存在意外\n" + "原因: " + ex.Message, "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return false;
            }
        }
        public void MultPingHost(string OrIPAddress, int Port, int Delay) //範圍port測試函式 (用法參考於網路) v202307029
        {
            //儲存ip位置
            IPAddress ipHost;
            //檢查ip位置
            if (IPAddress.TryParse(OrIPAddress, out _) == true || IPAddress.TryParse(OrIPAddress, out _) == false)
            {
                Status_Bar_RunStatus.Text = "執行狀態: 正在解析目標主機位置...";
                ipHost = DoGetHostEntry(OrIPAddress);
                if (ipHost == IPAddress.None)
                {
                    ConvertipHost = "解析不能";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                }
                else if (Convert.ToString(ipHost) == "0.0.0.0" || Convert.ToString(ipHost) == "127.0.0.1")
                {
                    ConvertipHost = "本機位置";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                }
                else if (ipHost == null)
                {
                    ConvertipHost = "該主機不可解析";
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                }
                else
                {
                    ConvertipHost = Convert.ToString(ipHost);
                    Status_Bar_RunStatus.Text = "執行狀態: 解析完成...";
                }
            }
            else
            {
                
                AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, false, "目標位置無效");//紀錄
                Status_Bar_FunctionReturn.Text = "結果:  執行未完成(失敗!)";
                Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                Status_Bar_RunStatus.Text = "執行狀態: 因為意外而結束!";
                Status_Bar_FunctionReturn.ForeColor = Color.Red;
                MessageBox.Show("目標: " + OrIPAddress + "(" + ConvertipHost + ")" + "\n端口: " + Port + "\n結果: 由於目標位置無效，自動掃描作業已終止!\n", "測試結果:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //開始測試
            TcpClient tcpScanner = new TcpClient();
            try
            {
                if (!tcpScanner.ConnectAsync(OrIPAddress, Port).Wait(Delay))
                {
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, false, "等待回應超時");//紀錄
                    Status_Bar_RunStatus.Text = "執行狀態:  本次測試完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    return;
                }
                else
                {
                    
                    tcpScanner.Close();
                    tcpScanner.Dispose();
                    AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, true, "該端口有服務正在監聽");//紀錄
                    Status_Bar_RunStatus.Text = "執行狀態:  本次測試完成...";
                    Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                    StatusStrip.Refresh();
                    return;
                }
            }
            catch (Exception ex)
            {
                tcpScanner.Close();
                tcpScanner.Dispose();
                AddSubItems(OrIPAddress.ToString(), ConvertipHost, Port, false, ex.Message);//紀錄
                Status_Bar_FunctionReturn.Text = "結果: 執行未完成(失敗!)";
                Status_Bar_Button.Text = "動作: 開始按鈕執行完成!";
                Status_Bar_RunStatus.Text = "執行狀態: 因為意外而結束!";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                StatusStrip.Refresh();
                return;
            }
        }
        public void AddSubItems(string IpaddressData, string ConvertIpaddressData, int port, bool result, string reason)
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
            var Data_Item_Convert_Ipaddress = new ListViewItem.ListViewSubItem();//目標
            var Data_Item_Port = new ListViewItem.ListViewSubItem();//端口
            var Data_Item_Result = new ListViewItem.ListViewSubItem();//成敗
            var Data_Item_reason = new ListViewItem.ListViewSubItem();//原因

            //設定物件內容
            Data_MainItem_Time.Text = (DateTime.Now.ToString("HH:mm:ss.ff"));
            Data_Item_Ipaddress.Text = IpaddressData;//目標主機ip
            Data_Item_Convert_Ipaddress.Text = ConvertIpaddressData;//目標ip轉換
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

            if (Data_Item_Convert_Ipaddress.Text == "解析不能")
            {
                Data_Item_Convert_Ipaddress.ForeColor = Color.Red;
            }
            else if (Data_Item_Convert_Ipaddress.Text=="本機位置")
            {
                Data_Item_Convert_Ipaddress.ForeColor = Color.Red;
            }
            else if (Data_Item_Convert_Ipaddress.Text == "該主機不可解析")
            {
                Data_Item_Convert_Ipaddress.ForeColor = Color.Red;
            }

            //新增物品
            MultData_listView.Items.Add(Data_MainItem_Time);//新增主要物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Ipaddress);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Convert_Ipaddress);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Port);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_Result);//子物品
            Data_MainItem_Time.SubItems.Add(Data_Item_reason);//子物品

            //設置焦點
            MultData_listView.EnsureVisible(MultData_listView.Items.Count - 1);

        }
        public IPAddress DoGetHostEntry(string hostname)//取得主機位置
        {

            IPAddress GetEdIp = null;
            Status_Bar_RunStatus.Text = "執行狀態: 正在解析目標主機位置...(階段: 1)";
            StatusStrip.Refresh();
            try
            {
                IPHostEntry host = Dns.GetHostEntry(hostname);

                //Console.WriteLine($"GetHostEntry({hostname}) returns:");
                Status_Bar_RunStatus.Text = "執行狀態: 正在解析目標主機位置...(階段: 2)";
                StatusStrip.Refresh();
                foreach (IPAddress address in host.AddressList)
                {
                    return address;
                }
                return GetEdIp;
            }
            catch
            {
                Status_Bar_RunStatus.Text = "執行狀態: 正在解析目標主機位置...(階段: 3)";
                StatusStrip.Refresh();
                return GetEdIp;
            }
        }
        public void SetListView() //list view設定建立
        {
            //MultData_listView.UseItemStyleForSubItems = false;
            MultData_listView.Items.Clear();//清除開發範例用之item
        }

        private void MuitTimer_Tick(object sender, EventArgs e)//順向port ping計時器
        {
            MultPingHost(IPtextBox.Text, StartPort, Convert.ToInt32(Delay_textBox.Text));
            //Status_Bar_FunctionReturn.Text = "(" + StartPort + ")count:" + RunAmount + "(" + i + ")";
            Status_Bar_FunctionReturn.Text = "結果: 多端口測試中(" + StartPort + ")";
            Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
            StatusStrip.Refresh();
            if (i == RunAmount)
            {
                MuitTimer.Stop();
                Status_Bar_FunctionReturn.Text = "結果: 多端口測試結束(" + StartPort + ")";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                StatusStrip.Refresh();
            }
            StartPort++; //每執行一次就將端口+1
            i++; //每執行一次就將次數+1
        }

        private void MuitTimerRef_Tick(object sender, EventArgs e)//反向port ping計時器
        {
            MultPingHost(IPtextBox.Text, StartPort, Convert.ToInt32(Delay_textBox.Text));
            //Status_Bar_FunctionReturn.Text = "(" + StartPort + ")count:" + RunAmount + "(" + i + ")";
            Status_Bar_FunctionReturn.Text = "結果: 多端口測試中(" + StartPort + ")";
            Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
            StatusStrip.Refresh();
            if (i == RunAmount)
            {
                MuitTimerRef.Stop();
                Status_Bar_FunctionReturn.Text = "結果: 多端口測試結束(" + StartPort + ")";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
                StatusStrip.Refresh();
            }
            StartPort++; //每執行一次就將端口+1
            i++; //每執行一次就將次數+1
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            MultData_listView.Items.Clear();//清除所有item並不包含標頭行。
            Status_Bar_FunctionReturn.Text = "結果: 所有紀錄資料已被清除!";
            Status_Bar_Button.Text = "動作: 清除執行完成!";
            Status_Bar_RunStatus.Text = "執行狀態: 已完成!";
            Status_Bar_FunctionReturn.ForeColor = Color.DarkGreen;
            StatusStrip.Refresh();
            return;
        }

        private void Stop_Button_Click(object sender, EventArgs e)
        {
            if (MuitTimer.Enabled || MuitTimerRef.Enabled)
            {
                MuitTimer.Stop();
                MuitTimerRef.Stop();
                Status_Bar_FunctionReturn.Text = "結果: 執行已被中止!";
                Status_Bar_Button.Text = "動作: 停止按鈕執行完成!";
                Status_Bar_RunStatus.Text = "執行狀態: 多端口測試作業已被中止!";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                return;
            }
            else
            {
                Status_Bar_FunctionReturn.Text = "結果: 沒有任何作業被中止!";
                Status_Bar_Button.Text = "動作: 停止按鈕執行完成!";
                Status_Bar_RunStatus.Text = "執行狀態: 沒有執行中的作業!";
                Status_Bar_FunctionReturn.ForeColor = Color.DarkGoldenrod;
                return;
            }
        }

        private void Status_Bar_Button_TextChanged(object sender, EventArgs e)
        {
            StatusStrip.Refresh();
        }

        private void Status_Bar_FunctionReturn_TextChanged(object sender, EventArgs e)
        {
            StatusStrip.Refresh();
        }

        private void Status_Bar_RunStatus_TextChanged(object sender, EventArgs e)
        {
            StatusStrip.Refresh();
        }

        private void PortTestForm_Load(object sender, EventArgs e)
        {
            //使用映射方法修改屬性
            Type dgvType = this.MultData_listView.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.MultData_listView, true, null);
        }
    }
}

