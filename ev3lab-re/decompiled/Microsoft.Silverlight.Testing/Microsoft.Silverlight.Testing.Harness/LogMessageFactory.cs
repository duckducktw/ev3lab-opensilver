namespace Microsoft.Silverlight.Testing.Harness;

public class LogMessageFactory
{
	protected LogMessageType DefaultLogMessageType { get; set; }

	public LogMessage Create()
	{
		return Create(DefaultLogMessageType);
	}

	public virtual LogMessage Create(LogMessageType messageType)
	{
		return new LogMessage(messageType);
	}
}
