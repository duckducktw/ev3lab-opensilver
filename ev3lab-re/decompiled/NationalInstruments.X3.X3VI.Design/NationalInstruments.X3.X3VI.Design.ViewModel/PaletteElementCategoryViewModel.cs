using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class PaletteElementCategoryViewModel
{
	private PaletteElementCategory _model;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public string UniqueID => _model.UniqueId;

	public string ToolTip => _model.ToolTip;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<PaletteElementLeafViewModel> PaletteElements { get; set; }

	public PaletteElementCategoryViewModel(PaletteElementCategory paletteCategory)
	{
		_model = paletteCategory;
		PaletteElements = new ObservableCollection<PaletteElementLeafViewModel>();
	}
}
