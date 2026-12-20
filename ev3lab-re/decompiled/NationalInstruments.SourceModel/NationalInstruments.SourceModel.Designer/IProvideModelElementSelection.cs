using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IProvideModelElementSelection
{
	void AddToSelection(ElementSelection selection);
}
