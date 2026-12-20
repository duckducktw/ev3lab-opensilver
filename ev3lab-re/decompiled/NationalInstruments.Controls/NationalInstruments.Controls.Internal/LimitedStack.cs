using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class LimitedStack<TData>
{
	private int _maxItems;

	private LinkedList<TData> _stack;

	public int MaxItems
	{
		get
		{
			return _maxItems;
		}
		set
		{
			while (_stack.Count > value)
			{
				_stack.RemoveFirst();
			}
			_maxItems = value;
		}
	}

	public int Count => _stack.Count;

	internal LinkedList<TData> Stack => _stack;

	public LimitedStack(int num)
	{
		_stack = new LinkedList<TData>();
		_maxItems = num;
	}

	public void Clear()
	{
		_stack.Clear();
	}

	public bool IsEmpty()
	{
		return _stack.IsEmpty();
	}

	public TData Peek()
	{
		return _stack.Last.Value;
	}

	public bool TryPop(out TData poppedVal)
	{
		LinkedListNode<TData> last = _stack.Last;
		if (last != null)
		{
			_stack.RemoveLast();
			poppedVal = last.Value;
			return true;
		}
		poppedVal = default;
		return false;
	}

	public void Push(TData value)
	{
		LinkedListNode<TData> node = new LinkedListNode<TData>(value);
		_stack.AddLast(node);
		if (_stack.Count > _maxItems)
		{
			_stack.RemoveFirst();
		}
	}
}
