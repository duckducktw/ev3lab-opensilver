using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IElementViewModel
{
	Element Element { get; }

	bool CanCopy { get; }

	void Rebind(Element modelElement);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "TODO")]
	bool AnimateDelete(bool multiDelete);
}
