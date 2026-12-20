using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Xml;
using System.Xml.Serialization;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.ServerInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Communication.SocketClient;

public abstract class SocketClientBase : IClientBase, IDisposable
{
	private XmlSerializer _requestSerializer;

	private XmlSerializer _responseSerializer;

	private XmlSerializer _serverMessageSerializer;

	private Dictionary<string, DispatcherTimer> _pollingRequestDictionary;

	private bool _disposed;

	[Import]
	public SimpleSocketClient SimpleSocketClient { get; set; }

	protected SocketClientBase()
	{
		_pollingRequestDictionary = new Dictionary<string, DispatcherTimer>();
		_disposed = false;
	}

	protected virtual void Initialize(Type[] requestTypes, Type[] responseTypes, Type[] serverMessageTypes)
	{
		ThrowIfDisposed();
		Type[] array = new Type[responseTypes.Length + 1];
		Array.Copy(responseTypes, array, responseTypes.Length);
		array[^1] = typeof(ExceptionResponse);
		DateTime now = DateTime.Now;
		_requestSerializer = new XmlSerializer(typeof(ClientRequestList), requestTypes);
		_responseSerializer = new XmlSerializer(typeof(ClientResponseList), array);
		_serverMessageSerializer = new XmlSerializer(typeof(ServerMessageList), serverMessageTypes);
		DateTime now2 = DateTime.Now;
		X3Log.DebugLog.WriteLine("Generated XmlSerializer for requests/responses/server messages in (seconds): " + (now2 - now).TotalSeconds);
	}

	public void ReceiveServerMessage(byte[] data)
	{
		using MemoryStream memoryStream = new MemoryStream(data, 0, data.Length);
		using XmlReader xmlReader = XmlReader.Create(memoryStream);
		if (_serverMessageSerializer.CanDeserialize(xmlReader))
		{
			ServerMessageList serverMessageList = _serverMessageSerializer.Deserialize(xmlReader) as ServerMessageList;
			memoryStream.Close();
			ServerMessage[] list = serverMessageList.List;
			foreach (ServerMessage message in list)
			{
				ProcessServerMessage(message);
			}
		}
	}

	protected abstract void ProcessServerMessage(ServerMessage message);

	public void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler)
	{
		IssueRequest(request, handler, null);
	}

	public void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState)
	{
		IssueRequest(request, handler, userState, responseAllowedOnAnyThread: false);
	}

	public void IssueRequest(ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState, bool responseAllowedOnAnyThread)
	{
		if (OperatingSystem.IsBrowser())
		{
			// WASM: no desktop server; requests are dropped (UI-only port)
			return;
		}
		bool responseMustBeOnUIThread = ((DependencyObject)Deployment.Current).Dispatcher.CheckAccess() && !responseAllowedOnAnyThread;
		try
		{
			ThrowIfDisposed();
		}
		catch (ObjectDisposedException e)
		{
			if (handler != null)
			{
				CallRequestCompletedEventHandler(handler, e, userState, null, responseMustBeOnUIThread);
			}
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		ClientRequestList o = new ClientRequestList(request);
		_requestSerializer.Serialize(memoryStream, o);
		SimpleSocketClient.SendMessage(memoryStream.ToArray(), request is AppShutdownRequest, (byte[] responseData) =>
		{
			if (responseData == null)
			{
				if (handler != null)
				{
					CallRequestCompletedEventHandler(handler, new ObjectDisposedException("_clientAdapter"), userState, null, responseMustBeOnUIThread);
				}
				return;
			}
			using MemoryStream memoryStream2 = new MemoryStream(responseData, 0, responseData.Length);
			try
			{
				using XmlReader xmlReader = XmlReader.Create(memoryStream2, new XmlReaderSettings
				{
					CheckCharacters = false
				});
				if (_responseSerializer.CanDeserialize(xmlReader))
				{
					ClientResponseList clientResponseList = _responseSerializer.Deserialize(xmlReader) as ClientResponseList;
					memoryStream2.Close();
					ClientResponse clientResponse = clientResponseList.List[0];
					if (handler != null)
					{
						Exception e2 = null;
						if (clientResponse is ExceptionResponse)
						{
							string message = "Exception caught on desktop side and sent back as ExceptionResponse. Exception string from desktop side:" + Environment.NewLine + ((ExceptionResponse)clientResponse).ExceptionString;
							e2 = new Exception(message);
						}
						CallRequestCompletedEventHandler(handler, e2, userState, clientResponse, responseMustBeOnUIThread);
					}
				}
			}
			catch (InvalidOperationException e3)
			{
				if (handler != null)
				{
					CallRequestCompletedEventHandler(handler, e3, userState, null, responseMustBeOnUIThread);
				}
			}
			catch (XmlException e4)
			{
				if (handler != null)
				{
					CallRequestCompletedEventHandler(handler, e4, userState, null, responseMustBeOnUIThread);
				}
			}
		});
	}

	public void CreatePollingRequest(string pollingRequestID, string ipAddress, TimeSpan interval, ClientRequest request, EventHandler<RequestCompletedEventArgs> handler, object userState)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		DispatcherTimer val = new DispatcherTimer();
		val.Tick += (object sender, EventArgs e) =>
		{
			IssueRequest(request, handler, null);
		};
		val.Interval = interval;
		lock (_pollingRequestDictionary)
		{
			_pollingRequestDictionary.Add(pollingRequestID, val);
		}
	}

	public void RemovePollingRequest(string pollingRequestID)
	{
		if (pollingRequestID == null)
		{
			return;
		}
		lock (_pollingRequestDictionary)
		{
			if (_pollingRequestDictionary.ContainsKey(pollingRequestID))
			{
				StopPollingRequest(pollingRequestID);
				lock (_pollingRequestDictionary)
				{
					_pollingRequestDictionary.Remove(pollingRequestID);
					return;
				}
			}
		}
	}

	public void StartPollingRequest(string pollingRequestID)
	{
		lock (_pollingRequestDictionary)
		{
			if (_pollingRequestDictionary.ContainsKey(pollingRequestID))
			{
				_pollingRequestDictionary[pollingRequestID].Start();
			}
		}
	}

	public void StopPollingRequest(string pollingRequestID)
	{
		if (pollingRequestID == null)
		{
			return;
		}
		lock (_pollingRequestDictionary)
		{
			if (_pollingRequestDictionary.ContainsKey(pollingRequestID))
			{
				_pollingRequestDictionary[pollingRequestID].Stop();
			}
		}
	}

	private void CallRequestCompletedEventHandler(EventHandler<RequestCompletedEventArgs> handler, Exception e, object userState, ClientResponse response, bool responseMustBeOnUIThread)
	{
		if (handler != null)
		{
			RequestCompletedEventArgs e2 = new RequestCompletedEventArgs(e, cancelled: false, userState, response);
			if (responseMustBeOnUIThread && !((DependencyObject)Deployment.Current).Dispatcher.CheckAccess())
			{
				((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Delegate)handler, new object[2] { this, e2 });
			}
			else
			{
				handler(this, e2);
			}
		}
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	~SocketClientBase()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed && disposing)
		{
			lock (_pollingRequestDictionary)
			{
				foreach (KeyValuePair<string, DispatcherTimer> item in _pollingRequestDictionary)
				{
					item.Value.Stop();
				}
				_pollingRequestDictionary.Clear();
			}
		}
		_disposed = true;
	}
}
