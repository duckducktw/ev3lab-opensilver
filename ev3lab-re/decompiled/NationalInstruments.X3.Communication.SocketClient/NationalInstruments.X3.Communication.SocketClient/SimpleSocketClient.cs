using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using NationalInstruments.X3.Shared;
using X3.Shared;

namespace NationalInstruments.X3.Communication.SocketClient;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class SimpleSocketClient
{
	private int _port;

	private Socket _socket;

	private Dictionary<Guid, SocketClientCallback> _pendingCallbacks = new Dictionary<Guid, SocketClientCallback>();

	private Guid _sharedSecret;

	private SocketClientCallback _serverMessageCallback;

	private SimpleBlockingQueue<Tuple<byte[], Guid>> _messagesToSend;

	public void Initialize(int port, Guid sharedSecret, SocketClientCallback serverMessageCallback)
	{
		_port = port;
		_sharedSecret = sharedSecret;
		_serverMessageCallback = serverMessageCallback;
		_messagesToSend = new SimpleBlockingQueue<Tuple<byte[], Guid>>();
	}

	public void Start()
	{
		ThreadPool.QueueUserWorkItem((object t) =>
		{
			_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			SocketAsyncEventArgs e = new SocketAsyncEventArgs();
			e.UserToken = new SocketSendReceiveHelper();
			e.RemoteEndPoint = new IPEndPoint(IPAddress.Loopback, _port);
			e.Completed += ConnectAsyncCompleted;
			if (!_socket.ConnectAsync(e))
			{
				ConnectAsyncCompleted(this, e);
			}
		});
	}

	private void ConnectAsyncCompleted(object sender, SocketAsyncEventArgs e)
	{
		SocketSendReceiveHelper socketSendReceiveHelper = (SocketSendReceiveHelper)e.UserToken;
		socketSendReceiveHelper.Start(_socket, _messagesToSend, ReceiveAction, _sharedSecret, server: false);
	}

	private void ReceiveAction(Guid requestGuid, byte[] response)
	{
		SocketClientCallback pendingCallback = null;
		if (requestGuid != Guid.Empty)
		{
			lock (_pendingCallbacks)
			{
				pendingCallback = _pendingCallbacks[requestGuid];
				_pendingCallbacks.Remove(requestGuid);
			}
		}
		else
		{
			pendingCallback = _serverMessageCallback;
		}
		ThreadPool.QueueUserWorkItem((object t) =>
		{
			pendingCallback(response);
		});
	}

	public void SendMessage(byte[] data, bool isFinalMessage, SocketClientCallback callback)
	{
		Guid guid = ((!isFinalMessage) ? Guid.NewGuid() : SocketSendReceiveHelper.FinalMessageGuid);
		lock (_pendingCallbacks)
		{
			_pendingCallbacks[guid] = callback;
		}
		_messagesToSend.Enqueue(new Tuple<byte[], Guid>(data, guid));
	}
}
