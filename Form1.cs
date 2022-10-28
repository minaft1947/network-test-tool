using System;
using System.Windows.Forms;
using System.Net.NetworkInformation; //關於調用ping時使用到的成員
using System.Windows.Forms.DataVisualization.Charting; //使用圖表資料時調用到的成員
using System.Text;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;
using System.Drawing;

namespace NewPingTool
{
    public partial class Form1 : Form
    {
        //全域變數與設定
        int TimerRunSec = -1;
        int RunIngTimer = -1;
        int Timer_s = 0; //計時器-秒
        int Timer_m = 0; //計時器-分鐘
        int Timer_h = 0; //計時器-小時
        int Timer_d = 0; //計時器-天
        float A1 = 0; //x軸計數器
        int ms_X = 0; //x軸座標
        int Run_Counter = 0; //執行計數器
        int timeout; //毫秒
        int Ticks; //執行間隔
        int PingFail = 0; //失敗次數計數器
        int PingRun = 0;//成功次數計數器
        int TTL = 128; //存活時間
        int ScaleView_X = 8; //圖表 X軸 一次應該顯示幾個點
        int ScaleView_Y = 100; //圖表 Y軸 一次應該顯示幾個點
        long MaxMs = 0; //最大延遲
        long MinMs = 0; //最小延遲
        long NowMs = 0; //現在延遲
        string locate;//目標位置
        string IPAddress; //顯示用目標位置
        string DfDis; //用於ipv6時分割封包旗標返回null時顯示內容
        string TtlDis;//用於ipv6時ttl值回傳null時顯示內容
        string data;
        string ip1; //內網v4
        string ip2; //內網v6
        double AvgT = 0;
        double AvgMS;
        bool DF = false; //是否允許分割封包
        bool UseTimer = false; //是否以計時模式進行
        bool AutoClear = false;
        bool AutoResetTime = false;
        //執行類別
        readonly Ping p = new Ping();
        PingReply r;

