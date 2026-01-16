using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace coCaRo
{
    public class SocketManager
    {
        Socket client;
        public bool ConnectServer()
        {
            IPEndPoint iep = new IPEndPoint(IPAddress.Parse(IP), PORT);
            client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                // Bắt đầu kết nối (Không chặn luồng)
                IAsyncResult result = client.BeginConnect(iep, null, null);

                // Đợi kết quả trong 2000ms (2 giây)
                bool success = result.AsyncWaitHandle.WaitOne(2000, true);

                if (success && client.Connected)
                {
                    client.EndConnect(result); // Kết thúc kết nối thành công
                    return true;
                }
                else
                {
                    // Quá 2 giây hoặc lỗi -> Đóng luôn
                    client.Close();
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        Socket server;
        public void CreateServer()
        {
            IPEndPoint iep = new IPEndPoint(IPAddress.Parse(IP), PORT);
            server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
            server.Bind(iep);
            server.Listen(10);

            Thread acceptClient = new Thread(() =>
            {
                try
                {
                    client = server.Accept();
                }
                catch
                {
                    // Khi server bị đóng đột ngột (do người chơi thoát), dòng này sẽ chạy.
                    // Chỉ cần bắt lỗi và không làm gì cả để luồng tự kết thúc êm đẹp.
                }
            });
            acceptClient.IsBackground = true;
            acceptClient.Start();
        }

        public string IP = "";
        public int PORT = 9999;
        public const int BUFFER = 1024;
        public bool isServer = true;

        public bool Send(object data)
        {
            byte[] sendData = SerializeData(data);

            return SendData(client, sendData);
        }

        public object Receive()
        {
            byte[] receiveData = new byte[BUFFER];
            try
            {
                bool isOk = ReceiveData(client, receiveData);
                if (!isOk) return null; // Nếu không nhận được gì thì trả về null

                return DeserializeData(receiveData);
            }
            catch
            {
                return null; // Có lỗi thì trả về null chứ không crash
            }
        }

        private bool SendData(Socket target, byte[] data)
        {
            return target.Send(data) > 0;
        }


        private bool ReceiveData(Socket target, byte[] data)
        {
            return target.Receive(data) > 0;
        }
        
        public byte[] SerializeData(Object o)
        {
            MemoryStream ms = new MemoryStream();
            BinaryFormatter bf1 = new BinaryFormatter();
            bf1.Serialize(ms, o);
            return ms.ToArray();
        }

        
        public object DeserializeData(byte[] theByteArray)
        {
            MemoryStream ms = new MemoryStream(theByteArray);
            BinaryFormatter bf1 = new BinaryFormatter();
            ms.Position = 0;
            return bf1.Deserialize(ms);
        }

        
        public string GetLocalIPv4(NetworkInterfaceType _type)
        {
            string output = "";
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (item.NetworkInterfaceType == _type && item.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation ip in item.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            output = ip.Address.ToString();
                        }
                    }
                }
            }
            return output;
        }

        public void Close()
        {
            try
            {
                if (server != null) server.Close();
                if (client != null) client.Close();
            }
            catch { }
        }
        public bool IsConnected
        {
            get { return client != null && client.Connected; }
        }
    }
}