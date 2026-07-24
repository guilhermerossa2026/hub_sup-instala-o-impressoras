using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace PrinterInstallerHub.Services {
    public static class NetworkHelper {
        public static bool TestPing(string ip, int timeoutMs) {
            try {
                Ping ping = new Ping();
                PingReply reply = ping.Send(ip, timeoutMs);
                return reply.Status == IPStatus.Success;
            } catch {
                return false;
            }
        }

        public static bool TestPort9100(string ip, int timeoutMs) {
            try {
                using (TcpClient client = new TcpClient()) {
                    var result = client.BeginConnect(ip, 9100, null, null);
                    if (result.AsyncWaitHandle.WaitOne(timeoutMs)) {
                        client.EndConnect(result);
                        return true;
                    }
                }
            } catch { }
            return false;
        }
    }
}
