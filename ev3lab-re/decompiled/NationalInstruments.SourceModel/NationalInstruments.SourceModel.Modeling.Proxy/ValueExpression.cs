using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class ValueExpression : PropertyExpression
{
	private static readonly object _unsetValue = new object();

	public object Value { get; set; }

	public bool IsValueUnset => object.ReferenceEquals(Value, _unsetValue);

	public override object CurrentValue => Value;

	public ValueExpression(object value)
	{
		Value = value;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Suppress this until we have a way of notifying the user.")]
	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
		try
		{
			owner.ProxiedObjectManager.PushPropertyToEntry(entry, new PropertyPushInfo
			{
				Property = property,
				FavorDependencyProperty = true,
				Value = Value
			});
		}
		catch (Exception)
		{
		}
	}

	public override object GetXamlWritableValue(XamlGeneratingHints hints)
	{
		return Value;
	}
}
