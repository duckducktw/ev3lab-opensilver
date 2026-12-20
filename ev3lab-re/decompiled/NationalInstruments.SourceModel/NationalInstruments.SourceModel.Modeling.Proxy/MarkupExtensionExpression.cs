using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class MarkupExtensionExpression : PropertyExpression
{
	public virtual MarkupExtension Expression { get; private set; }

	public override object CurrentValue => Expression;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "expr", Justification = "TODO")]
	public MarkupExtensionExpression(MarkupExtension expr)
	{
		Expression = expr;
	}

	public override void UpdateProxiedEntry(XamlElement owner, ProxiedElementEntry entry, PropertyIdentifier property, bool isNew)
	{
	}

	public override object GetXamlWritableValue(XamlGeneratingHints hints)
	{
		return Expression;
	}
}
