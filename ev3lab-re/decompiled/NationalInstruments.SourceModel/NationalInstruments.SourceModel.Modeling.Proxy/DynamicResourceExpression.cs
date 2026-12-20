using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class DynamicResourceExpression : MarkupExtensionExpression
{
	public string Key { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public DynamicResourceExpression(string key)
		: base(new MarkupExtension())
	{
		Expression.Name = "DynamicResource";
		Expression.Properties[key] = string.Empty;
		Key = key;
	}
}
