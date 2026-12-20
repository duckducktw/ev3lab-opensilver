using System;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class PropertyTransactionItem : TransactionItem
{
	public string PropertyName { get; private set; }

	public Type PropertyType { get; private set; }

	public abstract object OldValue { get; }

	public abstract object NewValue { get; }

	protected PropertyTransactionItem(Element targetElement, string propertyName, Type propertyType)
		: base(targetElement)
	{
		PropertyName = propertyName;
		PropertyType = propertyType;
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
		eventManager.EnqueueEvent(this, null, (EventArgs ignore) =>
		{
			((Element)TargetElement).OnPropertyChanged(PropertyName);
		});
	}
}
