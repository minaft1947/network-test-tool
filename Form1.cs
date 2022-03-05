using System;
using System.Windows.Forms;
using System.Net.NetworkInformation; //關於調用ping時使用到的成員
using System.Windows.Forms.DataVisualization.Charting; //使用圖表資料時調用到的成員
using System.Drawing;

namespace NewPingTool
{
    public partial class Form1 : Form
    {
        //全域設定
        //全域變數
        float A1 = 0; //x軸計數器
        int ms_X = 0; //x軸座標
        int Run_Counter = 0; //執行計數器
        int timeout; //毫秒
        int Ticks; //執行間隔
        int PingFail = 0; //失敗次數計數器
        int PingSuccess = 0;//成功次數計數器
        long MaxMs = 0;
        long MinMs = 0;
        long NowMs = 0;
        string locate;//目標位置
        string IPAddress;
        double AvgT =0;
        double AvgMS;
        bool ForeverRefish; //即時更新圖表焦點 核取方塊



        //執行類別
        Ping p = new Ping();
        PingReply r;

        
        public Form1()
        {
            InitializeComponent();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = 0; //X軸數顯示值從0開始
            chartArea.AxisY.Minimum = -1; //Y軸數值顯示從-1開始
            chartArea.AxisX.ScaleView.Size = 10; //設定X軸範圍內一開始顯示多少點
            chartArea.AxisY.ScaleView.Size = 100; //設定X軸範圍內一開始顯示多少點
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisY.IntervalAutoMode = IntervalAutoMode.FixedCount;
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None; //設定scrollbar
            chartArea.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None; //設定scrollbar
            chart1.ChartAreas[0] = chartArea; // chart new 出來時就有內建第一個chartarea
            listBox1.HorizontalScrollbar = true;//使listbox顯示出水平卷軸
            listBox1.HorizontalExtent = 150;//可以水平捲動150像素


            //當游標停滯在某個控制項時，就會跳出一個小視窗
            ToolTip toolTip1 = new ToolTip();
            ToolTip toolTip2 = new ToolTip();
            ToolTip toolTip3 = new ToolTip();
            ToolTip toolTip4 = new ToolTip();
            ToolTip toolTip5 = new ToolTip();
            ToolTip toolTip6 = new ToolTip();
            ToolTip toolTip7 = new ToolTip();
            ToolTip toolTip8 = new ToolTip();
            ToolTip toolTip9 = new ToolTip();
            ToolTip toolTip10 = new ToolTip();
            ToolTip toolTip11 = new ToolTip();
            ToolTip toolTip12 = new ToolTip();
            //定義控制項會跳出提示的文字
            toolTip1.SetToolTip(textBox1, "被嘗試PING之主機位址，不可留空，網址去除https，IPv4 or IPv6皆可用。" +
                                          "\n範例:" +
                                          "\ngoogle.com(估狗搜尋引擎) " +
                                          "\nstaynight.ddns.net(創世神伺服器) " +
                                          "\n127.0.0.1(本機位址)");

            toolTip2.SetToolTip(textBox2, "此處意旨每執行一次測試動作之相隔時間。" +
                                          "\n最快為55毫秒,"+
                                          "\n由於執行精度問題不建議將數值設置得太小,"+
                                          "\n不可為空，僅限數字，以毫秒為單位。");

            toolTip3.SetToolTip(textBox3, "填入需要的執行次數，如果不限次數請留空或者填入\"-1\"。");

            toolTip4.SetToolTip(textBox4, "次數紀錄區，顯示已經執行幾次。");

            toolTip5.SetToolTip(textBox5, "最大等待時間意旨超過該區域內規定時間則判定超時。" +
                                          "\n由於程式整體執行流暢度考量，最大延遲不建議超過5秒(即5000)"+
                                          "\n單位為毫秒，若留空則預設999。");

            toolTip6.SetToolTip(chart1, "這是將延遲數值轉換得出的圖表" +
                                        "\n若測試結果為失敗或者超時將不會繪製圖表。");

            toolTip7.SetToolTip(listBox1, "此處將記錄所有執行結果，不論成敗。");

            toolTip8.SetToolTip(textBox6, "紀錄ping執行過程中\"最高\"延遲。");
            toolTip9.SetToolTip(textBox7, "同步圖表的平均值數，僅顯示小數點後2位。");
            toolTip10.SetToolTip(textBox8, "紀錄ping執行過程中\"最低\"延遲。");
            toolTip11.SetToolTip(textBox9, "此處紀錄實際上已經執行的ping次數，該值受執行間隔與目標主機連線回應能力影響精度。");
            toolTip12.SetToolTip(textBox10, "此處紀錄執行時發生的錯誤次數");

            //以下為提示視窗的設定(通常會設定的部分)
            //ToolTipTitle：設定提示視窗的標題。
            toolTip1.ToolTipTitle = "網址填入區:";
            toolTip2.ToolTipTitle = "執行間隔填入區:";
            toolTip3.ToolTipTitle = "執行次數填入區:";
            toolTip4.ToolTipTitle = "記錄次數區:";
            toolTip5.ToolTipTitle = "最大等待時間填入區:";
            toolTip6.ToolTipTitle = "紀錄圖表:";
            toolTip7.ToolTipTitle = "文字記錄:";
            toolTip8.ToolTipTitle = "最高延遲紀錄:";
            toolTip9.ToolTipTitle = "平均延遲紀錄:";
            toolTip10.ToolTipTitle = "最低延遲紀錄:";
            toolTip11.ToolTipTitle = "實際執行次數:";
            toolTip12.ToolTipTitle = "執行失敗次數:";
            //設定顯示在提示視窗的圖示類型。
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip2.ToolTipIcon = ToolTipIcon.Info;
            toolTip3.ToolTipIcon = ToolTipIcon.Info;
            toolTip4.ToolTipIcon = ToolTipIcon.Info;
            toolTip5.ToolTipIcon = ToolTipIcon.Info;
            toolTip6.ToolTipIcon = ToolTipIcon.Info;
            toolTip7.ToolTipIcon = ToolTipIcon.Info;
            toolTip8.ToolTipIcon = ToolTipIcon.Info;
            toolTip9.ToolTipIcon = ToolTipIcon.Info;
            toolTip10.ToolTipIcon = ToolTipIcon.Info;
            toolTip11.ToolTipIcon = ToolTipIcon.Info;
            toolTip12.ToolTipIcon = ToolTipIcon.Info;
            //指定游標到達控制項上時等待多久出現提示的時間
            toolTip1.InitialDelay = 100;
            toolTip2.InitialDelay = 100;
            toolTip3.InitialDelay = 100;
            toolTip4.InitialDelay = 100;
            toolTip5.InitialDelay = 100;
            toolTip6.InitialDelay = 100;
            toolTip7.InitialDelay = 100;
            toolTip8.InitialDelay = 100;
            toolTip9.InitialDelay = 100;
            toolTip10.InitialDelay = 100;
            toolTip11.InitialDelay = 100;
            toolTip12.InitialDelay = 100;
            ////前景顏色
            //toolTip1.ForeColor = Color.Blue;
            //toolTip2.ForeColor = Color.Blue;
            //toolTip3.ForeColor = Color.Blue;
            //toolTip4.ForeColor = Color.Blue;
            //toolTip5.ForeColor = Color.Blue;
            ////是背景顏色
            //toolTip1.BackColor = Color.Gray;
            //toolTip2.BackColor = Color.Gray;
            //toolTip3.BackColor = Color.Gray;
            //toolTip4.BackColor = Color.Gray;
            //toolTip5.BackColor = Color.Gray;
            //當游標停滯在控制項，顯示提示視窗的時間。(以毫秒為單位)
            toolTip1.AutoPopDelay = 600000;
            toolTip2.AutoPopDelay = 600000;
            toolTip3.AutoPopDelay = 600000;
            toolTip4.AutoPopDelay = 600000;
            toolTip5.AutoPopDelay = 600000;
        }

