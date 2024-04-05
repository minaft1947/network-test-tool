namespace NewPingTool
{
    partial class PortTestForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "00:00:00.00",
            "google.com",
            "255.255.255.255",
            "25565",
            "成功",
            ""}, -1);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PortTestForm));
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.SinglePorttextBox = new System.Windows.Forms.TextBox();
            this.Multiple_Form_textbox = new System.Windows.Forms.TextBox();
            this.StartButton = new System.Windows.Forms.Button();
            this.Multiple_To_textbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.IPtextBox = new System.Windows.Forms.TextBox();
            this.Delay_textBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.MultData_listView = new System.Windows.Forms.ListView();
            this.time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ipaddress_Data = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ipaddress_Convert_Data = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.port = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.fail_reason = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MuitTimer = new System.Windows.Forms.Timer(this.components);
            this.MuitTimerRef = new System.Windows.Forms.Timer(this.components);
            this.ClearButton = new System.Windows.Forms.Button();
            this.StatusStrip = new System.Windows.Forms.StatusStrip();
            this.Status_Bar_Button = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_FunctionReturn = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_Bar_RunStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.Status_bar_separate3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.Stop_Button = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.StatusStrip.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox1.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox1.Location = new System.Drawing.Point(3, 45);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(93, 36);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "單端口: ";
            this.checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox1.UseVisualStyleBackColor = false;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox2.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox2.Location = new System.Drawing.Point(3, 87);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(93, 36);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "多端口: ";
            this.checkBox2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // SinglePorttextBox
            // 
            this.SinglePorttextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.SinglePorttextBox.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.SinglePorttextBox.Location = new System.Drawing.Point(102, 48);
            this.SinglePorttextBox.Name = "SinglePorttextBox";
            this.SinglePorttextBox.ReadOnly = true;
            this.SinglePorttextBox.Size = new System.Drawing.Size(153, 30);
            this.SinglePorttextBox.TabIndex = 4;
            // 
            // Multiple_Form_textbox
            // 
            this.Multiple_Form_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Multiple_Form_textbox.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Multiple_Form_textbox.Location = new System.Drawing.Point(2, 4);
            this.Multiple_Form_textbox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Multiple_Form_textbox.Name = "Multiple_Form_textbox";
            this.Multiple_Form_textbox.ReadOnly = true;
            this.Multiple_Form_textbox.Size = new System.Drawing.Size(58, 30);
            this.Multiple_Form_textbox.TabIndex = 5;
            // 
            // StartButton
            // 
            this.StartButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StartButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.StartButton.Location = new System.Drawing.Point(2, 2);
            this.StartButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(81, 42);
            this.StartButton.TabIndex = 6;
            this.StartButton.Text = "開始測試";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // Multiple_To_textbox
            // 
            this.Multiple_To_textbox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Multiple_To_textbox.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Multiple_To_textbox.Location = new System.Drawing.Point(95, 4);
            this.Multiple_To_textbox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Multiple_To_textbox.Name = "Multiple_To_textbox";
            this.Multiple_To_textbox.ReadOnly = true;
            this.Multiple_To_textbox.Size = new System.Drawing.Size(58, 30);
            this.Multiple_To_textbox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(64, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 38);
            this.label1.TabIndex = 8;
            this.label1.Text = "~";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("新細明體", 11F);
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 42);
            this.label2.TabIndex = 9;
            this.label2.Text = "IP位置: ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IPtextBox
            // 
            this.IPtextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.IPtextBox.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.IPtextBox.Location = new System.Drawing.Point(102, 6);
            this.IPtextBox.Name = "IPtextBox";
            this.IPtextBox.Size = new System.Drawing.Size(153, 30);
            this.IPtextBox.TabIndex = 10;
            this.IPtextBox.Text = "127.0.0.1";
            // 
            // Delay_textBox
            // 
            this.Delay_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Delay_textBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Delay_textBox.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Delay_textBox.Location = new System.Drawing.Point(101, 132);
            this.Delay_textBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Delay_textBox.Name = "Delay_textBox";
            this.Delay_textBox.Size = new System.Drawing.Size(155, 30);
            this.Delay_textBox.TabIndex = 14;
            this.Delay_textBox.Text = "1000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F);
            this.label4.Location = new System.Drawing.Point(2, 126);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 43);
            this.label4.TabIndex = 15;
            this.label4.Text = "等待時間:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MultData_listView
            // 
            this.MultData_listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.time,
            this.Ipaddress_Data,
            this.Ipaddress_Convert_Data,
            this.port,
            this.result,
            this.fail_reason});
            this.MultData_listView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MultData_listView.Font = new System.Drawing.Font("新細明體", 12F);
            this.MultData_listView.HideSelection = false;
            listViewItem1.Checked = true;
            listViewItem1.StateImageIndex = 1;
            this.MultData_listView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.MultData_listView.Location = new System.Drawing.Point(268, 2);
            this.MultData_listView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MultData_listView.Name = "MultData_listView";
            this.MultData_listView.Size = new System.Drawing.Size(746, 223);
            this.MultData_listView.TabIndex = 16;
            this.MultData_listView.UseCompatibleStateImageBehavior = false;
            this.MultData_listView.View = System.Windows.Forms.View.Details;
            // 
            // time
            // 
            this.time.Text = "時間";
            this.time.Width = 101;
            // 
            // Ipaddress_Data
            // 
            this.Ipaddress_Data.Text = "目標";
            this.Ipaddress_Data.Width = 118;
            // 
            // Ipaddress_Convert_Data
            // 
            this.Ipaddress_Convert_Data.Text = "目標主機IP";
            this.Ipaddress_Convert_Data.Width = 136;
            // 
            // port
            // 
            this.port.Text = "端口";
            // 
            // result
            // 
            this.result.Text = "成敗";
            this.result.Width = 66;
            // 
            // fail_reason
            // 
            this.fail_reason.Text = "原因(如果有)";
            this.fail_reason.Width = 457;
            // 
            // MuitTimer
            // 
            this.MuitTimer.Interval = 1000;
            this.MuitTimer.Tick += new System.EventHandler(this.MuitTimer_Tick);
            // 
            // MuitTimerRef
            // 
            this.MuitTimerRef.Interval = 1000;
            this.MuitTimerRef.Tick += new System.EventHandler(this.MuitTimerRef_Tick);
            // 
            // ClearButton
            // 
            this.ClearButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClearButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.ClearButton.Location = new System.Drawing.Point(172, 2);
            this.ClearButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(84, 42);
            this.ClearButton.TabIndex = 17;
            this.ClearButton.Text = "清除紀錄";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // StatusStrip
            // 
            this.StatusStrip.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.StatusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.StatusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Status_Bar_Button,
            this.Status_bar_separate,
            this.Status_Bar_FunctionReturn,
            this.Status_bar_separate2,
            this.Status_Bar_RunStatus,
            this.Status_bar_separate3});
            this.StatusStrip.Location = new System.Drawing.Point(0, 227);
            this.StatusStrip.Name = "StatusStrip";
            this.StatusStrip.Size = new System.Drawing.Size(1016, 25);
            this.StatusStrip.TabIndex = 18;
            this.StatusStrip.Text = "statusStrip1";
            // 
            // Status_Bar_Button
            // 
            this.Status_Bar_Button.Name = "Status_Bar_Button";
            this.Status_Bar_Button.Size = new System.Drawing.Size(147, 20);
            this.Status_Bar_Button.Text = "Status_Bar_Button";
            this.Status_Bar_Button.TextChanged += new System.EventHandler(this.Status_Bar_Button_TextChanged);
            // 
            // Status_bar_separate
            // 
            this.Status_bar_separate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Status_bar_separate.Name = "Status_bar_separate";
            this.Status_bar_separate.Size = new System.Drawing.Size(13, 20);
            this.Status_bar_separate.Text = "|";
            // 
            // Status_Bar_FunctionReturn
            // 
            this.Status_Bar_FunctionReturn.Name = "Status_Bar_FunctionReturn";
            this.Status_Bar_FunctionReturn.Size = new System.Drawing.Size(161, 20);
            this.Status_Bar_FunctionReturn.Text = "Status_Bar_Function";
            this.Status_Bar_FunctionReturn.TextChanged += new System.EventHandler(this.Status_Bar_FunctionReturn_TextChanged);
            // 
            // Status_bar_separate2
            // 
            this.Status_bar_separate2.Name = "Status_bar_separate2";
            this.Status_bar_separate2.Size = new System.Drawing.Size(13, 20);
            this.Status_bar_separate2.Text = "|";
            // 
            // Status_Bar_RunStatus
            // 
            this.Status_Bar_RunStatus.Name = "Status_Bar_RunStatus";
            this.Status_Bar_RunStatus.Size = new System.Drawing.Size(86, 20);
            this.Status_Bar_RunStatus.Text = "RunStatus";
            this.Status_Bar_RunStatus.TextChanged += new System.EventHandler(this.Status_Bar_RunStatus_TextChanged);
            // 
            // Status_bar_separate3
            // 
            this.Status_bar_separate3.Name = "Status_bar_separate3";
            this.Status_bar_separate3.Size = new System.Drawing.Size(13, 20);
            this.Status_bar_separate3.Text = "|";
            // 
            // Stop_Button
            // 
            this.Stop_Button.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Stop_Button.Font = new System.Drawing.Font("新細明體", 12F);
            this.Stop_Button.Location = new System.Drawing.Point(87, 2);
            this.Stop_Button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Stop_Button.Name = "Stop_Button";
            this.Stop_Button.Size = new System.Drawing.Size(81, 42);
            this.Stop_Button.TabIndex = 19;
            this.Stop_Button.Text = "停止作業";
            this.Stop_Button.UseVisualStyleBackColor = true;
            this.Stop_Button.Click += new System.EventHandler(this.Stop_Button_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 77.99588F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22.00412F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(262, 223);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 159F));
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel5, 1, 2);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.checkBox1, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.checkBox2, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.Delay_textBox, 1, 3);
            this.tableLayoutPanel4.Controls.Add(this.SinglePorttextBox, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.IPtextBox, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 4;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(258, 169);
            this.tableLayoutPanel4.TabIndex = 22;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel5.Controls.Add(this.Multiple_Form_textbox, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.Multiple_To_textbox, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.label1, 1, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(101, 86);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(155, 38);
            this.tableLayoutPanel5.TabIndex = 22;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tableLayoutPanel3.Controls.Add(this.Stop_Button, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.StartButton, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.ClearButton, 2, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(2, 175);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(258, 46);
            this.tableLayoutPanel3.TabIndex = 22;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 750F));
            this.tableLayoutPanel2.Controls.Add(this.MultData_listView, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("新細明體", 12F);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1016, 227);
            this.tableLayoutPanel2.TabIndex = 21;
            // 
            // PortTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1016, 252);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.StatusStrip);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PortTestForm";
            this.Text = "端口測試工具";
            this.Load += new System.EventHandler(this.PortTestForm_Load);
            this.StatusStrip.ResumeLayout(false);
            this.StatusStrip.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.TextBox SinglePorttextBox;
        private System.Windows.Forms.TextBox Multiple_Form_textbox;
        private System.Windows.Forms.Button StartButton;
        private System.Windows.Forms.TextBox Multiple_To_textbox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox IPtextBox;
        private System.Windows.Forms.TextBox Delay_textBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListView MultData_listView;
        private System.Windows.Forms.ColumnHeader time;
        private System.Windows.Forms.ColumnHeader port;
        private System.Windows.Forms.ColumnHeader result;
        private System.Windows.Forms.ColumnHeader fail_reason;
        private System.Windows.Forms.ColumnHeader Ipaddress_Data;
        private System.Windows.Forms.Timer MuitTimer;
        private System.Windows.Forms.Timer MuitTimerRef;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.ColumnHeader Ipaddress_Convert_Data;
        private System.Windows.Forms.StatusStrip StatusStrip;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_Button;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_FunctionReturn;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate2;
        private System.Windows.Forms.Button Stop_Button;
        private System.Windows.Forms.ToolStripStatusLabel Status_Bar_RunStatus;
        private System.Windows.Forms.ToolStripStatusLabel Status_bar_separate3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
    }
}