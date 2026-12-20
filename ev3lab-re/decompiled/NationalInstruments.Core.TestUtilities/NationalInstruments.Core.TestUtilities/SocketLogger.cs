using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NationalInstruments.Core.TestUtilities;

public static class SocketLogger
{
	public static void SendLog(int port, string log)
	{
		Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		SocketAsyncEventArgs e = null;
		try
		{
			e = new SocketAsyncEventArgs();
			e.RemoteEndPoint = new IPEndPoint(IPAddress.Loopback, port);
			e.UserToken = log;
			e.Completed += (object sender, SocketAsyncEventArgs connectionCompletedArgs) =>
			{
				if (connectionCompletedArgs.SocketError == SocketError.Success)
				{
					UTF8Encoding uTF8Encoding = new UTF8Encoding();
					byte[] bytes = uTF8Encoding.GetBytes((string)connectionCompletedArgs.UserToken);
					SocketAsyncEventArgs e2 = new SocketAsyncEventArgs();
					e2.SetBuffer(bytes, 0, bytes.Length);
					e2.Completed += (object newSender, SocketAsyncEventArgs dataSentArgs) =>
					{
						if (dataSentArgs.ConnectSocket != null)
						{
							dataSentArgs.ConnectSocket.Close();
						}
						dataSentArgs.Dispose();
					};
					socket.SendAsync(e2);
				}
				else
				{
					connectionCompletedArgs.ConnectSocket.Dispose();
				}
			};
			socket.ConnectAsync(e);
		}
		catch
		{
			e?.Dispose();
			socket.Close();
			throw;
		}
	}
}
