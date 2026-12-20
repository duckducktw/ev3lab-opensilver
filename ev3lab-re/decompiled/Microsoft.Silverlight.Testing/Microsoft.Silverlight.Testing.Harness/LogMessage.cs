using System.Globalization;

namespace Microsoft.Silverlight.Testing.Harness;

public class LogMessage
{
	private const LogMessageType DefaultLogMessageType = LogMessageType.Information;

	public DecoratorDictionary Decorators { get; private set; }

	public LogMessageType MessageType { get; set; }

	public string Message { get; set; }

	public object this[object decorator]
	{
		get
		{
			return Decorators[decorator];
		}
		set
		{
			Decorators[decorator] = value;
		}
	}

	public LogMessage()
		: this(LogMessageType.Information)
	{
	}

	public LogMessage(LogMessageType messageType)
	{
		Decorators = new DecoratorDictionary();
		MessageType = messageType;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { MessageType, Message });
	}

	public bool HasDecorator(object decorator)
	{
		return HasDecorators(decorator);
	}

	public bool HasDecorators(params object[] decorators)
	{
		return Decorators.HasDecorators(decorators);
	}
}
