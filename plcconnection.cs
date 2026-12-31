
using System;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace UC10VisionSoftware
{
    public class PlcConnection
    {
        private TcpClient client;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;

        private readonly object plcLock = new object();

        public string PlcIpAddress { get; set; } = "192.168.0.10";
        public int PlcPort { get; set; } = 5000;

        public bool IsConnected =>
            client != null && client.Connected &&
            stream != null;

        // Connect to Vision Master TCP Server
        public bool Connect()
        {
            try
            {
                Disconnect();

                client = new TcpClient();
                client.Connect(PlcIpAddress, PlcPort);

                stream = client.GetStream();

                reader = new StreamReader(
                    stream, Encoding.ASCII);

                writer = new StreamWriter(
                    stream, Encoding.ASCII)
                {
                    AutoFlush = true
                };

                Console.WriteLine(
                    "Connected to Vision Master TCP Server.");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Vision Master Connection Error: " + ex.Message);

                Disconnect();
                return false;
            }
        }

        public void Disconnect()
        {
            try
            {
                writer?.Dispose();
                reader?.Dispose();
                stream?.Dispose();
                client?.Close();
            }
            catch { }

            writer = null;
            reader = null;
            stream = null;
            client = null;
        }

        // Send command and receive response
        public string SendCommand(string command)
        {
            lock (plcLock)
            {
                try
                {
                    if (!IsConnected)
                        return "Not Connected";

                    writer.WriteLine(command);

                    string response = reader.ReadLine();

                    if (response == null)
                        return "Connection Closed";

                    Console.WriteLine(
                        $"TX: {command} | RX: {response}");

                    return response.Trim();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "TCP Communication Error: " + ex.Message);

                    return "Error: " + ex.Message;
                }
            }
        }

        // Read MR
        public string ReadMR(int address)
        {
            return SendCommand($"READ_MR={address}");
        }

        // Write MR
        public string WriteMR(int address, int bit)
        {
            return SendCommand($"WRITE_MR={address},{bit}");
        }

        // Read DM
        public string ReadDM(int address)
        {
            return SendCommand($"READ_DM={address}");
        }

        // Read DM Integer
        public int ReadDMInt(int address)
        {
            string response = ReadDM(address);

            if (int.TryParse(response, out int value))
                return value;

            throw new Exception(
                $"Invalid DM response: {response}");
        }

        // Write DM Integer
        public void WriteDMInt(int address, int value)
        {
            string response =
                SendCommand($"WRITE_DM={address},{value}");

            if (response != "OK")
                throw new Exception(
                    $"DM write failed: {response}");
        }

        public string WriteDM(int address, int value)
        {
            return SendCommand(
                $"WRITE_DM={address},{value}");
        }
    }
}
