namespace BTL_Nhom3
{
    partial class Client1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Client1));
            this.BT_Connected = new System.Windows.Forms.Button();
            this.BT_Upload = new System.Windows.Forms.Button();
            this.BT_Delete = new System.Windows.Forms.Button();
            this.BT_Search = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LB_MyFile = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LB_Result = new System.Windows.Forms.ListBox();
            this.BT_Dowload = new System.Windows.Forms.Button();
            this.ConnectPanel = new System.Windows.Forms.Panel();
            this.label_status = new System.Windows.Forms.Label();
            this.LB_Port = new System.Windows.Forms.Label();
            this.LB_IP = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.LB_Connect = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.ConnectPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // BT_Connected
            // 
            this.BT_Connected.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Connected.ForeColor = System.Drawing.Color.RoyalBlue;
            this.BT_Connected.Location = new System.Drawing.Point(745, 466);
            this.BT_Connected.Name = "BT_Connected";
            this.BT_Connected.Size = new System.Drawing.Size(132, 55);
            this.BT_Connected.TabIndex = 1;
            this.BT_Connected.Text = "Kết nối Server";
            this.BT_Connected.UseVisualStyleBackColor = true;
            this.BT_Connected.Click += new System.EventHandler(this.BT_Connected_Click);
            // 
            // BT_Upload
            // 
            this.BT_Upload.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Upload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BT_Upload.Location = new System.Drawing.Point(18, 387);
            this.BT_Upload.Name = "BT_Upload";
            this.BT_Upload.Size = new System.Drawing.Size(146, 55);
            this.BT_Upload.TabIndex = 2;
            this.BT_Upload.Text = "Upload";
            this.BT_Upload.UseVisualStyleBackColor = true;
            this.BT_Upload.Click += new System.EventHandler(this.BT_Upload_Click);
            // 
            // BT_Delete
            // 
            this.BT_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Delete.ForeColor = System.Drawing.Color.Red;
            this.BT_Delete.Location = new System.Drawing.Point(190, 387);
            this.BT_Delete.Name = "BT_Delete";
            this.BT_Delete.Size = new System.Drawing.Size(147, 55);
            this.BT_Delete.TabIndex = 3;
            this.BT_Delete.Text = "Delete";
            this.BT_Delete.UseVisualStyleBackColor = true;
            this.BT_Delete.Click += new System.EventHandler(this.BT_Delete_Click);
            // 
            // BT_Search
            // 
            this.BT_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Search.ForeColor = System.Drawing.Color.DarkTurquoise;
            this.BT_Search.Location = new System.Drawing.Point(16, 387);
            this.BT_Search.Name = "BT_Search";
            this.BT_Search.Size = new System.Drawing.Size(102, 55);
            this.BT_Search.TabIndex = 4;
            this.BT_Search.Text = "Search";
            this.BT_Search.UseVisualStyleBackColor = true;
            this.BT_Search.Click += new System.EventHandler(this.BT_Search_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.LB_MyFile);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.BT_Upload);
            this.panel1.Controls.Add(this.BT_Delete);
            this.panel1.Location = new System.Drawing.Point(15, 85);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(570, 520);
            this.panel1.TabIndex = 5;
            // 
            // LB_MyFile
            // 
            this.LB_MyFile.FormattingEnabled = true;
            this.LB_MyFile.ItemHeight = 17;
            this.LB_MyFile.Location = new System.Drawing.Point(18, 48);
            this.LB_MyFile.Name = "LB_MyFile";
            this.LB_MyFile.Size = new System.Drawing.Size(319, 327);
            this.LB_MyFile.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "My File";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.TB_Search);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.LB_Result);
            this.panel2.Controls.Add(this.BT_Search);
            this.panel2.Location = new System.Drawing.Point(585, 85);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(570, 520);
            this.panel2.TabIndex = 6;
            // 
            // TB_Search
            // 
            this.TB_Search.Location = new System.Drawing.Point(124, 406);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(211, 23);
            this.TB_Search.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(18, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 26);
            this.label2.TabIndex = 6;
            this.label2.Text = "Result";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // LB_Result
            // 
            this.LB_Result.FormattingEnabled = true;
            this.LB_Result.ItemHeight = 17;
            this.LB_Result.Location = new System.Drawing.Point(16, 48);
            this.LB_Result.Name = "LB_Result";
            this.LB_Result.Size = new System.Drawing.Size(319, 327);
            this.LB_Result.TabIndex = 5;
            // 
            // BT_Dowload
            // 
            this.BT_Dowload.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Dowload.ForeColor = System.Drawing.Color.Magenta;
            this.BT_Dowload.Location = new System.Drawing.Point(744, 389);
            this.BT_Dowload.Name = "BT_Dowload";
            this.BT_Dowload.Size = new System.Drawing.Size(133, 55);
            this.BT_Dowload.TabIndex = 8;
            this.BT_Dowload.Text = "Download";
            this.BT_Dowload.UseVisualStyleBackColor = true;
            this.BT_Dowload.Click += new System.EventHandler(this.BT_Dowload_Click);
            // 
            // ConnectPanel
            // 
            this.ConnectPanel.BackColor = System.Drawing.Color.SteelBlue;
            this.ConnectPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ConnectPanel.Controls.Add(this.LB_Connect);
            this.ConnectPanel.Controls.Add(this.label_status);
            this.ConnectPanel.Controls.Add(this.LB_Port);
            this.ConnectPanel.Controls.Add(this.LB_IP);
            this.ConnectPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.ConnectPanel.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConnectPanel.Location = new System.Drawing.Point(0, 0);
            this.ConnectPanel.Name = "ConnectPanel";
            this.ConnectPanel.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.ConnectPanel.Size = new System.Drawing.Size(1182, 70);
            this.ConnectPanel.TabIndex = 9;
            this.ConnectPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.ConnectPanel_Paint);
            // 
            // label_status
            // 
            this.label_status.AutoSize = true;
            this.label_status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_status.ForeColor = System.Drawing.Color.Red;
            this.label_status.Location = new System.Drawing.Point(1010, 22);
            this.label_status.Name = "label_status";
            this.label_status.Size = new System.Drawing.Size(119, 25);
            this.label_status.TabIndex = 4;
            this.label_status.Text = "Disconnected";
            // 
            // LB_Port
            // 
            this.LB_Port.AutoSize = true;
            this.LB_Port.Location = new System.Drawing.Point(750, 22);
            this.LB_Port.Name = "LB_Port";
            this.LB_Port.Size = new System.Drawing.Size(48, 23);
            this.LB_Port.TabIndex = 2;
            this.LB_Port.Text = "Port:";
            // 
            // LB_IP
            // 
            this.LB_IP.AutoSize = true;
            this.LB_IP.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_IP.ForeColor = System.Drawing.Color.White;
            this.LB_IP.Location = new System.Drawing.Point(491, 18);
            this.LB_IP.Name = "LB_IP";
            this.LB_IP.Size = new System.Drawing.Size(30, 23);
            this.LB_IP.TabIndex = 0;
            this.LB_IP.Text = "IP:";
            this.LB_IP.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog1_FileOk_1);
            // 
            // LB_Connect
            // 
            this.LB_Connect.AutoSize = true;
            this.LB_Connect.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Connect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.LB_Connect.Location = new System.Drawing.Point(28, 18);
            this.LB_Connect.Name = "LB_Connect";
            this.LB_Connect.Size = new System.Drawing.Size(161, 25);
            this.LB_Connect.TabIndex = 5;
            this.LB_Connect.Text = "Connection Panel";
            // 
            // Client1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.ConnectPanel);
            this.Controls.Add(this.BT_Dowload);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BT_Connected);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Client1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Client1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ConnectPanel.ResumeLayout(false);
            this.ConnectPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button BT_Connected;
        private System.Windows.Forms.Button BT_Upload;
        private System.Windows.Forms.Button BT_Delete;
        private System.Windows.Forms.Button BT_Search;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox LB_Result;
        private System.Windows.Forms.ListBox LB_MyFile;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Button BT_Dowload;
        private System.Windows.Forms.Panel ConnectPanel;
        private System.Windows.Forms.Label LB_IP;
        private System.Windows.Forms.Label label_status;
        private System.Windows.Forms.Label LB_Port;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label LB_Connect;
    }
}

