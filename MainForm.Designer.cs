using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HashTable_SAOD
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbConsole = new TextBox();
            tbCoeff1 = new TextBox();
            tbCoeff2 = new TextBox();
            tbCoeff3 = new TextBox();
            tbCoeff4 = new TextBox();
            tbCoeff5 = new TextBox();
            btnReadFile = new Button();
            btnTableInit = new Button();
            pnlChart = new Panel();
            cbExtendable = new CheckBox();
            tbSize = new TextBox();
            label1 = new Label();
            lblInfo = new Label();
            btnRandCoeff = new Button();
            gbFind = new GroupBox();
            tbFound = new TextBox();
            tbPhone = new TextBox();
            btnFind = new Button();
            gbFind.SuspendLayout();
            SuspendLayout();
            // 
            // tbConsole
            // 
            tbConsole.Location = new Point(12, 13);
            tbConsole.Margin = new Padding(3, 4, 3, 4);
            tbConsole.Multiline = true;
            tbConsole.Name = "tbConsole";
            tbConsole.ScrollBars = ScrollBars.Vertical;
            tbConsole.Size = new Size(263, 277);
            tbConsole.TabIndex = 1;
            // 
            // tbCoeff1
            // 
            tbCoeff1.Location = new Point(11, 298);
            tbCoeff1.Margin = new Padding(3, 4, 3, 4);
            tbCoeff1.Name = "tbCoeff1";
            tbCoeff1.Size = new Size(69, 27);
            tbCoeff1.TabIndex = 3;
            tbCoeff1.Text = "1";
            tbCoeff1.TextChanged += settings_Changed;
            // 
            // tbCoeff2
            // 
            tbCoeff2.Location = new Point(86, 298);
            tbCoeff2.Margin = new Padding(3, 4, 3, 4);
            tbCoeff2.Name = "tbCoeff2";
            tbCoeff2.Size = new Size(69, 27);
            tbCoeff2.TabIndex = 4;
            tbCoeff2.Text = "2";
            tbCoeff2.TextChanged += settings_Changed;
            // 
            // tbCoeff3
            // 
            tbCoeff3.Location = new Point(161, 298);
            tbCoeff3.Margin = new Padding(3, 4, 3, 4);
            tbCoeff3.Name = "tbCoeff3";
            tbCoeff3.Size = new Size(69, 27);
            tbCoeff3.TabIndex = 5;
            tbCoeff3.Text = "3";
            tbCoeff3.TextChanged += settings_Changed;
            // 
            // tbCoeff4
            // 
            tbCoeff4.Location = new Point(236, 298);
            tbCoeff4.Margin = new Padding(3, 4, 3, 4);
            tbCoeff4.Name = "tbCoeff4";
            tbCoeff4.Size = new Size(69, 27);
            tbCoeff4.TabIndex = 6;
            tbCoeff4.Text = "1";
            tbCoeff4.TextChanged += settings_Changed;
            // 
            // tbCoeff5
            // 
            tbCoeff5.Location = new Point(311, 298);
            tbCoeff5.Margin = new Padding(3, 4, 3, 4);
            tbCoeff5.Name = "tbCoeff5";
            tbCoeff5.Size = new Size(69, 27);
            tbCoeff5.TabIndex = 7;
            tbCoeff5.Text = "2";
            tbCoeff5.TextChanged += settings_Changed;
            // 
            // btnReadFile
            // 
            btnReadFile.Location = new Point(11, 438);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(132, 29);
            btnReadFile.TabIndex = 12;
            btnReadFile.Text = "Read File";
            btnReadFile.UseVisualStyleBackColor = true;
            btnReadFile.Click += btnReadFile_Click;
            // 
            // btnTableInit
            // 
            btnTableInit.BackColor = Color.IndianRed;
            btnTableInit.Location = new Point(11, 403);
            btnTableInit.Name = "btnTableInit";
            btnTableInit.Size = new Size(132, 29);
            btnTableInit.TabIndex = 13;
            btnTableInit.Text = "Init hash-table";
            btnTableInit.UseVisualStyleBackColor = false;
            btnTableInit.Click += btnTableInit_Click;
            // 
            // pnlChart
            // 
            pnlChart.Location = new Point(537, 13);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(988, 543);
            pnlChart.TabIndex = 14;
            // 
            // cbExtendable
            // 
            cbExtendable.AutoSize = true;
            cbExtendable.Location = new Point(14, 369);
            cbExtendable.Name = "cbExtendable";
            cbExtendable.Size = new Size(119, 24);
            cbExtendable.TabIndex = 15;
            cbExtendable.Text = "Is Extendable";
            cbExtendable.UseVisualStyleBackColor = true;
            cbExtendable.CheckedChanged += settings_Changed;
            // 
            // tbSize
            // 
            tbSize.Location = new Point(165, 336);
            tbSize.Name = "tbSize";
            tbSize.Size = new Size(103, 27);
            tbSize.TabIndex = 16;
            tbSize.TextChanged += settings_Changed;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 339);
            label1.Name = "label1";
            label1.Size = new Size(148, 20);
            label1.TabIndex = 17;
            label1.Text = "Count of buckets (N):";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(11, 489);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(50, 20);
            lblInfo.TabIndex = 18;
            lblInfo.Text = "label2";
            // 
            // btnRandCoeff
            // 
            btnRandCoeff.Location = new Point(386, 297);
            btnRandCoeff.Name = "btnRandCoeff";
            btnRandCoeff.Size = new Size(94, 29);
            btnRandCoeff.TabIndex = 19;
            btnRandCoeff.Text = "Random";
            btnRandCoeff.UseVisualStyleBackColor = true;
            btnRandCoeff.Click += btnRandCoeff_Click;
            // 
            // gbFind
            // 
            gbFind.Controls.Add(tbFound);
            gbFind.Controls.Add(tbPhone);
            gbFind.Controls.Add(btnFind);
            gbFind.Enabled = false;
            gbFind.Location = new Point(281, 13);
            gbFind.Name = "gbFind";
            gbFind.Size = new Size(250, 185);
            gbFind.TabIndex = 20;
            gbFind.TabStop = false;
            gbFind.Text = "Find Element";
            // 
            // tbFound
            // 
            tbFound.Location = new Point(6, 86);
            tbFound.Multiline = true;
            tbFound.Name = "tbFound";
            tbFound.Size = new Size(225, 91);
            tbFound.TabIndex = 2;
            // 
            // tbPhone
            // 
            tbPhone.Location = new Point(6, 26);
            tbPhone.Name = "tbPhone";
            tbPhone.Size = new Size(125, 27);
            tbPhone.TabIndex = 1;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(137, 26);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(94, 29);
            btnFind.TabIndex = 0;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1553, 600);
            Controls.Add(gbFind);
            Controls.Add(btnRandCoeff);
            Controls.Add(lblInfo);
            Controls.Add(label1);
            Controls.Add(tbSize);
            Controls.Add(cbExtendable);
            Controls.Add(pnlChart);
            Controls.Add(btnTableInit);
            Controls.Add(btnReadFile);
            Controls.Add(tbCoeff5);
            Controls.Add(tbCoeff4);
            Controls.Add(tbCoeff3);
            Controls.Add(tbCoeff2);
            Controls.Add(tbCoeff1);
            Controls.Add(tbConsole);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            gbFind.ResumeLayout(false);
            gbFind.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox tbConsole;
        private TextBox tbCoeff1;
        private TextBox tbCoeff2;
        private TextBox tbCoeff3;
        private TextBox tbCoeff4;
        private TextBox tbCoeff5;
        private Button btnReadFile;
        private Button btnTableInit;
        private Panel pnlChart;
        private CheckBox cbExtendable;
        private TextBox tbSize;
        private Label label1;
        private Label lblInfo;
        private Button btnRandCoeff;
        private GroupBox gbFind;
        private Button btnFind;
        private TextBox tbPhone;
        private TextBox tbFound;
    }
}

