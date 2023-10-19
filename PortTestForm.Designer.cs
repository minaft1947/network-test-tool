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
            this.StatusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox1.Location = new System.Drawing.Point(13, 54);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(98, 23);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "單端口: ";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox2.Location = new System.Drawing.Point(13, 92);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(98, 23);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "多端口: ";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // SinglePorttextBox
            // 
            this.SinglePorttextBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.SinglePorttextBox.Location = new System.Drawing.Point(111, 50);
            this.SinglePorttextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SinglePorttextBox.Name = "SinglePorttextBox";
            this.SinglePorttextBox.ReadOnly = true;
            this.SinglePorttextBox.Size = new System.Drawing.Size(235, 31);
            this.SinglePorttextBox.TabIndex = 4;
            // 
            // Multiple_Form_textbox
            // 
            this.Multiple_Form_textbox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Multiple_Form_textbox.Location = new System.Drawing.Point(111, 86);
            this.Multiple_Form_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Multiple_Form_textbox.Name = "Multiple_Form_textbox";
            this.Multiple_Form_textbox.ReadOnly = true;
            this.Multiple_Form_textbox.Size = new System.Drawing.Size(97, 31);
            this.Multiple_Form_textbox.TabIndex = 5;
            // 
            // StartButton
            // 
            this.StartButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.StartButton.Location = new System.Drawing.Point(9, 164);
            this.StartButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(107, 44);
            this.StartButton.TabIndex = 6;
            this.StartButton.Text = "開始測試";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // Multiple_To_textbox
            // 
            this.Multiple_To_textbox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Multiple_To_textbox.Location = new System.Drawing.Point(236, 88);
            this.Multiple_To_textbox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Multiple_To_textbox.Name = "Multiple_To_textbox";
            this.Multiple_To_textbox.ReadOnly = true;
            this.Multiple_To_textbox.Size = new System.Drawing.Size(111, 31);
            this.Multiple_To_textbox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(215, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "~";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 11F);
            this.label2.Location = new System.Drawing.Point(16, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 19);
            this.label2.TabIndex = 9;
            this.label2.Text = "IP位置: ";
            // 
            // IPtextBox
            // 
            this.IPtextBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.IPtextBox.Location = new System.Drawing.Point(97, 15);
            this.IPtextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.IPtextBox.Name = "IPtextBox";
            this.IPtextBox.Size = new System.Drawing.Size(248, 31);
            this.IPtextBox.TabIndex = 10;
            this.IPtextBox.Text = "127.0.0.1";
            // 
            // Delay_textBox
            // 
            this.Delay_textBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Delay_textBox.Location = new System.Drawing.Point(111, 125);
            this.Delay_textBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Delay_textBox.Name = "Delay_textBox";
            this.Delay_textBox.Size = new System.Drawing.Size(236, 31);
            this.Delay_textBox.TabIndex = 14;
            this.Delay_textBox.Text = "1000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F);
            this.label4.Location = new System.Drawing.Point(12, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "等待時間:";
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
            this.MultData_listView.Font = new System.Drawing.Font("新細明體", 12F);
            this.MultData_listView.HideSelection = false;
            listViewItem1.Checked = true;
            listViewItem1.StateImageIndex = 1;
            this.MultData_listView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.MultData_listView.Location = new System.Drawing.Point(353, 10);
            this.MultData_listView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MultData_listView.Name = "MultData_listView";
            this.MultData_listView.Size = new System.Drawing.Size(987, 196);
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
            this.Ipaddress_Convert_Data.Width = 131;
            // 
            // port
            // 
            this.port.Text = "端口";
            // 
            // result
            // 
            this.result.Text = "成敗";
            this.result.Width = 55;
            // 
            // fail_reason
            // 
            this.fail_reason.Text = "原因(如果有)";
            this.fail_reason.Width = 248;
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
            this.ClearButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.ClearButton.Location = new System.Drawing.Point(235, 164);
            this.ClearButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(113, 44);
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
            this.StatusStrip.Location = new System.Drawing.Point(0, 218);
            this.StatusStrip.Name = "StatusStrip";
            this.StatusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.StatusStrip.Size = new System.Drawing.Size(1355, 31);
            this.StatusStrip.TabIndex = 18;
            this.StatusStrip.Text = "statusStrip1";
            // 
            // Status_Bar_Button
            // 
            this.Status_Bar_Button.Name = "Status_Bar_Button";
            this.Status_Bar_Button.Size = new System.Drawing.Size(180, 25);
            this.Status_Bar_Button.Text = "Status_Bar_Button";
            this.Status_Bar_Button.TextChanged += new System.EventHandler(this.Status_Bar_Button_TextChanged);
            // 
            // Status_bar_separate
            // 
            this.Status_bar_separate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Status_bar_separate.Name = "Status_bar_separate";
            this.Status_bar_separate.Size = new System.Drawing.Size(17, 25);
            this.Status_bar_separate.Text = "|";
            // 
            // Status_Bar_FunctionReturn
            // 
            this.Status_Bar_FunctionReturn.Name = "Status_Bar_FunctionReturn";
            this.Status_Bar_FunctionReturn.Size = new System.Drawing.Size(199, 25);
            this.Status_Bar_FunctionReturn.Text = "Status_Bar_Function";
            this.Status_Bar_FunctionReturn.TextChanged += new System.EventHandler(this.Status_Bar_FunctionReturn_TextChanged);
            // 
            // Status_bar_separate2
            // 
            this.Status_bar_separate2.Name = "Status_bar_separate2";
            this.Status_bar_separate2.Size = new System.Drawing.Size(17, 25);
            this.Status_bar_separate2.Text = "|";
            // 
            // Status_Bar_RunStatus
            // 
            this.Status_Bar_RunStatus.Name = "Status_Bar_RunStatus";
            this.Status_Bar_RunStatus.Size = new System.Drawing.Size(106, 25);
            this.Status_Bar_RunStatus.Text = "RunStatus";
            this.Status_Bar_RunStatus.TextChanged += new System.EventHandler(this.Status_Bar_RunStatus_TextChanged);
            // 
            // Status_bar_separate3
            // 
            this.Status_bar_separate3.Name = "Status_bar_separate3";
            this.Status_bar_separate3.Size = new System.Drawing.Size(17, 25);
            this.Status_bar_separate3.Text = "|";
            // 
            // Stop_Button
            // 
            this.Stop_Button.Font = new System.Drawing.Font("新細明體", 12F);
            this.Stop_Button.Location = new System.Drawing.Point(121, 164);
            this.Stop_Button.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Stop_Button.Name = "Stop_Button";
            this.Stop_Button.Size = new System.Drawing.Size(108, 44);
            this.Stop_Button.TabIndex = 19;
            this.Stop_Button.Text = "停止作業";
            this.Stop_Button.UseVisualStyleBackColor = true;
            this.Stop_Button.Click += new System.EventHandler(this.Stop_Button_Click);
            // 
            // PortTestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1355, 249);
            this.Controls.Add(this.Stop_Button);
            this.Controls.Add(this.StatusStrip);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.MultData_listView);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Delay_textBox);
            this.Controls.Add(this.IPtextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Multiple_To_textbox);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.Multiple_Form_textbox);
            this.Controls.Add(this.SinglePorttextBox);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "PortTestForm";
            this.Text = "端口測試工具";
            this.StatusStrip.ResumeLayout(false);
            this.StatusStrip.PerformLayout();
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
    }
}