        private void ReNewTimer_Tick(object sender, EventArgs e) //計時器在一個刻內執行的事情
        {
            try
            {
                //#####################################
                //#          記錄區自動捲動           #
                //#####################################
                listBox1.SelectedIndex = listBox1.Items.Count - 1;
                listBox1.SelectedIndex = -1;
                //#####################################
                //#        Ping執行代表修改           #
                //#####################################
                locate = textBox1.Text;
                r = p.Send(locate, timeout); //在開始執行時的條件 
                //#####################################
                //#   執行前檢查目標文字盒是否留空    #
                //#####################################
                if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == "")
                {
                    MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else//檢查通過
                {
                    //######################################################
                    //#   輸出到listbox的內容並且在從中額外執行新的作業    #
                    //######################################################
                    if (r.Status == IPStatus.Success)//完全成功時做
                    {
                        string IPv4 = Convert.ToString(r.Address.MapToIPv4());
                        string IPv6 = Convert.ToString(r.Address.MapToIPv6());
                        string IPvAll = r.Address.ToString();
                        //#####################################
                        //#        針對選取的值修改ip輸出     #
                        //#####################################
                        if (checkBoxV4.Checked == true) //如果v4打勾
                        {
                            IPAddress = IPv4;
                        }
                        else if (checkBoxV6.Checked == true)//如果v6打勾
                        {
                            IPAddress = IPv6;
                        }
                        else if (checkBoxV4.Checked == true & checkBoxV6.Checked == true) //如果兩個都打勾
                        {
                            MessageBox.Show("輸出協議一次只能選擇一種", "參數錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            checkBoxV6.Checked = false;
                            checkBoxV4.Checked = false;
                            IPAddress = IPvAll;
                            ReNewTimer.Stop();
                        }
                        else
                        {
                            IPAddress = IPvAll;
                        }
                        //#####################################
                        //#        完整的輸出方式配置         #
                        //#####################################
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        listBox1.Items.Add("請求: " + locate.ToString()
                                        + " 回覆: [" + IPAddress + "] "
                                        + " 延遲: " + UseTime
                                        + " 毫秒。");
                        //#####################################
                        //#            成功次數+1             #
                        //#####################################
                        PingSuccess = PingSuccess + 1;
                        textBox9.Text = Convert.ToString(PingSuccess);
                        //#####################################
                        //#            刷新延遲圖表           #
                        //#####################################
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        chart1.Series[0].Points.AddXY(ms_X, A1); //X點以定義為0 Y點定義為延遲值
                        if (ms_X > 10)
                        {
                            chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - 10; //將x軸焦點維持在最新的點那邊
                        }
                        ms_X++;
                        //#####################################
                        //#            刷新平均延遲           #
                        //#####################################
                        //取平均值
                        AvgMS += r.RoundtripTime;
                        AvgT = AvgMS/ms_X;
                        chart1.Series[1].Points.AddXY(ms_X, AvgT);
                        textBox7.Text = Convert.ToString(AvgT.ToString("0.00")) + "ms";

                        //chart1.Series[1].Points.AddXY(ms_X, A1); //X點以定義為0 Y點定義為延遲值

                        //#####################################
                        //#            校正圖表焦點           #
                        //#####################################
                        if (chart1.ChartAreas[0].AxisY.ScaleView.Position < r.RoundtripTime & ForeverRefish == true)//設定y軸焦點
                        {
                            chart1.ChartAreas[0].AxisY.ScaleView.Position = r.RoundtripTime + 3;
                        }
                        else if (chart1.ChartAreas[0].AxisY.ScaleView.Position > r.RoundtripTime & ForeverRefish == true)//設定y軸焦點
                        {
                            chart1.ChartAreas[0].AxisY.ScaleView.Position = r.RoundtripTime - 3;
                        }
                        else if (chart1.ChartAreas[0].AxisY.ScaleView.Position > r.RoundtripTime & ForeverRefish == true)//設定y軸焦點
                        {
                            chart1.ChartAreas[0].AxisY.ScaleView.Position = r.RoundtripTime;
                        }
                        else
                        {
                            //甚麼也不做
                        }
                        //#####################################
                        //#            最大最小延遲           #
                        //#####################################
                        NowMs = r.RoundtripTime;
                        if(MaxMs < NowMs)
                        {
                            MaxMs = NowMs;
                            textBox6.Text = Convert.ToString(NowMs);
                        }
                        else if (MaxMs == 0)
                        {
                            MaxMs = NowMs;
                            textBox6.Text = Convert.ToString(NowMs);
                        }

                        if (MinMs > NowMs)
                        {
                            MinMs = NowMs;
                            textBox8.Text = Convert.ToString(NowMs);
                        }
                        else if (MinMs == 0)
                        {
                            MinMs = NowMs;
                            textBox8.Text = Convert.ToString(NowMs);
                        }



                    }
                    else if(r.Status == IPStatus.TimedOut)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 超時(失敗)");
                        //#####################################
                        //#            失敗次數+1             #
                        //#####################################
                        PingFail = PingFail + 1;
                        textBox10.Text = Convert.ToString(PingFail);
                    }
                    else if (r.Status == IPStatus.DestinationPortUnreachable)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 目標端口擁塞(失敗)");
                        //#####################################
                        //#            失敗次數+1             #
                        //#####################################
                        PingFail = PingFail + 1;
                        textBox10.Text = Convert.ToString(PingFail);
                    }
                    else if (r.Status == IPStatus.DestinationNetworkUnreachable)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 無法與目標建立連線(失敗)");
                        //#####################################
                        //#            失敗次數+1             #
                        //#####################################
                        PingFail = PingFail + 1;
                        textBox10.Text = Convert.ToString(PingFail);
                    }
                    else
                    {
                        //#####################################
                        //#            失敗次數+1             #
                        //#####################################
                        PingFail = PingFail + 1;
                        textBox10.Text = Convert.ToString(PingFail);
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        listBox1.Items.Add("請求: " + locate.ToString() + " 出現異常例外(失敗)");
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        return;
                    }
                }

