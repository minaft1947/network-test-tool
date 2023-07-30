namespace NewPingTool
{
    partial class Form2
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.SinglePorttextBox = new System.Windows.Forms.TextBox();
            this.Multiple_Form_textbox = new System.Windows.Forms.TextBox();
            this.StartButton = new System.Windows.Forms.Button();
            this.Multiple_To_textbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.IPtextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label_state = new System.Windows.Forms.Label();
            this.Delay_textBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.MultData_listView = new System.Windows.Forms.ListView();
            this.time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Ipaddress_Data = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.port = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.fail_reason = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MuitTimer = new System.Windows.Forms.Timer(this.components);
            this.MuitTimerRef = new System.Windows.Forms.Timer(this.components);
            this.ClearButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox1.Location = new System.Drawing.Point(10, 43);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(79, 19);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "單端口: ";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox2.Location = new System.Drawing.Point(10, 74);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(79, 19);
            this.checkBox2.TabIndex = 3;
            this.checkBox2.Text = "多端口: ";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // SinglePorttextBox
            // 
            this.SinglePorttextBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.SinglePorttextBox.Location = new System.Drawing.Point(91, 40);
            this.SinglePorttextBox.Name = "SinglePorttextBox";
            this.SinglePorttextBox.ReadOnly = true;
            this.SinglePorttextBox.Size = new System.Drawing.Size(156, 27);
            this.SinglePorttextBox.TabIndex = 4;
            // 
            // Multiple_Form_textbox
            // 
            this.Multiple_Form_textbox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Multiple_Form_textbox.Location = new System.Drawing.Point(83, 69);
            this.Multiple_Form_textbox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Multiple_Form_textbox.Name = "Multiple_Form_textbox";
            this.Multiple_Form_textbox.ReadOnly = true;
            this.Multiple_Form_textbox.Size = new System.Drawing.Size(74, 27);
            this.Multiple_Form_textbox.TabIndex = 5;
            // 
            // StartButton
            // 
            this.StartButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.StartButton.Location = new System.Drawing.Point(9, 162);
            this.StartButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(118, 35);
            this.StartButton.TabIndex = 6;
            this.StartButton.Text = "開始測試";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // Multiple_To_textbox
            // 
            this.Multiple_To_textbox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Multiple_To_textbox.Location = new System.Drawing.Point(177, 70);
            this.Multiple_To_textbox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Multiple_To_textbox.Name = "Multiple_To_textbox";
            this.Multiple_To_textbox.ReadOnly = true;
            this.Multiple_To_textbox.Size = new System.Drawing.Size(70, 27);
            this.Multiple_To_textbox.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(161, 74);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(15, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "~";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("新細明體", 11F);
            this.label2.Location = new System.Drawing.Point(12, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 9;
            this.label2.Text = "IP位置: ";
            // 
            // IPtextBox
            // 
            this.IPtextBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.IPtextBox.Location = new System.Drawing.Point(73, 12);
            this.IPtextBox.Name = "IPtextBox";
            this.IPtextBox.Size = new System.Drawing.Size(174, 27);
            this.IPtextBox.TabIndex = 10;
            this.IPtextBox.Text = "127.0.0.1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("新細明體", 12F);
            this.label3.Location = new System.Drawing.Point(7, 137);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "目前狀態: ";
            // 
            // label_state
            // 
            this.label_state.AutoSize = true;
            this.label_state.Font = new System.Drawing.Font("新細明體", 12F);
            this.label_state.Location = new System.Drawing.Point(80, 137);
            this.label_state.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_state.Name = "label_state";
            this.label_state.Size = new System.Drawing.Size(167, 16);
            this.label_state.TabIndex = 12;
            this.label_state.Text = "等待配置並開始作業....";
            // 
            // Delay_textBox
            // 
            this.Delay_textBox.Font = new System.Drawing.Font("新細明體", 12F);
            this.Delay_textBox.Location = new System.Drawing.Point(83, 100);
            this.Delay_textBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Delay_textBox.Name = "Delay_textBox";
            this.Delay_textBox.Size = new System.Drawing.Size(164, 27);
            this.Delay_textBox.TabIndex = 14;
            this.Delay_textBox.Text = "1000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("新細明體", 12F);
            this.label4.Location = new System.Drawing.Point(9, 106);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "等待時間:";
            // 
            // MultData_listView
            // 
            this.MultData_listView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.time,
            this.Ipaddress_Data,
            this.port,
            this.result,
            this.fail_reason});
            this.MultData_listView.Font = new System.Drawing.Font("新細明體", 12F);
            this.MultData_listView.HideSelection = false;
            this.MultData_listView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.MultData_listView.Location = new System.Drawing.Point(252, 8);
            this.MultData_listView.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MultData_listView.Name = "MultData_listView";
            this.MultData_listView.Size = new System.Drawing.Size(571, 189);
            this.MultData_listView.TabIndex = 16;
            this.MultData_listView.UseCompatibleStateImageBehavior = false;
            this.MultData_listView.View = System.Windows.Forms.View.Details;
            // 
            // time
            // 
            this.time.Text = "時間";
            this.time.Width = 110;
            // 
            // Ipaddress_Data
            // 
            this.Ipaddress_Data.Text = "目標";
            this.Ipaddress_Data.Width = 120;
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
            this.fail_reason.Width = 200;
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
            this.ClearButton.Location = new System.Drawing.Point(131, 162);
            this.ClearButton.Margin = new System.Windows.Forms.Padding(2);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(118, 35);
            this.ClearButton.TabIndex = 17;
            this.ClearButton.Text = "清除紀錄";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(833, 208);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.MultData_listView);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Delay_textBox);
            this.Controls.Add(this.label_state);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.IPtextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Multiple_To_textbox);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.Multiple_Form_textbox);
            this.Controls.Add(this.SinglePorttextBox);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.Text = "端口測試工具";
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
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_state;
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
    }
}