using System.Diagnostics;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Property {PropertyName} changed from {OldValue} to {NewValue} on {TargetElement.GetType().Name}")]
public class TypedPropertyTransactionItem<T> : PropertyTransactionItem
{
	private readonly PropertySetter<T> _setter;

	private T _oldValue;

	private T _newValue;

	public override object OldValue => _oldValue;

	public override object NewValue => _newValue;

	public TypedPropertyTransactionItem(Element targetElement, string propertyName, T oldValue, T newValue, PropertySetter<T> setter)
		: base(targetElement, propertyName, typeof(T))
	{
		_setter = setter;
		_oldValue = oldValue;
		_newValue = newValue;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		_setter(_newValue, reason);
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		_setter(_oldValue, reason);
		if (State == TransactionState.Committed)
		{
			State = TransactionState.RolledBack;
		}
		else if (State == TransactionState.Active)
		{
			State = TransactionState.Cancelled;
		}
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		if (olderTransaction is TypedPropertyTransactionItem<T> typedPropertyTransactionItem && typedPropertyTransactionItem.TargetElement == TargetElement && typedPropertyTransactionItem.PropertyName.Equals(PropertyName))
		{
			return true;
		}
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		TypedPropertyTransactionItem<T> typedPropertyTransactionItem = olderTransaction as TypedPropertyTransactionItem<T>;
		_oldValue = typedPropertyTransactionItem._oldValue;
		return CollapseCommand.Collapse;
	}
}
