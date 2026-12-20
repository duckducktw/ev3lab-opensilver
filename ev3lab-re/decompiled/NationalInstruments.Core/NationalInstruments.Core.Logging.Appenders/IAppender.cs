namespace NationalInstruments.Core.Logging.Appenders;

public interface IAppender
{
	void LineAppended(object sender, LineAppendedEventArgs e);
}
