using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class PrimitiveViewModel : ElementBoundsViewModel
{
	public PrimitiveViewModel(PrimitiveControl view, Element viewElement)
		: base(viewElement)
	{
	}
}