        public Form1()
        {
            InitializeComponent();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = 0; //X軸數顯示值從0開始
            chartArea.AxisY.Minimum = -1; //Y軸數值顯示從-1開始
            chartArea.AxisX.ScaleView.Size = ScaleView_X; //設定X軸範圍內一開始顯示多少點
            chartArea.AxisY.ScaleView.Size = ScaleView_Y; //設定Y軸範圍內一開始顯示多少點
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None; //設定scrollbar
            chartArea.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None; //設定scrollbar
            chart1.ChartAreas[0] = chartArea; // chart new 出來時就有內建第一個chartarea
            listBox1.HorizontalScrollbar = true;//使listbox顯示出水平卷軸
            listBox1.HorizontalExtent = 1500;//可以水平捲動150像素
            //設置X軸和Y軸線條的顏色和寬度
            chartArea.AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.LineWidth = 1;
            chartArea.AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.LineWidth = 1;
            //設置圖表區網格橫縱線條的顏色和寬度
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.MajorGrid.LineWidth = 1;
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.MajorGrid.LineWidth = 1;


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
            ToolTip toolTip13 = new ToolTip();
            ToolTip toolTip14 = new ToolTip();
            ToolTip toolTip15 = new ToolTip();
            ToolTip toolTip16 = new ToolTip();
            //定義控制項會跳出提示的文字
            toolTip1.SetToolTip(textBox1, "被嘗試PING之主機位址，不可留空，IPv4 or IPv6皆可用，若填入網址將會自動擷取網域。" +
                                          "\n範例:" +
                                          "\ngoogle.com(估狗搜尋引擎) " +
                                          "\n127.0.0.1(本機位址)");

            toolTip2.SetToolTip(textBox2, "此處意旨每執行一次測試動作之相隔時間。" +
                                          "\n由於執行精度問題不建議將數值設置得太小," +
                                          "\n不可為空，僅限數字，以毫秒為單位。");

            toolTip3.SetToolTip(textBox3, "填入需要的執行次數，如果不限次數請留空或者填入\"-1\"。");

            toolTip4.SetToolTip(textBox4, "次數紀錄區，顯示已經執行幾次。");

            toolTip5.SetToolTip(textBox5, "最大等待時間意旨超過該區域內規定時間則判定超時。" +
                                          "\n由於程式整體執行流暢度考量，最大延遲不建議超過5秒(即5000)" +
                                          "\n單位為毫秒，若留空則預設999。" +
                                          "\n※幾使timeout也有可能收到回覆封包");


            toolTip6.SetToolTip(chart1, "這是將延遲數值轉換得出的圖表" +
                                        "\n若測試結果為失敗或者超時將不會繪製圖表。");

            toolTip7.SetToolTip(listBox1, "此處將記錄所有執行結果，不論成敗。");

            toolTip8.SetToolTip(textBox6, "紀錄ping執行過程中\"最高\"延遲。");
            toolTip9.SetToolTip(textBox7, "同步圖表的平均值數，僅顯示小數點後2位。");
            toolTip10.SetToolTip(textBox8, "紀錄ping執行過程中\"最低\"延遲。");
            toolTip11.SetToolTip(textBox9, "此處紀錄實際上已經執行的ping次數，該值受執行間隔與目標主機連線回應能力影響精度。");
            toolTip12.SetToolTip(textBox10, "此處紀錄執行時發生的錯誤次數");

            toolTip13.SetToolTip(textBox12, "此處為由(設定之TTL)-(回傳的TTL)計算出經過的路由數量" +
                                            "\n※該值僅供實驗性參考，若自行修改過TTL值則該參數完全不可信(在預設值128之外的情況下)" +
                                            "\n※該值僅適用於IPV6協議，勾選強制使用IPV4不會改變此值。");

            toolTip14.SetToolTip(textBox11, "此處設定TTL，改變數字才會更新TTL的值。" +
                                            "\n※每次經過1個路由TTL值都會被-1。" +
                                            "\n※一旦TTL值為0路由將會丟棄封包，並回傳訊息。" +
                                            "\n※該值僅適用於IPV4協議，在pingIPV6時勾選強制使用IPV4不會改變此值。" +
                                            "\n※windows中預設為128，除非必要否則不建議隨意修改。");

            toolTip15.SetToolTip(button5, "此按鈕將會調用cmd中的ping指令來驗證目標ip位址是否存在或者其他資訊" +
                                            "\n※該按鈕會受到強制ipv4 or ipv6選項影響" +
                                            "\n※該按鈕會同步使用指定的延遲(timeout)" +
                                            "\n※該按鈕調用之指令僅會顯示參考資訊。");

            toolTip16.SetToolTip(button5, "紀錄執行的時間，它會被清除按鈕重製。");
            //以下為提示視窗的設定(通常會設定的部分)
            //ToolTipTitle：設定提示視窗的標題。
            toolTip1.ToolTipTitle = "目標位址填入區:";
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
            toolTip13.ToolTipTitle = "路由經過數:";
            toolTip14.ToolTipTitle = "TTL值設定:";
            toolTip15.ToolTipTitle = "外部驗證:";
            toolTip16.ToolTipTitle = "執行經過的時間:";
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
            toolTip13.ToolTipIcon = ToolTipIcon.Info;
            toolTip14.ToolTipIcon = ToolTipIcon.Info;
            toolTip15.ToolTipIcon = ToolTipIcon.Info;
            toolTip16.ToolTipIcon = ToolTipIcon.Info;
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
            toolTip13.InitialDelay = 100;
            toolTip14.InitialDelay = 100;
            toolTip15.InitialDelay = 100;
            toolTip16.InitialDelay = 100;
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
            toolTip6.AutoPopDelay = 600000;
            toolTip7.AutoPopDelay = 600000;
            toolTip8.AutoPopDelay = 600000;
            toolTip9.AutoPopDelay = 600000;
            toolTip10.AutoPopDelay = 600000;
            toolTip11.AutoPopDelay = 600000;
            toolTip12.AutoPopDelay = 600000;
            toolTip13.AutoPopDelay = 600000;
            toolTip14.AutoPopDelay = 600000;
            toolTip15.AutoPopDelay = 600000;
            toolTip16.AutoPopDelay = 600000;
        }
        private void ReNewTimer_Tick(object sender, EventArgs e) //計時器在一個刻內執行的事情
        {
            try
            {
                //Ping執行代表修改
                locate = textBox1.Text;
                PingOptions Options = new PingOptions
                {
                    Ttl = TTL, //設定存活時間
                    DontFragment = DF //是否允許分割封包
                };
                data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                //執行前檢查目標文字盒是否留空
                if (string.IsNullOrWhiteSpace(textBox1.Text) == true || textBox1.Text == "")
                {
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else//檢查通過
                {
                    r = p.Send(locate, timeout, buffer, Options); //在開始執行時的條件
                    //輸出到listbox的內容並且在從中額外執行新的作業
                    if (r.Status == IPStatus.Success)//完全成功時做
                    {
                        //定義行為
                        string IPv4 = Convert.ToString(r.Address.MapToIPv4());
                        string IPv6 = Convert.ToString(r.Address.MapToIPv6());
                        string IPvAll = r.Address.ToString();
                        //針對選取的值修改ip輸出
                        if (Set_Menu_Cfg_ForceV4.Checked == true) //如果v4打勾
                        {
                            IPAddress = IPv4;
                        }
                        else if (Set_Menu_Cfg_ForceV6.Checked == true)//如果v6打勾
                        {
                            IPAddress = IPv6;
                        }
                        else
                        {
                            IPAddress = IPvAll;
                        }
                        //完整的輸出方式配置
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        if (r.Options == null)//由於ipv6不適用TTL與分割封包標誌則先判斷Options是否為null
                        {
                            TtlDis = "TTL: Null ";
                            DfDis = "分割封包: Null";
                        }
                        else
                        {
                            TtlDis = "TTL: " + Convert.ToString(r.Options.Ttl);
                            DfDis = "分割封包: " + r.Options.DontFragment;
                        }

                        listBox1.Items.Add("請求: " + locate.ToString()
                                         + " ,回覆: [" + IPAddress + "] "
                                         + " ,延遲: " + UseTime + "ms"
                                         + " ," + TtlDis
                                         + " ," + DfDis);
                        //執行次數+1 並更新文字框內資訊
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        //刷新延遲圖表
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        chart1.Series[0].Points.AddXY(ms_X, A1); //X點以定義為0 Y點定義為延遲值
                        if (ms_X > ScaleView_X)
                        {
                            chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - ScaleView_X; //將x軸焦點維持在最新的點那邊
                        }
                        ms_X++;
                        //刷新平均延遲
                        //取平均值
                        AvgMS += r.RoundtripTime;
                        AvgT = AvgMS / ms_X;
                        chart1.Series[1].Points.AddXY(ms_X, AvgT);
                        textBox7.Text = Convert.ToString(AvgT.ToString("0.00")) + "ms";
                        //chart1.Series[1].Points.AddXY(ms_X, A1); //X點以定義為0 Y點定義為延遲值
                        //最大最小延遲
                        NowMs = r.RoundtripTime;
                        if (MaxMs < NowMs)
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
                        //計算經過路由

                        if (r.Options == null)
                        {
                            textBox12.Text = "Ipv4Only";
                        }
                        else
                        {
                            int OTTL = Convert.ToInt32(textBox11.Text);//指定的TTL
                            int RTTL = r.Options.Ttl;//執行的TTL
                            textBox12.Text = Convert.ToString(OTTL - RTTL);
                        }
                    }
                    else if (r.Status == IPStatus.TimedOut)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 等待超時(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: TOut";
                    }
                    else if (r.Status == IPStatus.DestinationPortUnreachable)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 目標端口擁塞(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: DPU";
                    }
                    else if (r.Status == IPStatus.DestinationNetworkUnreachable)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 目標網域/IP不存在(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: CF";
                    }
                    else if (r.Status == IPStatus.DestinationProhibited)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 連線被防火牆或管理員拒絕(失敗)[IPV6 ONLY]");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: CF";
                    }
                    else if (r.Status == IPStatus.TimeExceeded)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 留存時間已為0，封包被遺棄(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: TE";
                    }
                    else if (r.Status == IPStatus.TtlExpired)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 留存時間已為0，封包被遺棄(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: TE";
                    }
                    else if (r.Status == IPStatus.TtlReassemblyTimeExceeded)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 封包分段傳輸，已等待超過60秒(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: TT";
                    }
                    else if (r.Status == IPStatus.NoResources)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 本機網路擁塞(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: NR";
                    }
                    else if (r.Status == IPStatus.DestinationHostUnreachable)
                    {
                        listBox1.Items.Add("請求: " + locate.ToString() + " 目標主機不存在(失敗)");
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: TT";
                    }
                    else
                    {
                        string UseTime = r.RoundtripTime.ToString(); //儲存字串值
                        listBox1.Items.Add("請求: " + locate.ToString() + " 出現異常例外(失敗)");
                        A1 = Convert.ToInt32(UseTime); //字串值轉換
                        PingFail++;
                        textBox10.Text = Convert.ToString(PingFail);
                        PingRun++;
                        textBox9.Text = Convert.ToString(PingRun);
                        textBox12.Text = "錯誤: NULL";
                        return;
                    }
                    //記錄區自動捲動
                    listBox1.SelectedIndex = listBox1.Items.Count - 1;
                    listBox1.SelectedIndex = -1;
                    //自動跟隨延遲最大值
                    if (MaxMs > chart1.ChartAreas[0].AxisY.ScaleView.Size)
                    {
                        chart1.ChartAreas[0].AxisY.ScaleView.Size = MaxMs;
                    }
                }
                //處理計數器
                int Set_Counter;
                string SuperRun = "-1";
                if (textBox3.Text == SuperRun || textBox3.Text == string.Empty) //如果textbox3為空 或 -1
                {
                    Run_Counter++;
                    textBox4.Text = Run_Counter.ToString();
                }
                else
                {
                    Set_Counter = Convert.ToInt32(textBox3.Text);
                    if (Run_Counter >= Set_Counter && UseTimer == false) //如果次數計數器等於設定計數器並且計時執行狀態是否
                    {
                        ReNewTimer.Stop();
                        RunTimer.Stop();
                        Run_Counter = 0;
                        return;
                    }
                    else
                    {
                        Run_Counter++;
                        textBox4.Text = Run_Counter.ToString();
                    }
                }
                RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
            }
            catch (Exception ex)
            {
                ms_X = 1;
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                ReNewTimer.Enabled = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[1].Points.Clear();
                chart1.Series[0].Points.AddXY(0, 0);
                chart1.Series[1].Points.AddXY(0, 0);
                chart1.ChartAreas[0].AxisX.ScaleView.Position = 0;
                MessageBox.Show("錯誤: " + ex.Message + "\n\n基本排錯:\n1.該錯誤可能是因為目標網域或ip位置包含到了其他資料造成的錯誤" + "\n2.輸入了不是網域或ip的內容", "發生錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e) //開始按鈕
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) == true || textBox2.Text.All(char.IsDigit) == false || Convert.ToInt32(textBox2.Text) <= 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                MessageBox.Show("間格不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(textBox5.Text) == true || textBox5.Text.All(char.IsDigit) == false || Convert.ToInt32(textBox5.Text) <= 0) //如果超時方格內未填入字串則將延遲設置為999毫秒
            {
                MessageBox.Show("等待回應時間不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Text = "999";
                return;
            }
            else
            {
                if (UseTimer == true)
                {
                    if (string.IsNullOrWhiteSpace(SetRunTimerBox.Text) == true || SetRunTimerBox.Text.All(char.IsDigit) == false || Convert.ToInt32(SetRunTimerBox.Text) <= 0)
                    {
                        MessageBox.Show("執行時間不可留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        SetRunTimerBox.Text = "60";
                        return;
                    }
                    Ticks = Convert.ToInt32(textBox2.Text);//設定Ticks為延遲方塊內的字串轉換
                    timeout = Convert.ToInt32(textBox5.Text);//設定TimeOut為延遲方塊內的字串轉換
                    ReNewTimer.Enabled = true;
                    ReNewTimer.Interval = Ticks;
                    RunTimer.Enabled = true;
                    RunTimer.Interval = 1000;
                    ReNewTimer.Start();
                    RunTimer.Start();
                    SetRunTimer.Start();
                }
                if (AutoClear == true)
                {
                    //ClearALLDatas();
                    button2_Click(e, e);
                }
                if (AutoResetTime == true)
                {
                    TimerRunSec = -1;
                }
                if (Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked == true)
                {
                    MinMs = 0;
                    MaxMs = 0;
                    NowMs = 0;
                    textBox6.Text = MaxMs.ToString();
                    textBox7.Text = NowMs.ToString();
                    textBox8.Text = MinMs.ToString();
                }
                Ticks = Convert.ToInt32(textBox2.Text);//設定Ticks為延遲方塊內的字串轉換
                timeout = Convert.ToInt32(textBox5.Text);//設定TimeOut為延遲方塊內的字串轉換
                ReNewTimer.Enabled = true;
                ReNewTimer.Interval = Ticks;
                RunTimer.Enabled = true;
                RunTimer.Interval = 1000;
                ReNewTimer.Start();
                RunTimer.Start();
            }
        }

        private void button4_Click(object sender, EventArgs e)//暫停按鈕
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
        }

        private void button3_Click(object sender, EventArgs e)//停止按鈕
        {
            if (ReNewTimer.Enabled == true)
            {
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0;
                PingFail = 0;
                PingRun = 0;
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            else
            {
                ReNewTimer.Enabled = false;
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0;
                PingFail = 0;
                PingRun = 0;
            }
        }

        private void button2_Click(object sender, EventArgs e)//清除紀錄按鈕
        {
            ReNewTimer.Stop();//先停止在清除
            RunTimer.Stop();//先停止在清除
            SetRunTimer.Stop();//先停止在清除
            ms_X = 0; //x軸計數器歸0
            Run_Counter = 0; //執行計數器歸0
            TimerRunSec = -1; //執行秒數歸0
            AvgMS = 0;
            PingFail = 0;
            PingRun = 0;
            TimerRunSec = 0;
            listBox1.Items.Clear();
            textBox4.Text = "0";
            textBox6.Text = "N/A";
            textBox7.Text = "N/A";
            textBox8.Text = "N/A";
            textBox9.Text = "N/A";
            textBox10.Text = "N/A";
            textBox12.Text = "N/A";
            RunTimerBox.Text = "N/A";
            Timer_s = 0;
            Timer_m = 0;
            Timer_h = 0;
            Timer_d = 0;
            MinMs = 0;
            MaxMs = 0;
            NowMs = 0;
            chart1.Series[0].Points.Clear();
            chart1.Series[1].Points.Clear();
            chart1.Series[0].Points.AddXY(0, 0);
            chart1.Series[1].Points.AddXY(0, 0);
            chart1.ChartAreas[0].AxisX.ScaleView.Position = 0;
            chart1.ChartAreas[0].AxisY.ScaleView.Size = 100;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)//如果在執行時修改目標位置會執行動作
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            //判斷是不是網址(標頭檢查)
            if (textBox1.Text.StartsWith("https://") == true)//有加密
            {
                textBox1.Text = textBox1.Text.Replace("https://", "");//把標頭處理掉
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/")); //把資料處理掉
            }
            else if (textBox1.Text.StartsWith("http://") == true)//沒有加密
            {
                textBox1.Text = textBox1.Text.Replace("http://", "");//把標頭處理掉
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/")); //把資料處理掉
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)//如果在執行時修改執行間隔內容將直接同步
        {
            int.TryParse(textBox2.Text, out int s);//嘗試轉換填寫延遲之方塊內容並輸出成功值到s
            if (textBox2.Text == string.Empty || s == 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                return;
            }
            else
            {
                Ticks = Convert.ToInt32(textBox2.Text);
                ReNewTimer.Interval = Ticks;
            }
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            int.TryParse(textBox11.Text, out int s);//嘗試轉換填寫延遲之方塊內容並輸出成功值到s
            if (textBox11.Text == string.Empty || s == 0) //如果延遲方格內未填入字串或嘗試轉換回傳失敗則執行
            {
                MessageBox.Show("存活值(TTL)不得為空，也不建議填入小於10之值!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TTL = 128;
                textBox11.Text = "128";
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                return;
            }
            else
            {
                TTL = Convert.ToInt32(textBox11.Text);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox4.Text == "0")
            {
                MessageBox.Show("在驗證前，請至少先執行過一次ping!", "執行意外", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text) == true)//檢查延遲
            {
                MessageBox.Show("請指定有效的延遲!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox5.Text = "999";
                timeout = Convert.ToInt32(textBox5.Text);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text) == true || textBox1.Text == "") //檢查地址是否留空
            {
                MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = "127.0.0.1";
                return;
            }
            if (Set_Menu_Cfg_ForceV4.Checked == true & Set_Menu_Cfg_ForceV6.Checked == true) //如果兩個要求都打勾
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
                Set_Menu_Cfg_ForceV6.Checked = false;
                MessageBox.Show("驗證用的輸出協議一次只能選擇一種，否則將以預設輸出!", "參數錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //主條件判斷完畢，開始處理驗證部分。
            else if (Set_Menu_Cfg_ForceV4.Checked == true)
            {
                locate = textBox1.Text;
                string command = "/K " + "ping " + locate + " -4 " + "-w " + timeout + " -n " + "10" + "&&" + "pause" + "&&" + "exit";
                Process.Start("CMD.exe", command);
            }
            else if (Set_Menu_Cfg_ForceV6.Checked == true)
            {
                locate = textBox1.Text;
                string command = "/K " + "ping " + locate + " -6 " + "-w " + timeout + " -n " + "10" + "&&" + "pause" + "&&" + "exit";
                Process.Start("CMD.exe", command);
            }
            else
            {
                locate = textBox1.Text;
                string command = "/K " + "ping " + locate + " -w " + timeout + " -n " + "10" + "&&" + "pause" + "&&" + "exit";
                Process.Start("CMD.exe", command);
            }
        }

        private void Tool_Menu_GetLocateIP_Click(object sender, EventArgs e)
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    ip1 = ip.ToString();
                }
                if (ip.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    ip2 = ip.ToString();
                }
            }
            string start_ip = GetExtranetIPAddress();
            MessageBox.Show("本機內網域(V4): " + ip1 + "\n" + "本機內網域(V6): " + ip2 + "\n本機對外IP:" + start_ip, "IP位址資訊", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
        private string GetExtranetIPAddress()// 取得外網 IP Address
        {
            try
            {
                HttpWebRequest request = WebRequest.Create("https://myip.com.tw/") as HttpWebRequest; //通過外部網站傳遞資訊過濾
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                string ip = string.Empty;
                WebResponse response = request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string result = reader.ReadToEnd();
                    string pattern = @"\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}";
                    ip = Regex.Match(result, pattern).ToString();
                }
                return ip; // result: 210.125.21.xxx
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n外部測試IP的回應伺服器已停止運作或發生錯誤!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "ServerError";
            }
        }
        private void Tool_Menu_OutputLog_txt_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未開放:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Tool_Menu_OutputLog_csv_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未開放:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Set_Menu_OutputCfg_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未開放:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Set_Menu_Cfg_RegularDelay_5000_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "5000";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "5000")
            {
                textBox5.Text = "5000";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_1000_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "1000";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "1000")
            {
                textBox5.Text = "1000";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_500_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "500";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "500")
            {
                textBox5.Text = "500";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_300_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "300";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "300")
            {
                textBox5.Text = "300";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }
        private void Set_Menu_Cfg_RegularDelay_200_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "200";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "200")
            {
                textBox5.Text = "200";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_100_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "100";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "100")
            {
                textBox5.Text = "100";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_50_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "50";
                textBox5.ReadOnly = true;
            }
            else if (textBox5.Text != "50")
            {
                textBox5.Text = "50";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_OnlySet_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = true;
            textBox5.ReadOnly = true;
        }

        private void Set_Menu_Cfg_RegularDelay_StopRegular_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = false;
            textBox5.ReadOnly = false;
        }

        private void Set_Menu_Cfg_TTL_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_TTL.Checked == true)
            {
                textBox11.ReadOnly = false;
                Set_Menu_Cfg_TTL.Checked = false;
            }
            else
            {
                textBox11.Text = "128";
                textBox11.ReadOnly = true;
                Set_Menu_Cfg_TTL.Checked = true;
            }
        }

