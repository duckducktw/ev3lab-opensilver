using System.Linq;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class AdornerHelpers
{
	public static bool Contains(this AdornerLayer layer, Adorner adorner)
	{
		Adorner[] adorners = layer.GetAdorners(adorner.AdornedElement);
		if (adorners != null)
		{
			return Enumerable.Contains(adorners, adorner);
		}
		return false;
	}
}
