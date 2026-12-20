using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IElementPresentation
{
	IElementViewModel BindToElement(DesignerEditControl editControl, Element element);

	void InitializeElement(Element element);
}
