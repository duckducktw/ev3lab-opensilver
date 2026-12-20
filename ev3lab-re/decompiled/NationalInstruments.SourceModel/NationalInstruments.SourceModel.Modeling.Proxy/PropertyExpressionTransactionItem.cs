namespace NationalInstruments.SourceModel.Modeling.Proxy;

public abstract class PropertyExpressionTransactionItem : TransactionItem
{
	public XamlElement TargetXamlElement => TargetElement as XamlElement;

	public PropertyIdentifier Property { get; set; }

	public abstract object OldValue { get; }

	public abstract object NewValue { get; }

	protected PropertyExpressionTransactionItem(XamlElement targetElement, PropertyIdentifier property)
		: base(targetElement)
	{
		Property = property;
	}
}
