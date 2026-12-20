using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class ShowHideInfo
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public IList<PropertyInfoAndModelValueEntry> VisibilityProperties { get; set; }

	public bool ShowLabelCheck { get; set; }

	public bool IsEmpty
	{
		get
		{
			if (VisibilityProperties.Count == 0)
			{
				return !ShowLabelCheck;
			}
			return false;
		}
	}

	public ShowHideInfo(IList<PropertyInfoAndModelValueEntry> properties, bool showLabelCheck)
	{
		VisibilityProperties = properties;
		ShowLabelCheck = showLabelCheck;
	}
}
