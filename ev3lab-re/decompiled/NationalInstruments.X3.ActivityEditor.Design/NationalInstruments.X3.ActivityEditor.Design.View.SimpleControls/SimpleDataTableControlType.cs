using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(ISimpleControlButtonSelectorsType))]
[Export(typeof(ISimpleControlType))]
[ExportMetadata("UniqueID", "DataTable")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class SimpleDataTableControlType : SimpleControlType<SimpleDataTableControl>, ISimpleControlButtonSelectorsType
{
	public SimpleDataTableControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameDataTable;
		ContextHelpKey = "ContentEditorSlideTypePickerTable";
		SelectorImagePath = "Resources/simple-control-data-table.png";
		Weight = 7.0;
	}
}