                //###################
                //#   處理計數器    #
                //###################
                int Set_Counter;
                string SuperRun = "-1";
                if (textBox3.Text == SuperRun || textBox3.Text == string.Empty ) //如果textbox3為空 或 -1
                {
                    Run_Counter = Run_Counter + 1;
                    textBox4.Text = Run_Counter.ToString();
                }
                else 
                {
                    Set_Counter = Convert.ToInt32(textBox3.Text);
                    if (Run_Counter >= Set_Counter)
                    {
                        ReNewTimer.Stop();
                        Run_Counter = 0;
                        return;
                    }
                    else
                    {
                        Run_Counter = Run_Counter + 1;
                        textBox4.Text = Run_Counter.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ms_X = 1;
                ReNewTimer.Stop();
                ReNewTimer.Enabled = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[1].Points.Clear();
                chart1.Series[0].Points.AddXY(0, 0);
                chart1.Series[1].Points.AddXY(0, 0);
                chart1.ChartAreas[0].AxisX.ScaleView.Position = 0;
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e) //開始按鈕
        {
            int.TryParse(textBox2.Text, out int s);//嘗試轉換填寫延遲之方塊內容並輸出成功值到s
            Ticks = Convert.ToInt32(textBox2.Text);// 設定Ticks為延遲方塊內的字串轉換
            timeout = Convert.ToInt32(textBox5.Text);// 設定TimeOut為延遲方塊內的字串轉換
            if (textBox2.Text == string.Empty || s == 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                MessageBox.Show("間格不可以留空或者非數字", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (textBox5.Text == string.Empty ) //如果超時方格內未填入字串則將延遲設置為999毫秒
            {
                timeout = 999;
            }
            else if (ReNewTimer.Enabled == true)
            {
                timeout = Convert.ToInt32(textBox5.Text);
                ReNewTimer.Interval = Ticks;
                ReNewTimer.Start();
            }
            else
            {
                timeout = Convert.ToInt32(textBox5.Text);
                ReNewTimer.Enabled = true;
                ReNewTimer.Interval = Ticks;
                ReNewTimer.Start();
            }
        }

        private void button4_Click(object sender, EventArgs e)//暫停按鈕
        {
            ReNewTimer.Stop();
        }

        private void button3_Click(object sender, EventArgs e)//停止按鈕
        {
            if (ReNewTimer.Enabled == true)
            {
                //ms_X = 0;
                //Run_Counter = 0;
                //ReNewTimer.Enabled = false;
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0;
                PingFail = 0;
                PingSuccess = 0;
                ReNewTimer.Stop();
                //chart1.Series[0].Points.Clear();
                //chart1.Series[1].Points.Clear();
                //chart1.Series[0].Points.AddXY(0, 0);
                //chart1.Series[1].Points.AddXY(0, 0);
                //chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ms_X;
            }
            else
            {
                //ms_X = 0;
                ReNewTimer.Enabled = false;
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0;
                PingFail = 0;
                PingSuccess = 0;
                //chart1.Series[0].Points.Clear();
                //chart1.Series[1].Points.Clear();
                //chart1.Series[0].Points.AddXY(0, 0);
                //chart1.Series[1].Points.AddXY(0, 0);
                //chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ms_X;
            }
        }

        private void button2_Click(object sender, EventArgs e)//清除紀錄按鈕
        {
            ReNewTimer.Stop();//先停止在清除
            ms_X = 0; //x軸計數器歸0
            Run_Counter = 0; //執行計數器歸0
            AvgMS = 0;
            PingFail = 0;
            PingSuccess = 0;
            listBox1.Items.Clear();
            textBox4.Text = "0";
            textBox6.Text = "N/A";
            textBox7.Text = "N/A";
            textBox8.Text = "N/A";
            textBox9.Text = "N/A";
            textBox10.Text = "N/A";
            MinMs = 0;
            MaxMs = 0;
            NowMs = 0;
            chart1.Series[0].Points.Clear();
            chart1.Series[1].Points.Clear();
            chart1.Series[0].Points.AddXY(0, 0);
            chart1.Series[1].Points.AddXY(0, 0);
            chart1.ChartAreas[0].AxisX.ScaleView.Position = 0;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)//如果在執行時修改目標未址會執行動作
        {
            ReNewTimer.Stop();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)//如果在執行時修改執行間隔內容將直接同步
        {
            int.TryParse(textBox2.Text, out int s);//嘗試轉換填寫延遲之方塊內容並輸出成功值到s
            if (textBox2.Text == string.Empty || s == 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                ReNewTimer.Stop();
                return;
            }
            else
            {
                Ticks = Convert.ToInt32(textBox2.Text);
                ReNewTimer.Interval = Ticks;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)//即時更新圖表
        {
            if (checkBox1.Checked == true)
            {
                ForeverRefish = true;
            }
            else
            {
                ForeverRefish = false;
            }
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
