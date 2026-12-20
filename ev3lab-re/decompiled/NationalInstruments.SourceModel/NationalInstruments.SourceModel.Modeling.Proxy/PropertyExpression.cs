using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public abstract class PropertyExpression
{
	public abstract object CurrentValue { get; }

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public abstract void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew);

	public abstract object GetXamlWritableValue(XamlGeneratingHints hints);

	public virtual bool TryReplaceValue(object newValue)
	{
		return false;
	}
}
