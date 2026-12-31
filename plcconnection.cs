using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace UC10
{
    public class PlcConnection
    {
        private TcpClient client;
        private NetworkStream stream;
        private readonly object plcLock = new object();

        // Use this one object everywhere in the app
        public static PlcConnection Shared { get; } = new PlcConnection();

        // Change to 192.168.1.10 if that is really your PLC
        public string PlcIpAddress { get; set; } = "192.168.0.10";
        public int PlcPort { get; set; } = 8501;

        public string LastError { get; private set; } = "Connect() was never called";

        public bool IsConnected =>
            stream != null && client != null && client.Connected;

        public bool Connect()
        {
            lock (plcLock)
            {
                try
                {
                    Disconnect();

                    client = new TcpClient();
                    client.Connect(PlcIpAddress, PlcPort);

                    stream = client.GetStream();
                    stream.ReadTimeout = 2000;
                    stream.WriteTimeout = 2000;

                    LastError = "";
                    return true;
                }
                catch (Exception ex)
                {
                    Disconnect();
                    LastError = $"{PlcIpAddress}:{PlcPort} - {ex.Message}";
                    Console.WriteLine("PLC connect error: " + LastError);
                    return false;
                }
            }
        }

        public void Disconnect()
        {
            lock (plcLock)
            {
                stream?.Close();
                client?.Close();
                stream = null;
                client = null;
            }
        }

        // Sends one Host Link command (CR is added here) and returns the reply
        public string SendCommand(string command)
        {
            lock (plcLock)
            {
                // Connect automatically if there is no open connection
                if (stream == null && !Connect())
                    return "Not Connected: " + LastError;

                try
                {
                    byte[] send = Encoding.ASCII.GetBytes(command + "\r");
                    stream.Write(send, 0, send.Length);

                    // Read until the reply's line feed
                    var reply = new StringBuilder();
                    int b;
                    while ((b = stream.ReadByte()) != '\n')
                    {
                        if (b == -1)
                            throw new IOException("PLC closed the connection");
                        reply.Append((char)b);
                    }

                    return reply.ToString().Trim();
                }
                catch (Exception ex)
                {
                    // Drop the connection so a late reply is not read by the next command
                    LastError = ex.Message;
                    Disconnect();
                    return "Error: " + ex.Message;
                }
            }
        }

        public string ReadMR(int address) => SendCommand($"RD MR{address}");

        public string WriteMR(int address, int bit) => SendCommand($"WR MR{address} {bit}");

        public string ReadDM(int address) => SendCommand($"RD DM{address}");

        public string WriteDM(int address, int value) => SendCommand($"WR DM{address} {value}");

        public int ReadDMInt(int address)
        {
            string response = ReadDM(address);

            if (int.TryParse(response, out int value))
                return value;

            throw new Exception($"Invalid integer value: {response}");
        }

        public void WriteDMInt(int address, int value)
        {
            string response = WriteDM(address, value);

            if (response != "OK")
                throw new Exception($"DM write failed: {response}");
        }

        // One DM word = two ASCII characters
        public string ReadDMString(int address)
        {
            int value = ReadDMInt(address);

            char high = (char)((value >> 8) & 0xFF);
            char low = (char)(value & 0xFF);

            return $"{high}{low}".Trim('\0', ' ');
        }

        public double ReadDMDouble(int address)
        {
            return ParseDouble(ReadDMString(address) + ReadDMString(address + 1));
        }

        public double ReadDMDoubleThreeAdd(int address)
        {
            return ParseDouble(ReadDMString(address)
                             + ReadDMString(address + 1)
                             + ReadDMString(address + 2));
        }

        private static double ParseDouble(string text)
        {
            if (double.TryParse(text, out double value))
                return value;

            throw new Exception($"Invalid decimal value: {text}");
        }
    }
}