        private void Set_Menu_Cfg_ForceV4_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV4.Checked == true)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
            }
            else
            {
                if (Set_Menu_Cfg_ForceV6.Checked == true)
                {
                    Set_Menu_Cfg_ForceV6.Checked = false;
                }
                Set_Menu_Cfg_ForceV4.Checked = true;

            }
        }

        private void Set_Menu_Cfg_ForceV6_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV6.Checked == true)
            {
                Set_Menu_Cfg_ForceV6.Checked = false;
            }
            else
            {
                if (Set_Menu_Cfg_ForceV4.Checked == true)
                {
                    Set_Menu_Cfg_ForceV4.Checked = false;
                }
                Set_Menu_Cfg_ForceV6.Checked = true;

            }
        }

        private void Set_Menu_Cfg_CanUnAsync_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_CanUnAsync.Checked == true)
            {
                DF = false;//允許封包分割傳送
                Set_Menu_Cfg_CanUnAsync.Checked = false;
            }
            else
            {
                DF = true;//不允許封包分割傳送
                Set_Menu_Cfg_CanUnAsync.Checked = true;
            }
        }

        private void RunTimerBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void RunTimer_Tick(object sender, EventArgs e)
        {
            Timer_s++;
            if (Timer_s == 60)
            {
                Timer_s = 0;
                Timer_m++;
            }
            if (Timer_m == 60)
            {
                Timer_m = 0;
                Timer_h++;
            }
            if (Timer_h == 24)
            {
                Timer_h = 0;
                Timer_d++;
            }
            RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
        }

        private void Set_Menu_Cfg_RunMethod_Timer_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RunMethod_Timer.Checked == true) //如果點擊時是開著的
            {
                //繼續開著
            }
            else//如果點擊時是關著的
            {
                if (Set_Menu_Cfg_RunMethod_Counter.Checked == true) //當下另一個選項是開著的
                {
                    Set_Menu_Cfg_RunMethod_Counter.Checked = false;
                }
                Set_Menu_Cfg_RunMethod_Timer.Checked = true;
                SetRunTimerBox.ReadOnly = false;
                SetRunTimerBox.Text = "填入時間...";
                textBox3.ReadOnly = true;
                UseTimer = true;
            }
        }
        private void Set_Menu_Cfg_RunMethod_Counter_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RunMethod_Counter.Checked == true)//如果點擊時是開著的
            {
                //繼續開著
            }
            else//如果點擊時是關著的
            {
                if (Set_Menu_Cfg_RunMethod_Timer.Checked == true) //當下另一個選項是開著的
                {
                    Set_Menu_Cfg_RunMethod_Timer.Checked = false;
                }
                Set_Menu_Cfg_RunMethod_Counter.Checked = true;
                SetRunTimerBox.ReadOnly = true;
                textBox3.ReadOnly = false;
                SetRunTimerBox.Text = "目前以計數執行";
                UseTimer = false;
            }
        }

        private void SetRunTimer_Tick(object sender, EventArgs e)
        {
            TimerRunSec++;
            RunIngTimer++;
            int RunTicks = Convert.ToInt32(SetRunTimerBox.Text);
            if (RunIngTimer >= RunTicks)
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
        }

        private void SetRunTimerBox_TextChanged(object sender, EventArgs e)
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
        }

        private void Set_Menu_Cfg_AutoClear_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_InStart_AutoClear.Checked == true)
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = false;
                AutoClear = false;
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = true;
                AutoClear = true;
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetTime_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_InStart_AutoResetTime.Checked == true)
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = false;
                AutoResetTime = false;
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = true;
                AutoResetTime = true;
            }
        }

        private void Set_Menu_Cfg_Chart_AllReset_Click(object sender, EventArgs e)
        {
            //設置X軸和Y軸線條的顏色和寬度
            chart1.ChartAreas[0].AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.Series[0].Color = Color.FromArgb(255, 136, 236, 247);
            chart1.Series[1].Color = Color.FromArgb(255, 255, 192, 128);
            chart1.ChartAreas[0].AxisX.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.LineWidth = 1;
            //設置圖表區網格橫縱線條的顏色和寬度
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = 1;
            Cfg_SetXPointsBox.Text = "10";
            chart1.ChartAreas[0].AxisX.ScaleView.Size = Convert.ToInt32(Cfg_SetXPointsBox.Text);
            Cfg_SetYPointsBox.Text = "100";
            chart1.ChartAreas[0].AxisY.ScaleView.Size = Convert.ToInt32(Cfg_SetYPointsBox.Text);
            MessageBox.Show("已經圖表設定恢復至預設值", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Set_Menu_Cfg_Chart_LineSetting_Delay_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[0].Color = colorDialog1.Color;
            }
        }
        private void Set_Menu_Cfg_Chart_LineSetting_AvgDelay_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[1].Color = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_XLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisX.LineColor = colorDialog1.Color;
                //chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_YLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
                //chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Cfg_SetXPointsBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Cfg_SetXPointsBox.Text) == true || Cfg_SetXPointsBox.Text.All(char.IsDigit) == false || Convert.ToInt32(Cfg_SetXPointsBox.Text) <= 0)
            {
                MessageBox.Show("圖表X軸數列值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (Convert.ToInt32(Cfg_SetXPointsBox.Text) > 20)
            {
                MessageBox.Show("不建議將圖表X軸數列設定為大於20個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisX.ScaleView.Size = Convert.ToInt32(Cfg_SetXPointsBox.Text);
        }

        private void Cfg_SetYPointsBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Cfg_SetYPointsBox.Text) == true || Cfg_SetYPointsBox.Text.All(char.IsDigit) == false || Convert.ToInt32(Cfg_SetYPointsBox.Text) <= 0)
            {
                MessageBox.Show("圖表Y軸數列值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (Convert.ToInt32(Cfg_SetYPointsBox.Text) > 1000)
            {
                MessageBox.Show("不建議將圖表Y軸數列設定為大於1000個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisY.ScaleView.Size = Convert.ToInt32(Cfg_SetYPointsBox.Text);
        }

        private void SetYThicknessBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SetYThicknessBox.Text) == true || SetYThicknessBox.Text.All(char.IsDigit) == false || Convert.ToInt32(SetYThicknessBox.Text) <= 0)
            {
                MessageBox.Show("圖表Y軸數列粗細不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetYThicknessBox.Text = "1";
                return;
            }
            else if (Convert.ToInt32(SetYThicknessBox.Text) > 5)
            {
                MessageBox.Show("不建議將圖表Y軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = Convert.ToInt32(SetYThicknessBox.Text);
        }

        private void SetXThicknessBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SetXThicknessBox.Text) == true || SetXThicknessBox.Text.All(char.IsDigit) == false || Convert.ToInt32(SetXThicknessBox.Text) <= 0)
            {
                MessageBox.Show("圖表X軸數列粗細設定不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetXThicknessBox.Text = "1";
                return;
            }
            else if (Convert.ToInt32(SetXThicknessBox.Text) > 5)
            {
                MessageBox.Show("不建議將圖表X軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = Convert.ToInt32(SetXThicknessBox.Text);
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataXLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                //chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
                chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataYLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                //chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
                chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetDelayMs_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked == false)
            {
                Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked = true;
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked = false;
            }
        }
        private void FunctionNoComplete()
        {
            MessageBox.Show("該功能目前未設計完成!"+ "\n將在而後更新提供!","提示",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void Tool_Menu_GetInternet_Click(object sender, EventArgs e) //功能未完成時
        {
            FunctionNoComplete();
        }
    }
}
