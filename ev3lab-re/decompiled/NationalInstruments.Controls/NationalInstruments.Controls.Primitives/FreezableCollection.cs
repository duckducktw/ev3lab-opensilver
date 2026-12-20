using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class FreezableCollection<T> : Collection<T>, IEnumerable, IFreezable where T : DependencyObject
{
	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}

	protected override void ClearItems()
	{
		GuardNotFrozen();
		for (int i = 0; i < Count; i++)
		{
			base[i].SafeSubpropertyChanged(ItemSubpropertyChanged, subscribe: false);
		}
		base.ClearItems();
		OnSubpropertyChanged();
	}

	protected override void InsertItem(int index, T item)
	{
		GuardNotNullAndNotFrozen(item);
		item.SafeSubpropertyChanged(ItemSubpropertyChanged, subscribe: true);
		base.InsertItem(index, item);
		OnSubpropertyChanged();
	}

	protected override void RemoveItem(int index)
	{
		GuardNotFrozen();
		base[index].SafeSubpropertyChanged(ItemSubpropertyChanged, subscribe: false);
		base.RemoveItem(index);
		OnSubpropertyChanged();
	}

	protected override void SetItem(int index, T item)
	{
		GuardNotNullAndNotFrozen(item);
		base[index].SafeSubpropertyChanged(ItemSubpropertyChanged, subscribe: false);
		item.SafeSubpropertyChanged(ItemSubpropertyChanged, subscribe: true);
		base.SetItem(index, item);
		OnSubpropertyChanged();
	}

	private void ItemSubpropertyChanged(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private void GuardNotFrozen()
	{
		IsFrozen.GuardValue("IsFrozen").IsEqualTo(expected: false, "Cannot change collection contents when frozen.", new object[0]);
	}

	private void GuardNotNullAndNotFrozen(T item)
	{
		GuardNotFrozen();
		item.GuardValue("item").NotNull<T>();
	}
}
