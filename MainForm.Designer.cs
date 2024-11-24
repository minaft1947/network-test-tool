
namespace NewPingTool
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ColumnHeader Log_Time;
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "16:30:56.079",
            "staynight.ddns.net(255.255.255.255)",
            "0ms",
            "32",
            "128",
            "否"}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "21:30:10.054",
            "google.com(2404:6800:4012:4::200e:)",
            "5ms",
            "64",
            "57",
            "否",
            ""}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.TextBox13 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.SetRunTimerBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.RunTimerBox = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.Logs_listView = new System.Windows.Forms.ListView();
            this.Log_ReponseIPaddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Logs_Delay = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Logs_Packsize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Logs_TTL = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Logs_DF = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Logs_Reason = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ReNewTimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.RunTimer = new System.Windows.Forms.Timer(this.components);
            this.SetRunTimer = new System.Windows.Forms.Timer(this.components);
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.StopTimer = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.MenuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Set_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_OutputCfg = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_IntputCfg = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_5000 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_1000 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_500 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_300 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_200 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_100 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_OnlySet = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RegularDelay_StopRegular = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_TTL = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_ForceV4 = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_ForceV6 = new System.Windows.Forms.ToolStripMenuItem();
            this.CustomPackSize_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_CanUnAsync = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RunMethod = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RunMethod_Timer = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_RunMethod_Counter = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_InStart = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_InStart_AutoClear = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_InStart_AutoResetTime = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetYThickness = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetXThickness = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetXPoints = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetYPoints = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_Delay = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_XLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_YLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_AllReset = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_PointSummery = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_IgnoreException = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_GetInternet = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_GetLocateIP = new System.Windows.Forms.ToolStripMenuItem();
            this.PortTestTool_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Tracert_test_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLog_txt = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLog_csv = new System.Windows.Forms.ToolStripMenuItem();
            this.Logs_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Low = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Medium = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_High = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Reset = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Set_TimeFormat = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Set_TimeColor = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Set_MaxLogCounter = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.LogsColor = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_Locate = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_Delay = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_Packsize = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_TTL = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_DontFragment = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor_Reason = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.Status_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.StatusBar_MessageColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_InfoColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_NormalColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_WarnColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_ErrorColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_SeriousErrorColor_Set = new System.Windows.Forms.ToolStripMenuItem();
            this.Status_Messager_Color_Reset = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Status_Messager_Debug_Visible = new System.Windows.Forms.ToolStripMenuItem();
            this.StatusStrip = new System.Windows.Forms.StatusStrip();
            this.Status_Bar_Button = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_RunStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_Debug = new System.Windows.Forms.ToolStripStatusLabel();
            this.label15 = new System.Windows.Forms.Label();
            this.MaxLogsCounter_textBox = new System.Windows.Forms.TextBox();
            Log_Time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.MenuStrip1.SuspendLayout();
            this.StatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // Log_Time
            // 
            Log_Time.Text = "時間";
            Log_Time.Width = 107;
            // 
            // groupBox4
            // 
            this.groupBox4.AutoSize = true;
            this.groupBox4.Controls.Add(this.chart1);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(4, 4);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(880, 511);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "圖表";
            // 
            // chart1
            // 
            this.chart1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.chart1.BackImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.chart1.BorderlineColor = System.Drawing.Color.Black;
            this.chart1.BorderlineWidth = 0;
            chartArea1.AxisX.InterlacedColor = System.Drawing.Color.White;
            chartArea1.AxisX.LineColor = System.Drawing.Color.DimGray;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.DarkGray;
            chartArea1.AxisY.LineColor = System.Drawing.Color.DimGray;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.DarkGray;
            chartArea1.BackImageTransparentColor = System.Drawing.Color.White;
            chartArea1.BorderColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Cursor = System.Windows.Forms.Cursors.Default;
            this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(4, 22);
            this.chart1.Margin = new System.Windows.Forms.Padding(4);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.BackImageTransparentColor = System.Drawing.Color.White;
            series1.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Unscaled;
            series1.BackSecondaryColor = System.Drawing.Color.White;
            series1.BorderColor = System.Drawing.Color.CornflowerBlue;
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(236)))), ((int)(((byte)(247)))));
            series1.Legend = "Legend1";
            series1.LegendText = "延遲";
            series1.LegendToolTip = "本次嘗試ping之延遲";
            series1.Name = "MS_Series";
            series2.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Unscaled;
            series2.BorderWidth = 2;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            series2.Legend = "Legend1";
            series2.LegendText = "平均延遲";
            series2.LegendToolTip = "本次計算得出之平均延遲";
            series2.MarkerSize = 10;
            series2.Name = "MsAvg_Series";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastPoint;
            series3.CustomProperties = "IsXAxisQuantitative=True";
            series3.Legend = "Legend1";
            series3.LegendText = "ping失敗";
            series3.LegendToolTip = "本次嘗試ping失敗";
            series3.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            series3.Name = "PingFail_Series";
            this.chart1.Series.Add(series1);
            this.chart1.Series.Add(series2);
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(872, 485);
            this.chart1.TabIndex = 0;
            this.chart1.TabStop = false;
            this.chart1.Text = "chart1";
            this.chart1.DoubleClick += new System.EventHandler(this.chart1_DoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel4);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(2, 521);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(884, 295);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "設置與輸出控制與回傳值";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel5, 0, 5);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel6, 0, 4);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel7, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel8, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel9, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel10, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(2, 20);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 6;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.00001F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.18367F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.81633F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(880, 273);
            this.tableLayoutPanel4.TabIndex = 44;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 5;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.19173F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.33984F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.96211F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.40298F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.988519F));
            this.tableLayoutPanel5.Controls.Add(this.button1, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.button4, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.button3, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.button2, 3, 0);
            this.tableLayoutPanel5.Controls.Add(this.button5, 4, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(2, 211);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(876, 60);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Font = new System.Drawing.Font("新細明體", 11F);
            this.button1.Location = new System.Drawing.Point(2, 2);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(199, 56);
            this.button1.TabIndex = 1;
            this.button1.Text = "開始 / 繼續";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button4.Font = new System.Drawing.Font("新細明體", 11F);
            this.button4.Location = new System.Drawing.Point(205, 2);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(209, 56);
            this.button4.TabIndex = 10;
            this.button4.Text = "暫停";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.Font = new System.Drawing.Font("新細明體", 11F);
            this.button3.Location = new System.Drawing.Point(418, 2);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(197, 56);
            this.button3.TabIndex = 9;
            this.button3.Text = "停止";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Font = new System.Drawing.Font("新細明體", 11F);
            this.button2.Location = new System.Drawing.Point(619, 2);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(166, 56);
            this.button2.TabIndex = 6;
            this.button2.Text = "清除紀錄";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button5
            // 
            this.button5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button5.Font = new System.Drawing.Font("新細明體", 11F);
            this.button5.Location = new System.Drawing.Point(789, 2);
            this.button5.Margin = new System.Windows.Forms.Padding(2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(85, 56);
            this.button5.TabIndex = 35;
            this.button5.Text = "驗證";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.AutoSize = true;
            this.tableLayoutPanel6.ColumnCount = 6;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel6.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label10, 2, 0);
            this.tableLayoutPanel6.Controls.Add(this.textBox12, 3, 0);
            this.tableLayoutPanel6.Controls.Add(this.textBox11, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.label15, 4, 0);
            this.tableLayoutPanel6.Controls.Add(this.MaxLogsCounter_textBox, 5, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(2, 168);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(876, 39);
            this.tableLayoutPanel6.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("新細明體", 11F);
            this.label9.Location = new System.Drawing.Point(2, 0);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 39);
            this.label9.TabIndex = 30;
            this.label9.Text = "存活值(TTL):";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("新細明體", 11F);
            this.label10.Location = new System.Drawing.Point(216, 0);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(132, 39);
            this.label10.TabIndex = 32;
            this.label10.Text = "經過的路由數:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox12
            // 
            this.textBox12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox12.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox12.Location = new System.Drawing.Point(352, 4);
            this.textBox12.Margin = new System.Windows.Forms.Padding(2);
            this.textBox12.Name = "textBox12";
            this.textBox12.ReadOnly = true;
            this.textBox12.Size = new System.Drawing.Size(104, 31);
            this.textBox12.TabIndex = 33;
            this.textBox12.Text = "N/A";
            // 
            // textBox11
            // 
            this.textBox11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox11.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox11.Location = new System.Drawing.Point(124, 4);
            this.textBox11.Margin = new System.Windows.Forms.Padding(2);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(88, 31);
            this.textBox11.TabIndex = 29;
            this.textBox11.Text = "128";
            this.textBox11.TextChanged += new System.EventHandler(this.textBox11_TextChanged);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.AutoSize = true;
            this.tableLayoutPanel7.ColumnCount = 7;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 73F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 79F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 83F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 299F));
            this.tableLayoutPanel7.Controls.Add(this.textBox14, 6, 0);
            this.tableLayoutPanel7.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.label14, 5, 0);
            this.tableLayoutPanel7.Controls.Add(this.textBox5, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.label8, 2, 0);
            this.tableLayoutPanel7.Controls.Add(this.textBox9, 3, 0);
            this.tableLayoutPanel7.Controls.Add(this.textBox10, 4, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(2, 128);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(876, 36);
            this.tableLayoutPanel7.TabIndex = 2;
            // 
            // textBox14
            // 
            this.textBox14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox14.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox14.Location = new System.Drawing.Point(593, 2);
            this.textBox14.Margin = new System.Windows.Forms.Padding(2);
            this.textBox14.Name = "textBox14";
            this.textBox14.ReadOnly = true;
            this.textBox14.Size = new System.Drawing.Size(295, 31);
            this.textBox14.TabIndex = 43;
            this.textBox14.Text = "N/A";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("新細明體", 11F);
            this.label4.Location = new System.Drawing.Point(2, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 36);
            this.label4.TabIndex = 15;
            this.label4.Text = "最大等待(毫秒):";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Font = new System.Drawing.Font("新細明體", 11F);
            this.label14.Location = new System.Drawing.Point(477, 0);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(112, 36);
            this.label14.TabIndex = 42;
            this.label14.Text = "封包遺失率:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox5
            // 
            this.textBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox5.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox5.Location = new System.Drawing.Point(147, 2);
            this.textBox5.Margin = new System.Windows.Forms.Padding(2);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(69, 31);
            this.textBox5.TabIndex = 16;
            this.textBox5.Text = "1000";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("新細明體", 11F);
            this.label8.Location = new System.Drawing.Point(220, 0);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 36);
            this.label8.TabIndex = 26;
            this.label8.Text = "成敗次數:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox9
            // 
            this.textBox9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox9.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox9.Location = new System.Drawing.Point(315, 2);
            this.textBox9.Margin = new System.Windows.Forms.Padding(2);
            this.textBox9.Name = "textBox9";
            this.textBox9.ReadOnly = true;
            this.textBox9.Size = new System.Drawing.Size(75, 31);
            this.textBox9.TabIndex = 27;
            this.textBox9.Text = "N/A";
            // 
            // textBox10
            // 
            this.textBox10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox10.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox10.Location = new System.Drawing.Point(394, 2);
            this.textBox10.Margin = new System.Windows.Forms.Padding(2);
            this.textBox10.Name = "textBox10";
            this.textBox10.ReadOnly = true;
            this.textBox10.Size = new System.Drawing.Size(79, 31);
            this.textBox10.TabIndex = 28;
            this.textBox10.Text = "N/A";
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.AutoSize = true;
            this.tableLayoutPanel8.ColumnCount = 7;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 316F));
            this.tableLayoutPanel8.Controls.Add(this.TextBox13, 6, 0);
            this.tableLayoutPanel8.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.label13, 5, 0);
            this.tableLayoutPanel8.Controls.Add(this.textBox3, 1, 0);
            this.tableLayoutPanel8.Controls.Add(this.textBox4, 2, 0);
            this.tableLayoutPanel8.Controls.Add(this.label7, 3, 0);
            this.tableLayoutPanel8.Controls.Add(this.textBox8, 4, 0);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(2, 86);
            this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 1;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(876, 38);
            this.tableLayoutPanel8.TabIndex = 3;
            // 
            // TextBox13
            // 
            this.TextBox13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TextBox13.Font = new System.Drawing.Font("新細明體", 12F);
            this.TextBox13.Location = new System.Drawing.Point(618, 3);
            this.TextBox13.Margin = new System.Windows.Forms.Padding(2);
            this.TextBox13.Name = "TextBox13";
            this.TextBox13.ReadOnly = true;
            this.TextBox13.Size = new System.Drawing.Size(312, 31);
            this.TextBox13.TabIndex = 41;
            this.TextBox13.Text = "32";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("新細明體", 11F);
            this.label3.Location = new System.Drawing.Point(2, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 38);
            this.label3.TabIndex = 12;
            this.label3.Text = "執行次數:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("新細明體", 11F);
            this.label13.Location = new System.Drawing.Point(454, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(160, 38);
            this.label13.TabIndex = 40;
            this.label13.Text = "封包大小(位元組):";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox3
            // 
            this.textBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox3.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox3.Location = new System.Drawing.Point(100, 3);
            this.textBox3.Margin = new System.Windows.Forms.Padding(2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(76, 31);
            this.textBox3.TabIndex = 13;
            this.textBox3.Text = "50";
            // 
            // textBox4
            // 
            this.textBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox4.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox4.Location = new System.Drawing.Point(180, 3);
            this.textBox4.Margin = new System.Windows.Forms.Padding(2);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(76, 31);
            this.textBox4.TabIndex = 14;
            this.textBox4.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("新細明體", 11F);
            this.label7.Location = new System.Drawing.Point(260, 0);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 38);
            this.label7.TabIndex = 23;
            this.label7.Text = "最低延遲:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox8
            // 
            this.textBox8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox8.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox8.Location = new System.Drawing.Point(358, 3);
            this.textBox8.Margin = new System.Windows.Forms.Padding(2);
            this.textBox8.Name = "textBox8";
            this.textBox8.ReadOnly = true;
            this.textBox8.Size = new System.Drawing.Size(92, 31);
            this.textBox8.TabIndex = 25;
            this.textBox8.Text = "N/A";
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.AutoSize = true;
            this.tableLayoutPanel9.ColumnCount = 6;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Controls.Add(this.SetRunTimerBox, 5, 0);
            this.tableLayoutPanel9.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.label12, 4, 0);
            this.tableLayoutPanel9.Controls.Add(this.textBox2, 1, 0);
            this.tableLayoutPanel9.Controls.Add(this.label6, 2, 0);
            this.tableLayoutPanel9.Controls.Add(this.textBox7, 3, 0);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(2, 44);
            this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 1;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(876, 38);
            this.tableLayoutPanel9.TabIndex = 4;
            // 
            // SetRunTimerBox
            // 
            this.SetRunTimerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.SetRunTimerBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.SetRunTimerBox.ForeColor = System.Drawing.SystemColors.MenuText;
            this.SetRunTimerBox.Location = new System.Drawing.Point(582, 3);
            this.SetRunTimerBox.Margin = new System.Windows.Forms.Padding(2);
            this.SetRunTimerBox.Name = "SetRunTimerBox";
            this.SetRunTimerBox.ReadOnly = true;
            this.SetRunTimerBox.Size = new System.Drawing.Size(292, 31);
            this.SetRunTimerBox.TabIndex = 39;
            this.SetRunTimerBox.Text = "以計數器執行...";
            this.SetRunTimerBox.TextChanged += new System.EventHandler(this.SetRunTimerBox_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(2, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 38);
            this.label1.TabIndex = 7;
            this.label1.Text = "間隔(豪秒):";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("新細明體", 11F);
            this.label12.Location = new System.Drawing.Point(453, 0);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(125, 38);
            this.label12.TabIndex = 38;
            this.label12.Text = "持續執行(秒):";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            this.textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox2.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox2.Location = new System.Drawing.Point(108, 3);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(151, 31);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = "1000";
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("新細明體", 11F);
            this.label6.Location = new System.Drawing.Point(263, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 38);
            this.label6.TabIndex = 22;
            this.label6.Text = "平均延遲:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox7
            // 
            this.textBox7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox7.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox7.Location = new System.Drawing.Point(358, 3);
            this.textBox7.Margin = new System.Windows.Forms.Padding(2);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(91, 31);
            this.textBox7.TabIndex = 24;
            this.textBox7.Text = "N/A";
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.AutoSize = true;
            this.tableLayoutPanel10.ColumnCount = 6;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.label11, 4, 0);
            this.tableLayoutPanel10.Controls.Add(this.textBox1, 1, 0);
            this.tableLayoutPanel10.Controls.Add(this.textBox6, 3, 0);
            this.tableLayoutPanel10.Controls.Add(this.label5, 2, 0);
            this.tableLayoutPanel10.Controls.Add(this.RunTimerBox, 5, 0);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 1;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(876, 38);
            this.tableLayoutPanel10.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("新細明體", 11F);
            this.label2.Location = new System.Drawing.Point(2, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 38);
            this.label2.TabIndex = 8;
            this.label2.Text = "目標:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Font = new System.Drawing.Font("新細明體", 11F);
            this.label11.Location = new System.Drawing.Point(452, 0);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 38);
            this.label11.TabIndex = 36;
            this.label11.Text = "經過時間:";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox1.Location = new System.Drawing.Point(64, 3);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(194, 31);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "127.0.0.1";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox6
            // 
            this.textBox6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox6.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox6.Location = new System.Drawing.Point(358, 3);
            this.textBox6.Margin = new System.Windows.Forms.Padding(2);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(90, 31);
            this.textBox6.TabIndex = 21;
            this.textBox6.Text = "N/A";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("新細明體", 11F);
            this.label5.Location = new System.Drawing.Point(262, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 38);
            this.label5.TabIndex = 20;
            this.label5.Text = "最高延遲:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RunTimerBox
            // 
            this.RunTimerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.RunTimerBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.RunTimerBox.Location = new System.Drawing.Point(548, 3);
            this.RunTimerBox.Margin = new System.Windows.Forms.Padding(2);
            this.RunTimerBox.Name = "RunTimerBox";
            this.RunTimerBox.ReadOnly = true;
            this.RunTimerBox.Size = new System.Drawing.Size(326, 31);
            this.RunTimerBox.TabIndex = 37;
            this.RunTimerBox.Text = "N/A";
            // 
            // groupBox3
            // 
            this.groupBox3.AutoSize = true;
            this.groupBox3.Controls.Add(this.Logs_listView);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(896, 4);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox3.Size = new System.Drawing.Size(885, 814);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "記錄";
            // 
            // Logs_listView
            // 
            this.Logs_listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            Log_Time,
            this.Log_ReponseIPaddress,
            this.Logs_Delay,
            this.Logs_Packsize,
            this.Logs_TTL,
            this.Logs_DF,
            this.Logs_Reason});
            this.Logs_listView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Logs_listView.Font = new System.Drawing.Font("新細明體", 12F);
            this.Logs_listView.HideSelection = false;
            this.Logs_listView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2});
            this.Logs_listView.Location = new System.Drawing.Point(4, 22);
            this.Logs_listView.Margin = new System.Windows.Forms.Padding(4);
            this.Logs_listView.Name = "Logs_listView";
            this.Logs_listView.Size = new System.Drawing.Size(877, 788);
            this.Logs_listView.TabIndex = 1;
            this.Logs_listView.UseCompatibleStateImageBehavior = false;
            this.Logs_listView.View = System.Windows.Forms.View.Details;
            // 
            // Log_ReponseIPaddress
            // 
            this.Log_ReponseIPaddress.Text = "請求目標(回覆位址)";
            this.Log_ReponseIPaddress.Width = 257;
            // 
            // Logs_Delay
            // 
            this.Logs_Delay.Text = "延遲";
            this.Logs_Delay.Width = 65;
            // 
            // Logs_Packsize
            // 
            this.Logs_Packsize.Text = "位元組";
            this.Logs_Packsize.Width = 68;
            // 
            // Logs_TTL
            // 
            this.Logs_TTL.Text = "TTL";
            this.Logs_TTL.Width = 52;
            // 
            // Logs_DF
            // 
            this.Logs_DF.Text = "禁止分割";
            this.Logs_DF.Width = 98;
            // 
            // Logs_Reason
            // 
            this.Logs_Reason.Text = "失敗原因(如果有)";
            this.Logs_Reason.Width = 146;
            // 
            // ReNewTimer
            // 
            this.ReNewTimer.Interval = 1000;
            this.ReNewTimer.Tick += new System.EventHandler(this.ReNewTimer_Tick);
            // 
            // groupBox2
            // 
            this.groupBox2.AutoSize = true;
            this.groupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox2.Location = new System.Drawing.Point(-11, 20);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(8, 7);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "圖表";
            // 
            // RunTimer
            // 
            this.RunTimer.Interval = 1000;
            this.RunTimer.Tick += new System.EventHandler(this.RunTimer_Tick);
            // 
            // SetRunTimer
            // 
            this.SetRunTimer.Interval = 1000;
            this.SetRunTimer.Tick += new System.EventHandler(this.SetRunTimer_Tick);
            // 
            // colorDialog1
            // 
            this.colorDialog1.AnyColor = true;
            // 
            // StopTimer
            // 
            this.StopTimer.Interval = 1000;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 32);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1785, 822);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.groupBox4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 63.52494F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 36.47505F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(888, 818);
            this.tableLayoutPanel2.TabIndex = 12;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.MenuStrip1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.StatusStrip, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1789, 886);
            this.tableLayoutPanel3.TabIndex = 22;
            // 
            // MenuStrip1
            // 
            this.MenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu,
            this.Tool_Menu,
            this.Logs_Menu,
            this.Status_Menu});
            this.MenuStrip1.Location = new System.Drawing.Point(0, 0);
            this.MenuStrip1.Name = "MenuStrip1";
            this.MenuStrip1.Size = new System.Drawing.Size(1789, 27);
            this.MenuStrip1.TabIndex = 24;
            this.MenuStrip1.Text = "menuStrip1";
            // 
            // Set_Menu
            // 
            this.Set_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg,
            this.Set_Menu_Cfg_RegularDelay,
            this.Set_Menu_Cfg_TTL,
            this.Set_Menu_Cfg_ForceV4,
            this.Set_Menu_Cfg_ForceV6,
            this.CustomPackSize_ToolStripMenuItem,
            this.Set_Menu_Cfg_CanUnAsync,
            this.Set_Menu_Cfg_RunMethod,
            this.Set_Menu_Cfg_InStart,
            this.Set_Menu_Cfg_Chart,
            this.Set_Menu_Cfg_IgnoreException});
            this.Set_Menu.Name = "Set_Menu";
            this.Set_Menu.Size = new System.Drawing.Size(53, 23);
            this.Set_Menu.Text = "設定";
            // 
            // Set_Menu_Cfg
            // 
            this.Set_Menu_Cfg.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_OutputCfg,
            this.Set_Menu_IntputCfg});
            this.Set_Menu_Cfg.Name = "Set_Menu_Cfg";
            this.Set_Menu_Cfg.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg.Text = "設定檔";
            // 
            // Set_Menu_OutputCfg
            // 
            this.Set_Menu_OutputCfg.Name = "Set_Menu_OutputCfg";
            this.Set_Menu_OutputCfg.Size = new System.Drawing.Size(167, 26);
            this.Set_Menu_OutputCfg.Text = "輸出設定檔";
            this.Set_Menu_OutputCfg.Click += new System.EventHandler(this.Set_Menu_OutputCfg_Click);
            // 
            // Set_Menu_IntputCfg
            // 
            this.Set_Menu_IntputCfg.Name = "Set_Menu_IntputCfg";
            this.Set_Menu_IntputCfg.Size = new System.Drawing.Size(167, 26);
            this.Set_Menu_IntputCfg.Text = "使用設定檔";
            this.Set_Menu_IntputCfg.Click += new System.EventHandler(this.Set_Menu_IntputCfg_Click);
            // 
            // Set_Menu_Cfg_RegularDelay
            // 
            this.Set_Menu_Cfg_RegularDelay.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_RegularDelay_5000,
            this.Set_Menu_Cfg_RegularDelay_1000,
            this.Set_Menu_Cfg_RegularDelay_500,
            this.Set_Menu_Cfg_RegularDelay_300,
            this.Set_Menu_Cfg_RegularDelay_200,
            this.Set_Menu_Cfg_RegularDelay_100,
            this.Set_Menu_Cfg_RegularDelay_OnlySet,
            this.Set_Menu_Cfg_RegularDelay_StopRegular});
            this.Set_Menu_Cfg_RegularDelay.Name = "Set_Menu_Cfg_RegularDelay";
            this.Set_Menu_Cfg_RegularDelay.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_RegularDelay.Text = "固定延遲";
            // 
            // Set_Menu_Cfg_RegularDelay_5000
            // 
            this.Set_Menu_Cfg_RegularDelay_5000.Name = "Set_Menu_Cfg_RegularDelay_5000";
            this.Set_Menu_Cfg_RegularDelay_5000.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_5000.Text = "5000 ms";
            this.Set_Menu_Cfg_RegularDelay_5000.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_5000_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_1000
            // 
            this.Set_Menu_Cfg_RegularDelay_1000.Name = "Set_Menu_Cfg_RegularDelay_1000";
            this.Set_Menu_Cfg_RegularDelay_1000.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_1000.Text = "1000 ms";
            this.Set_Menu_Cfg_RegularDelay_1000.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_1000_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_500
            // 
            this.Set_Menu_Cfg_RegularDelay_500.Name = "Set_Menu_Cfg_RegularDelay_500";
            this.Set_Menu_Cfg_RegularDelay_500.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_500.Text = "500 ms";
            this.Set_Menu_Cfg_RegularDelay_500.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_500_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_300
            // 
            this.Set_Menu_Cfg_RegularDelay_300.Name = "Set_Menu_Cfg_RegularDelay_300";
            this.Set_Menu_Cfg_RegularDelay_300.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_300.Text = "300 ms";
            this.Set_Menu_Cfg_RegularDelay_300.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_300_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_200
            // 
            this.Set_Menu_Cfg_RegularDelay_200.Name = "Set_Menu_Cfg_RegularDelay_200";
            this.Set_Menu_Cfg_RegularDelay_200.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_200.Text = "200 ms";
            this.Set_Menu_Cfg_RegularDelay_200.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_200_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_100
            // 
            this.Set_Menu_Cfg_RegularDelay_100.Name = "Set_Menu_Cfg_RegularDelay_100";
            this.Set_Menu_Cfg_RegularDelay_100.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_100.Text = "100 ms";
            this.Set_Menu_Cfg_RegularDelay_100.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_100_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_OnlySet
            // 
            this.Set_Menu_Cfg_RegularDelay_OnlySet.Name = "Set_Menu_Cfg_RegularDelay_OnlySet";
            this.Set_Menu_Cfg_RegularDelay_OnlySet.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_OnlySet.Text = "僅固定";
            this.Set_Menu_Cfg_RegularDelay_OnlySet.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_OnlySet_Click);
            // 
            // Set_Menu_Cfg_RegularDelay_StopRegular
            // 
            this.Set_Menu_Cfg_RegularDelay_StopRegular.Name = "Set_Menu_Cfg_RegularDelay_StopRegular";
            this.Set_Menu_Cfg_RegularDelay_StopRegular.Size = new System.Drawing.Size(153, 26);
            this.Set_Menu_Cfg_RegularDelay_StopRegular.Text = "解除固定";
            this.Set_Menu_Cfg_RegularDelay_StopRegular.Click += new System.EventHandler(this.Set_Menu_Cfg_RegularDelay_StopRegular_Click);
            // 
            // Set_Menu_Cfg_TTL
            // 
            this.Set_Menu_Cfg_TTL.Name = "Set_Menu_Cfg_TTL";
            this.Set_Menu_Cfg_TTL.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_TTL.Text = "固定TTL";
            this.Set_Menu_Cfg_TTL.Click += new System.EventHandler(this.Set_Menu_Cfg_TTL_Click);
            // 
            // Set_Menu_Cfg_ForceV4
            // 
            this.Set_Menu_Cfg_ForceV4.Name = "Set_Menu_Cfg_ForceV4";
            this.Set_Menu_Cfg_ForceV4.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_ForceV4.Text = "強制以IPV4輸出";
            this.Set_Menu_Cfg_ForceV4.Click += new System.EventHandler(this.Set_Menu_Cfg_ForceV4_Click);
            // 
            // Set_Menu_Cfg_ForceV6
            // 
            this.Set_Menu_Cfg_ForceV6.Name = "Set_Menu_Cfg_ForceV6";
            this.Set_Menu_Cfg_ForceV6.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_ForceV6.Text = "強制以IPV6輸出";
            this.Set_Menu_Cfg_ForceV6.Click += new System.EventHandler(this.Set_Menu_Cfg_ForceV6_Click);
            // 
            // CustomPackSize_ToolStripMenuItem
            // 
            this.CustomPackSize_ToolStripMenuItem.Name = "CustomPackSize_ToolStripMenuItem";
            this.CustomPackSize_ToolStripMenuItem.Size = new System.Drawing.Size(242, 26);
            this.CustomPackSize_ToolStripMenuItem.Text = "自訂封包大小";
            this.CustomPackSize_ToolStripMenuItem.Click += new System.EventHandler(this.CustomPackSize_ToolStripMenuItem_Click);
            // 
            // Set_Menu_Cfg_CanUnAsync
            // 
            this.Set_Menu_Cfg_CanUnAsync.Name = "Set_Menu_Cfg_CanUnAsync";
            this.Set_Menu_Cfg_CanUnAsync.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_CanUnAsync.Text = "禁止封包分割傳送";
            this.Set_Menu_Cfg_CanUnAsync.Click += new System.EventHandler(this.Set_Menu_Cfg_CanUnAsync_Click);
            // 
            // Set_Menu_Cfg_RunMethod
            // 
            this.Set_Menu_Cfg_RunMethod.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_RunMethod_Timer,
            this.Set_Menu_Cfg_RunMethod_Counter});
            this.Set_Menu_Cfg_RunMethod.Name = "Set_Menu_Cfg_RunMethod";
            this.Set_Menu_Cfg_RunMethod.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_RunMethod.Text = "執行方式";
            // 
            // Set_Menu_Cfg_RunMethod_Timer
            // 
            this.Set_Menu_Cfg_RunMethod_Timer.Name = "Set_Menu_Cfg_RunMethod_Timer";
            this.Set_Menu_Cfg_RunMethod_Timer.Size = new System.Drawing.Size(122, 26);
            this.Set_Menu_Cfg_RunMethod_Timer.Text = "時間";
            this.Set_Menu_Cfg_RunMethod_Timer.Click += new System.EventHandler(this.Set_Menu_Cfg_RunMethod_Timer_Click);
            // 
            // Set_Menu_Cfg_RunMethod_Counter
            // 
            this.Set_Menu_Cfg_RunMethod_Counter.Checked = true;
            this.Set_Menu_Cfg_RunMethod_Counter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Set_Menu_Cfg_RunMethod_Counter.Name = "Set_Menu_Cfg_RunMethod_Counter";
            this.Set_Menu_Cfg_RunMethod_Counter.Size = new System.Drawing.Size(122, 26);
            this.Set_Menu_Cfg_RunMethod_Counter.Text = "次數";
            this.Set_Menu_Cfg_RunMethod_Counter.Click += new System.EventHandler(this.Set_Menu_Cfg_RunMethod_Counter_Click);
            // 
            // Set_Menu_Cfg_InStart
            // 
            this.Set_Menu_Cfg_InStart.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_InStart_AutoClear,
            this.Set_Menu_Cfg_InStart_AutoResetTime,
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs});
            this.Set_Menu_Cfg_InStart.Name = "Set_Menu_Cfg_InStart";
            this.Set_Menu_Cfg_InStart.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_InStart.Text = "每次執行時的附加動作";
            // 
            // Set_Menu_Cfg_InStart_AutoClear
            // 
            this.Set_Menu_Cfg_InStart_AutoClear.Name = "Set_Menu_Cfg_InStart_AutoClear";
            this.Set_Menu_Cfg_InStart_AutoClear.Size = new System.Drawing.Size(227, 26);
            this.Set_Menu_Cfg_InStart_AutoClear.Text = "自動清除所有資料";
            this.Set_Menu_Cfg_InStart_AutoClear.Click += new System.EventHandler(this.Set_Menu_Cfg_AutoClear_Click);
            // 
            // Set_Menu_Cfg_InStart_AutoResetTime
            // 
            this.Set_Menu_Cfg_InStart_AutoResetTime.Name = "Set_Menu_Cfg_InStart_AutoResetTime";
            this.Set_Menu_Cfg_InStart_AutoResetTime.Size = new System.Drawing.Size(227, 26);
            this.Set_Menu_Cfg_InStart_AutoResetTime.Text = "自動重製經過時間";
            this.Set_Menu_Cfg_InStart_AutoResetTime.Click += new System.EventHandler(this.Set_Menu_Cfg_InStart_AutoResetTime_Click);
            // 
            // Set_Menu_Cfg_InStart_AutoResetDelayMs
            // 
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs.Name = "Set_Menu_Cfg_InStart_AutoResetDelayMs";
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs.Size = new System.Drawing.Size(227, 26);
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs.Text = "重製最高與最低延遲";
            this.Set_Menu_Cfg_InStart_AutoResetDelayMs.Click += new System.EventHandler(this.Set_Menu_Cfg_InStart_AutoResetDelayMs_Click);
            // 
            // Set_Menu_Cfg_Chart
            // 
            this.Set_Menu_Cfg_Chart.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_Chart_SetYThickness,
            this.Set_Menu_Cfg_Chart_SetXThickness,
            this.Set_Menu_Cfg_Chart_SetXPoints,
            this.Set_Menu_Cfg_Chart_SetYPoints,
            this.Set_Menu_Cfg_Chart_LineSetting,
            this.Set_Menu_Cfg_Chart_AllReset,
            this.Set_Menu_Cfg_Chart_PointSummery});
            this.Set_Menu_Cfg_Chart.Name = "Set_Menu_Cfg_Chart";
            this.Set_Menu_Cfg_Chart.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_Chart.Text = "圖表";
            // 
            // Set_Menu_Cfg_Chart_SetYThickness
            // 
            this.Set_Menu_Cfg_Chart_SetYThickness.Name = "Set_Menu_Cfg_Chart_SetYThickness";
            this.Set_Menu_Cfg_Chart_SetYThickness.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetYThickness.Text = "圖表底部延遲(X軸)線體粗細";
            this.Set_Menu_Cfg_Chart_SetYThickness.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_SetXThickness_Click);
            // 
            // Set_Menu_Cfg_Chart_SetXThickness
            // 
            this.Set_Menu_Cfg_Chart_SetXThickness.Name = "Set_Menu_Cfg_Chart_SetXThickness";
            this.Set_Menu_Cfg_Chart_SetXThickness.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetXThickness.Text = "圖表左邊延遲(Y軸)線體粗細";
            this.Set_Menu_Cfg_Chart_SetXThickness.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_SetYThickness_Click);
            // 
            // Set_Menu_Cfg_Chart_SetXPoints
            // 
            this.Set_Menu_Cfg_Chart_SetXPoints.Name = "Set_Menu_Cfg_Chart_SetXPoints";
            this.Set_Menu_Cfg_Chart_SetXPoints.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetXPoints.Text = "圖表顯示次數資料數(X軸)";
            this.Set_Menu_Cfg_Chart_SetXPoints.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_SetXPoints_Click);
            // 
            // Set_Menu_Cfg_Chart_SetYPoints
            // 
            this.Set_Menu_Cfg_Chart_SetYPoints.Name = "Set_Menu_Cfg_Chart_SetYPoints";
            this.Set_Menu_Cfg_Chart_SetYPoints.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetYPoints.Text = "圖表顯示延遲區間(Y軸)";
            this.Set_Menu_Cfg_Chart_SetYPoints.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_SetYPoints_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting
            // 
            this.Set_Menu_Cfg_Chart_LineSetting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_Chart_LineSetting_Delay,
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay,
            this.Set_Menu_Cfg_Chart_LineSetting_XLine,
            this.Set_Menu_Cfg_Chart_LineSetting_YLine,
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine,
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine});
            this.Set_Menu_Cfg_Chart_LineSetting.Name = "Set_Menu_Cfg_Chart_LineSetting";
            this.Set_Menu_Cfg_Chart_LineSetting.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_LineSetting.Text = "線條顏色";
            // 
            // Set_Menu_Cfg_Chart_LineSetting_Delay
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_Delay.Name = "Set_Menu_Cfg_Chart_LineSetting_Delay";
            this.Set_Menu_Cfg_Chart_LineSetting_Delay.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_Delay.Text = "延遲線顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_Delay.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_Delay_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_AvgDelay
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay.Name = "Set_Menu_Cfg_Chart_LineSetting_AvgDelay";
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay.Text = "平均延遲線顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_XLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_XLine.Name = "Set_Menu_Cfg_Chart_LineSetting_XLine";
            this.Set_Menu_Cfg_Chart_LineSetting_XLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_XLine.Text = "網格豎軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_XLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_YLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_YLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Name = "Set_Menu_Cfg_Chart_LineSetting_YLine";
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Text = "網格橫軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_XLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_DataXLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Name = "Set_Menu_Cfg_Chart_LineSetting_DataXLine";
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Text = "資料豎軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_DataYLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_DataYLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Name = "Set_Menu_Cfg_Chart_LineSetting_DataYLine";
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Text = "資料橫軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_DataXLine_Click);
            // 
            // Set_Menu_Cfg_Chart_AllReset
            // 
            this.Set_Menu_Cfg_Chart_AllReset.Name = "Set_Menu_Cfg_Chart_AllReset";
            this.Set_Menu_Cfg_Chart_AllReset.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_AllReset.Text = "恢復預設值";
            this.Set_Menu_Cfg_Chart_AllReset.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_AllReset_Click);
            // 
            // Set_Menu_Cfg_Chart_PointSummery
            // 
            this.Set_Menu_Cfg_Chart_PointSummery.Name = "Set_Menu_Cfg_Chart_PointSummery";
            this.Set_Menu_Cfg_Chart_PointSummery.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_PointSummery.Text = "圖表標點資訊";
            this.Set_Menu_Cfg_Chart_PointSummery.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_PointSummery_Click);
            // 
            // Set_Menu_Cfg_IgnoreException
            // 
            this.Set_Menu_Cfg_IgnoreException.Name = "Set_Menu_Cfg_IgnoreException";
            this.Set_Menu_Cfg_IgnoreException.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_IgnoreException.Text = "執行時忽略例外錯誤";
            this.Set_Menu_Cfg_IgnoreException.Click += new System.EventHandler(this.Set_Menu_Cfg_IgnoreException_Click);
            // 
            // Tool_Menu
            // 
            this.Tool_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tool_Menu_GetInternet,
            this.Tool_Menu_GetLocateIP,
            this.PortTestTool_ToolStripMenuItem,
            this.Tracert_test_ToolStripMenuItem,
            this.Tool_Menu_OutputLogs});
            this.Tool_Menu.Name = "Tool_Menu";
            this.Tool_Menu.Size = new System.Drawing.Size(53, 23);
            this.Tool_Menu.Text = "工具";
            // 
            // Tool_Menu_GetInternet
            // 
            this.Tool_Menu_GetInternet.Name = "Tool_Menu_GetInternet";
            this.Tool_Menu_GetInternet.Size = new System.Drawing.Size(238, 26);
            this.Tool_Menu_GetInternet.Text = "網路卡資訊(cmd實作)";
            this.Tool_Menu_GetInternet.Click += new System.EventHandler(this.Tool_Menu_GetInternet_Click);
            // 
            // Tool_Menu_GetLocateIP
            // 
            this.Tool_Menu_GetLocateIP.Name = "Tool_Menu_GetLocateIP";
            this.Tool_Menu_GetLocateIP.Size = new System.Drawing.Size(238, 26);
            this.Tool_Menu_GetLocateIP.Text = "取得本機位置";
            this.Tool_Menu_GetLocateIP.Click += new System.EventHandler(this.Tool_Menu_GetLocateIP_Click);
            // 
            // PortTestTool_ToolStripMenuItem
            // 
            this.PortTestTool_ToolStripMenuItem.Name = "PortTestTool_ToolStripMenuItem";
            this.PortTestTool_ToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.PortTestTool_ToolStripMenuItem.Text = "端口測試工具";
            this.PortTestTool_ToolStripMenuItem.Click += new System.EventHandler(this.PortTestTool_ToolStripMenuItem_Click);
            // 
            // Tracert_test_ToolStripMenuItem
            // 
            this.Tracert_test_ToolStripMenuItem.Name = "Tracert_test_ToolStripMenuItem";
            this.Tracert_test_ToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.Tracert_test_ToolStripMenuItem.Text = "節點測試工具";
            this.Tracert_test_ToolStripMenuItem.Click += new System.EventHandler(this.Tracert_test_ToolStripMenuItem_Click);
            // 
            // Tool_Menu_OutputLogs
            // 
            this.Tool_Menu_OutputLogs.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tool_Menu_OutputLog_txt,
            this.Tool_Menu_OutputLog_csv});
            this.Tool_Menu_OutputLogs.Name = "Tool_Menu_OutputLogs";
            this.Tool_Menu_OutputLogs.Size = new System.Drawing.Size(238, 26);
            this.Tool_Menu_OutputLogs.Text = "匯出記錄檔";
            // 
            // Tool_Menu_OutputLog_txt
            // 
            this.Tool_Menu_OutputLog_txt.Name = "Tool_Menu_OutputLog_txt";
            this.Tool_Menu_OutputLog_txt.Size = new System.Drawing.Size(166, 26);
            this.Tool_Menu_OutputLog_txt.Text = "匯出成 .txt";
            this.Tool_Menu_OutputLog_txt.Click += new System.EventHandler(this.Tool_Menu_OutputLog_txt_Click);
            // 
            // Tool_Menu_OutputLog_csv
            // 
            this.Tool_Menu_OutputLog_csv.Name = "Tool_Menu_OutputLog_csv";
            this.Tool_Menu_OutputLog_csv.Size = new System.Drawing.Size(166, 26);
            this.Tool_Menu_OutputLog_csv.Text = "匯出成 .csv";
            this.Tool_Menu_OutputLog_csv.Click += new System.EventHandler(this.Tool_Menu_OutputLog_csv_Click);
            // 
            // Logs_Menu
            // 
            this.Logs_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LogsValue_Low,
            this.LogsValue_Medium,
            this.LogsValue_High,
            this.LogsValue_Reset,
            this.LogsValue_Set_TimeFormat,
            this.LogsValue_Set_TimeColor,
            this.LogsValue_Set_MaxLogCounter,
            this.toolStripSeparator2,
            this.LogsColor,
            this.LogsColor_Locate,
            this.LogsColor_Delay,
            this.LogsColor_Packsize,
            this.LogsColor_TTL,
            this.LogsColor_DontFragment,
            this.LogsColor_Reason,
            this.toolStripSeparator3});
            this.Logs_Menu.Name = "Logs_Menu";
            this.Logs_Menu.Size = new System.Drawing.Size(53, 23);
            this.Logs_Menu.Text = "紀錄";
            // 
            // LogsValue_Low
            // 
            this.LogsValue_Low.Name = "LogsValue_Low";
            this.LogsValue_Low.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Low.Text = "設定低延遲區段";
            this.LogsValue_Low.Click += new System.EventHandler(this.LogsValue_Low_Click);
            // 
            // LogsValue_Medium
            // 
            this.LogsValue_Medium.Name = "LogsValue_Medium";
            this.LogsValue_Medium.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Medium.Text = "設定中等延遲區段";
            this.LogsValue_Medium.Click += new System.EventHandler(this.LogsValue_Medium_Click);
            // 
            // LogsValue_High
            // 
            this.LogsValue_High.Name = "LogsValue_High";
            this.LogsValue_High.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_High.Text = "設定高延遲區段";
            this.LogsValue_High.Click += new System.EventHandler(this.LogsValue_High_Click);
            // 
            // LogsValue_Reset
            // 
            this.LogsValue_Reset.Name = "LogsValue_Reset";
            this.LogsValue_Reset.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Reset.Text = "恢復預設值";
            this.LogsValue_Reset.Click += new System.EventHandler(this.LogsValue_Reset_Click);
            // 
            // LogsValue_Set_TimeFormat
            // 
            this.LogsValue_Set_TimeFormat.Name = "LogsValue_Set_TimeFormat";
            this.LogsValue_Set_TimeFormat.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Set_TimeFormat.Text = "修改時間格式";
            this.LogsValue_Set_TimeFormat.Click += new System.EventHandler(this.LogsValue_Set_TimeFormat_Click);
            // 
            // LogsValue_Set_TimeColor
            // 
            this.LogsValue_Set_TimeColor.Name = "LogsValue_Set_TimeColor";
            this.LogsValue_Set_TimeColor.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Set_TimeColor.Text = "修改時間顏色";
            this.LogsValue_Set_TimeColor.Click += new System.EventHandler(this.LogsValue_Set_TimeColor_Click);
            // 
            // LogsValue_Set_MaxLogCounter
            // 
            this.LogsValue_Set_MaxLogCounter.Name = "LogsValue_Set_MaxLogCounter";
            this.LogsValue_Set_MaxLogCounter.Size = new System.Drawing.Size(224, 26);
            this.LogsValue_Set_MaxLogCounter.Text = "最大紀錄資料數";
            this.LogsValue_Set_MaxLogCounter.Click += new System.EventHandler(this.LogsValue_Set_MaxLogCounter_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(221, 6);
            // 
            // LogsColor
            // 
            this.LogsColor.Enabled = false;
            this.LogsColor.Name = "LogsColor";
            this.LogsColor.Size = new System.Drawing.Size(224, 26);
            this.LogsColor.Text = "上色選項:";
            this.LogsColor.Click += new System.EventHandler(this.LogsColor_Click);
            // 
            // LogsColor_Locate
            // 
            this.LogsColor_Locate.Name = "LogsColor_Locate";
            this.LogsColor_Locate.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_Locate.Text = "請求目標";
            this.LogsColor_Locate.Click += new System.EventHandler(this.LogsColor_Locate_Click);
            // 
            // LogsColor_Delay
            // 
            this.LogsColor_Delay.Checked = true;
            this.LogsColor_Delay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LogsColor_Delay.Name = "LogsColor_Delay";
            this.LogsColor_Delay.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_Delay.Text = "延遲";
            this.LogsColor_Delay.Click += new System.EventHandler(this.LogsColor_Delay_Click);
            // 
            // LogsColor_Packsize
            // 
            this.LogsColor_Packsize.Checked = true;
            this.LogsColor_Packsize.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LogsColor_Packsize.Name = "LogsColor_Packsize";
            this.LogsColor_Packsize.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_Packsize.Text = "位元組";
            this.LogsColor_Packsize.Click += new System.EventHandler(this.LogsColor_Packsize_Click);
            // 
            // LogsColor_TTL
            // 
            this.LogsColor_TTL.Name = "LogsColor_TTL";
            this.LogsColor_TTL.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_TTL.Text = "TTL";
            this.LogsColor_TTL.Click += new System.EventHandler(this.LogsColor_TTL_Click);
            // 
            // LogsColor_DontFragment
            // 
            this.LogsColor_DontFragment.Name = "LogsColor_DontFragment";
            this.LogsColor_DontFragment.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_DontFragment.Text = "禁止分割";
            this.LogsColor_DontFragment.Click += new System.EventHandler(this.LogsColor_DontFragment_Click);
            // 
            // LogsColor_Reason
            // 
            this.LogsColor_Reason.Name = "LogsColor_Reason";
            this.LogsColor_Reason.Size = new System.Drawing.Size(224, 26);
            this.LogsColor_Reason.Text = "失敗原因";
            this.LogsColor_Reason.Click += new System.EventHandler(this.LogsColor_Reason_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(221, 6);
            // 
            // Status_Menu
            // 
            this.Status_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.StatusBar_MessageColor_Set,
            this.Status_Messager_InfoColor_Set,
            this.Status_Messager_NormalColor_Set,
            this.Status_Messager_WarnColor_Set,
            this.Status_Messager_ErrorColor_Set,
            this.Status_Messager_SeriousErrorColor_Set,
            this.Status_Messager_Color_Reset,
            this.toolStripSeparator1,
            this.Status_Messager_Debug_Visible});
            this.Status_Menu.Name = "Status_Menu";
            this.Status_Menu.Size = new System.Drawing.Size(68, 23);
            this.Status_Menu.Text = "狀態欄";
            // 
            // StatusBar_MessageColor_Set
            // 
            this.StatusBar_MessageColor_Set.Checked = true;
            this.StatusBar_MessageColor_Set.CheckState = System.Windows.Forms.CheckState.Checked;
            this.StatusBar_MessageColor_Set.Name = "StatusBar_MessageColor_Set";
            this.StatusBar_MessageColor_Set.Size = new System.Drawing.Size(242, 26);
            this.StatusBar_MessageColor_Set.Text = "狀態欄資訊文字上色";
            this.StatusBar_MessageColor_Set.Click += new System.EventHandler(this.StatusBar_MessageColor_Set_Click);
            // 
            // Status_Messager_InfoColor_Set
            // 
            this.Status_Messager_InfoColor_Set.Name = "Status_Messager_InfoColor_Set";
            this.Status_Messager_InfoColor_Set.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_InfoColor_Set.Text = "設定提示資訊顏色";
            this.Status_Messager_InfoColor_Set.Click += new System.EventHandler(this.Status_Messager_InfoColor_Set_Click);
            // 
            // Status_Messager_NormalColor_Set
            // 
            this.Status_Messager_NormalColor_Set.Name = "Status_Messager_NormalColor_Set";
            this.Status_Messager_NormalColor_Set.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_NormalColor_Set.Text = "設定普通資訊顏色";
            this.Status_Messager_NormalColor_Set.Click += new System.EventHandler(this.Status_Messager_NormalColor_Set_Click);
            // 
            // Status_Messager_WarnColor_Set
            // 
            this.Status_Messager_WarnColor_Set.Name = "Status_Messager_WarnColor_Set";
            this.Status_Messager_WarnColor_Set.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_WarnColor_Set.Text = "設定警告資訊顏色";
            this.Status_Messager_WarnColor_Set.Click += new System.EventHandler(this.Status_Messager_WarnColor_Set_Click);
            // 
            // Status_Messager_ErrorColor_Set
            // 
            this.Status_Messager_ErrorColor_Set.Name = "Status_Messager_ErrorColor_Set";
            this.Status_Messager_ErrorColor_Set.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_ErrorColor_Set.Text = "設定錯誤資訊顏色";
            this.Status_Messager_ErrorColor_Set.Click += new System.EventHandler(this.Status_Messager_ErrorColor_Set_Click);
            // 
            // Status_Messager_SeriousErrorColor_Set
            // 
            this.Status_Messager_SeriousErrorColor_Set.Name = "Status_Messager_SeriousErrorColor_Set";
            this.Status_Messager_SeriousErrorColor_Set.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_SeriousErrorColor_Set.Text = "設定嚴重錯誤資訊顏色";
            this.Status_Messager_SeriousErrorColor_Set.Click += new System.EventHandler(this.Status_Messager_SeriousErrorColor_Set_Click);
            // 
            // Status_Messager_Color_Reset
            // 
            this.Status_Messager_Color_Reset.Name = "Status_Messager_Color_Reset";
            this.Status_Messager_Color_Reset.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_Color_Reset.Text = "恢復預設值";
            this.Status_Messager_Color_Reset.Click += new System.EventHandler(this.Status_Messager_Color_Reset_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(239, 6);
            // 
            // Status_Messager_Debug_Visible
            // 
            this.Status_Messager_Debug_Visible.Name = "Status_Messager_Debug_Visible";
            this.Status_Messager_Debug_Visible.Size = new System.Drawing.Size(242, 26);
            this.Status_Messager_Debug_Visible.Text = "顯示偵錯欄位";
            this.Status_Messager_Debug_Visible.Click += new System.EventHandler(this.Status_Messager_Debug_Visible_Click);
            // 
            // StatusStrip
            // 
            this.StatusStrip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StatusStrip.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.StatusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.StatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Status_Bar_Button,
            this.Status_bar_separate,
            this.Status_Bar_RunStatus,
            this.Status_bar_separate3,
            this.Status_Bar_Debug});
            this.StatusStrip.Location = new System.Drawing.Point(0, 856);
            this.StatusStrip.Name = "StatusStrip";
            this.StatusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 18, 0);
            this.StatusStrip.Size = new System.Drawing.Size(1789, 30);
            this.StatusStrip.TabIndex = 23;
            this.StatusStrip.Text = "statusStrip1";
            // 
            // Status_Bar_Button
            // 
            this.Status_Bar_Button.Name = "Status_Bar_Button";
            this.Status_Bar_Button.Size = new System.Drawing.Size(180, 24);
            this.Status_Bar_Button.Text = "Status_Bar_Button";
            // 
            // Status_bar_separate
            // 
            this.Status_bar_separate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Status_bar_separate.Name = "Status_bar_separate";
            this.Status_bar_separate.Size = new System.Drawing.Size(17, 24);
            this.Status_bar_separate.Text = "|";
            // 
            // Status_Bar_RunStatus
            // 
            this.Status_Bar_RunStatus.Name = "Status_Bar_RunStatus";
            this.Status_Bar_RunStatus.Size = new System.Drawing.Size(211, 24);
            this.Status_Bar_RunStatus.Text = "Status_Bar_RunStatus";
            // 
            // Status_bar_separate3
            // 
            this.Status_bar_separate3.Name = "Status_bar_separate3";
            this.Status_bar_separate3.Size = new System.Drawing.Size(17, 24);
            this.Status_bar_separate3.Text = "|";
            // 
            // Status_Bar_Debug
            // 
            this.Status_Bar_Debug.Name = "Status_Bar_Debug";
            this.Status_Bar_Debug.Size = new System.Drawing.Size(76, 24);
            this.Status_Bar_Debug.Text = "Debug";
            this.Status_Bar_Debug.Visible = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Font = new System.Drawing.Font("新細明體", 11F);
            this.label15.Location = new System.Drawing.Point(461, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(130, 39);
            this.label15.TabIndex = 34;
            this.label15.Text = "最大紀錄筆數:";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MaxLogsCounter_textBox
            // 
            this.MaxLogsCounter_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MaxLogsCounter_textBox.Font = new System.Drawing.Font("新細明體", 11F);
            this.MaxLogsCounter_textBox.Location = new System.Drawing.Point(597, 3);
            this.MaxLogsCounter_textBox.Name = "MaxLogsCounter_textBox";
            this.MaxLogsCounter_textBox.ReadOnly = true;
            this.MaxLogsCounter_textBox.Size = new System.Drawing.Size(276, 29);
            this.MaxLogsCounter_textBox.TabIndex = 35;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1789, 886);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.groupBox2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MenuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "網路延遲測試工具";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.MenuStrip1.ResumeLayout(false);
            this.MenuStrip1.PerformLayout();
            this.StatusStrip.ResumeLayout(false);
            this.StatusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer ReNewTimer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Timer RunTimer;
        private System.Windows.Forms.Timer SetRunTimer;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TextBox13;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox SetRunTimerBox;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox RunTimerBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox textBox12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox11;
        private System.Windows.Forms.TextBox textBox10;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ListView Logs_listView;
        private System.Windows.Forms.ColumnHeader Log_ReponseIPaddress;
        private System.Windows.Forms.ColumnHeader Logs_Delay;
        private System.Windows.Forms.ColumnHeader Logs_Packsize;
        private System.Windows.Forms.ColumnHeader Logs_TTL;
        private System.Windows.Forms.ColumnHeader Logs_DF;
        private System.Windows.Forms.ColumnHeader Logs_Reason;
        private System.Windows.Forms.Timer StopTimer;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox14;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.MenuStrip MenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_OutputCfg;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_IntputCfg;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_5000;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_1000;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_500;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_300;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_200;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_100;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_OnlySet;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RegularDelay_StopRegular;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_TTL;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_ForceV4;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_ForceV6;
        private System.Windows.Forms.ToolStripMenuItem CustomPackSize_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_CanUnAsync;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod_Timer;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod_Counter;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoClear;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoResetTime;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoResetDelayMs;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetXThickness;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetYThickness;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetXPoints;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetYPoints;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_Delay;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_AvgDelay;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_XLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_YLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_DataXLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_DataYLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_AllReset;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_PointSummery;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_GetInternet;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_GetLocateIP;
        private System.Windows.Forms.ToolStripMenuItem PortTestTool_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLogs;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLog_txt;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLog_csv;
        private System.Windows.Forms.ToolStripMenuItem Logs_Menu;
        private System.Windows.Forms.ToolStripMenuItem LogsColor;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Low;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Medium;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_High;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Reset;
        private System.Windows.Forms.ToolStripMenuItem Status_Menu;
        private System.Windows.Forms.ToolStripMenuItem StatusBar_MessageColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_InfoColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_NormalColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_WarnColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_ErrorColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_SeriousErrorColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_Color_Reset;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_Debug_Visible;
        private System.Windows.Forms.StatusStrip StatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_Button;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_RunStatus;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate3;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_Debug;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_Delay;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_Packsize;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_TTL;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_DontFragment;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_Reason;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem LogsColor_Locate;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Set_TimeFormat;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Set_TimeColor;
        private System.Windows.Forms.ToolStripMenuItem Tracert_test_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_IgnoreException;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Set_MaxLogCounter;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox MaxLogsCounter_textBox;
    }
}

