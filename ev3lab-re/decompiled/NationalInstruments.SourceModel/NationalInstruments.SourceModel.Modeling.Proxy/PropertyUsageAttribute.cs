using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class PropertyUsageAttribute : Attribute
{
	internal bool IsModelOnly { get; private set; }

	internal bool DesignTime => XamlUsage.AllowedAtDesign();

	internal bool CompileTime => XamlUsage.AllowedAtCompile();

	public ModelUsage ModelUsage { get; private set; }

	public XamlUsage XamlUsage { get; private set; }

	public PropertyUsageAttribute(ModelUsage modelUsage, XamlUsage xamlUsage)
	{
		IsModelOnly = modelUsage == ModelUsage.ModelOnly;
		ModelUsage = modelUsage;
		XamlUsage = xamlUsage;
	}
}
