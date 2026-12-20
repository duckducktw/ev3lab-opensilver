using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class NotifyCollectionChangingEventArgs : EventArgs
{
	private readonly IList _newItems;

	private readonly IList _oldItems;

	private readonly int _startingIndex = -1;

	private Action _changeCompleteCallbacks;

	public IList NewItems => _newItems;

	public IList OldItems => _oldItems;

	public int StartingIndex => _startingIndex;

	public NotifyCollectionChangingEventArgs(IList newItems, IList oldItems, int startingIndex)
	{
		Guard<IList> guard = oldItems.GuardParam("oldItems").Satisfies(oldItems != null || newItems != null, "Both old and new items cannot be null.", new object[0]);
		startingIndex.GuardParam("startingIndex").NonNegative();
		_newItems = newItems ?? Default<object>.EmptyArray;
		_oldItems = oldItems ?? Default<object>.EmptyArray;
		guard.Satisfies(_newItems.Count > 0 || _oldItems.Count > 0, "Both old and new items cannot be empty.", new object[0]);
		_startingIndex = startingIndex;
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", Justification = "Out parameter required, as return value used for primary output.")]
	public static NotifyCollectionChangingEventArgs Create(IList newItems, IList oldItems, int startingIndex, out Func<Action> retrieveChangeCompleteCallbacks)
	{
		NotifyCollectionChangingEventArgs e = new NotifyCollectionChangingEventArgs(newItems, oldItems, startingIndex);
		retrieveChangeCompleteCallbacks = e.RetrieveChangeCompleteCallbacks;
		return e;
	}

	public void AddChangeCompleteCallback(Action callback)
	{
		callback.GuardParam("callback").NotNull();
		_changeCompleteCallbacks = (Action)Delegate.Combine(_changeCompleteCallbacks, callback);
	}

	public override string ToString()
	{
		return "{0}: NewItems={1}, OldItems={2}, StartingIndex={3}".FormatWithCurrentCulture(GetType().GetDisplayName(), NewItems.Count, OldItems.Count, StartingIndex);
	}

	private Action RetrieveChangeCompleteCallbacks()
	{
		Action changeCompleteCallbacks = _changeCompleteCallbacks;
		_changeCompleteCallbacks = null;
		return changeCompleteCallbacks;
	}
}
