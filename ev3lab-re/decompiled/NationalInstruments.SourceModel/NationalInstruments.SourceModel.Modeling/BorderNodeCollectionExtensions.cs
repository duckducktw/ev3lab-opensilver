using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public static class BorderNodeCollectionExtensions
{
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Required")]
	public static T AddNew<T>(this IList<BorderNode> borderNodes) where T : BorderNode, new()
	{
		T val = new T();
		borderNodes.Add(val);
		return val;
	}
}
