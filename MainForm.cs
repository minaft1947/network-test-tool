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
using System.Reflection;
using ChartArea = System.Windows.Forms.DataVisualization.Charting.ChartArea; //強調引用
using IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode; //強調引用
using ToolTip = System.Windows.Forms.ToolTip;
using System.Runtime.InteropServices;

namespace NewPingTool
{
    public partial class MainForm : Form
    {
        //全域變數與設定
        int RunIngTimer = 0;
        int Timer_s = 0; //計時器-秒
        int Timer_m = 0; //計時器-分鐘
        int Timer_h = 0; //計時器-小時
        int Timer_d = 0; //計時器-天
        int ms_X = 0; //x軸座標(ping的次數)
        int Run_Counter = 0; //執行計數器(不會歸零)
        int timeout; //毫秒
        int Ticks; //執行間隔
        int PingFail = 0; //失敗次數計數器
        int PingRun = 0;//已執行次數計數器
        int TTL = 128; //存活時間
        int Value_HighArea = 200; //
        int Value_MediumArea = 100; //
        int Value_LowArea = 50; //
        int MaxLogsCounter = 5000; //最大資料紀錄比數
        private int newValue;
        //int failCounter = 0;
        string Locate_Comparison; //位置比對
        float MaxMs = 0; //最大延遲
        float MinMs = 0; //最小延遲
        long NowMs = 0; //現在延遲
        string locate;//目標位置
        string IpAddress; //顯示用目標位置
        string data;
        string ip1; //內網v4
        string ip2; //內網v6
        string TimeFormat = "HH:mm:ss.fff"; //時間格式
        readonly string CustomByte = string.Empty;
        double AvgT = 0;
        double AvgMS;
        double PackLossMount = 0;
        bool DF = false; //是否允許分割封包
        bool UseTimer = false; //是否以計時模式進行
        bool AutoClear = false;
        bool AutoResetTime = false;
        bool PointSummry = false;
        bool completed = false;
        bool PrecisionDeviationTips = false;//時間精度偏差提示
        Color info = Color.RoyalBlue; //淡藍色
        Color Normal = Color.ForestGreen; //綠色
        Color Warn = Color.DarkGoldenrod; //黃色
        Color Error = Color.Crimson; //紅色
        Color SeriousError = Color.DarkRed; //深紅
        Color TimeForce_Color = Color.Gray; //時間欄位預設顏色
        //執行類別
        readonly Ping p = new Ping();
        PingReply r;

        public int NewValue//宣告傳回的value
        {
            set
            {
                newValue = value;
            }
        }
        public MainForm()
        {
            InitializeComponent();
            ChartArea chartArea = new ChartArea();
            Logs_listView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            Logs_listView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            chart1.Series[0].Points.AddXY(0.0, 0.0);
            chart1.Series[1].Points.AddXY(0.0, 0.0);
            //chart1.Series[2].Points.AddXY(0.0, 0.0); //在這裡新增會導致未開始時就出現一個紅點
            chartArea.AxisX.Minimum = 0.0;
            chartArea.AxisY.Minimum = -1.0;
            chartArea.AxisX.ScaleView.Size = 10;
            chartArea.AxisY.ScaleView.Size = 90;
            chartArea.AxisX.Interval = 1.0;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None;
            chartArea.AxisY.ScrollBar.ButtonStyle = ScrollBarButtonStyles.None;
            chart1.ChartAreas[0] = chartArea;
            chartArea.AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.LineWidth = 1;
            chartArea.AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.LineWidth = 1;
            chartArea.AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisX.MajorGrid.LineWidth = 1;
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.MajorGrid.LineWidth = 1;
            chart1.Cursor = default;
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
            ToolTip toolTip19 = new ToolTip();
            toolTip.SetToolTip(textBox1, "被嘗試PING之主機位址，不可留空，IPv4 or IPv6皆可用，若填入網址將會自動擷取網域。\n範例:\ngoogle.com(估狗搜尋引擎) \n127.0.0.1(本機位址)");
            toolTip2.SetToolTip(textBox2, "此處意旨每執行一次測試動作之相隔時間。\n由於執行精度問題不建議將數值設置得太小,\n不可為空，僅限數字，以毫秒為單位。");
            toolTip3.SetToolTip(textBox3, "填入需要的執行次數，如果不限次數請留空或者填入\"-1\"。");
            toolTip4.SetToolTip(textBox4, "次數紀錄區，顯示已經執行幾次。");
            toolTip5.SetToolTip(textBox5, "最大等待時間意旨超過該區域內規定時間則判定超時。\n由於程式整體執行流暢度考量，最大延遲不建議超過5秒(即5000)\n單位為毫秒，若留空則預設1000。\n不建議將直設得太小，否則無效。\n※幾使timeout也有可能收到回覆封包");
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
            toolTip19.SetToolTip(textBox14, "在與目標的連線測試中，遺失封包的百分率。\n※愈高的值，代表連線障礙越大。\n※除了沒有考慮的例外，此值不會超過100%。");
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
            toolTip19.ToolTipTitle = "封包遺失率:";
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
            toolTip19.ToolTipIcon = ToolTipIcon.Info;
            Logs_listView.Items.Clear();//清除開發範例用之item
            ChangeStatus("當前沒有任何作業正在執行!", info, "空閒中...", info);//狀態列更新
        }
        private void ReNewTimer_Tick(object sender, EventArgs e)
        {
            //取得ipaddress
            locate = textBox1.Text;
            //檢查ip位置
            //if (IPAddress.TryParse(locate, out _) == false)
            //{
            //    ReNewTimer.Stop();
            //    RunTimer.Stop();
            //    SetRunTimer.Stop();
            //    MessageBox.Show("請更換有效的IP位置或者稍後在試，因為目標主機目前不可ping通。\n原因: 擲回該錯誤的原因也有可能是因為目標防火牆阻擋了ICMP封包的傳送", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            //    ChangeStatus("測試作業被中斷!", Warn, "請更換或修正IP位置，因為該目標不可通!", Error);
            //    return;
            //}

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
                        IpAddress = Convert.ToString(r.Address.MapToIPv4()); ;
                    }
                    else if (Set_Menu_Cfg_ForceV6.Checked)
                    {
                        IpAddress = Convert.ToString(r.Address.MapToIPv6());
                    }
                    else
                    {
                        IpAddress = r.Address.ToString();
                    }


