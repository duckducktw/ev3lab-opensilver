using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling;

public interface IViewElement
{
	Element LogicalModel { get; }

	double Left { get; set; }

	double Top { get; set; }

	double Width { get; set; }

	double Height { get; set; }

	Rect Bounds { get; set; }

	Size MinimumSize { get; set; }

	double Angle { get; set; }

	double Scale { get; set; }

	Transform Transform { get; }

	bool Selectable { get; }

	bool FavorChildSelection { get; }

	bool Resizable { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	bool Reparentable { get; }

	string Template { get; set; }

	bool CheckView(ValidationContext context);

	void EnsureView(ValidationContext context);

	void EnsureView();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	IEnumerable<IViewElement> HitTest(Rect r);
}
