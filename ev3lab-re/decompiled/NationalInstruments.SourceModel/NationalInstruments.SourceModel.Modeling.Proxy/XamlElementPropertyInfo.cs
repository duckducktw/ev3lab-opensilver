using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "This struct does not need to override equality operators.")]
public sealed class XamlElementPropertyInfo
{
	private XamlUsage _xamlUsage = XamlUsage.DesignAndCompile;

	public PropertyIdentifier PropertyIdentifier { get; set; }

	public object Value { get; set; }

	public XamlUsage PropertyXamlUsage
	{
		get
		{
			return _xamlUsage;
		}
		set
		{
			_xamlUsage = value;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{{{0} {1}}}", new object[2]
		{
			PropertyIdentifier.ToString(),
			Value.ToString()
		});
	}
}
