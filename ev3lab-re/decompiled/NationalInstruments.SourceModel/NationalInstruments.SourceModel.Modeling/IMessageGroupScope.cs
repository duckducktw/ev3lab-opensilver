namespace NationalInstruments.SourceModel.Modeling;

public interface IMessageGroupScope
{
	IMessageGroupScope ParentMessageGroupScope { get; }

	MessageGroup AllMessages { get; }
}
