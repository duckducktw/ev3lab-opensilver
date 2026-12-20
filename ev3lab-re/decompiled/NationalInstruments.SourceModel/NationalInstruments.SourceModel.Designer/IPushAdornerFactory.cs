using System.Windows;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

public interface IPushAdornerFactory
{
	Adorner CreateInstance(UIElement adornedElement);
}
