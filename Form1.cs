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
        int RunIngTimer = 0;
        int Timer_s = 0; //計時器-秒
        int Timer_m = 0; //計時器-分鐘
        int Timer_h = 0; //計時器-小時
        int Timer_d = 0; //計時器-天
        //float A1 = 0; //
        int ms_X = 0; //x軸座標(ping的次數)
        int Run_Counter = 0; //執行計數器
        int timeout; //毫秒
        int Ticks; //執行間隔
        int PingFail = 0; //失敗次數計數器
        int PingRun = 0;//成功次數計數器
        int TTL = 128; //存活時間
        //int ScaleView_X = 10; //圖表 X軸 一次應該顯示幾個點
        //int ScaleView_Y = 100; //圖表 Y軸 一次應該顯示幾個點
        long MaxMs = 0; //最大延遲
        long MinMs = 0; //最小延遲
        long NowMs = 0; //現在延遲
        string locate;//目標位置
        string IPAddress; //顯示用目標位置
        //string DfDis; //用於ipv6時分割封包旗標返回null時顯示內容
        //string TtlDis;//用於ipv6時ttl值回傳null時顯示內容
        //string PackSize; //用於回傳封包大小的字串
        string data;
        string ip1; //內網v4
        string ip2; //內網v6
        readonly string CustomByte = string.Empty;
        double AvgT = 0;
        double AvgMS;
        bool DF = false; //是否允許分割封包
        bool UseTimer = false; //是否以計時模式進行
        bool AutoClear = false;
        bool AutoResetTime = false;
        bool PointSummry = false;
        //執行類別
        readonly Ping p = new Ping();
        PingReply r;
        public Form1()
        {
            InitializeComponent();
            ChartArea chartArea = new ChartArea();
            //Logs_listView.DoubleBuffered = true;
            chart1.Series[0].Points.AddXY(0.0, 0.0);
            chart1.Series[1].Points.AddXY(0.0, 0.0);
            //chart1.Series[2].Points.AddXY(0.0, 0.0); //在這裡新增會導致未開始時就出現一個紅點
            chartArea.AxisX.Minimum = 0.0;
            chartArea.AxisY.Minimum = -1.0;
            chartArea.AxisX.ScaleView.Size = Convert.ToInt32(Cfg_SetXPointsBox.Text);
            chartArea.AxisY.ScaleView.Size = Convert.ToInt32(Cfg_SetYPointsBox.Text);
            chartArea.AxisX.Interval = 1.0;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None;
            chartArea.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None;
            chart1.ChartAreas[0] = chartArea;
            //listBox1.HorizontalScrollbar = true;
            //listBox1.HorizontalExtent = 1500;
            chartArea.AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.LineWidth = Convert.ToInt32(SetYThicknessBox.Text);
            chartArea.AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.LineWidth = Convert.ToInt32(SetXThicknessBox.Text);
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.MajorGrid.LineWidth = 1;
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.MajorGrid.LineWidth = 1;
            ToolTip toolTip = new ToolTip();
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
            ToolTip toolTip17 = new ToolTip();
            ToolTip toolTip18 = new ToolTip();
            toolTip.SetToolTip(textBox1, "被嘗試PING之主機位址，不可留空，IPv4 or IPv6皆可用，若填入網址將會自動擷取網域。\n範例:\ngoogle.com(估狗搜尋引擎) \n127.0.0.1(本機位址)");
            toolTip2.SetToolTip(textBox2, "此處意旨每執行一次測試動作之相隔時間。\n由於執行精度問題不建議將數值設置得太小,\n不可為空，僅限數字，以毫秒為單位。");
            toolTip3.SetToolTip(textBox3, "填入需要的執行次數，如果不限次數請留空或者填入\"-1\"。");
            toolTip4.SetToolTip(textBox4, "次數紀錄區，顯示已經執行幾次。");
            toolTip5.SetToolTip(textBox5, "最大等待時間意旨超過該區域內規定時間則判定超時。\n由於程式整體執行流暢度考量，最大延遲不建議超過5秒(即5000)\n單位為毫秒，若留空則預設999。\n不建議將直設得太小，否則無效。\n※幾使timeout也有可能收到回覆封包");
            toolTip6.SetToolTip(chart1, "這是將延遲數值轉換得出的圖表\n若測試結果為失敗或者超時將不會繪製圖表。");
            toolTip7.SetToolTip(Logs_listView, "此處將記錄所有執行結果，不論成敗。");
            toolTip8.SetToolTip(textBox6, "紀錄ping執行過程中\"最高\"延遲。");
            toolTip9.SetToolTip(textBox7, "同步圖表的平均值數，僅顯示小數點後2位。");
            toolTip10.SetToolTip(textBox8, "紀錄ping執行過程中\"最低\"延遲。");
            toolTip11.SetToolTip(textBox9, "此處紀錄實際上已經執行的ping次數，該值受執行間隔與目標主機連線回應能力影響精度。");
            toolTip12.SetToolTip(textBox10, "此處紀錄執行時發生的錯誤次數");
            toolTip13.SetToolTip(textBox12, "此處為由(設定之TTL)-(回傳的TTL)計算出經過的路由數量\n※該值僅供實驗性參考，若自行修改過TTL值則該參數完全不可信(在預設值128之外的情況下)\n※該值僅適用於IPV6協議，勾選強制使用IPV4不會改變此值。");
            toolTip14.SetToolTip(textBox11, "此處設定TTL，改變數字才會更新TTL的值。\n※每次經過1個路由TTL值都會被-1。\n※一旦TTL值為0路由將會丟棄封包，並回傳訊息。\n※該值僅適用於IPV4協議，在pingIPV6時勾選強制使用IPV4不會改變此值。\n※windows中預設為128，除非必要否則不建議隨意修改。");
            toolTip15.SetToolTip(button5, "此按鈕將會調用cmd中的ping指令來驗證目標ip位址是否存在或者其他資訊\n※該按鈕會受到強制ipv4 or ipv6選項影響\n※該按鈕會同步使用指定的延遲(timeout)\n※封包大小也會同步輸入的值\n※該按鈕調用之指令僅會顯示參考資訊。");
            toolTip16.SetToolTip(RunTimerBox, "紀錄執行的時間，它會被清除按鈕重製。");
            toolTip17.SetToolTip(TextBox13, "此處可以更改封包的大小，預設為32，除非要使用測試否則不建議修改他。");
            toolTip18.SetToolTip(SetRunTimerBox, "在使用計時器時設定持續執行的時間。");
            toolTip.ToolTipTitle = "目標位址填入區:";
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
            toolTip17.ToolTipTitle = "封包大小(單位: 字節):";
            toolTip18.ToolTipTitle = "執行時間:";
            toolTip.ToolTipIcon = ToolTipIcon.Info;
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
            toolTip17.ToolTipIcon = ToolTipIcon.Info;
            toolTip18.ToolTipIcon = ToolTipIcon.Info;
            toolTip.InitialDelay = 100;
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
            toolTip.AutoPopDelay = 600000;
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
        private void ReNewTimer_Tick(object sender, EventArgs e)
        {
            //取得ipaddress
            locate = textBox1.Text;
            //檢查ip位置
            if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == "")
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                label_state.Text = "請填入正確的IP格式!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }

            try
            {
                //設定ping參數
                PingOptions options = new PingOptions
                {
                    Ttl = TTL,
                    DontFragment = DF
                };
                //依照位元大小填入的數字，填入指定數量的字元並轉換
                data = CustomByte.PadLeft(Convert.ToInt32(TextBox13.Text), 'a');
                byte[] bytes = Encoding.ASCII.GetBytes(data);
                r = p.Send(locate, timeout, bytes, options);
                if (r.Status == IPStatus.Success)
                {
                    //按照強制ipv4或v6輸出否則按照預設輸出
                    if (Set_Menu_Cfg_ForceV4.Checked)
                    {
                        IPAddress = Convert.ToString(r.Address.MapToIPv4()); ;
                    }
                    else if (Set_Menu_Cfg_ForceV6.Checked)
                    {
                        IPAddress = Convert.ToString(r.Address.MapToIPv6());
                    }
                    else
                    {
                        IPAddress = r.Address.ToString();
                    }


                    //避免將可能產生例外的直接輸出資訊到函式
                    string text = r.RoundtripTime.ToString();
                    string Ipaddress = locate + "(" + IPAddress + ")";
                    long DelayTime = r.RoundtripTime;
                    int PackSize = Encoding.ASCII.GetByteCount(data);
                    string TTL = string.Empty;
                    string DF;
                    if (r.Options == null) //如果TTL不符合協議則回傳
                    {
                        TTL = "無";
                        DF = "無";
                    }
                    else
                    {
                        TTL = r.Options.Ttl.ToString();
                        DF = r.Options.DontFragment.ToString();
                    }
                    //成功次數與X軸+1
                    PingRun++;
                    ms_X++;

                    AddLogsItems(Ipaddress, DelayTime, PackSize, TTL, DF, "");//輸出log
                    textBox9.Text = Convert.ToString(PingRun);//顯示成功次數計數器

                    float A1 = r.RoundtripTime;//延遲資料的Y軸高度
                    chart1.Series[0].Points.AddXY(ms_X, A1);
                    //檢查焦點
                    if (ms_X > Convert.ToInt32(Cfg_SetXPointsBox.Text))
                    {
                        chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - Convert.ToInt32(Cfg_SetXPointsBox.Text);
                    }

                    AvgMS += r.RoundtripTime;
                    AvgT = AvgMS / ms_X;
                    chart1.Series[1].Points.AddXY(ms_X, AvgT);
                    textBox7.Text = Convert.ToString(AvgT.ToString("0.00")) + "ms";

                    NowMs = r.RoundtripTime;//設定NowMs的值
                    RefreshDelay(NowMs);//刷新延遲
                    if (r.Options == null)
                    {
                        textBox12.Text = "Ipv4Only";
                    }
                    else
                    {
                        int num = Convert.ToInt32(textBox11.Text);
                        int ttl = r.Options.Ttl;
                        textBox12.Text = Convert.ToString(num - ttl);
                    }
                    label_state.Text = "作業進行中...(Success)";
                    label_state.ForeColor = Color.Green;
                    label_state.Refresh();

                }
                else if (r.Status == IPStatus.TimedOut)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "等待超時(失敗)");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 等待超時(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TOut";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (Tout)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.BadDestination)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "無效的目標位址");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 無效的目標位址");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: IPNULL";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業已終止... (IP_NULL)";
                    label_state.ForeColor = Color.Red;
                    label_state.Refresh();
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("目標的網域或者IP並不存在，請複查並修正'IP位置'的文字中框的內容後重試。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.DestinationPortUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "目標端口擁塞");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 目標端口擁塞(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    label_state.Text = "作業進行中... (DPU)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationNetworkUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "無法連接到目標的網域");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 無法連接到目標的網域(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DNU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業已終止... (DNU)";
                    label_state.ForeColor = Color.Red;
                    label_state.Refresh();
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("目標的網域或者IP並不存在，請複查並修正後重試。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadHeader)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", " 封包標頭錯誤(失敗)");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 封包標頭錯誤(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BH";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業已終止... (BH)";
                    label_state.ForeColor = Color.Red;
                    label_state.Refresh();
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("該例外理論上不應該發生，如果您有設置本軟體外的設定，請先檢查修正後再重式。", "發生意外:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadOption)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", " 封包要求的參數不正確");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 封包要求的參數不正確(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BO";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業已終止... (BO)";
                    label_state.ForeColor = Color.Red;
                    label_state.Refresh();
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("該例外理論上不應該發生，如果您有設置本軟體外的設定，請先檢查修正後再重式。", "發生意外:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadRoute)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "相互之間路由通道不順");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 相互之間路由通道不順(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BR";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (BR)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.DestinationPortUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "目標主機之通訊埠無法使用");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 目標主機之通訊埠無法使用(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    label_state.Text = "作業進行中... (DPU)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationProtocolUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "目標無法依相應的通訊協定回傳要求[IPV4 ONLY]");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 目標無法依相應的通訊協定回傳要求(失敗)[IPV4 ONLY]");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPRU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (DPRU)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.DestinationUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "失敗原因不明");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 失敗原因不明(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (DU)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.PacketTooBig)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "封包字節數超過MTU協議限制");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 封包字節數超過MTU協議限制(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: PT";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (PT)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.IcmpError)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "ICMP通訊協議包含錯誤");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " ICMP通訊協議包含錯誤(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: IE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (IE)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.HardwareError)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "硬體錯誤");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 硬體錯誤(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: HE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (HE)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.DestinationScopeMismatch)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "封包目地與來源資訊不相符");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 封包目地與來源資訊不相符(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DS";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (DS)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.SourceQuench)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "本機輸出緩存不足或者目標無法及時處理請求");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 本機輸出緩存不足或者目標無法及時處理請求(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DS";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (DS)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.Unknown)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "失敗原因不明");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 失敗原因不明(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: Unknown";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    label_state.Text = "作業進行中... (Unknown)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationProhibited)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "連線被防火牆或管理員拒絕[IPV6 ONLY]");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 連線被防火牆或管理員拒絕(失敗)[IPV6 ONLY]");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DP";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (NULL)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();

                }
                else if (r.Status == IPStatus.TimeExceeded)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "留存時間已為0，封包被遺棄");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 留存時間已為0，封包被遺棄(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (TE)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.TtlExpired)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "留存時間已為0，封包被遺棄");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 留存時間已為0，封包被遺棄(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (TE)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.TtlReassemblyTimeExceeded)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "封包分段傳輸超過60秒");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 封包分段傳輸超過60秒(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TT";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (TT)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.UnrecognizedNextHeader)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "目標無法處理帶有字定義標頭封包");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 目標無法處理帶有字定義標頭封包(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: UNH";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (UNH)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else if (r.Status == IPStatus.NoResources)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", "本機或目標網路擁塞");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 本機或目標網路擁塞(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: NR";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (NR)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                    
                }
                else if (r.Status == IPStatus.DestinationHostUnreachable)
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", " 無法與目標建立連線(失敗)");
                    PingFail++;
                    PingRun++;
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 無法與目標建立連線(失敗)");
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DHU";
                    chart1.Series[3].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (DHU)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                else
                {
                    AddLogsItems(locate.ToString(), -1, -1, "Error", "Error", " 沒有對應的異常可以解析，無法與目標建立通訊(失敗)");
                    PingFail++;
                    PingRun++;
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 沒有對應的異常可以解析，無法與目標建立通訊(失敗)");
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: NULL";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    label_state.Text = "作業進行中... (NULL)";
                    label_state.ForeColor = Color.Salmon;
                    label_state.Refresh();
                }
                //如果當前延遲大於圖表的資料豎軸，那就將資料豎軸最大值提升到目前的延遲。
                if (MaxMs > chart1.ChartAreas[0].AxisY.ScaleView.Size)
                {
                    chart1.ChartAreas[0].AxisY.ScaleView.Size = MaxMs;
                }

                //如果在執行次數填入-1
                string text2 = "-1";
                if (textBox3.Text == text2 || textBox3.Text == string.Empty)
                {
                    Run_Counter++;
                    textBox4.Text = Run_Counter.ToString();
                }
                else
                {
                    int num2 = Convert.ToInt32(textBox3.Text);
                    if (Run_Counter >= num2 && !UseTimer)
                    {
                        label_state.Text = "作業完成!";
                        label_state.ForeColor = Color.Green;
                        label_state.Refresh();
                        ReNewTimer.Stop();
                        RunTimer.Stop();
                        Run_Counter = 0;
                        return;
                    }
                    Run_Counter++;
                    textBox4.Text = Run_Counter.ToString();
                }
                RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
            }
            catch (Exception ex)
            {
                Run_Counter++;
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                ReNewTimer.Enabled = false;
                label_state.Text = "遭遇致命錯誤，已終止測試作業。";
                label_state.ForeColor = Color.Salmon;
                label_state.Refresh();
                MessageBox.Show("錯誤: " + ex.Message + "\n\n基本排錯:\n1.該錯誤可能是因為目標網域或ip位置包含到了其他資料造成的錯誤\n2.輸入了不是網域或ip的內容\n3.若有其他疑問可至DC尋找1947#1844詢問", "發生錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
        }
        public void RefreshDelay(long NowMs)
        {
            if (MaxMs < NowMs)//如果當前延遲大於最大延遲
            {
                MaxMs = NowMs;
                textBox6.Text = Convert.ToString(NowMs);
            }
            else if (textBox6.Text == "N/A")//如果當前最大值是N/A
            {
                MaxMs = NowMs;
                textBox6.Text = Convert.ToString(NowMs);
            }
            if (MinMs > NowMs)//如果最小延遲小於當前延遲
            {
                MinMs = NowMs;
                textBox8.Text = Convert.ToString(NowMs);
            }
            else if (textBox8.Text == "N/A")//如果當前最小延遲是N/A
            {
                MinMs = NowMs;
                textBox8.Text = Convert.ToString(NowMs);
            }
        }
        public void AddLogsItems(string IPaddressData, long Delay, int Packsize, string TTL, string DontFragment, string Reason)
        {
            string DontFragmentRepleace;
            //文字替換處理
            if (DontFragment == "False")
            {
                DontFragmentRepleace = DontFragment.Replace("False", "否");

            }
            else if (DontFragment == "True")
            {
                DontFragmentRepleace = DontFragment.Replace("True", "是");
            }
            else
            {
                DontFragmentRepleace = DontFragment; //維持原樣
            }


            //宣告新的物件
            var Data_MainItem_Ipaddress = new ListViewItem();//ip
            var Data_Item_Delay = new ListViewItem.ListViewSubItem();//延遲
            var Data_Item_Packsize = new ListViewItem.ListViewSubItem();//位元組
            var Data_Item_TTL = new ListViewItem.ListViewSubItem();//TTL
            var Data_Item_DontFragment = new ListViewItem.ListViewSubItem();//禁止封包分割
            var Data_Item_reason = new ListViewItem.ListViewSubItem();//原因

            //設定顏色與判斷
            Data_MainItem_Ipaddress.UseItemStyleForSubItems = false;//取消強制所有子項目的顏色
            Data_MainItem_Ipaddress.ForeColor = Color.Black;

            //封包分割顏色設置
            if (Data_Item_DontFragment.Text == "是")//如果成敗的string=是
            {
                Data_Item_DontFragment.ForeColor = Color.Red; //將文字變成紅色
            }
            else if (Data_Item_DontFragment.Text == "否")
            {
                Data_Item_DontFragment.ForeColor = Color.Green;
            }
            else if (Data_Item_DontFragment.Text == "無")
            {
                Data_Item_DontFragment.ForeColor = Color.DarkGray;
            }
            //延遲區段顏色設置(再上色設定被勾選的情況下)
            if (Delay < 1 && LogsColor.Checked == true)//極低 ~0ms
            {
                Data_Item_Delay.ForeColor = Color.RoyalBlue;
            }
            else if (Delay < Convert.ToInt32(Color_LowArea_High.Text) && Delay > 0 && LogsColor.Checked == true)//低 - 
            {
                Data_Item_Delay.ForeColor = Color.Green;
            }
            else if (Delay > Convert.ToInt32(Color_LowArea_High.Text) && Delay < Convert.ToInt32(Color_MediumArea_High.Text) && LogsColor.Checked == true)//中等
            {
                Data_Item_Delay.ForeColor = Color.DarkGoldenrod;
            }
            else if (Delay > Convert.ToInt32(Color_MediumArea_High.Text) && Delay < Convert.ToInt32(Color_HighArea_High) && LogsColor.Checked == true)//高
            {
                Data_Item_Delay.ForeColor = Color.Salmon;
            }
            else if (Delay > Convert.ToInt32(Color_HighArea_High.Text) && LogsColor.Checked == true) //極高 
            {
                Data_Item_Delay.ForeColor = Color.Firebrick;
            }
            else //未定義
            {
                Data_Item_Delay.ForeColor = Color.Black;
            }

            //設定物件內容
            Data_MainItem_Ipaddress.Text = IPaddressData;//ip
            Data_Item_Delay.Text = Delay.ToString("0.00");//延遲
            Data_Item_Packsize.Text = Packsize.ToString();//位元組
            Data_Item_TTL.Text = TTL.ToString();//TTL
            Data_Item_DontFragment.Text = DontFragmentRepleace;//禁止封包分割
            Data_Item_reason.Text = Reason;//原因

            Logs_listView.BeginUpdate();
            //新增物品
            Logs_listView.Items.Add(Data_MainItem_Ipaddress);//新增主要物品
            Data_MainItem_Ipaddress.SubItems.Add(Data_Item_Delay);//子物品
            Data_MainItem_Ipaddress.SubItems.Add(Data_Item_Packsize);//子物品
            Data_MainItem_Ipaddress.SubItems.Add(Data_Item_TTL);//子物品
            Data_MainItem_Ipaddress.SubItems.Add(Data_Item_DontFragment);//子物品
            Data_MainItem_Ipaddress.SubItems.Add(Data_Item_reason);//子物品
            Logs_listView.EndUpdate();

            //設置焦點
            Logs_listView.EnsureVisible(Logs_listView.Items.Count - 1);
        }

        private void button1_Click(object sender, EventArgs e)//開始按鈕
        {
            //檢查資料
            if (string.IsNullOrWhiteSpace(textBox2.Text) || !textBox2.Text.All(char.IsDigit) || Convert.ToInt32(textBox2.Text) <= 0)
            {
                MessageBox.Show("間格不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                label_state.Text = "請修正間格輸入格式錯誤!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text) || !textBox5.Text.All(char.IsDigit) || Convert.ToInt32(textBox5.Text) <= 0)
            {
                MessageBox.Show("等待回應時間不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "1000";
                label_state.Text = "等待回應時間格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            if (string.IsNullOrWhiteSpace(TextBox13.Text) || !TextBox13.Text.All(char.IsDigit) || Convert.ToInt32(TextBox13.Text) <= 0 || Convert.ToInt32(TextBox13.Text) > 65500)
            {
                MessageBox.Show("封包大小不可以留空或者非數字或者小於0或大於65500", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "32";
                label_state.Text = "封包大小格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            else if (Convert.ToInt32(TextBox13.Text) > 32750)
            {
                MessageBox.Show("封包大小不建議過大。\n※在ipv6中過大的封包可能會被自動捨棄。\n※在ipv4中過大的封包將會被自動分割傳送，若是標頭不正常或禁止分割傳輸超過MTU限制也會導致封包被捨棄。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (string.IsNullOrWhiteSpace(Color_LowArea_High.Text) || !Color_LowArea_High.Text.All(char.IsDigit) || Convert.ToInt32(Color_LowArea_High.Text) < 1)
            {
                MessageBox.Show("填入的值不能非數字或者小於1!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Color_LowArea_High.Text = "100";

                label_state.Text = "最低延遲界限值格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            else if (string.IsNullOrWhiteSpace(Color_MediumArea_High.Text) || !Color_MediumArea_High.Text.All(char.IsDigit) || Convert.ToInt32(Color_MediumArea_High.Text) < Convert.ToInt32(Color_LowArea_High.Text))
            {
                MessageBox.Show("填入的值不能非數字或者小於低延遲區間的值!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Color_MediumArea_High.Text = (Convert.ToInt32(Color_LowArea_High.Text) + 250).ToString();

                label_state.Text = "中等延遲界限值格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            else if (string.IsNullOrWhiteSpace(Color_HighArea_High.Text) || !Color_HighArea_High.Text.All(char.IsDigit) || Convert.ToInt32(Color_HighArea_High.Text) < Convert.ToInt32(Color_MediumArea_High.Text))
            {
                MessageBox.Show("填入的值不能非數字或者小於低延遲區間的值!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Color_HighArea_High.Text = (Convert.ToInt32(Color_MediumArea_High.Text) + 250).ToString();

                label_state.Text = "最高延遲界限格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }

            //如果使用計時器執行
            if (UseTimer)
            {
                if (string.IsNullOrWhiteSpace(SetRunTimerBox.Text) || !SetRunTimerBox.Text.All(char.IsDigit) || Convert.ToInt32(SetRunTimerBox.Text) <= 0)
                {
                    MessageBox.Show("執行時間不可留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    SetRunTimerBox.Text = "60";

                    label_state.Text = "執行時間格式錯誤，已自動修正!";
                    label_state.ForeColor = Color.Red;
                    label_state.Refresh();
                    return;
                }
                Ticks = Convert.ToInt32(textBox2.Text);
                timeout = Convert.ToInt32(textBox5.Text);
                ReNewTimer.Enabled = true;
                ReNewTimer.Interval = Ticks;
                RunTimer.Enabled = true;
                RunTimer.Interval = 1000;
                ReNewTimer.Start();
                RunTimer.Start();
                SetRunTimer.Start();
            }
            //如果需要自動清理
            if (AutoClear == true)
            {
                button2_Click(e, e);
            }
            //自動重製經過時間
            if (AutoResetTime == true)
            {
                Timer_s = 0; //重製-秒
                Timer_m = 0; //重製-分鐘
                Timer_h = 0; //重製-小時
                Timer_d = 0; //重製-天
            }
            //自動重製最高與最低延遲
            if (Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked)
            {
                MinMs = 0L;
                MaxMs = 0L;
                NowMs = 0L;
                textBox6.Text = MaxMs.ToString();
                textBox7.Text = NowMs.ToString();
                textBox8.Text = MinMs.ToString();
            }

            //檢查完成，取得目前表單內被填入的必要資訊。
            Ticks = Convert.ToInt32(textBox2.Text);
            timeout = Convert.ToInt32(textBox5.Text);
            ReNewTimer.Enabled = true;
            ReNewTimer.Interval = Ticks;
            RunTimer.Enabled = true;
            RunTimer.Interval = 1000;
            //ScaleView_X = Convert.ToInt32(Cfg_SetXPointsBox.Text);
            //ScaleView_Y = Convert.ToInt32(Cfg_SetXPointsBox.Text);

            //啟動計時器
            ReNewTimer.Start();
            RunTimer.Start();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label_state.Text = "已暫停作業!";
            label_state.ForeColor = Color.DarkGoldenrod;
            label_state.Refresh();
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ReNewTimer.Enabled)
            {
                MinMs = 0L;
                MaxMs = 0L;
                NowMs = 0L;
                AvgMS = 0.0;
                PingFail = 0;
                PingRun = 0;
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                label_state.Text = "已停止作業!";
                label_state.ForeColor = Color.DarkGoldenrod;
                label_state.Refresh();
            }
            else
            {
                ReNewTimer.Enabled = false;
                MinMs = 0L;
                MaxMs = 0L;
                NowMs = 0L;
                AvgMS = 0.0;
                PingFail = 0;
                PingRun = 0;
                label_state.Text = "已停止做業!";
                label_state.ForeColor = Color.DarkGoldenrod;
                label_state.Refresh();
            }
        }

        private void button2_Click(object sender, EventArgs e)//清除按鈕
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            ms_X = 0;
            Run_Counter = 0;
            AvgMS = 0.0;
            PingFail = 0;
            PingRun = 0;
            //TimerRunSec = 0;
            Logs_listView.Items.Clear();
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
            chart1.Series[2].Points.Clear();
            chart1.Series[0].Points.AddXY(0.0, 0.0);
            chart1.Series[1].Points.AddXY(0.0, 0.0);
            //chart1.Series[2].Points.AddXY(0.0, 0.0);//在這裡新增會導致未開始時就出現一個紅點
            chart1.ChartAreas[0].AxisX.ScaleView.Position = 0.0;
            //chart1.ChartAreas[0].AxisY.ScaleView.Size = 100.0;
            label_state.Text = "已清除紀錄資料!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label_state.Text = "偵測到位置設定更改，已自動暫停作業!";
            label_state.ForeColor = Color.Goldenrod;
            label_state.Refresh();
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            if (textBox1.Text.StartsWith("https://"))
            {
                textBox1.Text = textBox1.Text.Replace("https://", "");
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/"));
            }
            else if (textBox1.Text.StartsWith("http://"))
            {
                textBox1.Text = textBox1.Text.Replace("http://", "");
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/"));
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int.TryParse(textBox2.Text, out var result);
            if (textBox2.Text == string.Empty || result == 0 && RunTimer.Enabled)
            {
                label_state.Text = "偵測到間隔設定更改異常，\n已自動暫停作業!";
                label_state.ForeColor = Color.Goldenrod;
                label_state.Refresh();
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            else
            {
                Ticks = Convert.ToInt32(textBox2.Text);
                ReNewTimer.Interval = Ticks;
            }
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            int.TryParse(textBox11.Text, out var result);
            if (textBox11.Text == string.Empty && RunTimer.Enabled || result == 0 && RunTimer.Enabled)
            {
                MessageBox.Show("存活值(TTL)不得為空，也不建議填入小於10之值!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                TTL = 128;
                textBox11.Text = "128";

                label_state.Text = "TTL格式錯誤，\n已自動修正並暫停作業!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();

                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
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
                MessageBox.Show("在驗證前，請至少先執行過一次ping!", "執行意外", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            else if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("請指定有效的延遲!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "999";
                timeout = Convert.ToInt32(textBox5.Text);

                label_state.Text = "延遲格式錯誤，\n已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
            }
            else if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == "")
            {
                MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox1.Text = "127.0.0.1";

                label_state.Text = "IP格式錯誤，\n已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
            }
            else if (Set_Menu_Cfg_ForceV4.Checked & Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
                Set_Menu_Cfg_ForceV6.Checked = false;
                MessageBox.Show("驗證用的輸出協議一次只能選擇一種，否則將以預設輸出!", "參數錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);

                label_state.Text = "IP轉換協議設定錯誤，\n已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
            }
            else if (Set_Menu_Cfg_ForceV4.Checked)
            {
                locate = textBox1.Text;
                string arguments = "/K ping " + locate + " -4 -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments);
            }
            else if (Set_Menu_Cfg_ForceV6.Checked)
            {
                locate = textBox1.Text;
                string arguments2 = "/K ping " + locate + " -6 -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments2);
            }
            else
            {
                locate = textBox1.Text;
                string arguments3 = "/K ping " + locate + " -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments3);
            }
        }

        private void Tool_Menu_GetLocateIP_Click(object sender, EventArgs e)
        {
            IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            IPAddress[] addressList = hostEntry.AddressList;
            foreach (IPAddress iPAddress in addressList)
            {
                if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
                {
                    ip1 = iPAddress.ToString();
                }
                if (iPAddress.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    ip2 = iPAddress.ToString();
                }
            }
            string extranetIPAddress = GetExtranetIPAddress();
            MessageBox.Show("本機內網域(V4): " + ip1 + "\n本機內網域(V6): " + ip2 + "\n本機對外IP:" + extranetIPAddress, "IP位址資訊", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private string GetExtranetIPAddress()
        {
            try
            {
                HttpWebRequest httpWebRequest = WebRequest.Create("https://myip.com.tw/") as HttpWebRequest;
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/x-www-form-urlencoded";
                string result = string.Empty;
                WebResponse response = httpWebRequest.GetResponse();
                using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
                {
                    string input = streamReader.ReadToEnd();
                    string pattern = "\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}";
                    result = Regex.Match(input, pattern).ToString();
                }
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n外部測試IP的回應伺服器已停止運作或發生錯誤!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return "ServerError";
            }
        }

        private void Tool_Menu_OutputLog_txt_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未完善:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void Tool_Menu_OutputLog_csv_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未完善:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void Set_Menu_OutputCfg_Click(object sender, EventArgs e)
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未完善:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void Set_Menu_Cfg_RegularDelay_5000_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "5000";
                textBox5.ReadOnly = true;

                label_state.Text = "已固定最大等待時間為5000!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "5000")
            {
                textBox5.Text = "5000";
                label_state.Text = "已固定最大等待時間為5000!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_1000_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "1000";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為1000!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "1000")
            {
                textBox5.Text = "1000";
                label_state.Text = "已固定最大等待時間為1000!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_500_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "500";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為500!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "500")
            {
                textBox5.Text = "500";
                label_state.Text = "已固定最大等待時間為500!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_300_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "300";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為300!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "300")
            {
                label_state.Text = "已固定最大等待時間為300!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
                textBox5.Text = "300";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_200_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "200";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為200!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "200")
            {
                label_state.Text = "已固定最大等待時間為200!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
                textBox5.Text = "200";
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_100_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "100";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為100!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "100")
            {
                label_state.Text = "已固定最大等待時間為100!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
                textBox5.Text = "100";
            }
            else
            {
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
            }
        }

        private void Set_Menu_Cfg_RegularDelay_50_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RegularDelay.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                textBox5.Text = "50";
                textBox5.ReadOnly = true;
                label_state.Text = "已固定最大等待時間為50!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else if (textBox5.Text != "50")
            {
                textBox5.Text = "50";
                label_state.Text = "已固定最大等待時間為50!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                label_state.Text = "已取消固定!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RegularDelay_OnlySet_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = true;
            textBox5.ReadOnly = true;
            label_state.Text = "已固定最大等待時間!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_RegularDelay_StopRegular_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = false;
            textBox5.ReadOnly = false;
            Set_Menu_Cfg_RegularDelay.Checked = true;
            label_state.Text = "已取消固定最大等待時間!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_TTL_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_TTL.Checked)
            {
                textBox11.ReadOnly = false;
                Set_Menu_Cfg_TTL.Checked = false;
                Set_Menu_Cfg_RegularDelay.Checked = true;
                label_state.Text = "已取消固定TTL!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                textBox11.Text = "128";
                textBox11.ReadOnly = true;
                Set_Menu_Cfg_TTL.Checked = true;
                Set_Menu_Cfg_RegularDelay.Checked = true;

                label_state.Text = "已固定TTL為128!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_ForceV4_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV4.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
                Set_Menu_Cfg_RegularDelay.Checked = true;
                return;
            }
            if (Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV6.Checked = false;
            }
            Set_Menu_Cfg_ForceV4.Checked = true;
            label_state.Text = "已強制輸出IP格式為IPV4!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_ForceV6_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV6.Checked = false;
                return;
            }
            if (Set_Menu_Cfg_ForceV4.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
            }
            Set_Menu_Cfg_ForceV6.Checked = true;
            label_state.Text = "已強制輸出IP格式為IPV6!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_CanUnAsync_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_CanUnAsync.Checked)
            {
                DF = false;
                Set_Menu_Cfg_CanUnAsync.Checked = false;

                label_state.Text = "已允許封包分割!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                DF = true;
                Set_Menu_Cfg_CanUnAsync.Checked = true;
                label_state.Text = "已禁止封包分割!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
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
            if (!Set_Menu_Cfg_RunMethod_Timer.Checked)
            {
                if (Set_Menu_Cfg_RunMethod_Counter.Checked)
                {
                    Set_Menu_Cfg_RunMethod_Counter.Checked = false;
                }
                Set_Menu_Cfg_RunMethod_Timer.Checked = true;
                SetRunTimerBox.ReadOnly = false;
                SetRunTimerBox.Text = "填入時間...";
                textBox3.ReadOnly = true;
                UseTimer = true;

                label_state.Text = "已將執行模式從次數改為時間!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_RunMethod_Counter_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_RunMethod_Counter.Checked)
            {
                if (Set_Menu_Cfg_RunMethod_Timer.Checked)
                {
                    Set_Menu_Cfg_RunMethod_Timer.Checked = false;
                }
                Set_Menu_Cfg_RunMethod_Counter.Checked = true;
                SetRunTimerBox.ReadOnly = true;
                textBox3.ReadOnly = false;
                SetRunTimerBox.Text = "目前以計數執行";
                UseTimer = false;
                label_state.Text = "已將執行模式從時間改為次數!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void SetRunTimer_Tick(object sender, EventArgs e)
        {
            RunIngTimer++;
            int num = Convert.ToInt32(SetRunTimerBox.Text);
            if (RunIngTimer >= num)
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                label_state.Text = "作業完成!";
                label_state.ForeColor = Color.Green;
                label_state.Refresh();
            }
            RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
        }

        private void SetRunTimerBox_TextChanged(object sender, EventArgs e)
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            label_state.Text = "偵測到時間設定更改，\n已自動暫停作業!";
            label_state.ForeColor = Color.Goldenrod;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_AutoClear_Click(object sender, EventArgs e)//自動清除資料
        {
            if (Set_Menu_Cfg_InStart_AutoClear.Checked)
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = false;
                AutoClear = false;
                label_state.Text = "已取消每次開始時自動清除!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = true;
                AutoClear = true;

                label_state.Text = "已設定每次開始時自動清除!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetTime_Click(object sender, EventArgs e)//自動重製時間
        {
            if (Set_Menu_Cfg_InStart_AutoResetTime.Checked)
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = false;
                AutoResetTime = false;
                label_state.Text = "已取消每次開始時自動重製經過時間!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = true;
                AutoResetTime = true;
                label_state.Text = "已設定每次開始時自動重製經過時間!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }

        private void Set_Menu_Cfg_Chart_AllReset_Click(object sender, EventArgs e) //恢復預設值
        {
            chart1.ChartAreas[0].AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.Series[0].Color = Color.FromArgb(255, 136, 236, 247);
            chart1.Series[1].Color = Color.FromArgb(255, 255, 192, 128);
            chart1.ChartAreas[0].AxisX.LineWidth = 1;
            SetYThicknessBox.Text = "1";
            chart1.ChartAreas[0].AxisY.LineWidth = 1;
            SetXThicknessBox.Text = "1";
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = 1;
            Cfg_SetYPointsBox.Text = "10";
            chart1.ChartAreas[0].AxisX.ScaleView.Size = Convert.ToInt32(Cfg_SetYPointsBox.Text);
            Cfg_SetXPointsBox.Text = "100";
            chart1.ChartAreas[0].AxisY.ScaleView.Size = Convert.ToInt32(Cfg_SetXPointsBox.Text);
            MessageBox.Show("已經圖表設定恢復至預設值", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            label_state.Text = "圖表已恢復到預設值!";
            label_state.ForeColor = Color.RoyalBlue;
            label_state.Refresh();
        }

        private void Set_Menu_Cfg_Chart_LineSetting_Delay_Click(object sender, EventArgs e)//延遲標線顏色設定
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[0].Color = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_AvgDelay_Click(object sender, EventArgs e)//平均延遲邊線顏色設定
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[1].Color = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_XLine_Click(object sender, EventArgs e)//資料豎軸顏色設定
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisX.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_YLine_Click(object sender, EventArgs e)//資料橫軸顏色設定
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
            }
        }

        private void Cfg_SetXPointsBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Cfg_SetXPointsBox.Text) || !Cfg_SetXPointsBox.Text.All(char.IsDigit) || Convert.ToInt32(Cfg_SetXPointsBox.Text) <= 0)
            {
                MessageBox.Show("圖表X軸數列值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Cfg_SetXPointsBox.Text = "90";

                label_state.Text = "圖表X軸資料格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();

                return;
            }
            if (Convert.ToInt32(Cfg_SetXPointsBox.Text) > 20)
            {
                MessageBox.Show("不建議將圖表X軸數列設定為大於20個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            chart1.ChartAreas[0].AxisX.ScaleView.Size = Convert.ToInt32(Cfg_SetYPointsBox.Text);
        }

        private void Cfg_SetYPointsBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Cfg_SetYPointsBox.Text) || !Cfg_SetYPointsBox.Text.All(char.IsDigit) || Convert.ToInt32(Cfg_SetYPointsBox.Text) <= 0)
            {
                MessageBox.Show("圖表Y軸數列值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Cfg_SetYPointsBox.Text = "90";
                label_state.Text = "圖表Y軸資料格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            if (Convert.ToInt32(Cfg_SetYPointsBox.Text) > 1000)
            {
                MessageBox.Show("不建議將圖表Y軸數列設定為大於1000個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            chart1.ChartAreas[0].AxisY.ScaleView.Size = Convert.ToInt32(Cfg_SetXPointsBox.Text);
        }

        private void SetYThicknessBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SetYThicknessBox.Text) || !SetYThicknessBox.Text.All(char.IsDigit) || Convert.ToInt32(SetYThicknessBox.Text) <= 0)
            {
                MessageBox.Show("圖表Y軸數列粗細不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                SetYThicknessBox.Text = "1";
                label_state.Text = "圖表Y軸資料格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            if (Convert.ToInt32(SetYThicknessBox.Text) > 5)
            {
                MessageBox.Show("不建議將圖表Y軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = Convert.ToInt32(SetXThicknessBox.Text);
        }

        private void SetXThicknessBox_MouseLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SetXThicknessBox.Text) || !SetXThicknessBox.Text.All(char.IsDigit) || Convert.ToInt32(SetXThicknessBox.Text) <= 0)
            {
                MessageBox.Show("圖表X軸數列粗細設定不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                SetYThicknessBox.Text = "1";
                label_state.Text = "圖表X軸資料格式錯誤，已自動修正!";
                label_state.ForeColor = Color.Red;
                label_state.Refresh();
                return;
            }
            if (Convert.ToInt32(SetXThicknessBox.Text) > 5)
            {
                MessageBox.Show("不建議將圖表X軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = Convert.ToInt32(SetYThicknessBox.Text);
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataXLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataYLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = colorDialog1.Color;
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetDelayMs_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked)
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
            MessageBox.Show("該功能目前未設計完成!\n將在而後更新提供!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void Tool_Menu_GetInternet_Click(object sender, EventArgs e)
        {
            FunctionNoComplete();
        }

        private void Set_Menu_Cfg_Chart_PointSummery_Click(object sender, EventArgs e)
        {
            if (!PointSummry)
            {
                PointSummry = true;
                Set_Menu_Cfg_Chart_PointSummery.Checked = true;
            }
            else
            {
                PointSummry = false;
                Set_Menu_Cfg_Chart_PointSummery.Checked = false;
            }
        }

        private void CustomPackSize_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CustomPackSize_ToolStripMenuItem.Checked)
            {
                TextBox13.ReadOnly = true;
                CustomPackSize_ToolStripMenuItem.Checked = false;
            }
            else
            {
                TextBox13.ReadOnly = false;
                CustomPackSize_ToolStripMenuItem.Checked = true;
            }
        }

        private void PortTestTool_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 NewForm = new Form2(textBox1.Text);
            NewForm.Show(); //顯示Form2
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //var result = MessageBox.Show("使用前說明:\n由於目前該工具部分功能與程式碼(例:端口測試)還不夠完善，其所得測試結果僅供參考，不建議用於需要高精度或安全之工作環境，另外也不允許將該工具用做任何違反法律條例之操作，若仍然使用本工具所出現之任何事故，由於已事先聲明風險，作者既不會負擔任何法律責任也不會提供任何賠償，經使用者閱讀後按下\"確認\"即代表已遵守目前的使用條款。", "使用前注意事項:", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            //if (result == DialogResult.OK)
            //{

            //}
            //if (result == DialogResult.Cancel)
            //{
            //    Close();
            //}
        }

        private void LogsColor_Click(object sender, EventArgs e)
        {
            if(LogsColor.Checked ==false)
            {
                LogsColor.Checked = true;
                label_state.Text = "現在起記錄區的部分值將會被上色!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
            else
            {
                LogsColor.Checked = false;
                label_state.Text = "現在起記錄區的部分值將會保持黑色!";
                label_state.ForeColor = Color.RoyalBlue;
                label_state.Refresh();
            }
        }
    }
}