                    //避免將可能產生例外的資料直接輸出資訊到函式
                    string text = r.RoundtripTime.ToString();
                    string Ipaddress = locate + "(" + IpAddress + ")";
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
                    //檢查並更新焦點
                    if (ms_X > Convert.ToInt32(chart1.ChartAreas[0].AxisX.ScaleView.Size))
                    {
                        chart1.ChartAreas[0].AxisX.ScaleView.Position = ms_X - Convert.ToInt32(chart1.ChartAreas[0].AxisX.ScaleView.Size);
                    }
                    //計算平均值並更新圖表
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
                    ChangeStatus("測試作業進行中!", Normal, "成功...", Normal);

                }
                else if (r.Status == IPStatus.TimedOut)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "等待回應超時");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TOut";
                    //ToutCounter++; //預留的參數
                    //chart1.Series[0].Points.AddXY(ms_X, 1.0);  //圖表測試
                    //chart1.Series[1].Points.AddXY(ms_X, 1.0);  //圖表測試
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "等待超時，失敗...(Tout)。", Error);
                    //測試錯誤超過次數時自動停止
                    //if(failCounter == 10)
                    //{
                    //    ReNewTimer.Stop();
                    //    RunTimer.Stop();
                    //    SetRunTimer.Stop();
                    //    MessageBox.Show("由於超時次數已經超過10次，目前目標網域被註銷或者本機網路不穩所導致。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    ChangeStatus("測試作業因為到達測試失敗限制而終止!", Warn, "錯誤次數到達限制(IP_Tout_Fall)。", SeriousError);
                    //}
                }
                else if (r.Status == IPStatus.BadDestination)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "無效的目標位址");
                    //listBox1.Items.Add("請求: " + locate.ToString() + " 無效的目標位址");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: IPNULL";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業因為意外而終止!", Warn, "無效的目標位址，嚴重失敗...(IP_NULL)。", SeriousError);
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("目標的網域或者IP並不存在，請複查並修正'IP位置'的文字中框的內容後重試。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.DestinationPortUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "目標端口擁塞");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPU";
                    ChangeStatus("測試作業進行中!", Normal, "目標端口擁塞，失敗...(DPU)。", Error);
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationNetworkUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "無法連接到目標的網域");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DNU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業因為意外而終止!", Warn, "無法連接到目標的網域，嚴重失敗...(DNU)。", SeriousError);
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    if (ms_X > Convert.ToInt32(chart1.ChartAreas[0].AxisX.ScaleView.Size))
                        MessageBox.Show("目標的網域或者IP並不存在，請複查並修正後重試。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadHeader)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", " 封包標頭錯誤(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BH";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業因為意外而終止!", Warn, "封包標頭錯誤，嚴重失敗...(BH)。", SeriousError);
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("該例外理論上不應該發生，如果您有設置本軟體外的設定，請先檢查修正後再重式。", "發生意外:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadOption)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", " 封包要求的參數不正確");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BO";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業因為意外而終止!", Warn, " 封包要求的參數不正確，嚴重失敗...(BO)。", SeriousError);
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    MessageBox.Show("該例外理論上不應該發生，如果您有設置本軟體外的設定，請先檢查修正後再重式。", "發生意外:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (r.Status == IPStatus.BadRoute)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "相互之間路由通道不順");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: BR";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "相互之間路由通道不順，失敗...(BR)。", Error);
                }
                else if (r.Status == IPStatus.DestinationPortUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "目標主機之通訊埠無法使用");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ChangeStatus("測試作業進行中!", Normal, "目標主機之通訊埠無法使用，失敗...(DPU)", Error);
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationProtocolUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "目標無法依相應的通訊協定回傳要求[IPV4 ONLY]");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DPRU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "目標無法依相應的通訊協定回傳要求[IPV4 ONLY]，失敗...(DRPU)。", Error);
                }
                else if (r.Status == IPStatus.DestinationUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "失敗原因不明");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DU";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "失敗原因不明，失敗...(DU)", Error);
                }
                else if (r.Status == IPStatus.PacketTooBig)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "封包字節數超過MTU協議限制");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: PT";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "封包字節數超過MTU協議限制，失敗...(PT)。", Error);
                }
                else if (r.Status == IPStatus.IcmpError)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "ICMP通訊協議包含錯誤");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: IE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "ICMP通訊協議包含錯誤，失敗...(IE)。", Error);
                }
                else if (r.Status == IPStatus.HardwareError)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "硬體錯誤");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: HE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "硬體錯誤，失敗...(HE)。", Error);
                }
                else if (r.Status == IPStatus.DestinationScopeMismatch)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "封包目地與來源資訊不相符");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DSM";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "封包目地與來源資訊不相符，失敗...(DSM)。", Error);
                }
                else if (r.Status == IPStatus.SourceQuench)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "本機輸出緩存不足或者目標無法及時處理請求");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: SQ";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "本機輸出緩存不足或者目標無法及時處理請求，失敗...(SQ)。", Error);
                }
                else if (r.Status == IPStatus.Unknown)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "失敗原因不明");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: Unknown";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ChangeStatus("測試作業進行中!", Normal, "失敗原因不明，失敗...(Unknown)。", Error);
                    ms_X++;
                }
                else if (r.Status == IPStatus.DestinationProhibited)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "連線被防火牆或管理員拒絕[IPV6 ONLY]");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DP";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "連線被防火牆或管理員拒絕[IPV6 ONLY]，失敗...(DP)。", Error);

                }
                else if (r.Status == IPStatus.TimeExceeded)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "留存時間已為0，封包被遺棄");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TiE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "留存時間已為0，封包被遺棄，失敗...(TiE)。", Error);
                }
                else if (r.Status == IPStatus.TtlExpired)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "留存時間已為0，封包被遺棄");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TtE";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "留存時間已為0，封包被遺棄，失敗...(TtE)。", Error);
                }
                else if (r.Status == IPStatus.TtlReassemblyTimeExceeded)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "封包分段傳輸超過60秒");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: TT";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "封包分段傳輸超過60秒，失敗...(TT)。", Error);
                }
                else if (r.Status == IPStatus.UnrecognizedNextHeader)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "目標無法處理帶有自定義標頭封包");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: UNH";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "目標無法處理帶有自定義標頭封包，失敗...(UNH)。", Error);
                }
                else if (r.Status == IPStatus.NoResources)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", "本機或目標網路擁塞");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: NR";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "本機或目標網路擁塞，失敗...(NR)。", Error);

                }
                else if (r.Status == IPStatus.DestinationHostUnreachable)
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", " 無法與目標建立連線(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: DHU";
                    chart1.Series[3].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "無法與目標建立連線，失敗...(DHU)。", Error);
                }
                else
                {
                    AddLogsItems(locate.ToString() + "(封包遺失)", -1, -1, "Error", "Error", " 沒有對應的異常可以解析，無法與目標建立通訊(失敗)");
                    PingFail++;
                    PingRun++;
                    textBox10.Text = Convert.ToString(PingFail);
                    textBox9.Text = Convert.ToString(PingRun);
                    textBox12.Text = "錯誤: NULL";
                    chart1.Series[2].Points.AddXY(ms_X, 1.0);
                    ms_X++;
                    ChangeStatus("測試作業進行中!", Normal, "沒有對應的異常可以解析，無法與目標建立通訊，失敗...(NULL)。", Error);
                }
                //如果當前延遲大於圖表的資料豎軸，那就將資料豎軸最大值提升到目前的延遲。
                if (MaxMs > chart1.ChartAreas[0].AxisY.ScaleView.Size)
                {
                    chart1.ChartAreas[0].AxisY.ScaleView.Size = MaxMs;
                }
                //如果資料數大於指定的值則移除列表內的第0項
                //if (chart1.Series[0].Points.Count >= MaxLogsCounter || chart1.Series[1].Points.Count >= MaxLogsCounter || chart1.Series[2].Points.Count >= MaxLogsCounter)
                //{
                //    chart1.Series[0].Points.RemoveAt(1);
                //    chart1.Series[1].Points.RemoveAt(1);
                //    chart1.Series[2].Points.RemoveAt(1);
                //}
                //如果資料數大於指定的值則移除列表內的第0項
                if (chart1.Series[1].Points.Count >= MaxLogsCounter)
                {
                    chart1.Series[1].Points.Clear();
                }
                //如果在執行次數填入-1
                if (textBox3.Text == "-1" || string.IsNullOrWhiteSpace(textBox3.Text) == true || !textBox3.Text.All(char.IsDigit) || Convert.ToInt32(textBox3.Text) < 0)
                {
                    Run_Counter++;
                    textBox4.Text = Run_Counter.ToString();//+1並刷新執行紀錄次數
                }
                else
                {
                    int num2 = Convert.ToInt32(textBox3.Text);
                    Run_Counter++;
                    if (Run_Counter >= num2 && UseTimer == false)
                    {
                        textBox4.Text = Run_Counter.ToString();
                        ChangeStatus("測試作業已完成!", Normal, "作業完成!", info);
                        ReNewTimer.Stop();
                        RunTimer.Stop();
                        PackLoss(); //完全停止後，計算封包遺失率。
                        completed = true;
                        Run_Counter = 0;
                        DataEditUnLock();//解除資料鎖
                        return;
                    }
                    textBox4.Text = Run_Counter.ToString();
                }
                RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
                PackLoss();
                //Status_Bar_Debug.Text = $"({PingFail})/({PingRun})={(float)PingFail / PingRun * 100}[{PackLossMount}]"; //偵錯
                //SectionRun_Counter++;
               
            }
            catch (SocketException ex)
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                PackLoss(); //完全停止後，計算封包遺失率。
                ReNewTimer.Enabled = false;
                textBox4.Text = Run_Counter.ToString();
                ChangeStatus("測試作業已自動終止!", Error, "在測試作業中出現例外錯誤!", SeriousError);
                AddLogsItems("執行失敗", -1, -1, "Null", "Null", ex.Message);
                DataEditUnLock();
                MessageBox.Show(ex.Message + "錯誤: ", "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            catch (NetworkInformationException ne)
            {
                if (Set_Menu_Cfg_IgnoreException.Checked == true)
                {
                    ChangeStatus("測試作業出現例外，但是繼續執行!", SeriousError, "在測試作業中出現例外錯誤，忽略錯誤繼續執行!", SeriousError);
                    AddLogsItems("執行失敗", -1, -1, "Null", "Null", " 本次執行過程中擲回了一個例外錯誤(" + ne.Message + ")");
                    DataEditUnLock();
                }
                else
                {
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    PackLoss(); //完全停止後，計算封包遺失率。
                    ReNewTimer.Enabled = false;
                    textBox4.Text = Run_Counter.ToString();
                    ChangeStatus("測試作業已自動終止!", Error, "在測試作業中出現例外錯誤!", SeriousError);
                    AddLogsItems("執行失敗", -1, -1, "Null", "Null", " 本次執行過程中擲回了一個例外錯誤(" + ne.Message + ")");
                    DataEditUnLock();
                    MessageBox.Show(ne + "錯誤: ", "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    //MessageBox.Show("錯誤: " + ex.Message + "\n\n基本排錯:\n1.該錯誤可能是因為目標網域或ip位置包含到了其他資料造成的錯誤\n2.輸入了不是網域或ip的內容\n3.若有其他疑問可至DC尋找1947#1844詢問", "發生錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            catch (Exception ex)
            {
                if (Set_Menu_Cfg_IgnoreException.Checked == true)
                {
                    ChangeStatus("測試作業出現例外，但是繼續執行!", SeriousError, "在測試作業中出現例外錯誤，忽略錯誤繼續執行!", SeriousError);
                    AddLogsItems("執行失敗", -1, -1, "Null", "Null", " 本次執行過程中擲回了一個例外錯誤(" + ex.Message + ")");
                    DataEditUnLock();
                }
                else
                {
                    ReNewTimer.Stop();
                    RunTimer.Stop();
                    SetRunTimer.Stop();
                    PackLoss(); //完全停止後，計算封包遺失率。
                    ReNewTimer.Enabled = false;
                    textBox4.Text = Run_Counter.ToString();
                    ChangeStatus("測試作業已自動終止!", Error, "在測試作業中出現例外錯誤!", SeriousError);
                    AddLogsItems("執行失敗", -1, -1, "Null", "Null", " 本次執行過程中擲回了一個例外錯誤(" + ex.Message + ")");
                    DataEditUnLock();
                    MessageBox.Show(ex + "錯誤: ", "", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    //MessageBox.Show("錯誤: " + ex.Message + "\n\n基本排錯:\n1.該錯誤可能是因為目標網域或ip位置包含到了其他資料造成的錯誤\n2.輸入了不是網域或ip的內容\n3.若有其他疑問可至DC尋找1947#1844詢問", "發生錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
        }
        public void RefreshDelay(long NowMs)
        {
            if (MaxMs < NowMs)//如果當前延遲大於最大延遲
            {
                MaxMs = NowMs;
                textBox6.Text = Convert.ToString(NowMs) + "ms";
            }
            else if (textBox6.Text == "N/A")//如果當前最大值是N/A
            {
                MaxMs = NowMs;
                textBox6.Text = Convert.ToString(NowMs) + "ms";
            }
            if (MinMs > NowMs)//如果最小延遲小於當前延遲
            {
                MinMs = NowMs;
                textBox8.Text = Convert.ToString(NowMs) + "ms";
            }
            else if (textBox8.Text == "N/A")//如果當前最小延遲是N/A
            {
                MinMs = NowMs;
                textBox8.Text = Convert.ToString(NowMs) + "ms";
            }
        }
        public void ChangeStatus(string button, Color S_Button_color, string status, Color S_Status_color)
        {
            Status_Bar_Button.Text = button;
            Status_Bar_Button.ForeColor = S_Button_color;
            Status_Bar_RunStatus.Text = status;
            Status_Bar_RunStatus.ForeColor = S_Status_color;
            StatusStrip.Refresh();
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
            else //例外
            {
                DontFragmentRepleace = DontFragment; //維持原樣
            }


            //宣告新的物件
            var Data_MainItem_NowTime = new ListViewItem();//時間
            var Data_Ipaddress = new ListViewItem.ListViewSubItem();//ip
            var Data_Item_Delay = new ListViewItem.ListViewSubItem();//延遲
            var Data_Item_Packsize = new ListViewItem.ListViewSubItem();//位元組
            var Data_Item_TTL = new ListViewItem.ListViewSubItem();//TTL
            var Data_Item_DontFragment = new ListViewItem.ListViewSubItem();//禁止封包分割
            var Data_Item_reason = new ListViewItem.ListViewSubItem();//原因

            //設定顏色與判斷
            Data_MainItem_NowTime.UseItemStyleForSubItems = false;//取消強制所有子項目的顏色
            Data_MainItem_NowTime.ForeColor = TimeForce_Color;

            //封包分割顏色設置
            if (DontFragmentRepleace == "是" && LogsColor_DontFragment.Checked)//如果成敗的string=是
            {
                Data_Item_DontFragment.ForeColor = Color.Red; //將文字變成紅色
            }
            else if (DontFragmentRepleace == "否" && LogsColor_DontFragment.Checked)
            {
                Data_Item_DontFragment.ForeColor = Color.Green;
            }
            else if (DontFragmentRepleace == "Error" && LogsColor_DontFragment.Checked)
            {
                Data_Item_DontFragment.ForeColor = Color.Red;
            }
            else if (LogsColor_DontFragment.Checked) //未定義時
            {
                Data_Item_DontFragment.ForeColor = Color.Gray;
            }
            else
            {
                Data_Item_DontFragment.ForeColor = Color.Black;
            }
            //延遲區段顏色設置(再上色設定被勾選的情況下)
            if (Delay == -1) //失敗
            {
                Data_Item_Delay.ForeColor = Color.Red;
            }
            else if (Delay <= 1 && LogsColor_Delay.Checked == true)//極低 ~0ms
            {
                Data_Item_Delay.ForeColor = Color.RoyalBlue;
            }
            else if (Delay <= Value_LowArea && Delay >= 0 && LogsColor_Delay.Checked == true)//低 - 
            {
                Data_Item_Delay.ForeColor = Color.Green;
            }
            else if (Delay >= Value_LowArea && Delay <= Value_MediumArea && LogsColor_Delay.Checked == true)//中等
            {
                Data_Item_Delay.ForeColor = Color.DarkGoldenrod;
            }
            else if (Delay >= Value_MediumArea && Delay <= Value_HighArea && LogsColor_Delay.Checked == true)//高
            {
                Data_Item_Delay.ForeColor = Color.Salmon;
            }
            else if (Delay > Value_HighArea && LogsColor_Delay.Checked == true) //極高 
            {
                Data_Item_Delay.ForeColor = Color.Firebrick;
            }
            else //未定義
            {
                Data_Item_Delay.ForeColor = Color.Black;
            }
            //原因區塊顏色
            if (LogsColor_Reason.Checked == true)
            {
                Data_Item_reason.ForeColor = Color.Crimson;
            }
            //回復目標顏色
            if (LogsColor_Locate.Checked == true && r.Options != null) //V4
            {
                Data_Ipaddress.ForeColor = Color.RoyalBlue;
            }
            if (LogsColor_Locate.Checked == true && r.Options == null) //V6
            {
                Data_Ipaddress.ForeColor = Color.Crimson;
            }
            //位元組數
            if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) == -1)
            {
                Data_Item_Packsize.ForeColor = Color.Red;
            }
            else if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) < 1024) //普遍
            {
                Data_Item_Packsize.ForeColor = Color.RoyalBlue;
            }
            else if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) < 3000) //基本路由器mtu限制
            {
                Data_Item_Packsize.ForeColor = Color.ForestGreen;
            }
            else if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) < 10240) //基本上不太可能
            {
                Data_Item_Packsize.ForeColor = Color.DarkGoldenrod;
            }
            else if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) < 35500) //基本上不太可能
            {
                Data_Item_Packsize.ForeColor = Color.Crimson;
            }
            else if (LogsColor_Packsize.Checked == true && Convert.ToInt32(Packsize.ToString()) > 35500) //基本上不太可能
            {
                Data_Item_Packsize.ForeColor = Color.DarkRed;
            }
            else //超越不可能的極限
            {
                Data_Item_Packsize.ForeColor = Color.Black;
            }
            //ttl
            if (LogsColor_TTL.Checked == true && TTL.ToString() == "Error")
            {
                Data_Item_TTL.ForeColor = Color.Red;
            }
            else if (LogsColor_TTL.Checked == true && TTL.ToString() == "Null")
            {
                Data_Item_TTL.ForeColor = Color.Gray;
            }
            else if (LogsColor_TTL.Checked == true && TTL.ToString() == "無")
            {
                Data_Item_TTL.ForeColor = Color.Gray;
            }
            else if (LogsColor_TTL.Checked == true && Convert.ToInt32(TTL.ToString()) > Math.Round(Convert.ToInt32(textBox11.Text) * 0.8) && r.Options != null)
            {
                Data_Item_TTL.ForeColor = Color.RoyalBlue;
            }
            else if (LogsColor_TTL.Checked == true && Convert.ToInt32(TTL.ToString()) < Math.Round(Convert.ToInt32(textBox11.Text) * 0.8) && r.Options != null)
            {
                Data_Item_TTL.ForeColor = Color.ForestGreen;
            }
            else if (LogsColor_TTL.Checked == true && Convert.ToInt32(TTL.ToString()) < Math.Round(Convert.ToInt32(textBox11.Text) * 0.4) && r.Options != null)
            {
                Data_Item_TTL.ForeColor = Color.DarkGoldenrod;
            }
            else if (LogsColor_TTL.Checked == true && Convert.ToInt32(TTL.ToString()) < Math.Round(Convert.ToInt32(textBox11.Text) * 0.2) && r.Options != null)
            {
                Data_Item_TTL.ForeColor = Color.DarkRed;
            }
            else
            {
                Data_Item_TTL.ForeColor = Color.Black;
            }
            //debug
            //Status_Bar_Debug.Text = "[" + TTL.ToString() + "]" + "與" + "[" + textBox11.Text + "]" + "比"
            //    + Math.Round(Convert.ToInt32(textBox11.Text) * 0.7) + "比" + Math.Round(Convert.ToInt32(textBox11.Text) * 0.5) + "比" + Math.Round(Convert.ToInt32(textBox11.Text) * 0.1);
            
            //設定物件內容
            Data_MainItem_NowTime.Text = DateTime.Now.ToString(TimeFormat);//時間
            Data_Ipaddress.Text = IPaddressData;//ip
            Data_Item_Delay.Text = Delay.ToString() + "ms";//延遲
            Data_Item_Packsize.Text = Packsize.ToString();//位元組
            Data_Item_TTL.Text = TTL.ToString();//TTL
            Data_Item_DontFragment.Text = DontFragmentRepleace;//禁止封包分割
            Data_Item_reason.Text = Reason;//原因


            Logs_listView.BeginUpdate();
            //新增物品
            Logs_listView.Items.Add(Data_MainItem_NowTime);//新增主要物品-時間
            Data_MainItem_NowTime.SubItems.Add(Data_Ipaddress);//子物品-ip
            Data_MainItem_NowTime.SubItems.Add(Data_Item_Delay);//子物品-延遲
            Data_MainItem_NowTime.SubItems.Add(Data_Item_Packsize);//子物品-位元組
            Data_MainItem_NowTime.SubItems.Add(Data_Item_TTL);//子物品-TTL
            Data_MainItem_NowTime.SubItems.Add(Data_Item_DontFragment);//子物品-分割旗標
            Data_MainItem_NowTime.SubItems.Add(Data_Item_reason);//子物品-失敗原因
            Logs_listView.EndUpdate();

            //設置焦點
            Logs_listView.EnsureVisible(Logs_listView.Items.Count - 1);
        }

        private void button1_Click(object sender, EventArgs e)//開始按鈕
        {
            //檢查最基本連線 內外網
            if (IsConnectionAvailable() == false)
            {
                var result = MessageBox.Show("在開始前偵測本機沒有任何的內外網路連線，如果您需要測試連線到網內外之網路主機的延遲，請確實修正網際網路障礙後再重試一次。\n"+ "\n※ 按下確定忽略錯誤並繼續\n※ 按下取消停止後續動作", "警告",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning);
                if (result == DialogResult.Cancel)
                {
                    return;
                }
            }
            //檢查資料
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "127.0.0.1";
                MessageBox.Show("請使用有效的網路位址或ip位址!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"目標\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text) || !textBox2.Text.All(char.IsDigit) || Convert.ToInt32(textBox2.Text) <= 0)
            {
                MessageBox.Show("間格不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("初始化作業已自動終止!", Error, "請修正\"間隔\"資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text) || !textBox5.Text.All(char.IsDigit) || Convert.ToInt32(textBox5.Text) <= 0)
            {
                MessageBox.Show("等待回應時間不可以留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "1000";
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"等待回應\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (string.IsNullOrWhiteSpace(TextBox13.Text) || !TextBox13.Text.All(char.IsDigit) || Convert.ToInt32(TextBox13.Text) <= 0 || Convert.ToInt32(TextBox13.Text) > 65500)
            {
                MessageBox.Show("封包大小不可以留空或者非數字或者小於0或大於65500", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "32";
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"封包大小\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (Convert.ToInt32(TextBox13.Text) > 32750)
            {
                MessageBox.Show("封包大小不建議過大。\n※在ipv6中過大的封包可能會被自動捨棄。\n※在ipv4中過大的封包將會被自動分割傳送，若是標頭不正常或禁止分割導致傳輸超過MTU限制則封包將被捨棄。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (Value_LowArea < 1)
            {
                MessageBox.Show("填入的值不能非數字或者小於1!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Value_LowArea = 50;
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"設定低延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (Value_MediumArea < Value_LowArea)
            {
                MessageBox.Show("填入的值不能非數字或者小於低延遲區間的值!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Value_MediumArea = 100;
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"設定中等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (Value_HighArea < Value_MediumArea)
            {
                MessageBox.Show("填入的值不能非數字或者小於低延遲區間的值!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                Value_HighArea = Value_MediumArea + 50;
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"設定高延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (PrecisionDeviationTips == false) //提示
            {
                MessageBox.Show("如果發現次數與經過時間不是剛好的，那是因為目標ping有延遲回應所導致，如果有時間精度控制的需要，請使用計時器模式執行。\n\n※在軟體每次重開後該提示都只會出現一次。", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Question);
                PrecisionDeviationTips = true;
            }


            if (Locate_Comparison != textBox1.Text)//如果目標位置不一樣，自動重製數值。
            {
                Status_Bar_Debug.Text = "已重製Ping次數!";
                Run_Counter = 0;
                PingRun = 0;
                PingFail = 0;
                AvgMS = 0;
                MinMs = 0;
                MaxMs = 0;
            }

            //如果使用計時器執行
            if (UseTimer)
            {
                if (string.IsNullOrWhiteSpace(SetRunTimerBox.Text) || !SetRunTimerBox.Text.All(char.IsDigit) || Convert.ToInt32(SetRunTimerBox.Text) <= 0)
                {
                    MessageBox.Show("執行時間不可留空或者非數字或者小於0", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    SetRunTimerBox.Text = "60";
                    ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"持續執行(秒)\"的值，因為資料框中的格式錯誤!", SeriousError);
                    return;
                }
                if (completed == true)
                {
                    RunIngTimer = 0;
                    Run_Counter = 0;
                    completed = false;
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
            //同步最大資料筆數設定
            MaxLogsCounter_textBox.Text = MaxLogsCounter.ToString();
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
            //啟動編輯鎖
            DataEditLock();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (ReNewTimer.Enabled == false && RunTimer.Enabled == false && SetRunTimer.Enabled == false) //暫停狀態提示
            {
                ChangeStatus("測試作業已經暫停!", Warn, "當前沒有任何測試作業可以被暫停!", Error);
                return;
            }
            ChangeStatus("測試作業已暫停!", Warn, "測試作業已被使用者暫停!", info);
            Locate_Comparison = textBox1.Text;
            Status_Bar_Debug.Text = "已紀錄目標位址!";
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            DataEditUnLock();//停用編輯鎖
        }

        private void button3_Click(object sender, EventArgs e)//停止按鈕
        {
            if (ReNewTimer.Enabled)
            {
                //PackLoss(); //完全停止後，計算封包遺失率。
                Locate_Comparison = textBox1.Text;
                Status_Bar_Debug.Text = "已紀錄目標位址!";
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0.0;
                PingFail = 0;
                PingRun = 0;
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                DataEditUnLock();//停用編輯鎖
                ChangeStatus("測試作業已停止!", Warn, "測試作業已被使用者停止", info);
            }
            else
            {
                ReNewTimer.Enabled = false;
                //PackLoss(); //完全停止後，計算封包遺失率。
                //Locate_Comparison = textBox1.Text;
                //Status_Bar_Debug.Text = "已紀錄目標位址!";
                DataEditUnLock();//停用編輯鎖
                MinMs = 0;
                MaxMs = 0;
                NowMs = 0;
                AvgMS = 0.0;
                PingFail = 0;
                PingRun = 0;
                ChangeStatus("測試作業已經被停止!", Warn, "當前沒有正在執行的作業可以被停止!", Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)//清除按鈕
        {
            ReNewTimer.Stop();
            RunTimer.Stop();
            SetRunTimer.Stop();
            DataEditUnLock();//停用編輯鎖
            ms_X = 0; //焦點
            Run_Counter = 0; //次數計數器
            RunIngTimer = 0; //時間計數器
            AvgMS = 0.0;
            PingFail = 0;
            PingRun = 0;
            Logs_listView.Items.Clear();
            textBox4.Text = "0";
            textBox6.Text = "N/A";
            textBox7.Text = "N/A";
            textBox8.Text = "N/A";
            textBox9.Text = "N/A";
            textBox10.Text = "N/A";
            textBox12.Text = "N/A";
            textBox14.Text = "N/A";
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
            ChangeStatus("已重製所有資料!", Warn, "測試作業的資料已被清除並重製!", info);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //int.TryParse(textBox2.Text, out var result);
            if (string.IsNullOrWhiteSpace(textBox2.Text) || !textBox2.Text.All(char.IsDigit) || Convert.ToInt32(textBox2.Text) <= 0 && RunTimer.Enabled)
            {
                MessageBox.Show("請指定有效的延遲!\n格式: 只能是數字且為正整數", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"間隔\"的值，因為資料框中的格式錯誤!", SeriousError);
                textBox2.Text = "1000";
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            else
            {
                Ticks = Convert.ToInt32(textBox2.Text);
                ReNewTimer.Interval = Ticks;
                ChangeStatus("同步修改初始化作業基本資訊中...", Normal, "正在依據輸入同步調整中...", info);
            }
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            //int.TryParse(textBox11.Text, out var result);
            if (string.IsNullOrWhiteSpace(textBox11.Text) || !textBox11.Text.All(char.IsDigit) || Convert.ToInt32(textBox11.Text) <= 0 && RunTimer.Enabled)
            {
                MessageBox.Show("存活值(TTL)不得為空，也不建議填入小於10之值!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                TTL = 128;
                textBox11.Text = "128";
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"TTL\"的值，因為資料框中的格式錯誤!", SeriousError);

                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            else
            {
                TTL = Convert.ToInt32(textBox11.Text);
                ChangeStatus("同步修改初始化作業基本資訊中...", Normal, "正在依據輸入同步調整中...", info);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            locate = textBox1.Text;
            if (string.IsNullOrWhiteSpace(textBox5.Text) || int.TryParse(TextBox13.Text, out _) == false)
            {
                MessageBox.Show("請指定有效的延遲!\n格式: 只能是數字且為正整數", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox5.Text = "1000";
                timeout = Convert.ToInt32(textBox5.Text);

                ChangeStatus("外部驗證作業已自動終止!", Error, "已自動修正\"延遲\"的值，因為資料框中的格式錯誤!", SeriousError);
            }
            else if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("請使用有效的網路位址或ip位址!\n擲回此錯誤意味著格式錯誤(網域名、IPV4、IPV6)或者目標無法被解析", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                textBox1.Text = "127.0.0.1";

                ChangeStatus("外部驗證作業已自動終止!", Error, "已自動修正\"目標\"的值，因為資料框中的格式錯誤!", SeriousError);
            }
            else if (string.IsNullOrWhiteSpace(TextBox13.Text) || int.TryParse(TextBox13.Text, out _) == false)
            {
                MessageBox.Show("請指定有效的封包大小!\n格式: 只能是數字", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                TextBox13.Text = "32";

                ChangeStatus("外部驗證作業已自動終止!", Error, "已自動修正\"封包大小\"的值，因為資料框中的格式錯誤!", SeriousError);
            }
            else if (Set_Menu_Cfg_ForceV4.Checked & Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
                Set_Menu_Cfg_ForceV6.Checked = false;
                MessageBox.Show("驗證用的輸出協議一次只能選擇一種，否則將以預設輸出!", "參數錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("外部驗證作業已自動終止!", Error, "已自動修正\"強制ip協議轉換\"的勾選，因為兩者不可同時並存!", SeriousError);
            }
            else if (Set_Menu_Cfg_ForceV4.Checked)
            {
                locate = textBox1.Text;
                timeout = timeout = Convert.ToInt32(textBox5.Text);
                string arguments = "/K ping " + locate + " -4 -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments);
            }
            else if (Set_Menu_Cfg_ForceV6.Checked)
            {
                locate = textBox1.Text;
                timeout = timeout = Convert.ToInt32(textBox5.Text);
                string arguments2 = "/K ping " + locate + " -6 -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments2);
            }
            else
            {
                locate = textBox1.Text;
                timeout = Convert.ToInt32(textBox5.Text);
                string arguments3 = "/K ping " + locate + " -w " + timeout + " -l " + Convert.ToInt32(TextBox13.Text) + " -n 10&&pause&&exit";
                Process.Start("CMD.exe", arguments3);
            }
            ChangeStatus("已啟動外部驗證作業!", Normal, "已成功建立並執行外部驗證作業!", info);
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
            if (IsConnectionAvailable()==false)
            {
                return "本機沒有對外連線";
                throw null;
            }
            try
            {
                //關於SSL/TLS範圍 https://blog.darkthread.net/blog/webclient-and-tls12/ 
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls |
                    SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                HttpWebRequest httpWebRequest = WebRequest.Create("https://myip.com.tw/") as HttpWebRequest;
                httpWebRequest.Method = "GET";
                httpWebRequest.ContentType = "application/x-www-form-urlencoded";
                //UserAgnet 是自訂義標頭，如果測試結果擲回遠端主機強制關閉現存的連線，在網路正常的情況下應該跟此有關。
                httpWebRequest.UserAgent = "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36";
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
                MessageBox.Show(ex + "\n外部測試IP的回應伺服器已停止運作或發生錯誤!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return " 外部伺服器錯誤";
            }
        }

        private void Tool_Menu_OutputLog_txt_Click(object sender, EventArgs e)
        {
            FunctionNoComplete();
        }

        private void Tool_Menu_OutputLog_csv_Click(object sender, EventArgs e)
        {
            FunctionNoComplete();
        }

        private void Set_Menu_OutputCfg_Click(object sender, EventArgs e)
        {
            FunctionNoComplete();
        }

        private void Set_Menu_Cfg_RegularDelay_5000_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_5000.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_5000.Checked = true;
                textBox5.Text = "5000";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為5000!", info);
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                Set_Menu_Cfg_RegularDelay_5000.Checked = false;
                textBox5.ReadOnly = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_1000_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_1000.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_1000.Checked = true;
                textBox5.Text = "1000";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為1000!", info); ;
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                Set_Menu_Cfg_RegularDelay_1000.Checked = false;
                textBox5.ReadOnly = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_500_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_500.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_500.Checked = true;
                textBox5.Text = "500";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為500!", info);
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                Set_Menu_Cfg_RegularDelay_500.Checked = false;
                textBox5.ReadOnly = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_300_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_300.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_300.Checked = true;
                textBox5.Text = "300";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為300!", info);
            }
            else
            {
                Set_Menu_Cfg_RegularDelay_300.Checked = false;
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_200_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_200.Checked)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_200.Checked = true;
                textBox5.Text = "200";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為200!", info);
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                Set_Menu_Cfg_RegularDelay_200.Checked = false;
                textBox5.ReadOnly = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_100_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_RegularDelay_100.Checked == false)
            {
                Set_Menu_Cfg_RegularDelay.Checked = true;
                Set_Menu_Cfg_RegularDelay_100.Checked = true;
                textBox5.Text = "100";
                textBox5.ReadOnly = true;
                ChangeStatus("已設定!", Normal, "已固定最大等待時間為100!", info);
            }
            else
            {
                Set_Menu_Cfg_RegularDelay.Checked = false;
                textBox5.ReadOnly = false;
                Set_Menu_Cfg_RegularDelay_100.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            }
            //如果其他的有設定，不要讓它重複。
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_OnlySet_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = true;
            textBox5.ReadOnly = true;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = true;
            ChangeStatus("已設定!", Normal, "已鎖定最大等待時間!", info);
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = false;
        }

        private void Set_Menu_Cfg_RegularDelay_StopRegular_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RegularDelay.Checked = false;
            textBox5.ReadOnly = false;
            Set_Menu_Cfg_RegularDelay_StopRegular.Checked = true;
            ChangeStatus("已恢復設定!", Normal, "已取消鎖定最大等待時間!", info);
            Set_Menu_Cfg_RegularDelay_5000.Checked = false;
            Set_Menu_Cfg_RegularDelay_1000.Checked = false;
            Set_Menu_Cfg_RegularDelay_500.Checked = false;
            Set_Menu_Cfg_RegularDelay_300.Checked = false;
            Set_Menu_Cfg_RegularDelay_200.Checked = false;
            Set_Menu_Cfg_RegularDelay_100.Checked = false;
            Set_Menu_Cfg_RegularDelay_OnlySet.Checked = false;
        }

        private void Set_Menu_Cfg_TTL_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_TTL.Checked)
            {
                textBox11.ReadOnly = false;
                Set_Menu_Cfg_TTL.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "已取消鎖定TTL資料!", info);
            }
            else
            {
                textBox11.Text = "128";
                textBox11.ReadOnly = true;
                Set_Menu_Cfg_TTL.Checked = true;
                ChangeStatus("已設定!", Normal, "已鎖定TTL的值為128!", info);
            }
        }

        private void Set_Menu_Cfg_ForceV4_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV4.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
                Set_Menu_Cfg_RegularDelay.Checked = true;
                ChangeStatus("已恢復設定!", Normal, "已取消強制IPV4協議轉換!", info);
                return;
            }
            if (Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV6.Checked = false;
            }
            Set_Menu_Cfg_ForceV4.Checked = true;
            ChangeStatus("已設定!", Normal, "已將測試協議強制定義成IPV4版本!", info);
        }

        private void Set_Menu_Cfg_ForceV6_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_ForceV6.Checked)
            {
                Set_Menu_Cfg_ForceV6.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "已取消強制IPV6協議轉換!", info);
                return;
            }
            if (Set_Menu_Cfg_ForceV4.Checked)
            {
                Set_Menu_Cfg_ForceV4.Checked = false;
            }
            Set_Menu_Cfg_ForceV6.Checked = true;
            ChangeStatus("已設定!", Normal, "已將測試協議強制定義成IPV6版本!", info);
        }

        private void Set_Menu_Cfg_CanUnAsync_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_CanUnAsync.Checked)
            {
                DF = false;
                Set_Menu_Cfg_CanUnAsync.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "已允許分割傳送太大的封包!", info);
            }
            else
            {
                DF = true;
                Set_Menu_Cfg_CanUnAsync.Checked = true;
                ChangeStatus("已設定!", Normal, "現在起封包將不會被分割傳送，不論位元組大小!", info);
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
            Set_Menu_Cfg_RunMethod_Timer.Checked = true;
            SetRunTimerBox.ReadOnly = false;
            SetRunTimerBox.Text = "填入時間...";
            textBox3.ReadOnly = true;
            UseTimer = true;
            ChangeStatus("已設定!", Normal, "現在起使用計時器來執行而不是次數!", info);
            if (Set_Menu_Cfg_RunMethod_Counter.Checked == true)
            {
                Set_Menu_Cfg_RunMethod_Counter.Checked = false;
            }
            DataEditUnLock();//解除編輯鎖
        }

        private void Set_Menu_Cfg_RunMethod_Counter_Click(object sender, EventArgs e)
        {
            Set_Menu_Cfg_RunMethod_Counter.Checked = true;
            SetRunTimerBox.ReadOnly = true;
            textBox3.ReadOnly = false;
            SetRunTimerBox.Text = "目前以計數執行";
            UseTimer = false;
            ChangeStatus("已設定!", Normal, "現在起使用次數來執行而不是計時器!", info);
            if (Set_Menu_Cfg_RunMethod_Timer.Checked == true)
            {
                Set_Menu_Cfg_RunMethod_Timer.Checked = false;
            }
            DataEditUnLock();//解除編輯鎖
        }

        private void SetRunTimer_Tick(object sender, EventArgs e)
        {
            int num = Convert.ToInt32(SetRunTimerBox.Text);
            if (RunIngTimer >= num)
            {
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
                RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";//停止時再修改
                completed = true;
                ChangeStatus("作業完成!", Normal, "已到達計時器設定之值，作業已自動暫停!", info);
            }
            RunTimerBox.Text = Convert.ToString(Timer_s) + "秒 " + Convert.ToString(Timer_m) + "分 " + Convert.ToString(Timer_h) + "小時 " + Convert.ToString(Timer_d) + "天";
            RunIngTimer++;
        }

        private void SetRunTimerBox_TextChanged(object sender, EventArgs e)
        {
            if (ReNewTimer.Enabled)
            {
                ChangeStatus("初始化作業已自動終止!", Warn, "偵測到測試目標被更改!", Error);
                ReNewTimer.Stop();
                RunTimer.Stop();
                SetRunTimer.Stop();
            }
            else
            {
                ChangeStatus("設定初始化作業基本資訊中...", Normal, "正在依據輸入調整中...", info);
            }
        }

        private void Set_Menu_Cfg_AutoClear_Click(object sender, EventArgs e)//自動清除資料
        {
            if (Set_Menu_Cfg_InStart_AutoClear.Checked)
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = false;
                AutoClear = false;
                ChangeStatus("已恢復設定!", Normal, "將不再自動清除資料!", info);
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoClear.Checked = true;
                AutoClear = true;
                ChangeStatus("已設定!", Normal, "現在起每次重新開始或繼續時將會自動清除資料!", info);
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetTime_Click(object sender, EventArgs e)//自動重製時間
        {
            if (Set_Menu_Cfg_InStart_AutoResetTime.Checked)
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = false;
                AutoResetTime = false;
                ChangeStatus("已恢復設定!", Normal, "將不再重製經過時間!", info);
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoResetTime.Checked = true;
                AutoResetTime = true;
                ChangeStatus("已設定!", Normal, "現在起每次重新開始或繼續時將會重製經過時間!", info);
            }
        }

        private void Set_Menu_Cfg_Chart_AllReset_Click(object sender, EventArgs e) //恢復預設值
        {
            chart1.ChartAreas[0].AxisX.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.Series[0].Color = Color.FromArgb(255, 136, 236, 247);
            chart1.Series[1].Color = Color.FromArgb(255, 255, 192, 128);
            chart1.ChartAreas[0].AxisX.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.LineWidth = 1;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(64, 64, 64, 64);
            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = 1;
            chart1.ChartAreas[0].AxisX.ScaleView.Size = 90;
            chart1.ChartAreas[0].AxisX.ScaleView.Size = 10;
            MessageBox.Show("已經圖表設定恢復至預設值", "提示:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            ChangeStatus("已設定!", Normal, "已將圖表的所有設定回復到預設值!", info);
        }

        private void Set_Menu_Cfg_Chart_LineSetting_Delay_Click(object sender, EventArgs e)//延遲標線顏色設定
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[0].Color = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }

        }

        private void Set_Menu_Cfg_Chart_LineSetting_AvgDelay_Click(object sender, EventArgs e)//平均延遲邊線顏色設定
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.Series[1].Color = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_XLine_Click(object sender, EventArgs e)//資料豎軸顏色設定
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisX.LineColor = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_YLine_Click(object sender, EventArgs e)//資料橫軸顏色設定
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataXLine_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = colorDialog1.Color;
            }
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.LineColor = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Set_Menu_Cfg_Chart_LineSetting_DataYLine_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Set_Menu_Cfg_InStart_AutoResetDelayMs_Click(object sender, EventArgs e)
        {
            if (!Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked)
            {
                Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked = true;
                ChangeStatus("已設定!", Normal, "現在起每次開始或繼續時將自動重製最大與最小延遲!", info);
            }
            else
            {
                Set_Menu_Cfg_InStart_AutoResetDelayMs.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "現在起將不再自動重製最大與最小延遲", info);
            }
        }

        private void FunctionNoComplete()
        {
            MessageBox.Show("正在嘗試開發中，之後版本更新將會提供!", "功能未完善:", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void Tool_Menu_GetInternet_Click(object sender, EventArgs e)
        {
            //FunctionNoComplete();
            string arguments = "/k ipconfig /allcompartments /all" + "&&pause&&exit";
            Process.Start("CMD.exe", arguments);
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
            if (CustomPackSize_ToolStripMenuItem.Checked == false)
            {
                TextBox13.ReadOnly = false;
                CustomPackSize_ToolStripMenuItem.Checked = true;
                ChangeStatus("已設定!", Normal, "現在起允許自訂封包位元組大小!", info);
            }
            else
            {
                TextBox13.ReadOnly = true;
                TextBox13.Text = "32";
                CustomPackSize_ToolStripMenuItem.Checked = false;
                ChangeStatus("已恢復設定!", Normal, "已固定封包大小", info);
            }
        }

        private void PortTestTool_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PortTestForm NewForm = new PortTestForm(textBox1.Text);
            NewForm.Show(); //顯示Form2
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //使用映射方法修改屬性
            Type dgvType = this.Logs_listView.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.Logs_listView, true, null);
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
            if (LogsColor.Checked == false)
            {
                LogsColor.Checked = true;
                ChangeStatus("已設定!", Normal, "現在起新增至紀錄框內資料若符合定義的值域時將被上色!", info);
            }
            else
            {
                LogsColor.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起新增至紀錄框內的資料將保持黑色!", info);
            }
        }

        private void StatusBar_MessageColor_Set_Click(object sender, EventArgs e) //顏色設定
        {
            if (StatusBar_MessageColor_Set.Checked == false)
            {
                info = Color.RoyalBlue;
                Normal = Color.ForestGreen;
                Warn = Color.DarkGoldenrod;
                Error = Color.Crimson;
                SeriousError = Color.DarkRed;
                StatusBar_MessageColor_Set.Checked = true;
                ChangeStatus("已設定!", Normal, "現在起狀態條中的文字將會依嚴重程度有不同的顏色!", info);

            }
            else
            {
                info = Color.Black;
                Normal = Color.Black;
                Warn = Color.Black;
                Error = Color.Black;
                SeriousError = Color.Black;
                StatusBar_MessageColor_Set.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起狀態條中的文字將一律保持黑色!", info);
            }
        }

        private void Status_Messager_InfoColor_Set_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                info = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Status_Messager_NormalColor_Set_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Normal = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Status_Messager_WarnColor_Set_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Warn = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Status_Messager_ErrorColor_Set_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Error = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Status_Messager_SeriousErrorColor_Set_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                SeriousError = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將圖表延遲線更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }

        private void Status_Messager_Color_Reset_Click(object sender, EventArgs e)
        {
            info = Color.RoyalBlue;
            Normal = Color.ForestGreen;
            Warn = Color.DarkGoldenrod;
            Error = Color.Crimson;
            SeriousError = Color.DarkRed;
            StatusBar_MessageColor_Set.Checked = true;
            ChangeStatus("已設定!", Normal, "已將狀態設定的所有設定回復到預設值!", info);
        }

        private void LogsValue_Reset_Click(object sender, EventArgs e)
        {
            Value_HighArea = 200;
            Value_MediumArea = 100;
            Value_LowArea = 50;
            ChangeStatus("已設定!", Normal, "已將圖表顏色界線值域回復至預設值!", info);
        }

        private void chart1_DoubleClick(object sender, EventArgs e)
        {
            if (chart1.ChartAreas[0].AxisX.ScrollBar.Enabled == true)
            {
                chart1.ChartAreas[0].AxisX.ScrollBar.Enabled = false;
                chart1.ChartAreas[0].AxisY.ScrollBar.Enabled = false;
                ChangeStatus("已設定!", Normal, "已將圖表滑條隱藏!", info);
            }
            else
            {
                chart1.ChartAreas[0].AxisX.ScrollBar.Enabled = true;
                chart1.ChartAreas[0].AxisY.ScrollBar.Enabled = true;
                ChangeStatus("已設定!", Normal, "已將圖表滑條顯示!", info);
            }
        }
        private void PackLoss()
        {
            try
            {
                if (Run_Counter != 0 && Run_Counter > 1)
                {
                    PackLossMount = Math.Round((double)PingFail / PingRun * 100, 2);
                    textBox14.Text = PackLossMount.ToString("0.00") + "%";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n錯誤產生於封包遺失百分比計算!", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void Status_Messager_Debug_Visible_Click(object sender, EventArgs e)
        {
            if (Status_Messager_Debug_Visible.Checked == false)
            {
                Status_Messager_Debug_Visible.Checked = true;
                Status_Bar_Debug.Visible = true;
                ChangeStatus("已設定偵錯!", Normal, "開始顯示偵錯資訊於第三欄位!", info);
            }
            else
            {
                Status_Messager_Debug_Visible.Checked = false;
                Status_Bar_Debug.Visible = false;
                ChangeStatus("已關閉偵錯!", Normal, "第三欄位資訊已隱藏!", info);
            }
        }

        private void Set_Menu_IntputCfg_Click(object sender, EventArgs e)
        {
            FunctionNoComplete();
        }

        private void Set_Menu_Cfg_Chart_SetYPoints_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("請輸入Y軸中要顯示的資料數", "條件:值只能是正整數且不為零(預設90)", Convert.ToInt32(chart1.ChartAreas[0].AxisY.ScaleView.Size));
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗
            //檢查輸入的值
            if (newValue <= 0)
            {
                MessageBox.Show("圖表顯示延遲資料數(Y軸)的值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                chart1.ChartAreas[0].AxisY.ScaleView.Size = 90;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"圖表顯示延遲資料數(Y軸)\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (newValue > 200)
            {
                MessageBox.Show("為了視覺效果，不建議將圖表Y軸數列設定為大於200個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            chart1.ChartAreas[0].AxisY.ScaleView.Size = 90;

            chart1.ChartAreas[0].AxisY.ScaleView.Size = newValue;
            ChangeStatus("已設定!", Normal, "已將\"圖表顯示延遲資料數(Y軸)\"預設值改為填入的值" + newValue + ")", info);

        }

        private void Set_Menu_Cfg_Chart_SetXPoints_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("請輸入X軸中要顯示的資料數", "條件:值只能是正整數且不為零(預設10)", Convert.ToInt32(chart1.ChartAreas[0].AxisX.ScaleView.Size));
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            //檢查輸入的值
            if (newValue <= 0)
            {
                MessageBox.Show("圖表顯示次數資料數(X軸)的值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                chart1.ChartAreas[0].AxisX.ScaleView.Size = 10;
                ChangeStatus("同步設定作業已自動修正並完成!", Error, "已自動修正\"圖表顯示次數資料數(X軸)\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (newValue > 20)
            {
                MessageBox.Show("為了視覺效果，不建議將圖表X軸數列設定為大於20個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            //設定傳入的值
            chart1.ChartAreas[0].AxisX.ScaleView.Size = newValue;
            //statsbar修改
            ChangeStatus("已設定!", Normal, "已將\"圖表顯示次數資料數(X軸)\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void Set_Menu_Cfg_Chart_SetYThickness_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("請輸入(Y軸)線體粗細(單位:像素)", "條件:值只能是正整數且不為零(預設1)", Convert.ToInt32(chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth));
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue <= 0)
            {
                MessageBox.Show("圖表左邊延遲(Y軸)線體粗細的值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = 1;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"圖表左邊延遲(Y軸)線體粗細\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (newValue > 5)
            {
                MessageBox.Show("為了視覺效果，不建議將圖表Y軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth = newValue;

            ChangeStatus("已設定!", Normal, "已將\"圖表左邊延遲(Y軸)線體粗細\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void Set_Menu_Cfg_Chart_SetXThickness_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("請輸入(X軸)線體粗細(單位:像素)", "條件:值只能是正整數且不為零(預設1)", Convert.ToInt32(chart1.ChartAreas[0].AxisY.MajorGrid.LineWidth));
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue <= 0)
            {
                MessageBox.Show("圖表左邊延遲(X軸)線體粗細的值不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = 1;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"圖表左邊延遲(X軸)線體粗細\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            if (newValue > 5)
            {
                MessageBox.Show("為了視覺效果，不建議將圖表X軸數列設定為大於5像素個點!", "建議:", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }

            chart1.ChartAreas[0].AxisX.MajorGrid.LineWidth = newValue;

            ChangeStatus("已設定!", Normal, "已將\"圖表底邊數量(X軸)線體粗細\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void LogsValue_Medium_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("設定中等延遲區段的值(單位:毫秒)", "條件:值只能是正整數且不為零(預設100)", Value_MediumArea);
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue <= 0)
            {
                MessageBox.Show("設定中等延遲區段不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Value_MediumArea = 100;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定中等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue > Value_HighArea)
            {
                Value_MediumArea = Convert.ToInt32(Value_HighArea * 0.5);
                MessageBox.Show("中等延遲的值(" + newValue + ")不可以高於高等延遲的值(" + Value_HighArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定中等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue < Value_LowArea)
            {
                Value_MediumArea = Convert.ToInt32(Value_LowArea * 1.5);
                MessageBox.Show("中等延遲的值(" + newValue + ")不可以低於低等延遲的值(" + Value_LowArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定中等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else
            {
                Value_MediumArea = newValue;
            }

            ChangeStatus("已設定!", Normal, "已將\"設定中等延遲區段的值(單位:毫秒)\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void LogsValue_Low_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("設定低等延遲區段的值(單位:毫秒)", "條件:值只能是正整數且不為零(預設50)", Value_LowArea);
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue <= 0)
            {
                MessageBox.Show("設定中等延遲區段不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Value_LowArea = newValue;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定低等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue > Value_MediumArea)
            {
                Value_LowArea = Convert.ToInt32(newValue * 0.2); //用中等值取2成做最低值
                MessageBox.Show("中等延遲的值(" + newValue + ")不可以低於低等延遲的值(" + Value_MediumArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定低等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue > Value_HighArea)
            {
                Value_LowArea = Convert.ToInt32(newValue * 0.2); //因為值給得太高，用中等值取2成做最低值
                MessageBox.Show("中等延遲的值(" + newValue + ")不可以高於高等延遲的值(" + Value_HighArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定低等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else
            {
                Value_LowArea = newValue;
            }

            ChangeStatus("已設定!", Normal, "已將\"設定低等延遲區段的值(單位:毫秒)\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void LogsValue_High_Click(object sender, EventArgs e) //最高值
        {
            IntSetValueForm NewForm = new IntSetValueForm("設定高等延遲區段的值(單位:毫秒)", "條件:值只能是正整數且不為零(預設200)", Value_HighArea);
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue <= 0)
            {
                MessageBox.Show("設定高等延遲區段不可留空或者非數字或者小於等於0!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Value_HighArea = Value_MediumArea * 2;
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定高等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue < Value_MediumArea)
            {
                Value_HighArea = Convert.ToInt32(Value_MediumArea * 2);
                MessageBox.Show("高等延遲的值(" + newValue + ")不可以低於中等延遲的值(" + Value_MediumArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定高等延遲區段\"的值為，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else if (newValue < Value_LowArea)
            {
                Value_HighArea = Convert.ToInt32(Value_MediumArea * 2);
                MessageBox.Show("高等延遲的值(" + newValue + ")不可以低於低等延遲的值(" + Value_LowArea + ")!!", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"設定高等延遲區段\"的值，因為資料框中的格式錯誤!", SeriousError);
                return;
            }
            else
            {
                Value_HighArea = newValue;
            }

            ChangeStatus("已設定!", Normal, "已將\"設定高等延遲區段的值(單位:毫秒)\"預設值改為填入的值(" + newValue + ")", info);
        }

        private void LogsColor_Delay_Click(object sender, EventArgs e)
        {

            if (LogsColor_Delay.Checked == true)
            {
                LogsColor_Delay.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的延遲資料將保持黑色", info);
                return;
            }
            LogsColor_Delay.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的延遲資料將會依照值的大小自動上色", info);
        }

        private void LogsColor_Packsize_Click(object sender, EventArgs e)
        {

            if (LogsColor_Packsize.Checked == true)
            {
                LogsColor_Packsize.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的位元組資料將保持黑色", info);
                return;
            }
            LogsColor_Packsize.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的位元組資料將會依照值的大小自動上色", info);
        }

        private void LogsColor_TTL_Click(object sender, EventArgs e)
        {

            if (LogsColor_TTL.Checked == true)
            {
                LogsColor_TTL.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的TTL資料將保持黑色", info);
                return;
            }
            LogsColor_TTL.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的TTL資料將會依照值的大小自動上色", info);
        }

        private void LogsColor_DontFragment_Click(object sender, EventArgs e)
        {

            if (LogsColor_DontFragment.Checked == true)
            {
                LogsColor_DontFragment.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的封包分割資料將保持黑色", info);
                return;
            }
            LogsColor_DontFragment.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的封包分割資料將會依照值的大小自動上色", info);
        }

        private void LogsColor_Reason_Click(object sender, EventArgs e)
        {

            if (LogsColor_Reason.Checked == true)
            {
                LogsColor_Reason.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的失敗原因資料將保持黑色", info);
                return;
            }
            LogsColor_Reason.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的失敗原因資料將會依照值的大小自動上色", info);
        }
        private void LogsColor_Locate_Click(object sender, EventArgs e)
        {
            if (LogsColor_Locate.Checked == true)
            {
                LogsColor_Locate.Checked = false;
                ChangeStatus("已設定!", Normal, "現在起紀錄區的目標與回覆位址資料將保持黑色", info);
                return;
            }
            LogsColor_Locate.Checked = true;
            ChangeStatus("已設定!", Normal, "現在起紀錄區的目標與回覆位址資料將會依照值的大小自動上色", info);
        }
        private void DataEditLock()
        {
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox5.ReadOnly = true;
            textBox11.ReadOnly = true;
            if (Set_Menu_Cfg_RunMethod_Timer.Checked == true)
            {
                SetRunTimerBox.ReadOnly = true;
            }
            if (CustomPackSize_ToolStripMenuItem.Checked == true) 
            {
                TextBox13.ReadOnly = true;
            }
        }
        private void DataEditUnLock()
        {
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            textBox5.ReadOnly = false;
            textBox11.ReadOnly = false;
            if (Set_Menu_Cfg_RunMethod_Timer.Checked == true)
            {
                SetRunTimerBox.ReadOnly = false;
            }
            if (CustomPackSize_ToolStripMenuItem.Checked == true)
            {
                TextBox13.ReadOnly = false;
            }
        }
        private void LogsValue_Set_TimeFormat_Click(object sender, EventArgs e)
        {
            int UserSelect=1;
            IntSetValueForm NewForm = new IntSetValueForm("設定時間的表示式:\n1.HH:mm:ss.fff (24:60:60.999)\n2.HH:mm:ss (24:60:60)\n3.tt hh:mm:ss (上午 12:60:60)\n4. hh:mm:ss (12:60:60)",
                                                          "條件:輸入上方選項數字來更改",
                                                          UserSelect);
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗

            if (newValue == 1)
            {
                TimeFormat = "HH:mm:ss.fff";
                ChangeStatus("已設定!", Normal, "已修改時間格式為HH:mm:ss.fff", info);
            }
            else if(newValue == 2)
            {
                TimeFormat = "HH:mm:ss";
                ChangeStatus("已設定!", Normal, "已修改時間格式為HH:mm:ss", info);
            }
            else if (newValue == 3)
            {
                TimeFormat = "tt hh:mm:ss";
                ChangeStatus("已設定!", Normal, "已修改時間格式為tt hh:mm:ss", info);
            }
            else if (newValue == 4)
            {
                TimeFormat = "hh:mm:ss";
                ChangeStatus("已設定!", Normal, "已修改時間格式為hh:mm:ss", info);
            }
            else
            {
                MessageBox.Show("請不要輸入不存在的選項。", "致命錯誤:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TimeFormat = "HH:mm:ss.fff";
                ChangeStatus("同步設定作業已自動修正並完成!!", Error, "已自動修正\"時間格式\"的值，因為選擇的格式不存在!", SeriousError);
            }
        }

        private void LogsValue_Set_TimeColor_Click(object sender, EventArgs e)
        {
            ChangeStatus("正在設定!", Normal, "等待使用者選色中...", info);
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                TimeForce_Color = colorDialog1.Color;
                ChangeStatus("已設定!", Normal, "已將時間記錄顏色更改為剛剛選擇的顏色", info);
                return;
            }
            else
            {
                ChangeStatus("設定沒有任何更改!", Normal, "由於使用者取消選色，沒有任何設定被更改。", info);
                return;
            }
        }
        private void Tracert_test_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TracertTestForm NewForm = new TracertTestForm(textBox1.Text);
            NewForm.Show(); //顯示Form2
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ReNewTimer.Stop();
            ChangeStatus("測試作業已暫停!", Warn, "偵測到目標改變!", info);
            //判斷是不是網址(標頭檢查)
            if (textBox1.Text.StartsWith("https://") == true)
            {
                textBox1.Text = textBox1.Text.Replace("https://", "");//把標頭處理掉
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/")); //把資料處理掉
            }
            else if (textBox1.Text.StartsWith("http://") == true)
            {
                textBox1.Text = textBox1.Text.Replace("http://", "");//把標頭處理掉
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.IndexOf("/")); //把資料處理掉
            }
        }
        [DllImport("wininet.dll")]
        private extern static bool InternetGetConnectedState(out int connDescription, int ReservedValue);

        //check if a connection to the Internet can be established 
        public static bool IsConnectionAvailable()
        {
            int Desc;
            return InternetGetConnectedState(out Desc, 0);
        }

        private void Set_Menu_Cfg_IgnoreException_Click(object sender, EventArgs e)
        {
            if (Set_Menu_Cfg_IgnoreException.Checked == true)
            {
                Set_Menu_Cfg_IgnoreException.Checked = false;
                return;
            }
            if (Set_Menu_Cfg_IgnoreException.Checked == false)
            {
                MessageBox.Show("若開啟該選項將可能導致例外錯誤被重複執行，請謹慎使用。", "警告:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Set_Menu_Cfg_IgnoreException.Checked = true;
                return;
            }
        }

        private void LogsValue_Set_MaxLogCounter_Click(object sender, EventArgs e)
        {
            IntSetValueForm NewForm = new IntSetValueForm("設定最大紀錄比數 (預設值為5000 當前" + MaxLogsCounter + ")",
                                                          "條件:只允許正整數",
                                                          MaxLogsCounter);
            NewForm.Owner = this; //設定控制視窗
            NewForm.ShowDialog(); //顯示設定值視窗
            if (newValue < 5)
            {
                MessageBox.Show("資料筆數不建議小於5!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("同步設定作業已完成!!", info, "已將最大紀錄比數設為" + newValue, info);
            }
            else if (newValue > 10000)
            {
                MessageBox.Show("由於整底程式執行順暢度，因此資料筆數不建議大於10000!", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("同步設定作業已完成!!", info, "已將最大紀錄比數設為" + newValue, info);
            }
            else if (newValue <= 0)
            {
                MessageBox.Show("請指定有效的延遲!\n格式: 只能是數字且為正整數", "參數錯誤", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                ChangeStatus("初始化作業已自動終止!", Error, "已自動修正\"最大紀錄筆數\"的值，因為設定的值將造成錯誤!", SeriousError);
                MaxLogsCounter = 5000;
            }
            else
            {
                MaxLogsCounter = newValue;
                ChangeStatus("同步設定作業已完成!!", info, "已將最大紀錄比數設為" + newValue, info);
                //同步最大資料筆數設定
                MaxLogsCounter_textBox.Text = MaxLogsCounter.ToString();
            }
        }
    }

}