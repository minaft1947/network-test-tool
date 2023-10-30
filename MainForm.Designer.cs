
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "staynight.ddns.net(255.255.255.255)",
            "50",
            "32",
            "127",
            "否",
            ""}, -1);
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem(new string[] {
            "google.com(2404:6800:4012:4::200e:)",
            "1000",
            "35565",
            "256",
            "否",
            ""}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.TextBox13 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.SetRunTimerBox = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.RunTimerBox = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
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
            this.Set_Menu_Cfg_Chart_SetXThickness = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.SetYThicknessBox = new System.Windows.Forms.ToolStripTextBox();
            this.Set_Menu_Cfg_Chart_SetYThickness = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.SetXThicknessBox = new System.Windows.Forms.ToolStripTextBox();
            this.Set_Menu_Cfg_Chart_SetXPoints = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip = new System.Windows.Forms.ToolStripMenuItem();
            this.Cfg_SetYPointsBox = new System.Windows.Forms.ToolStripTextBox();
            this.Set_Menu_Cfg_Chart_SetYPoints = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip = new System.Windows.Forms.ToolStripMenuItem();
            this.Cfg_SetXPointsBox = new System.Windows.Forms.ToolStripTextBox();
            this.Set_Menu_Cfg_Chart_LineSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_Delay = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_AvgDelay = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_XLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_YLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_AllReset = new System.Windows.Forms.ToolStripMenuItem();
            this.Set_Menu_Cfg_Chart_PointSummery = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_GetInternet = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_GetLocateIP = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLog_txt = new System.Windows.Forms.ToolStripMenuItem();
            this.Tool_Menu_OutputLog_csv = new System.Windows.Forms.ToolStripMenuItem();
            this.PortTestTool_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Logs_Menu = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsColor = new System.Windows.Forms.ToolStripMenuItem();
            this.LogsValue_Low = new System.Windows.Forms.ToolStripMenuItem();
            this.設定低延遲最高值下方輸入ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Value_LowArea_High = new System.Windows.Forms.ToolStripTextBox();
            this.LogsValue_Medium = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.Value_MediumArea_High = new System.Windows.Forms.ToolStripTextBox();
            this.LogsValue_High = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
            this.Value_HighArea_High = new System.Windows.Forms.ToolStripTextBox();
            this.LogsValue_Reset = new System.Windows.Forms.ToolStripMenuItem();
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
            this.RunTimer = new System.Windows.Forms.Timer(this.components);
            this.SetRunTimer = new System.Windows.Forms.Timer(this.components);
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.Status_Bar_RunStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_Button = new System.Windows.Forms.ToolStripStatusLabel();
            this.StatusStrip = new System.Windows.Forms.StatusStrip();
            this.Status_bar_separate = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_Debug = new System.Windows.Forms.ToolStripStatusLabel();
            this.StopTimer = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.MenuStrip1.SuspendLayout();
            this.StatusStrip.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.AutoSize = true;
            this.groupBox4.Controls.Add(this.chart1);
            this.groupBox4.Location = new System.Drawing.Point(4, 4);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(868, 558);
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
            this.chart1.Size = new System.Drawing.Size(860, 532);
            this.chart1.TabIndex = 0;
            this.chart1.TabStop = false;
            this.chart1.Text = "chart1";
            this.chart1.DoubleClick += new System.EventHandler(this.chart1_DoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox14);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.TextBox13);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.SetRunTimerBox);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.RunTimerBox);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.button5);
            this.groupBox1.Controls.Add(this.textBox12);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBox11);
            this.groupBox1.Controls.Add(this.textBox10);
            this.groupBox1.Controls.Add(this.textBox9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.textBox8);
            this.groupBox1.Controls.Add(this.textBox7);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBox6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBox5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBox4);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Location = new System.Drawing.Point(8, 564);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(866, 284);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "設置與輸出控制與回傳值";
            // 
            // textBox14
            // 
            this.textBox14.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox14.Location = new System.Drawing.Point(599, 134);
            this.textBox14.Margin = new System.Windows.Forms.Padding(2);
            this.textBox14.Name = "textBox14";
            this.textBox14.ReadOnly = true;
            this.textBox14.Size = new System.Drawing.Size(162, 31);
            this.textBox14.TabIndex = 43;
            this.textBox14.Text = "N/A";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("新細明體", 11F);
            this.label14.Location = new System.Drawing.Point(485, 139);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(109, 19);
            this.label14.TabIndex = 42;
            this.label14.Text = "封包遺失率:";
            // 
            // TextBox13
            // 
            this.TextBox13.Font = new System.Drawing.Font("新細明體", 12F);
            this.TextBox13.Location = new System.Drawing.Point(629, 96);
            this.TextBox13.Margin = new System.Windows.Forms.Padding(2);
            this.TextBox13.Name = "TextBox13";
            this.TextBox13.ReadOnly = true;
            this.TextBox13.Size = new System.Drawing.Size(129, 31);
            this.TextBox13.TabIndex = 41;
            this.TextBox13.Text = "32";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("新細明體", 11F);
            this.label13.Location = new System.Drawing.Point(485, 101);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(140, 19);
            this.label13.TabIndex = 40;
            this.label13.Text = "封包大小(字節):";
            // 
            // SetRunTimerBox
            // 
            this.SetRunTimerBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.SetRunTimerBox.ForeColor = System.Drawing.SystemColors.MenuText;
            this.SetRunTimerBox.Location = new System.Drawing.Point(612, 61);
            this.SetRunTimerBox.Margin = new System.Windows.Forms.Padding(2);
            this.SetRunTimerBox.Name = "SetRunTimerBox";
            this.SetRunTimerBox.ReadOnly = true;
            this.SetRunTimerBox.Size = new System.Drawing.Size(148, 31);
            this.SetRunTimerBox.TabIndex = 39;
            this.SetRunTimerBox.Text = "以計數器執行...";
            this.SetRunTimerBox.TextChanged += new System.EventHandler(this.SetRunTimerBox_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("新細明體", 11F);
            this.label12.Location = new System.Drawing.Point(485, 66);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(121, 19);
            this.label12.TabIndex = 38;
            this.label12.Text = "持續執行(秒):";
            // 
            // RunTimerBox
            // 
            this.RunTimerBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.RunTimerBox.Location = new System.Drawing.Point(588, 24);
            this.RunTimerBox.Margin = new System.Windows.Forms.Padding(2);
            this.RunTimerBox.Name = "RunTimerBox";
            this.RunTimerBox.ReadOnly = true;
            this.RunTimerBox.Size = new System.Drawing.Size(173, 31);
            this.RunTimerBox.TabIndex = 37;
            this.RunTimerBox.Text = "N/A";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("新細明體", 11F);
            this.label11.Location = new System.Drawing.Point(485, 29);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(90, 19);
            this.label11.TabIndex = 36;
            this.label11.Text = "經過時間:";
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("新細明體", 11F);
            this.button5.Location = new System.Drawing.Point(708, 221);
            this.button5.Margin = new System.Windows.Forms.Padding(2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(152, 50);
            this.button5.TabIndex = 35;
            this.button5.Text = "驗證";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // textBox12
            // 
            this.textBox12.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox12.Location = new System.Drawing.Point(385, 172);
            this.textBox12.Margin = new System.Windows.Forms.Padding(2);
            this.textBox12.Multiline = true;
            this.textBox12.Name = "textBox12";
            this.textBox12.ReadOnly = true;
            this.textBox12.Size = new System.Drawing.Size(96, 32);
            this.textBox12.TabIndex = 33;
            this.textBox12.Text = "N/A";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("新細明體", 11F);
            this.label10.Location = new System.Drawing.Point(251, 178);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(128, 19);
            this.label10.TabIndex = 32;
            this.label10.Text = "經過的路由數:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("新細明體", 11F);
            this.label9.Location = new System.Drawing.Point(12, 178);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 19);
            this.label9.TabIndex = 30;
            this.label9.Text = "存活值(TTL):";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("新細明體", 11F);
            this.button1.Location = new System.Drawing.Point(9, 221);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(195, 46);
            this.button1.TabIndex = 1;
            this.button1.Text = "開始 / 繼續";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox11
            // 
            this.textBox11.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox11.Location = new System.Drawing.Point(132, 172);
            this.textBox11.Margin = new System.Windows.Forms.Padding(2);
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(114, 31);
            this.textBox11.TabIndex = 29;
            this.textBox11.Text = "128";
            this.textBox11.TextChanged += new System.EventHandler(this.textBox11_TextChanged);
            // 
            // textBox10
            // 
            this.textBox10.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox10.Location = new System.Drawing.Point(406, 134);
            this.textBox10.Margin = new System.Windows.Forms.Padding(2);
            this.textBox10.Name = "textBox10";
            this.textBox10.ReadOnly = true;
            this.textBox10.Size = new System.Drawing.Size(74, 31);
            this.textBox10.TabIndex = 28;
            this.textBox10.Text = "N/A";
            // 
            // textBox9
            // 
            this.textBox9.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox9.Location = new System.Drawing.Point(346, 134);
            this.textBox9.Margin = new System.Windows.Forms.Padding(2);
            this.textBox9.Name = "textBox9";
            this.textBox9.ReadOnly = true;
            this.textBox9.Size = new System.Drawing.Size(54, 31);
            this.textBox9.TabIndex = 27;
            this.textBox9.Text = "N/A";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("新細明體", 11F);
            this.label8.Location = new System.Drawing.Point(252, 139);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 19);
            this.label8.TabIndex = 26;
            this.label8.Text = "成敗次數:";
            // 
            // textBox8
            // 
            this.textBox8.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox8.Location = new System.Drawing.Point(348, 98);
            this.textBox8.Margin = new System.Windows.Forms.Padding(2);
            this.textBox8.Name = "textBox8";
            this.textBox8.ReadOnly = true;
            this.textBox8.Size = new System.Drawing.Size(133, 31);
            this.textBox8.TabIndex = 25;
            this.textBox8.Text = "N/A";
            // 
            // textBox7
            // 
            this.textBox7.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox7.Location = new System.Drawing.Point(348, 58);
            this.textBox7.Margin = new System.Windows.Forms.Padding(2);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(133, 31);
            this.textBox7.TabIndex = 24;
            this.textBox7.Text = "N/A";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("新細明體", 11F);
            this.label7.Location = new System.Drawing.Point(254, 101);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 19);
            this.label7.TabIndex = 23;
            this.label7.Text = "最低延遲:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("新細明體", 11F);
            this.label6.Location = new System.Drawing.Point(252, 66);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 19);
            this.label6.TabIndex = 22;
            this.label6.Text = "平均延遲:";
            // 
            // textBox6
            // 
            this.textBox6.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox6.Location = new System.Drawing.Point(348, 24);
            this.textBox6.Margin = new System.Windows.Forms.Padding(2);
            this.textBox6.Name = "textBox6";
            this.textBox6.ReadOnly = true;
            this.textBox6.Size = new System.Drawing.Size(133, 31);
            this.textBox6.TabIndex = 21;
            this.textBox6.Text = "N/A";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("新細明體", 11F);
            this.label5.Location = new System.Drawing.Point(252, 29);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 19);
            this.label5.TabIndex = 20;
            this.label5.Text = "最高延遲:";
            // 
            // textBox5
            // 
            this.textBox5.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox5.Location = new System.Drawing.Point(156, 134);
            this.textBox5.Margin = new System.Windows.Forms.Padding(2);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(90, 31);
            this.textBox5.TabIndex = 16;
            this.textBox5.Text = "1000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 11F);
            this.label4.Location = new System.Drawing.Point(12, 139);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 19);
            this.label4.TabIndex = 15;
            this.label4.Text = "最大等待(毫秒):";
            // 
            // textBox4
            // 
            this.textBox4.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox4.Location = new System.Drawing.Point(174, 96);
            this.textBox4.Margin = new System.Windows.Forms.Padding(2);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(73, 31);
            this.textBox4.TabIndex = 14;
            this.textBox4.Text = "0";
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox3.Location = new System.Drawing.Point(106, 96);
            this.textBox3.Margin = new System.Windows.Forms.Padding(2);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(62, 31);
            this.textBox3.TabIndex = 13;
            this.textBox3.Text = "50";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 11F);
            this.label3.Location = new System.Drawing.Point(10, 102);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 19);
            this.label3.TabIndex = 12;
            this.label3.Text = "執行次數:";
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("新細明體", 11F);
            this.button4.Location = new System.Drawing.Point(209, 221);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(160, 49);
            this.button4.TabIndex = 10;
            this.button4.Text = "暫停";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("新細明體", 11F);
            this.button3.Location = new System.Drawing.Point(374, 221);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(155, 50);
            this.button3.TabIndex = 9;
            this.button3.Text = "停止";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 11F);
            this.label2.Location = new System.Drawing.Point(10, 29);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 19);
            this.label2.TabIndex = 8;
            this.label2.Text = "IP位址:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(10, 66);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 19);
            this.label1.TabIndex = 7;
            this.label1.Text = "間隔(豪秒):";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("新細明體", 11F);
            this.button2.Location = new System.Drawing.Point(534, 221);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(169, 50);
            this.button2.TabIndex = 6;
            this.button2.Text = "清除紀錄";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox2.Location = new System.Drawing.Point(111, 61);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(135, 31);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = "1000";
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("新細明體", 12F);
            this.textBox1.Location = new System.Drawing.Point(84, 24);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(163, 31);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "127.0.0.1";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox3.Controls.Add(this.Logs_listView);
            this.groupBox3.Location = new System.Drawing.Point(880, 10);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox3.Size = new System.Drawing.Size(901, 817);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "記錄";
            // 
            // Logs_listView
            // 
            this.Logs_listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Log_ReponseIPaddress,
            this.Logs_Delay,
            this.Logs_Packsize,
            this.Logs_TTL,
            this.Logs_DF,
            this.Logs_Reason});
            this.Logs_listView.Font = new System.Drawing.Font("新細明體", 12F);
            this.Logs_listView.HideSelection = false;
            this.Logs_listView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2});
            this.Logs_listView.Location = new System.Drawing.Point(8, 26);
            this.Logs_listView.Margin = new System.Windows.Forms.Padding(4);
            this.Logs_listView.Name = "Logs_listView";
            this.Logs_listView.Size = new System.Drawing.Size(885, 794);
            this.Logs_listView.TabIndex = 1;
            this.Logs_listView.UseCompatibleStateImageBehavior = false;
            this.Logs_listView.View = System.Windows.Forms.View.Details;
            // 
            // Log_ReponseIPaddress
            // 
            this.Log_ReponseIPaddress.Text = "請求目標(回覆位址)";
            this.Log_ReponseIPaddress.Width = 295;
            // 
            // Logs_Delay
            // 
            this.Logs_Delay.Text = "延遲";
            this.Logs_Delay.Width = 44;
            // 
            // Logs_Packsize
            // 
            this.Logs_Packsize.Text = "位元組";
            this.Logs_Packsize.Width = 78;
            // 
            // Logs_TTL
            // 
            this.Logs_TTL.Text = "TTL";
            this.Logs_TTL.Width = 42;
            // 
            // Logs_DF
            // 
            this.Logs_DF.Text = "禁止分割";
            this.Logs_DF.Width = 98;
            // 
            // Logs_Reason
            // 
            this.Logs_Reason.Text = "失敗原因(如果有)";
            this.Logs_Reason.Width = 230;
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
            this.MenuStrip1.Size = new System.Drawing.Size(1789, 28);
            this.MenuStrip1.TabIndex = 14;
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
            this.Set_Menu_Cfg_Chart});
            this.Set_Menu.Name = "Set_Menu";
            this.Set_Menu.Size = new System.Drawing.Size(53, 24);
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
            this.Set_Menu_Cfg_Chart_SetXThickness,
            this.Set_Menu_Cfg_Chart_SetYThickness,
            this.Set_Menu_Cfg_Chart_SetXPoints,
            this.Set_Menu_Cfg_Chart_SetYPoints,
            this.Set_Menu_Cfg_Chart_LineSetting,
            this.Set_Menu_Cfg_Chart_AllReset,
            this.Set_Menu_Cfg_Chart_PointSummery});
            this.Set_Menu_Cfg_Chart.Name = "Set_Menu_Cfg_Chart";
            this.Set_Menu_Cfg_Chart.Size = new System.Drawing.Size(242, 26);
            this.Set_Menu_Cfg_Chart.Text = "圖表";
            // 
            // Set_Menu_Cfg_Chart_SetXThickness
            // 
            this.Set_Menu_Cfg_Chart_SetXThickness.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.SetYThicknessBox});
            this.Set_Menu_Cfg_Chart_SetXThickness.Name = "Set_Menu_Cfg_Chart_SetXThickness";
            this.Set_Menu_Cfg_Chart_SetXThickness.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetXThickness.Text = "圖表左邊延遲(Y軸)線體粗細";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Enabled = false;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(267, 26);
            this.toolStripMenuItem2.Text = "於下方空格填入數字(像素)";
            // 
            // SetYThicknessBox
            // 
            this.SetYThicknessBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.SetYThicknessBox.Name = "SetYThicknessBox";
            this.SetYThicknessBox.Size = new System.Drawing.Size(182, 27);
            this.SetYThicknessBox.Text = "1";
            this.SetYThicknessBox.MouseLeave += new System.EventHandler(this.SetXThicknessBox_MouseLeave);
            // 
            // Set_Menu_Cfg_Chart_SetYThickness
            // 
            this.Set_Menu_Cfg_Chart_SetYThickness.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem3,
            this.SetXThicknessBox});
            this.Set_Menu_Cfg_Chart_SetYThickness.Name = "Set_Menu_Cfg_Chart_SetYThickness";
            this.Set_Menu_Cfg_Chart_SetYThickness.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetYThickness.Text = "圖表底部延遲(X軸)線體粗細";
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Enabled = false;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(267, 26);
            this.toolStripMenuItem3.Text = "於下方空格填入數字(像素)";
            // 
            // SetXThicknessBox
            // 
            this.SetXThicknessBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.SetXThicknessBox.Name = "SetXThicknessBox";
            this.SetXThicknessBox.Size = new System.Drawing.Size(182, 27);
            this.SetXThicknessBox.Text = "1";
            this.SetXThicknessBox.MouseLeave += new System.EventHandler(this.SetYThicknessBox_MouseLeave);
            // 
            // Set_Menu_Cfg_Chart_SetXPoints
            // 
            this.Set_Menu_Cfg_Chart_SetXPoints.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip,
            this.Cfg_SetYPointsBox});
            this.Set_Menu_Cfg_Chart_SetXPoints.Name = "Set_Menu_Cfg_Chart_SetXPoints";
            this.Set_Menu_Cfg_Chart_SetXPoints.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetXPoints.Text = "圖表顯示次數資料數(X軸)";
            // 
            // Set_Menu_Cfg_Chart_SetXPoints_Tip
            // 
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip.Enabled = false;
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip.Name = "Set_Menu_Cfg_Chart_SetXPoints_Tip";
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip.Size = new System.Drawing.Size(227, 26);
            this.Set_Menu_Cfg_Chart_SetXPoints_Tip.Text = "於下方空格填入數字";
            // 
            // Cfg_SetYPointsBox
            // 
            this.Cfg_SetYPointsBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.Cfg_SetYPointsBox.Name = "Cfg_SetYPointsBox";
            this.Cfg_SetYPointsBox.Size = new System.Drawing.Size(100, 27);
            this.Cfg_SetYPointsBox.Text = "90";
            this.Cfg_SetYPointsBox.MouseLeave += new System.EventHandler(this.Cfg_SetXPointsBox_MouseLeave);
            // 
            // Set_Menu_Cfg_Chart_SetYPoints
            // 
            this.Set_Menu_Cfg_Chart_SetYPoints.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip,
            this.Cfg_SetXPointsBox});
            this.Set_Menu_Cfg_Chart_SetYPoints.Name = "Set_Menu_Cfg_Chart_SetYPoints";
            this.Set_Menu_Cfg_Chart_SetYPoints.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_SetYPoints.Text = "圖表顯示延遲資料數(Y軸)";
            // 
            // Set_Menu_Cfg_Chart_SetYPoints_Tip
            // 
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip.Enabled = false;
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip.Name = "Set_Menu_Cfg_Chart_SetYPoints_Tip";
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip.Size = new System.Drawing.Size(254, 26);
            this.Set_Menu_Cfg_Chart_SetYPoints_Tip.Text = "於下方空格填入數字";
            // 
            // Cfg_SetXPointsBox
            // 
            this.Cfg_SetXPointsBox.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.Cfg_SetXPointsBox.Name = "Cfg_SetXPointsBox";
            this.Cfg_SetXPointsBox.Size = new System.Drawing.Size(180, 27);
            this.Cfg_SetXPointsBox.Text = "10";
            this.Cfg_SetXPointsBox.MouseLeave += new System.EventHandler(this.Cfg_SetYPointsBox_MouseLeave);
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
            this.Set_Menu_Cfg_Chart_LineSetting_XLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_XLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_YLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Name = "Set_Menu_Cfg_Chart_LineSetting_YLine";
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Text = "網格橫軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_YLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_YLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_DataXLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Name = "Set_Menu_Cfg_Chart_LineSetting_DataXLine";
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Text = "資料豎軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_DataXLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_DataXLine_Click);
            // 
            // Set_Menu_Cfg_Chart_LineSetting_DataYLine
            // 
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Name = "Set_Menu_Cfg_Chart_LineSetting_DataYLine";
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Size = new System.Drawing.Size(197, 26);
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Text = "資料橫軸顏色";
            this.Set_Menu_Cfg_Chart_LineSetting_DataYLine.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_LineSetting_DataYLine_Click);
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
            this.Set_Menu_Cfg_Chart_PointSummery.Checked = true;
            this.Set_Menu_Cfg_Chart_PointSummery.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Set_Menu_Cfg_Chart_PointSummery.Name = "Set_Menu_Cfg_Chart_PointSummery";
            this.Set_Menu_Cfg_Chart_PointSummery.Size = new System.Drawing.Size(277, 26);
            this.Set_Menu_Cfg_Chart_PointSummery.Text = "圖表標點資訊";
            this.Set_Menu_Cfg_Chart_PointSummery.Click += new System.EventHandler(this.Set_Menu_Cfg_Chart_PointSummery_Click);
            // 
            // Tool_Menu
            // 
            this.Tool_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tool_Menu_GetInternet,
            this.Tool_Menu_GetLocateIP,
            this.Tool_Menu_OutputLogs,
            this.PortTestTool_ToolStripMenuItem});
            this.Tool_Menu.Name = "Tool_Menu";
            this.Tool_Menu.Size = new System.Drawing.Size(53, 24);
            this.Tool_Menu.Text = "工具";
            // 
            // Tool_Menu_GetInternet
            // 
            this.Tool_Menu_GetInternet.Name = "Tool_Menu_GetInternet";
            this.Tool_Menu_GetInternet.Size = new System.Drawing.Size(224, 26);
            this.Tool_Menu_GetInternet.Text = "網路卡資訊";
            this.Tool_Menu_GetInternet.Click += new System.EventHandler(this.Tool_Menu_GetInternet_Click);
            // 
            // Tool_Menu_GetLocateIP
            // 
            this.Tool_Menu_GetLocateIP.Name = "Tool_Menu_GetLocateIP";
            this.Tool_Menu_GetLocateIP.Size = new System.Drawing.Size(224, 26);
            this.Tool_Menu_GetLocateIP.Text = "取得本機位置";
            this.Tool_Menu_GetLocateIP.Click += new System.EventHandler(this.Tool_Menu_GetLocateIP_Click);
            // 
            // Tool_Menu_OutputLogs
            // 
            this.Tool_Menu_OutputLogs.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Tool_Menu_OutputLog_txt,
            this.Tool_Menu_OutputLog_csv});
            this.Tool_Menu_OutputLogs.Name = "Tool_Menu_OutputLogs";
            this.Tool_Menu_OutputLogs.Size = new System.Drawing.Size(224, 26);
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
            // PortTestTool_ToolStripMenuItem
            // 
            this.PortTestTool_ToolStripMenuItem.Name = "PortTestTool_ToolStripMenuItem";
            this.PortTestTool_ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.PortTestTool_ToolStripMenuItem.Text = "端口測試工具";
            this.PortTestTool_ToolStripMenuItem.Click += new System.EventHandler(this.PortTestTool_ToolStripMenuItem_Click);
            // 
            // Logs_Menu
            // 
            this.Logs_Menu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LogsColor,
            this.LogsValue_Low,
            this.LogsValue_Medium,
            this.LogsValue_High,
            this.LogsValue_Reset});
            this.Logs_Menu.Name = "Logs_Menu";
            this.Logs_Menu.Size = new System.Drawing.Size(53, 24);
            this.Logs_Menu.Text = "紀錄";
            // 
            // LogsColor
            // 
            this.LogsColor.Checked = true;
            this.LogsColor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LogsColor.Name = "LogsColor";
            this.LogsColor.Size = new System.Drawing.Size(242, 26);
            this.LogsColor.Text = "在紀錄時自動填入顏色";
            this.LogsColor.Click += new System.EventHandler(this.LogsColor_Click);
            // 
            // LogsValue_Low
            // 
            this.LogsValue_Low.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.設定低延遲最高值下方輸入ToolStripMenuItem,
            this.Value_LowArea_High});
            this.LogsValue_Low.Name = "LogsValue_Low";
            this.LogsValue_Low.Size = new System.Drawing.Size(242, 26);
            this.LogsValue_Low.Text = "設定低延遲區段";
            // 
            // 設定低延遲最高值下方輸入ToolStripMenuItem
            // 
            this.設定低延遲最高值下方輸入ToolStripMenuItem.Enabled = false;
            this.設定低延遲最高值下方輸入ToolStripMenuItem.Name = "設定低延遲最高值下方輸入ToolStripMenuItem";
            this.設定低延遲最高值下方輸入ToolStripMenuItem.Size = new System.Drawing.Size(300, 26);
            this.設定低延遲最高值下方輸入ToolStripMenuItem.Text = "設定低延遲最高值(下方輸入)";
            // 
            // Value_LowArea_High
            // 
            this.Value_LowArea_High.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.Value_LowArea_High.Name = "Value_LowArea_High";
            this.Value_LowArea_High.Size = new System.Drawing.Size(226, 27);
            this.Value_LowArea_High.Text = "50";
            // 
            // LogsValue_Medium
            // 
            this.LogsValue_Medium.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem8,
            this.Value_MediumArea_High});
            this.LogsValue_Medium.Name = "LogsValue_Medium";
            this.LogsValue_Medium.Size = new System.Drawing.Size(242, 26);
            this.LogsValue_Medium.Text = "設定中等延遲區段";
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Enabled = false;
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(300, 26);
            this.toolStripMenuItem8.Text = "設定中等延遲最高(下方輸入)";
            // 
            // Value_MediumArea_High
            // 
            this.Value_MediumArea_High.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.Value_MediumArea_High.Name = "Value_MediumArea_High";
            this.Value_MediumArea_High.Size = new System.Drawing.Size(226, 27);
            this.Value_MediumArea_High.Text = "100";
            // 
            // LogsValue_High
            // 
            this.LogsValue_High.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem11,
            this.Value_HighArea_High});
            this.LogsValue_High.Name = "LogsValue_High";
            this.LogsValue_High.Size = new System.Drawing.Size(242, 26);
            this.LogsValue_High.Text = "設定高延遲區段";
            // 
            // toolStripMenuItem11
            // 
            this.toolStripMenuItem11.Enabled = false;
            this.toolStripMenuItem11.Name = "toolStripMenuItem11";
            this.toolStripMenuItem11.Size = new System.Drawing.Size(300, 26);
            this.toolStripMenuItem11.Text = "設定低延遲最高值(下方輸入)";
            // 
            // Value_HighArea_High
            // 
            this.Value_HighArea_High.Font = new System.Drawing.Font("Microsoft JhengHei UI", 9F);
            this.Value_HighArea_High.Name = "Value_HighArea_High";
            this.Value_HighArea_High.Size = new System.Drawing.Size(226, 27);
            this.Value_HighArea_High.Text = "200";
            // 
            // LogsValue_Reset
            // 
            this.LogsValue_Reset.Name = "LogsValue_Reset";
            this.LogsValue_Reset.Size = new System.Drawing.Size(242, 26);
            this.LogsValue_Reset.Text = "恢復預設值";
            this.LogsValue_Reset.Click += new System.EventHandler(this.LogsValue_Reset_Click);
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
            this.Status_Menu.Size = new System.Drawing.Size(68, 24);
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
            // Status_Bar_RunStatus
            // 
            this.Status_Bar_RunStatus.Name = "Status_Bar_RunStatus";
            this.Status_Bar_RunStatus.Size = new System.Drawing.Size(106, 30);
            this.Status_Bar_RunStatus.Text = "RunStatus";
            // 
            // Status_Bar_Button
            // 
            this.Status_Bar_Button.Name = "Status_Bar_Button";
            this.Status_Bar_Button.Size = new System.Drawing.Size(180, 30);
            this.Status_Bar_Button.Text = "Status_Bar_Button";
            // 
            // StatusStrip
            // 
            this.StatusStrip.AutoSize = false;
            this.StatusStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.StatusStrip.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.StatusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.StatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Status_Bar_Button,
            this.Status_bar_separate,
            this.Status_Bar_RunStatus,
            this.Status_bar_separate3,
            this.Status_Bar_Debug});
            this.StatusStrip.Location = new System.Drawing.Point(4, 851);
            this.StatusStrip.Name = "StatusStrip";
            this.StatusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 18, 0);
            this.StatusStrip.Size = new System.Drawing.Size(1785, 36);
            this.StatusStrip.TabIndex = 19;
            this.StatusStrip.Text = "statusStrip1";
            // 
            // Status_bar_separate
            // 
            this.Status_bar_separate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Status_bar_separate.Name = "Status_bar_separate";
            this.Status_bar_separate.Size = new System.Drawing.Size(17, 30);
            this.Status_bar_separate.Text = "|";
            // 
            // Status_bar_separate3
            // 
            this.Status_bar_separate3.Name = "Status_bar_separate3";
            this.Status_bar_separate3.Size = new System.Drawing.Size(17, 30);
            this.Status_bar_separate3.Text = "|";
            // 
            // Status_Bar_Debug
            // 
            this.Status_Bar_Debug.Name = "Status_Bar_Debug";
            this.Status_Bar_Debug.Size = new System.Drawing.Size(76, 30);
            this.Status_Bar_Debug.Text = "Debug";
            this.Status_Bar_Debug.Visible = false;
            // 
            // StopTimer
            // 
            this.StopTimer.Interval = 1000;
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.StatusStrip);
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 28);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1789, 888);
            this.panel1.TabIndex = 20;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1789, 916);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.MenuStrip1);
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
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.MenuStrip1.ResumeLayout(false);
            this.MenuStrip1.PerformLayout();
            this.StatusStrip.ResumeLayout(false);
            this.StatusStrip.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer ReNewTimer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.MenuStrip MenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_GetLocateIP;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLogs;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLog_txt;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_OutputLog_csv;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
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
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_CanUnAsync;
        private System.Windows.Forms.Timer RunTimer;
        private System.Windows.Forms.Timer SetRunTimer;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod_Timer;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_RunMethod_Counter;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetXPoints;
        private System.Windows.Forms.ToolStripTextBox Cfg_SetYPointsBox;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetYPoints;
        private System.Windows.Forms.ToolStripTextBox Cfg_SetXPointsBox;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_AllReset;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetXPoints_Tip;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetYPoints_Tip;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoClear;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoResetTime;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_Delay;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_AvgDelay;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_XLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_YLine;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetYThickness;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_SetXThickness;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripTextBox SetYThicknessBox;
        private System.Windows.Forms.ToolStripTextBox SetXThicknessBox;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_DataXLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_LineSetting_DataYLine;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_InStart_AutoResetDelayMs;
        private System.Windows.Forms.ToolStripMenuItem Tool_Menu_GetInternet;
        private System.Windows.Forms.ToolStripMenuItem Set_Menu_Cfg_Chart_PointSummery;
        private System.Windows.Forms.ToolStripMenuItem CustomPackSize_ToolStripMenuItem;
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
        private System.Windows.Forms.ToolStripMenuItem PortTestTool_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Logs_Menu;
        private System.Windows.Forms.ToolStripMenuItem LogsColor;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Low;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Medium;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_High;
        private System.Windows.Forms.ToolStripMenuItem 設定低延遲最高值下方輸入ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11;
        private System.Windows.Forms.ListView Logs_listView;
        private System.Windows.Forms.ColumnHeader Log_ReponseIPaddress;
        private System.Windows.Forms.ColumnHeader Logs_Delay;
        private System.Windows.Forms.ColumnHeader Logs_Packsize;
        private System.Windows.Forms.ColumnHeader Logs_TTL;
        private System.Windows.Forms.ColumnHeader Logs_DF;
        private System.Windows.Forms.ColumnHeader Logs_Reason;
        private System.Windows.Forms.ToolStripTextBox Value_LowArea_High;
        private System.Windows.Forms.ToolStripTextBox Value_MediumArea_High;
        private System.Windows.Forms.ToolStripTextBox Value_HighArea_High;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_RunStatus;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_Button;
        private System.Windows.Forms.StatusStrip StatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate3;
        private System.Windows.Forms.ToolStripMenuItem Status_Menu;
        private System.Windows.Forms.ToolStripMenuItem StatusBar_MessageColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_NormalColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_WarnColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_ErrorColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_SeriousErrorColor_Set;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_InfoColor_Set;
        private System.Windows.Forms.ToolStripMenuItem LogsValue_Reset;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_Color_Reset;
        private System.Windows.Forms.Timer StopTimer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox14;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem Status_Messager_Debug_Visible;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_Debug;
    }
}

