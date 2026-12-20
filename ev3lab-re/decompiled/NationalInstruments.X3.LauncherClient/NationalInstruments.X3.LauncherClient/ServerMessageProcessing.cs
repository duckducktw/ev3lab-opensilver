using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ServerInterfaces;

namespace NationalInstruments.X3.LauncherClient;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class ServerMessageProcessing
{
	private Dictionary<Type, ServerMessageCallback> _callbackDictionary;

	public ServerMessageProcessing()
	{
		_callbackDictionary = new Dictionary<Type, ServerMessageCallback>();
	}

	public void RegisterCallback(Type type, ServerMessageCallback callback)
	{
		if ((object)type.BaseType != typeof(ServerMessage))
		{
			throw new ArgumentException("Key must be of type ServerMessage", "type");
		}
		_callbackDictionary[type] = callback;
	}

	public bool CanExecute(ServerMessage message)
	{
		return _callbackDictionary.ContainsKey(message.GetType());
	}

	public void Execute(ServerMessage message)
	{
		if (!CanExecute(message))
		{
			throw new ArgumentException("Cannot process this message because no handler has been registered for it!", "message");
		}
		ServerMessageCallback serverMessageCallback = _callbackDictionary[message.GetType()];
		serverMessageCallback(message);
	}
}
