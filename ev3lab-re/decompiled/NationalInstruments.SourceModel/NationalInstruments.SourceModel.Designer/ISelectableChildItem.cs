using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface ISelectableChildItem
{
	Element SelectableParentElement { get; }
}
