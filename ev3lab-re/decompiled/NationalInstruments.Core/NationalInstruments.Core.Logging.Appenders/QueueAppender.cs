using System.Collections.Generic;

namespace NationalInstruments.Core.Logging.Appenders;

public sealed class QueueAppender : IAppender
{
	private readonly Queue<LineAppendedEventArgs> _queue = new Queue<LineAppendedEventArgs>();

	public int Count
	{
		get
		{
			lock (_queue)
			{
				return _queue.Count;
			}
		}
	}

	public void LineAppended(object sender, LineAppendedEventArgs e)
	{
		lock (_queue)
		{
			_queue.Enqueue(e);
		}
	}

	public LineAppendedEventArgs Dequeue()
	{
		lock (_queue)
		{
			return _queue.Dequeue();
		}
	}

	public IList<LineAppendedEventArgs> DequeueAll()
	{
		lock (_queue)
		{
			LineAppendedEventArgs[] result = _queue.ToArray();
			_queue.Clear();
			return result;
		}
	}

	public void Clear()
	{
		lock (_queue)
		{
			_queue.Clear();
		}
	}
}
