using System;
using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Harness;

public abstract class LogProvider
{
	private Dictionary<Func<LogMessage, bool>, Action<LogMessage>> _conditionalHandlers = new Dictionary<Func<LogMessage, bool>, Action<LogMessage>>();

	private Dictionary<LogMessageType, Action<LogMessage>> _definedHandlers = new Dictionary<LogMessageType, Action<LogMessage>>();

	public virtual void Process(LogMessage logMessage)
	{
		foreach (KeyValuePair<Func<LogMessage, bool>, Action<LogMessage>> conditionalHandler in _conditionalHandlers)
		{
			if (conditionalHandler.Value != null && conditionalHandler.Key(logMessage))
			{
				conditionalHandler.Value(logMessage);
				return;
			}
		}
		LogMessageType messageType = logMessage.MessageType;
		Action<LogMessage> value = null;
		if (_definedHandlers.TryGetValue(messageType, out value) && value != null)
		{
			value(logMessage);
		}
		else
		{
			ProcessRemainder(logMessage);
		}
	}

	protected virtual void ProcessRemainder(LogMessage message)
	{
	}

	protected void RegisterMessageTypeHandler(LogMessageType type, Action<LogMessage> action)
	{
		_definedHandlers.Add(type, action);
	}

	protected void RegisterConditionalHandler(Func<LogMessage, bool> condition, Action<LogMessage> action)
	{
		_conditionalHandlers.Add(condition, action);
	}

	protected void UnregisterConditionalHandler(Func<LogMessage, bool> condition)
	{
		_conditionalHandlers.Remove(condition);
	}

	protected void ClearConditionalHandlers()
	{
		_conditionalHandlers.Clear();
	}

	protected void ClearMessageTypeHandlers()
	{
		_definedHandlers.Clear();
	}
}
