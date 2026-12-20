using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class PropertyContext
{
	public static readonly PropertyContext EmptyContext = new PropertyContext();

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<PropertyFusion> PropertyFusions { get; private set; }

	public PropertyContext()
	{
		PropertyFusions = new List<PropertyFusion>();
	}

	public PropertyContext Merge(PropertyContext propertyContext)
	{
		PropertyContext propertyContext2 = new PropertyContext();
		propertyContext2.PropertyFusions.AddRange(PropertyFusions);
		if (propertyContext != null)
		{
			propertyContext2.PropertyFusions.AddRange(propertyContext.PropertyFusions);
		}
		return propertyContext2;
	}
}
