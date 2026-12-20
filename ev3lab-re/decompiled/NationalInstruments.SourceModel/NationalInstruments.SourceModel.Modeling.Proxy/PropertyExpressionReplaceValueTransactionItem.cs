namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class PropertyExpressionReplaceValueTransactionItem : PropertyExpressionTransactionItem
{
	private object _oldValue;

	private object _newValue;

	public override object OldValue => _oldValue;

	public override object NewValue => _newValue;

	public PropertyExpressionReplaceValueTransactionItem(XamlElement targetElement, PropertyIdentifier property, object oldValue, object newValue)
		: base(targetElement, property)
	{
		_oldValue = oldValue;
		_newValue = newValue;
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		if (olderTransaction is PropertyExpressionReplaceValueTransactionItem propertyExpressionReplaceValueTransactionItem)
		{
			return propertyExpressionReplaceValueTransactionItem.Property == Property;
		}
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		_oldValue = (olderTransaction as PropertyExpressionReplaceValueTransactionItem).OldValue;
		return CollapseCommand.Collapse;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		TargetXamlElement.SetValueProperty(Property, _newValue, useTransactions: false);
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		TargetXamlElement.SetValueProperty(Property, _oldValue, useTransactions: false);
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
