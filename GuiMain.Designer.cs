
using System;

namespace PromTrainer
{
    partial class GuiMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GuiMain));
            panel1 = new Panel();
            label1 = new Label();
            l_GameStatus = new Label();
            btn_StopGame = new Button();
            btn_NewGame = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            pbox_Promi = new PictureBox();
            l_WerIstDas = new Label();
            txtBox_AnswerInput = new TextBox();
            btn_GiveAnswer = new Button();
            l_BottomResult = new Label();
            btn_ImageSwap = new Button();
            pbox_Joker = new PictureBox();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbox_Promi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbox_Joker).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1264, 57);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Harlow Solid Italic", 36F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(209, 3);
            label1.Margin = new Padding(3, 20, 3, 3);
            label1.Name = "label1";
            label1.Size = new Size(1052, 57);
            label1.TabIndex = 0;
            label1.Text = "Promi-Trainer";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // l_GameStatus
            // 
            l_GameStatus.BackColor = Color.Transparent;
            l_GameStatus.Font = new Font("Segoe UI Semibold", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            l_GameStatus.ForeColor = Color.FromArgb(64, 64, 64);
            l_GameStatus.Location = new Point(23, 223);
            l_GameStatus.Name = "l_GameStatus";
            l_GameStatus.Size = new Size(187, 212);
            l_GameStatus.TabIndex = 1;
            l_GameStatus.Text = "Spielstatus";
            l_GameStatus.TextAlign = ContentAlignment.TopCenter;
            l_GameStatus.Visible = false;
            // 
            // btn_StopGame
            // 
            btn_StopGame.BackColor = Color.MediumSlateBlue;
            btn_StopGame.Enabled = false;
            btn_StopGame.Font = new Font("Segoe UI", 10F);
            btn_StopGame.Location = new Point(20, 132);
            btn_StopGame.Name = "btn_StopGame";
            btn_StopGame.Size = new Size(190, 40);
            btn_StopGame.TabIndex = 2;
            btn_StopGame.Text = "Beenden";
            btn_StopGame.UseVisualStyleBackColor = false;
            btn_StopGame.Click += Btn_StopGame_Click;
            // 
            // btn_NewGame
            // 
            btn_NewGame.BackColor = Color.FromArgb(255, 128, 128);
            btn_NewGame.Enabled = false;
            btn_NewGame.Font = new Font("Segoe UI", 10F);
            btn_NewGame.Location = new Point(20, 66);
            btn_NewGame.Name = "btn_NewGame";
            btn_NewGame.Size = new Size(190, 56);
            btn_NewGame.TabIndex = 0;
            btn_NewGame.Text = "Neues Spiel";
            btn_NewGame.UseVisualStyleBackColor = false;
            btn_NewGame.Click += Btn_NewGame_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(pbox_Promi, 0, 0);
            tableLayoutPanel1.Controls.Add(l_WerIstDas, 0, 1);
            tableLayoutPanel1.Location = new Point(229, 63);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(1055, 550);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // pbox_Promi
            // 
            pbox_Promi.BackColor = Color.Black;
            pbox_Promi.Dock = DockStyle.Fill;
            pbox_Promi.Image = Properties.Resources._0_ClarkG;
            pbox_Promi.InitialImage = Properties.Resources._0_ClarkG;
            pbox_Promi.Location = new Point(3, 3);
            pbox_Promi.Name = "pbox_Promi";
            pbox_Promi.Size = new Size(1049, 489);
            pbox_Promi.SizeMode = PictureBoxSizeMode.Zoom;
            pbox_Promi.TabIndex = 0;
            pbox_Promi.TabStop = false;
            // 
            // l_WerIstDas
            // 
            l_WerIstDas.Anchor = AnchorStyles.None;
            l_WerIstDas.AutoSize = true;
            l_WerIstDas.BackColor = Color.Black;
            l_WerIstDas.FlatStyle = FlatStyle.Popup;
            l_WerIstDas.Font = new Font("Segoe UI", 14F);
            l_WerIstDas.ForeColor = Color.FloralWhite;
            l_WerIstDas.Location = new Point(471, 510);
            l_WerIstDas.Name = "l_WerIstDas";
            l_WerIstDas.Size = new Size(113, 25);
            l_WerIstDas.TabIndex = 1;
            l_WerIstDas.Text = "Wer ist das?";
            l_WerIstDas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtBox_AnswerInput
            // 
            txtBox_AnswerInput.Anchor = AnchorStyles.Bottom;
            txtBox_AnswerInput.BackColor = Color.FloralWhite;
            txtBox_AnswerInput.BorderStyle = BorderStyle.FixedSingle;
            txtBox_AnswerInput.Enabled = false;
            txtBox_AnswerInput.Font = new Font("Segoe UI", 14F);
            txtBox_AnswerInput.ForeColor = Color.Black;
            txtBox_AnswerInput.Location = new Point(485, 621);
            txtBox_AnswerInput.Name = "txtBox_AnswerInput";
            txtBox_AnswerInput.PlaceholderText = "Name eingeben";
            txtBox_AnswerInput.Size = new Size(541, 32);
            txtBox_AnswerInput.TabIndex = 3;
            txtBox_AnswerInput.TextAlign = HorizontalAlignment.Center;
            txtBox_AnswerInput.WordWrap = false;
            txtBox_AnswerInput.KeyDown += TxtBoxAnswerInput_KeyDown;
            // 
            // btn_GiveAnswer
            // 
            btn_GiveAnswer.Anchor = AnchorStyles.Bottom;
            btn_GiveAnswer.BackColor = Color.Transparent;
            btn_GiveAnswer.Enabled = false;
            btn_GiveAnswer.FlatStyle = FlatStyle.Flat;
            btn_GiveAnswer.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_GiveAnswer.ForeColor = Color.FromArgb(64, 64, 64);
            btn_GiveAnswer.Location = new Point(1048, 621);
            btn_GiveAnswer.Name = "btn_GiveAnswer";
            btn_GiveAnswer.Size = new Size(143, 32);
            btn_GiveAnswer.TabIndex = 4;
            btn_GiveAnswer.Text = "Antwort geben";
            btn_GiveAnswer.UseVisualStyleBackColor = false;
            btn_GiveAnswer.Click += Btn_GiveAnswer_Click;
            // 
            // l_BottomResult
            // 
            l_BottomResult.Anchor = AnchorStyles.Bottom;
            l_BottomResult.BackColor = Color.Black;
            l_BottomResult.FlatStyle = FlatStyle.Popup;
            l_BottomResult.Font = new Font("Segoe UI", 14F);
            l_BottomResult.ForeColor = Color.FloralWhite;
            l_BottomResult.Location = new Point(318, 661);
            l_BottomResult.Margin = new Padding(50, 0, 50, 0);
            l_BottomResult.Name = "l_BottomResult";
            l_BottomResult.Size = new Size(873, 32);
            l_BottomResult.TabIndex = 0;
            l_BottomResult.Text = "was? hä?";
            l_BottomResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_ImageSwap
            // 
            btn_ImageSwap.Anchor = AnchorStyles.Bottom;
            btn_ImageSwap.BackColor = Color.Transparent;
            btn_ImageSwap.Enabled = false;
            btn_ImageSwap.FlatStyle = FlatStyle.Flat;
            btn_ImageSwap.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_ImageSwap.ForeColor = Color.FromArgb(64, 64, 64);
            btn_ImageSwap.Location = new Point(318, 621);
            btn_ImageSwap.Name = "btn_ImageSwap";
            btn_ImageSwap.Size = new Size(143, 32);
            btn_ImageSwap.TabIndex = 5;
            btn_ImageSwap.Text = "Bildwechsel";
            btn_ImageSwap.UseVisualStyleBackColor = false;
            btn_ImageSwap.Click += Btn_ImageSwap_Click;
            // 
            // pbox_Joker
            // 
            pbox_Joker.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pbox_Joker.BackgroundImageLayout = ImageLayout.None;
            pbox_Joker.Image = Properties.Resources.joker;
            pbox_Joker.Location = new Point(81, 448);
            pbox_Joker.Name = "pbox_Joker";
            pbox_Joker.Size = new Size(68, 75);
            pbox_Joker.SizeMode = PictureBoxSizeMode.StretchImage;
            pbox_Joker.TabIndex = 6;
            pbox_Joker.TabStop = false;
            pbox_Joker.Visible = false;
            pbox_Joker.Click += Pbox_Joker_Click;
            // 
            // GuiMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImage = Properties.Resources.wallpaper_prom1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1304, 701);
            Controls.Add(pbox_Joker);
            Controls.Add(btn_ImageSwap);
            Controls.Add(btn_NewGame);
            Controls.Add(btn_StopGame);
            Controls.Add(l_GameStatus);
            Controls.Add(l_BottomResult);
            Controls.Add(btn_GiveAnswer);
            Controls.Add(txtBox_AnswerInput);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1320, 740);
            Name = "GuiMain";
            Padding = new Padding(20, 0, 20, 20);
            SizeGripStyle = SizeGripStyle.Show;
            Text = "Promi-Trainer • 1.1 • [2025-02-25]  • © by martin & romi";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbox_Promi).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbox_Joker).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_NewGame;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.PictureBox pbox_Promi;
        private System.Windows.Forms.Label l_WerIstDas;
        private System.Windows.Forms.TextBox txtBox_AnswerInput;
        private System.Windows.Forms.Button btn_GiveAnswer;
        private System.Windows.Forms.Label l_BottomResult;
        private System.Windows.Forms.Label l_GameStatus;
        private System.Windows.Forms.Button btn_StopGame;
        private Button btn_ImageSwap;
        private PictureBox pbox_Joker;
    }
}