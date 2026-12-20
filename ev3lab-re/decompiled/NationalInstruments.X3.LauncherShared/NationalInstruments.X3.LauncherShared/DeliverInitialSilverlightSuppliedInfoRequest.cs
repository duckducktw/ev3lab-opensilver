using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.LauncherShared;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class DeliverInitialSilverlightSuppliedInfoRequest : LauncherRequest
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<X3MenuItem> Menus { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "NO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "NO")]
	public List<XmlSerializableKeyValuePair> MacApplicationMenuTagsToTitles { get; set; }

	public string WindowTitle { get; set; }

	public string LocalizedEditorHasCrashedString { get; set; }

	public string ApplicationLanguageString { get; set; }
}
