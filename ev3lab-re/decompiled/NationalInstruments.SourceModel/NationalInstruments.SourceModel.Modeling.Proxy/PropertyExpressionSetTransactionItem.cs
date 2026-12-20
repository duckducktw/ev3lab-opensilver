namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class PropertyExpressionSetTransactionItem : PropertyExpressionTransactionItem
{
	private PropertyExpression _oldExpression;

	private PropertyExpression _newExpression;

	public override object OldValue
	{
		get
		{
			if (_oldExpression == null)
			{
				return null;
			}
			return _oldExpression.GetXamlWritableValue((XamlGeneratingHints)0);
		}
	}

	public override object NewValue
	{
		get
		{
			if (_newExpression == null)
			{
				return null;
			}
			return _newExpression.GetXamlWritableValue((XamlGeneratingHints)0);
		}
	}

	public PropertyExpressionSetTransactionItem(XamlElement targetElement, PropertyIdentifier property, PropertyExpression oldExpression, PropertyExpression newExpression)
		: base(targetElement, property)
	{
		_oldExpression = oldExpression;
		_newExpression = newExpression;
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		if (olderTransaction is PropertyExpressionSetTransactionItem propertyExpressionSetTransactionItem)
		{
			return propertyExpressionSetTransactionItem.Property == Property;
		}
		return false;
	}

	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		_oldExpression = (olderTransaction as PropertyExpressionSetTransactionItem)._oldExpression;
		return CollapseCommand.Collapse;
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		TargetXamlElement.SetPropertyFromPropertyExpression(Property, _newExpression, useTransactions: false);
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		TargetXamlElement.SetPropertyFromPropertyExpression(Property, _oldExpression, useTransactions: false);
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
