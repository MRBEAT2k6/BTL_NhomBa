using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BTL_Nhom3_Server
{
    class Program
    {
        static TcpListener server;
        static List<ClientInfo> clients = new List<ClientInfo>();

        static Dictionary<string, List<int>> fileIndex = new Dictionary<string, List<int>>();

        static object lockObj = new object();
        static int idCounter = 0;

        //LOG
        static List<string> logs = new List<string>();

        static void Main(string[] args)
        {
            server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Log("SERVER STARTED");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();

                ClientInfo c = new ClientInfo(client);
                c.Id = ++idCounter;

                lock (clients)
                    clients.Add(c);

                Log($"Client {c.Id} connected");

                BroadcastFileList();

                Thread t = new Thread(HandleClient);
                t.IsBackground = true;
                t.Start(c);
            }
        }

        static void HandleClient(object obj)
        {
            ClientInfo c = (ClientInfo)obj;
            NetworkStream stream = c.Stream;

            byte[] buffer = new byte[4096];
            StringBuilder sb = new StringBuilder();

            try
            {
                while (true)
                {
                    int bytes = stream.Read(buffer, 0, buffer.Length);
                    if (bytes == 0) break;

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytes));

                    while (sb.ToString().Contains("\n"))
                    {
                        string full = sb.ToString();
                        int idx = full.IndexOf('\n');

                        string msg = full.Substring(0, idx);
                        sb.Remove(0, idx + 1);

                        if (msg.StartsWith("FILE|"))
                            HandleFileFromClient(c, msg);
                        else
                            Process(c, msg);
                    }
                }
            }
            catch { }

            Log($"Client {c.Id} disconnected");

            lock (clients)
                clients.Remove(c);

            CleanupFiles(c.Id);
            BroadcastFileList();
        }

        static void Process(ClientInfo sender, string msg)
        {
            string[] p = msg.Split('|');

            switch (p[0])
            {
                case "SHARE":
                    {
                        string file = p[1];

                        Log($"Client {sender.Id} shared {file}");

                        lock (lockObj)
                        {
                            if (!fileIndex.ContainsKey(file))
                                fileIndex[file] = new List<int>();

                            if (!fileIndex[file].Contains(sender.Id))
                                fileIndex[file].Add(sender.Id);
                        }

                        BroadcastFileList();
                        break;
                    }

                case "UNSHARE":
                    {
                        string file = p[1];

                        Log($"Client {sender.Id} removed {file}");

                        lock (lockObj)
                        {
                            if (fileIndex.ContainsKey(file))
                            {
                                fileIndex[file].Remove(sender.Id);

                                if (fileIndex[file].Count == 0)
                                    fileIndex.Remove(file);
                            }
                        }

                        BroadcastFileList();
                        break;
                    }

                case "SEARCH":
                    {
                        string keyword = p.Length > 1 ? p[1] : "";

                        Log($"Client {sender.Id} search: {keyword}");

                        Send(sender.Stream, "CLEAR");

                        lock (lockObj)
                        {
                            foreach (var f in fileIndex)
                            {
                                foreach (int owner in f.Value)
                                {
                                    Send(sender.Stream, $"RESULT|{f.Key}|Client{owner}");
                                }
                            }
                        }
                        break;
                    }

                case "DOWNLOAD":
                    {
                        string owner = p[1];
                        string file = p[2];

                        Log($"Client {sender.Id} download {file} from {owner}");

                        ClientInfo target;

                        lock (clients)
                        {
                            target = clients.FirstOrDefault(x => "Client" + x.Id == owner);
                        }

                        if (target == null)
                        {
                            Log("ERROR: Owner not found");
                            return;
                        }

                        target.TargetClient = sender;

                        Send(target.Stream, $"SEND_FILE|{file}");
                        break;
                    }
            }
        }

        static void HandleFileFromClient(ClientInfo sender, string msg)
        {
            string[] p = msg.Split('|');

            string file = p[1];
            int size = int.Parse(p[2]);

            Log($"Receiving {file} ({size} bytes)");

            byte[] data = Receive(sender.Stream, size);

            if (sender.TargetClient != null)
            {
                Log($"Sending {file} to Client {sender.TargetClient.Id}");

                SendFile(sender.TargetClient.Stream, file, data);
                sender.TargetClient = null;
            }
        }

        static void BroadcastFileList()
        {
            lock (clients)
            {
                foreach (var c in clients)
                {
                    Send(c.Stream, "CLEAR");

                    lock (lockObj)
                    {
                        foreach (var f in fileIndex)
                        {
                            foreach (int owner in f.Value)
                            {
                                Send(c.Stream, $"RESULT|{f.Key}|Client{owner}");
                            }
                        }
                    }
                }
            }

            DrawUI();
        }

        static void CleanupFiles(int clientId)
        {
            lock (lockObj)
            {
                foreach (var f in fileIndex.ToList())
                {
                    f.Value.Remove(clientId);

                    if (f.Value.Count == 0)
                        fileIndex.Remove(f.Key);
                }
            }
        }

        static byte[] Receive(NetworkStream stream, int size)
        {
            byte[] data = new byte[size];
            int total = 0;

            while (total < size)
            {
                int r = stream.Read(data, total, size - total);
                if (r == 0) throw new Exception();
                total += r;
            }

            return data;
        }

        static void SendFile(NetworkStream stream, string name, byte[] data)
        {
            Send(stream, $"FILE|{name}|{data.Length}");
            stream.Write(data, 0, data.Length);
        }

        static void Send(NetworkStream stream, string msg)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(msg + "\n");
                stream.Write(data, 0, data.Length);
            }
            catch { }
        }

        // ================= UI =================

        static void Log(string msg)
        {
            string log = $"[{DateTime.Now:HH:mm:ss}] {msg}";

            logs.Add(log);

            if (logs.Count > 15)
                logs.RemoveAt(0);

            DrawUI();
        }

        static void DrawUI()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===== FILE SHARING SERVER =====");
            Console.ResetColor();

            Console.WriteLine("Port: 5000 | Status: RUNNING");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine("CLIENT ONLINE:");
            lock (clients)
            {
                foreach (var c in clients)
                    Console.WriteLine($" - Client{c.Id}");
            }

            Console.WriteLine("------------------------------------------");

            Console.WriteLine("FILE SHARED:");
            lock (lockObj)
            {
                foreach (var f in fileIndex)
                {
                    foreach (var owner in f.Value)
                    {
                        Console.WriteLine($" - {f.Key} (Client{owner})");
                    }
                }
            }

            Console.WriteLine("------------------------------------------");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("LOG:");
            Console.ResetColor();

            foreach (var log in logs)
                Console.WriteLine(log);
        }
    }

    class ClientInfo
    {
        public TcpClient Client;
        public NetworkStream Stream;
        public int Id;
        public ClientInfo TargetClient;

        public ClientInfo(TcpClient c)
        {
            Client = c;
            Stream = c.GetStream();
        }
    }
}
