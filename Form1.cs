using System;
using System.Windows.Forms;
using System.Net.NetworkInformation; //關於調用ping時使用到的成員
using System.Windows.Forms.DataVisualization.Charting; //使用圖表資料時調用到的成員

namespace NewPingTool
{
    public partial class Form1 : Form
    {
        //全域設定
        //全域變數
        float A1 = 0;
        int ms_X = 0;
        int Run_Counter = 0;
        int timeout; //毫秒
        string locate;//目標位置

        //執行類別
        Ping p = new Ping();
        PingReply r;
        
        public Form1()
        {
            InitializeComponent();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = 0; //X軸數值從0開始
            chartArea.AxisY.Minimum = -1; //Y軸數值從0開始
            chartArea.AxisX.ScaleView.Size = 5; //設定X軸範圍內一開始顯示多少點
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.FixedCount;
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None; //設定scrollbar
            chart1.ChartAreas[0] = chartArea; // chart new 出來時就有內建第一個chartarea
        }

        private void ReNewTimer_Tick(object sender, EventArgs e) //計時器在一個刻內執行的事情
        {
            try
            {
                //#####################################
                //#        Ping執行代表修改           #
                //#####################################
                //Ping p = new Ping();
                //PingReply r;
                //string s;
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
                    if (r.Status == IPStatus.Success)
                    {
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        listBox1.Items.Add("請求: " + locate.ToString()
                                        + " 回覆: [" + r.Address.ToString() + "] "
                                        + " 延遲: " + UseTime
                                        + " 毫秒。");
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        chart1.Series[0].Points.AddXY(ms_X, A1); //X點以定義為0 Y點定義為延遲值
                        if (ms_X > 10)
                        {
                            chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - 10; //將視窗焦點維持在最新的點那邊
                        }
                        ms_X++;
                    }
                    else if(r.Status == IPStatus.TimedOut)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + "超時");
                    }
                    else
                    {
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        listBox1.Items.Add("請求: " + locate.ToString() + "失敗");
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        return;
                    }

                    //#################
                    //#   其他備註    #
                    //#################
                    //IPV4 + IPV6 r.Address.ToString()
                    //IPV4 r.Address.MapToIPv4()
                    //IPV6 r.Address.MapToIPv6()
                }
                //###################
                //#   處理計數器    #
                //###################
                int Set_Counter = Convert.ToInt32(textBox3.Text);
                string SuperRun = "-1";
                if (textBox3.Text == string.Empty)
                {
                    MessageBox.Show("間格不可以留空或者非數字", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (textBox3.Text == SuperRun)
                {
                    Run_Counter = Run_Counter + 1;
                    textBox4.Text = Run_Counter.ToString();
                }
                else
                {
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
                ReNewTimer.Stop();
                ReNewTimer.Enabled = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[0].Points.AddXY(0, 0);
                chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ms_X;
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e) //開始按鈕
        {
            int.TryParse(textBox2.Text, out int s);//嘗試轉換填寫延遲之方塊內容並輸出成功值到s
            int Ticks = Convert.ToInt32(textBox2.Text);// 設定Ticks為延遲方塊內的字串轉換
            timeout = Convert.ToInt32(textBox5.Text);// 設定TimeOut為延遲方塊內的字串轉換
            if (textBox2.Text == string.Empty || s == 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                MessageBox.Show("間格不可以留空或者非數字", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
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
                ReNewTimer.Enabled = false;
                ReNewTimer.Stop();
                chart1.Series[0].Points.Clear();
                chart1.Series[0].Points.AddXY(0, 0);
                chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ms_X;
            }
            else
            {

                ReNewTimer.Enabled = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[0].Points.AddXY(0, 0);
                chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ms_X;
            }
        }

        private void button2_Click(object sender, EventArgs e)//清除紀錄按鈕
        {
            listBox1.Items.Clear();
            textBox4.Text = "0";
            chart1.Series[0].Points.Clear();
            chart1.Series[0].Points.AddXY(0, 0);
        }
    }
}
