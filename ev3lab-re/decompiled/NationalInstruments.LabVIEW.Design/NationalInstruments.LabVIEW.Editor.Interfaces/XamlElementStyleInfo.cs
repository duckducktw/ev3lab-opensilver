using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class XamlElementStyleInfo
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public IList<StyleInfoBrushEntry> BrushProperties { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public IList<StyleInfoValueEntry> ValueProperties { get; set; }

	public bool ShowFontInfo { get; set; }

	public bool IsEmpty
	{
		get
		{
			if (BrushProperties.Count == 0 && ValueProperties.Count == 0)
			{
				return !ShowFontInfo;
			}
			return false;
		}
	}

	public XamlElementStyleInfo(IList<StyleInfoBrushEntry> brushProperties, bool showFontInfo, IList<StyleInfoValueEntry> valueProperties)
	{
		BrushProperties = brushProperties;
		ValueProperties = valueProperties;
		ShowFontInfo = showFontInfo;
	}
}
