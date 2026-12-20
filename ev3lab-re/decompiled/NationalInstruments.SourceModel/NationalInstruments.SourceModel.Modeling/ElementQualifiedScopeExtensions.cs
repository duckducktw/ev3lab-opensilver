using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public static class ElementQualifiedScopeExtensions
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static IQualifiedScope GetParentScope(this Element element)
	{
		for (Element parent = element.Parent; parent != null; parent = parent.Parent)
		{
			if (parent is IQualifiedScope)
			{
				return (IQualifiedScope)parent;
			}
		}
		return null;
	}
}
