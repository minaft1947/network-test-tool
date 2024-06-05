using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using YamlDotNet.Core.Tokens;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewPingTool
{
    public partial class TracertTestForm : Form
    {
        string Command;
        string locate;
        string d;
        string h;
        string j;
        string W;
        string R;
        string S;
        string IPv4;
        string IPv6;
        string exit;
        Color info = Color.RoyalBlue; //淡藍色
        Color Normal = Color.ForestGreen; //綠色
        Color Warn = Color.DarkGoldenrod; //黃色
        Color Error = Color.Crimson; //紅色
        Color SeriousError = Color.DarkRed; //深紅
        public TracertTestForm(string IPaddRess)
        {
            InitializeComponent();
            locate = IPaddRess;
            IPtextBox.Text = IPaddRess; //將IPtextBox.Text設定為從From1傳過來的資料
            Status_Bar_Button.Text = "當前沒有作業正在被執行...";
            Status_Bar_RunStatus.Text = "當前沒有正在執行的階段...";
        }

        private void ResetAll_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            d = string.Empty;
            h = string.Empty;
            j = string.Empty;
            W = string.Empty;
            R = string.Empty;
            S = string.Empty;
            IPv4 = string.Empty;
            IPv6 = string.Empty;
            d_checkBox.Checked = false;
            h_checkBox.Checked = false;
            j_checkBox.Checked = false;
            w_checkBox.Checked = false;
            R_checkBox.Checked = false;
            S_checkBox.Checked = false;
            IPv4_checkBox.Checked = false;
            IPv6_checkBox.Checked = false;
            IPtextBox.Text = locate;
            ChangeStatus("已設定!", info, "已將所有的選項與值回到預設值!",info);
        }

        private void TracertTestForm_Load(object sender, EventArgs e)
        {
            d = string.Empty;
            h = string.Empty;
            j = string.Empty;
            W = string.Empty;
            R = string.Empty;
            S = string.Empty;
            IPv4 = string.Empty;
            IPv6 = string.Empty;
        }
        public void ChangeStatus(string button, Color S_Button_color, string status, Color S_Status_color)
        {
            Status_Bar_Button.Text = button;
            Status_Bar_Button.ForeColor = S_Button_color;
            Status_Bar_RunStatus.Text = status;
            Status_Bar_RunStatus.ForeColor = S_Status_color;
            StatusStrip.Refresh();
        }

        private void d_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (d_checkBox.Checked == true) 
            {
                d = " -d";
            }
            else
            {
                d = "";
            }
        }

        private void h_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (h_checkBox.Checked == true)
            {
                h = " -h" +" " + Convert.ToInt32(ListMaxLocate_textBox.Text);
                ListMaxLocate_textBox.ReadOnly = false;
            }
            else
            {
                h = "";
                ListMaxLocate_textBox.ReadOnly = true;
            }
        }
        private void j_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (j_checkBox.Checked == true)
            {
                j = " -j" + " " + HostList_textBox.Text;
                HostList_textBox.ReadOnly = false;
            }
            else
            {
                j = "";
                HostList_textBox.ReadOnly = true;
            }
        }

        private void CommandOutput_Click(object sender, EventArgs e)
        {
            if (CheckErrorAndRefresh() == true)
            {
                ChangeStatus("請修正檢查出的錯誤!", info, "請檢察並修正錯誤後再試一次。", Warn);
            }
            else
            {
                locate = IPtextBox.Text;
                Command = "tracert" + d + h + j + W + R + S + IPv4 + IPv6 + " " + locate + exit;
                ChangeStatus("已輸出!", info, "指令已輸出到對話方塊中，請檢察。", info);
                MessageBox.Show(Command, "指令輸出瀏覽", MessageBoxButtons.OK, MessageBoxIcon.None);
            }
        }

        private void w_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (w_checkBox.Checked == true)
            {
                W = " -w" + " " + Convert.ToInt32(MaxDelay_textBox.Text);
                MaxDelay_textBox.ReadOnly = false;
            }
            else
            {
                W = "";
               MaxDelay_textBox.ReadOnly = true;
            }
        }

        private void R_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (R_checkBox.Checked == true)
            {
                R = " -R";
            }
            else
            {
                R = "";
            }
        }

        private void S_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (S_checkBox.Checked == true)
            {
                S = " -S" + " " + Srcadder_textBox.Text;
                Srcadder_textBox.ReadOnly = false;
            }
            else
            {
                S = "";
                Srcadder_textBox.ReadOnly = true;
            }
        }

        private void IPv4_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (IPv4_checkBox.Checked == true)
            {
                IPv4 = " -4";
                if (IPv6_checkBox.Checked == true || R_checkBox.Checked == true || S_checkBox.Checked == true)
                {
                    IPv6_checkBox.Checked = false;
                    R_checkBox.Checked = false;
                    S_checkBox.Checked = false;
                    ChangeStatus("以自動修正!", info, "已經自動取消與該選項相衝的選項", Warn);
                }
                IPv6_checkBox.Enabled = false;
                R_checkBox.Enabled = false;
                S_checkBox.Enabled = false;
            }
            else
            {
                IPv4 = "";
                IPv6_checkBox.Enabled = true;
                R_checkBox.Enabled = true;
                S_checkBox.Enabled = true;
            }
        }

        private void IPv6_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            if (IPv6_checkBox.Checked == true)
            {
                IPv6 = " -6";
                if (IPv4_checkBox.Checked == true || j_checkBox.Checked == true)
                {
                    IPv4_checkBox.Checked = false;
                    j_checkBox.Checked = false;
                    ChangeStatus("以自動修正!", info, "已經自動取消與該選項相衝的選項", Warn);
                }
                IPv4_checkBox.Enabled = false;
                j_checkBox.Enabled = false;
            }
            else
            {

                IPv6 = "";
                IPv4_checkBox.Enabled = true;
                j_checkBox.Enabled = true;
            }
        }

        private void Start_Processon_Click(object sender, EventArgs e)
        {
            if (CheckErrorAndRefresh() == true)
            {
                ChangeStatus("請修正檢查出的錯誤!", info, "請檢察並修正錯誤後再試一次。", Warn);
            }
            else
            {
                string arguments = "/K " + Command;
                Process.Start("CMD.exe", arguments);
                ChangeStatus("已執行!", info, "執行視窗已調出，請查閱!", info);
            }
        }

        private bool CheckErrorAndRefresh()
        {
            ChangeStatus("檢查中!", info, "正在檢查填入資料是否正確!", info);
            if (string.IsNullOrWhiteSpace(IPtextBox.Text))
            {
                MessageBox.Show("目標位置不可為空", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("發現錯誤!", Error, "請修正\"目標位置\"錯誤!", SeriousError);
                return true;
            }
            else
            {
                locate = IPtextBox.Text;
            }

            if (h_checkBox.Checked == true && string.IsNullOrWhiteSpace(ListMaxLocate_textBox.Text) || !ListMaxLocate_textBox.Text.All(char.IsDigit) || Convert.ToInt32(ListMaxLocate_textBox.Text) <= 0)
            {
                MessageBox.Show("-h 參數資料不可為空或者非正整數或小於零", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("發現錯誤!", Error, "請修正-h\"參數\"錯誤", SeriousError);
                return true;
            }
            else if (h_checkBox.Checked == true)
            {
                h = " -h" + " " + Convert.ToInt32(ListMaxLocate_textBox.Text);
                return false;
            }

            if (w_checkBox.Checked == true && string.IsNullOrWhiteSpace(MaxDelay_textBox.Text) || !MaxDelay_textBox.Text.All(char.IsDigit) || Convert.ToInt32(MaxDelay_textBox.Text) <= 0)
            {
                MessageBox.Show("-w 參數資料不可為空或者非正整數或小於零", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("發現錯誤!", Error, "請修正-w\"參數\"錯誤", SeriousError);
                return true;
            }
            else if (w_checkBox.Checked == true)
            {
                W = " -w" + " " + Convert.ToInt32(MaxDelay_textBox.Text);
                return false;
            }

            if (j_checkBox.Checked == true && string.IsNullOrWhiteSpace(HostList_textBox.Text))
            {
                MessageBox.Show("-j 參數資料不可為空", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("發現錯誤!", Error, "請修正-j\"參數\"錯誤", SeriousError);
                return true;
            }
            else if (j_checkBox.Checked == true)
            {
                j = " -j" + " " + HostList_textBox.Text;
                return false;
            }

            if (S_checkBox.Checked == true && string.IsNullOrWhiteSpace(Srcadder_textBox.Text))
            {
                MessageBox.Show("-S 參數資料不可為空", "致命錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ChangeStatus("發現錯誤!", Error, "請修正-S\"參數\"錯誤", SeriousError);
                return true;
            }
            else if (S_checkBox.Checked == true)
            {
                S = " -S" + " " + Srcadder_textBox.Text;
                return false;
            }
            

            ChangeStatus("檢查完成!", info, "資料無誤，準備執行!", info);
            Command = "tracert" + d + h + j + W + R + S + IPv4 + IPv6 + " " + locate + exit;
            return false;
        }

        private void ExitOption_ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(ExitOption_ToolStripMenuItem.Checked == true) 
            {
                ExitOption_ToolStripMenuItem.Checked = false;
                exit = "";
                return;
            }
            else
            {
                ExitOption_ToolStripMenuItem.Checked = true;
                exit = "&&pause&&exit";
            }
        }
    }
}
