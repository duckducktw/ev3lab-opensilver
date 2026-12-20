using System.Collections.Generic;
using System.Threading;

namespace X3.Shared;

public class SimpleBlockingQueue<T>
{
	private readonly Queue<T> _queue = new Queue<T>();

	private object _claimLockObject = new object();

	private bool _claimed;

	public bool Claimed
	{
		get
		{
			lock (_claimLockObject)
			{
				return _claimed;
			}
		}
	}

	public bool Claim()
	{
		lock (_claimLockObject)
		{
			if (!_claimed)
			{
				_claimed = true;
				return true;
			}
			return false;
		}
	}

	public void Enqueue(T item)
	{
		lock (_queue)
		{
			_queue.Enqueue(item);
			if (_queue.Count == 1)
			{
				Monitor.PulseAll(_queue);
			}
		}
	}

	public T Dequeue()
	{
		lock (_queue)
		{
			while (_queue.Count == 0)
			{
				Monitor.Wait(_queue);
			}
			return _queue.Dequeue();
		}
	}
}
