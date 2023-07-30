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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.SinglePorttextBox = new System.Windows.Forms.TextBox();
            this.MultipleTextBox1 = new System.Windows.Forms.TextBox();
            this.StartButton = new System.Windows.Forms.Button();
            this.MultipleTextBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.IPtextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("新細明體", 11F);
            this.checkBox1.Location = new System.Drawing.Point(16, 60);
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
            this.checkBox2.Location = new System.Drawing.Point(16, 102);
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
            this.SinglePorttextBox.Location = new System.Drawing.Point(129, 56);
            this.SinglePorttextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.SinglePorttextBox.Name = "SinglePorttextBox";
            this.SinglePorttextBox.ReadOnly = true;
            this.SinglePorttextBox.Size = new System.Drawing.Size(187, 31);
            this.SinglePorttextBox.TabIndex = 4;
            // 
            // MultipleTextBox1
            // 
            this.MultipleTextBox1.Font = new System.Drawing.Font("新細明體", 12F);
            this.MultipleTextBox1.Location = new System.Drawing.Point(129, 99);
            this.MultipleTextBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MultipleTextBox1.Name = "MultipleTextBox1";
            this.MultipleTextBox1.ReadOnly = true;
            this.MultipleTextBox1.Size = new System.Drawing.Size(75, 31);
            this.MultipleTextBox1.TabIndex = 5;
            // 
            // StartButton
            // 
            this.StartButton.Font = new System.Drawing.Font("新細明體", 12F);
            this.StartButton.Location = new System.Drawing.Point(16, 140);
            this.StartButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(301, 55);
            this.StartButton.TabIndex = 6;
            this.StartButton.Text = "開始測試";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // MultipleTextBox2
            // 
            this.MultipleTextBox2.Font = new System.Drawing.Font("新細明體", 12F);
            this.MultipleTextBox2.Location = new System.Drawing.Point(241, 99);
            this.MultipleTextBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MultipleTextBox2.Name = "MultipleTextBox2";
            this.MultipleTextBox2.ReadOnly = true;
            this.MultipleTextBox2.Size = new System.Drawing.Size(75, 31);
            this.MultipleTextBox2.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 11F);
            this.label1.Location = new System.Drawing.Point(213, 104);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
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
            this.IPtextBox.ReadOnly = true;
            this.IPtextBox.Size = new System.Drawing.Size(219, 31);
            this.IPtextBox.TabIndex = 10;
            this.IPtextBox.Text = "127.0.0.1";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 211);
            this.Controls.Add(this.IPtextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MultipleTextBox2);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.MultipleTextBox1);
            this.Controls.Add(this.SinglePorttextBox);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form2";
            this.Text = "本機端口測試";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.TextBox SinglePorttextBox;
        private System.Windows.Forms.TextBox MultipleTextBox1;
        private System.Windows.Forms.Button StartButton;
        private System.Windows.Forms.TextBox MultipleTextBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox IPtextBox;
    }
}