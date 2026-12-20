using System.Collections.Generic;
using System.Text;

namespace NationalInstruments.Core.Logging.Appenders;

public sealed class StringAppender : TextAppender
{
	private const int InitialStringBuilderCapacity = 4096;

	private readonly QueueAppender _entries = new QueueAppender();

	private readonly StringBuilder _stringBuilder = new StringBuilder(4096);

	public override void LineAppended(object sender, LineAppendedEventArgs e)
	{
		_entries.LineAppended(sender, e);
	}

	public override string ToString()
	{
		IList<LineAppendedEventArgs> list = _entries.DequeueAll();
		lock (_stringBuilder)
		{
			foreach (LineAppendedEventArgs item in list)
			{
				_stringBuilder.AppendLine(Formatter(item));
			}
			return _stringBuilder.ToString();
		}
	}

	public void Clear()
	{
		_entries.Clear();
		lock (_stringBuilder)
		{
			_stringBuilder.Clear();
		}
	}
}
