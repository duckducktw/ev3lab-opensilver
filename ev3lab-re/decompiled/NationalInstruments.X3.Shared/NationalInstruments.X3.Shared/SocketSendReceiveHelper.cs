using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using X3.Shared;

namespace NationalInstruments.X3.Shared;

public class SocketSendReceiveHelper
{
	private const int SuspiciousSizeThreshold = 1000000;

	private static readonly Guid _magicGuid = new Guid("{A36C0AC3-BFC7-43D3-928E-52F15C53F345}");

	private static readonly Guid _finalMessageGuid = new Guid("{60E3F689-547D-4386-965B-CD420AD347BD}");

	private Socket _socket;

	private Action<Guid, byte[]> _receiveAction;

	private AutoResetEvent _dataReceived = new AutoResetEvent(initialState: false);

	private AutoResetEvent _dataSent = new AutoResetEvent(initialState: false);

	private SimpleBlockingQueue<Tuple<byte[], Guid>> _messagesToSend;

	private SocketAsyncEventArgs _receivingSocketAsyncEventArgs = new SocketAsyncEventArgs();

	private SocketAsyncEventArgs _sendingSocketAsyncEventArgs = new SocketAsyncEventArgs();

	private object _stopLock = new object();

	private bool _stopped;

	public static Guid MagicGuid => _magicGuid;

	public static Guid FinalMessageGuid => _finalMessageGuid;

	private bool Stopped
	{
		get
		{
			lock (_stopLock)
			{
				return _stopped;
			}
		}
		set
		{
			lock (_stopLock)
			{
				_stopped = value;
			}
		}
	}

	public SocketSendReceiveHelper()
	{
		_receivingSocketAsyncEventArgs.Completed += ReceiveAsyncCompleted;
		_sendingSocketAsyncEventArgs.Completed += SendAsyncCompleted;
	}

	public void Start(Socket socket, SimpleBlockingQueue<Tuple<byte[], Guid>> messagesToSend, Action<Guid, byte[]> receiveAction, Guid sharedSecret, bool server)
	{
		ThreadPool.QueueUserWorkItem((object t) =>
		{
			_socket = socket;
			_messagesToSend = messagesToSend;
			_receiveAction = receiveAction;
			if (server)
			{
				byte[] array = new byte[16];
				ReadIntoBuffer(array, array.Length);
				Guid guid = new Guid(array);
				if (guid != sharedSecret)
				{
					X3Log.DebugLog.WriteLine("Client didn't know shared secret");
					return;
				}
			}
			else
			{
				SendBytes(sharedSecret.ToByteArray());
			}
			if (!_messagesToSend.Claim())
			{
				X3Log.DebugLog.WriteLine("Somebody else already claimed message queue.");
			}
			else
			{
				X3Log.DebugLog.WriteLine("Message queue successfully claimed.");
				Thread thread = new Thread(SendLoop)
				{
					IsBackground = true
				};
				thread.Name = "Socket SendLoop";
				thread.Start();
				Thread thread2 = new Thread(ReceiveLoop)
				{
					IsBackground = true
				};
				thread2.Name = "Socket ReceiveLoop";
				thread2.Start();
			}
		});
	}

	private void ReadIntoBuffer(byte[] buffer, int bytesToRead)
	{
		_receivingSocketAsyncEventArgs.SetBuffer(buffer, 0, bytesToRead);
		for (int num = bytesToRead; num > 0; num -= _receivingSocketAsyncEventArgs.BytesTransferred)
		{
			_receivingSocketAsyncEventArgs.SetBuffer(bytesToRead - num, num);
			if (!_socket.ReceiveAsync(_receivingSocketAsyncEventArgs))
			{
				ReceiveAsyncCompleted(this, _receivingSocketAsyncEventArgs);
			}
			_dataReceived.WaitOne();
		}
	}

	private void ReceiveAsyncCompleted(object sender, SocketAsyncEventArgs e)
	{
		_dataReceived.Set();
	}

	private void ReceiveLoop()
	{
		byte[] array = new byte[36];
		byte[] array2 = new byte[1024];
		while (!Stopped)
		{
			ReadIntoBuffer(array, array.Length);
			Guid guid = new Guid(array.Take(16).ToArray());
			if (guid != MagicGuid)
			{
				throw new InvalidOperationException("Launcher communication system corrupted - MagicGuid does not match: " + guid);
			}
			Guid guid2 = new Guid(array.Skip(16).Take(16).ToArray());
			int num = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(array.Skip(32).ToArray(), 0));
			if (num > 1000000)
			{
				X3Log.DebugLog.WriteLine("Receiving lots of bytes over launcher socket communication: " + num);
			}
			byte[] array3 = array2;
			if (array3.Length < num)
			{
				array3 = new byte[num];
			}
			ReadIntoBuffer(array3, num);
			byte[] array4 = new byte[num];
			Array.Copy(array3, array4, num);
			if (guid2 == FinalMessageGuid)
			{
				Stopped = true;
			}
			_receiveAction(guid2, array4);
		}
	}

	private void SendBytes(byte[] bytesToSend)
	{
		if (bytesToSend.Length > 1000000)
		{
			X3Log.DebugLog.WriteLine("Sending lots of bytes over launcher socket communication: " + bytesToSend.Length);
		}
		for (int num = bytesToSend.Length; num > 0; num -= _sendingSocketAsyncEventArgs.BytesTransferred)
		{
			int num2 = bytesToSend.Length - num;
			_sendingSocketAsyncEventArgs.SetBuffer(bytesToSend, num2, bytesToSend.Length - num2);
			if (!_socket.SendAsync(_sendingSocketAsyncEventArgs))
			{
				SendAsyncCompleted(this, _sendingSocketAsyncEventArgs);
			}
			_dataSent.WaitOne();
		}
	}

	private void SendAsyncCompleted(object sender, SocketAsyncEventArgs e)
	{
		_dataSent.Set();
	}

	private void SendLoop()
	{
		while (!Stopped)
		{
			Tuple<byte[], Guid> tuple = _messagesToSend.Dequeue();
			if (Stopped)
			{
				break;
			}
			byte[] bytesToSend = MagicGuid.ToByteArray().Concat(tuple.Item2.ToByteArray()).Concat(BitConverter.GetBytes(IPAddress.HostToNetworkOrder(tuple.Item1.Length)))
				.ToArray();
			SendBytes(bytesToSend);
			SendBytes(tuple.Item1);
			if (tuple.Item2 == FinalMessageGuid)
			{
				Stopped = true;
			}
		}
	}
}
