using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ConditionalPropertyValueEditorCollectionTypeCompared : IComparer<Type>
{
	public int Compare(Type a, Type b)
	{
		if ((object)a == b)
		{
			return 0;
		}
		if (a.IsAssignableFrom(b))
		{
			return 1;
		}
		if (b.IsAssignableFrom(a))
		{
			return -1;
		}
		return 0;
	}
}
