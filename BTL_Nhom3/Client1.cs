using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_Nhom3
{
    public partial class Client1 : Form
    {
        TcpClient client;
        NetworkStream stream;

        Dictionary<string, string> fileMap = new Dictionary<string, string>();

        string savePath = "";

        const string SERVER_IP = "127.0.0.1";
        const int SERVER_PORT = 5000;

        bool isConnected = false;

        StringBuilder sb = new StringBuilder();

        string keyword = "";

        public Client1()
        {
            InitializeComponent();
        }
        //================== Thiết kế giao diện =================
       

        // ================= RECEIVE =================
        void ReceiveData()
        {
            byte[] buffer = new byte[4096];

            try
            {
                while (true)
                {
                    int bytes = stream.Read(buffer, 0, buffer.Length);
                    if (bytes == 0) throw new Exception();

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytes));

                    while (sb.ToString().Contains("\n"))
                    {
                        string full = sb.ToString();
                        int idx = full.IndexOf('\n');

                        string msg = full.Substring(0, idx);
                        sb.Remove(0, idx + 1);

                        if (msg.StartsWith("FILE|"))
                            ReceiveFile(msg);
                        else
                            HandleMessage(msg);
                    }
                }
            }
            catch
            {
                HandleDisconnect();
            }
        }

        void HandleDisconnect()
        {
            ResetConnection();

            Invoke(new Action(() =>
            {
                label_status.Text = "Disconnected";
                label_status.ForeColor = Color.Red;
                BT_Connected.Enabled = true;
            }));
        }

        // ================= HANDLE =================
        void HandleMessage(string msg)
        {
            string[] p = msg.Split('|');

            switch (p[0])
            {
                case "CLEAR":
                    Invoke(new Action(() => LB_Result.Items.Clear()));
                    break;

                case "RESULT":
                    Invoke(new Action(() =>
                    {
                        string file = p[1].Trim();
                        string owner = p[2];

                        string item = file + " - " + owner;

                        if (string.IsNullOrEmpty(keyword) || file.ToLower().Contains(keyword))
                        {
                            if (!LB_Result.Items.Contains(item))
                                LB_Result.Items.Add(item);
                        }
                    }));
                    break;

                case "SEND_FILE":
                    SendFile(p);
                    break;
            }
        }

        // ================= SEND FILE =================
        void SendFile(string[] p)
        {
            string file = p[1];

            if (!fileMap.ContainsKey(file)) return;
            if (!File.Exists(fileMap[file])) return;

            byte[] data = File.ReadAllBytes(fileMap[file]);

            Send("FILE|" + file + "|" + data.Length);
            stream.Write(data, 0, data.Length);
        }

        // ================= RECEIVE FILE =================
        void ReceiveFile(string msg)
        {
            string[] p = msg.Split('|');

            string fileName = p[1];
            int size = int.Parse(p[2]);

            byte[] data = new byte[size];
            int total = 0;

            while (total < size)
            {
                int read = stream.Read(data, total, size - total);
                if (read == 0) return;

                total += read;
            }

            File.WriteAllBytes(savePath, data);

            Invoke(new Action(() =>
            {
                MessageBox.Show("Đã tải xong: " + fileName);
            }));
        }

        // ================= SEND =================
        void Send(string msg)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(msg + "\n");
                stream.Write(data, 0, data.Length);
            }
            catch { }
        }

        private void Client1_Load(object sender, EventArgs e)
        {
            LB_IP.Text = "IP: " + SERVER_IP;
            LB_Port.Text = "Port: " + SERVER_PORT;

            label_status.Text = "Disconnected";
            label_status.ForeColor = Color.Red;
        }


        private void BT_Connected_Click(object sender, EventArgs e)
        {
            if (isConnected) return;

            ResetConnection();

            try
            {
                client = new TcpClient();
                

                client.Connect(SERVER_IP, SERVER_PORT); 

                stream = client.GetStream();
                isConnected = true;

                label_status.Text = "Connected";
                label_status.ForeColor = Color.Green;
                BT_Connected.Enabled = false;

                Thread t = new Thread(ReceiveData);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                ResetConnection();

                label_status.Text = "Connect Failed";
                label_status.ForeColor = Color.Red;

                MessageBox.Show("Không thể kết nối!\n\n" + ex.Message);
            }
        }

        void ResetConnection()
        {
            try
            {
                stream?.Close();
                client?.Close();
            }
            catch { }

            stream = null;
            client = null;
            isConnected = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void BT_Upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in ofd.FileNames)
                {
                    string name = Path.GetFileName(file);

                    if (fileMap.ContainsKey(name))
                    {
                        DialogResult result = MessageBox.Show(
                            $"File \"{name}\" đã tồn tại.\nBạn có muốn ghi đè không?",
                            "Xác nhận",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (result == DialogResult.No)
                            continue;
                    }

                    fileMap[name] = file;

                    if (!LB_MyFile.Items.Contains(name))
                        LB_MyFile.Items.Add(name);

                    Send("SHARE|" + name);
                }
            }
        }


        private void BT_Dowload_Click(object sender, EventArgs e)
        {
            if (LB_Result.SelectedItem == null) return;

            string selected = LB_Result.SelectedItem.ToString();
            string[] p = selected.Split(new[] { " - " }, StringSplitOptions.None);

            string fileName = p[0].Trim();
            string owner = p[1].Trim();

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = fileName;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                savePath = sfd.FileName;
                Send("DOWNLOAD|" + owner + "|" + fileName);
            }
        }

        private void BT_Delete_Click(object sender, EventArgs e)
        {
            if (LB_MyFile.SelectedItem == null) return;

            string fileName = LB_MyFile.SelectedItem.ToString();

            LB_MyFile.Items.Remove(fileName);
            fileMap.Remove(fileName);

            Send("UNSHARE|" + fileName);

        }

        private void BT_Search_Click(object sender, EventArgs e)
        {
            keyword = TB_Search.Text.Trim().ToLower();

            LB_Result.Items.Clear();
            Send("SEARCH|" + keyword);
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void saveFileDialog1_FileOk_1(object sender, CancelEventArgs e)
        {

        }
        private void Client1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                stream?.Close();
                client?.Close();
            }
            catch { }

            BT_Connected.Enabled = true;
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void ConnectPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

