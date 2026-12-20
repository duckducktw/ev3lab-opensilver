using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Positioner", Justification = "TODO")]
public interface IChildPositioner
{
	Point GetChildPosition(Element child);

	void SetChildLeftPosition(Element child, double leftPosition);

	void SetChildTopPosition(Element child, double topPosition);

	void SetChildWidth(Element child, double width);

	void SetChildHeight(Element child, double height);
}
