using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.SourceModel.Designer;

public interface IDesignerPaletteLoader
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XML", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Stream GetPaletteXMLStream();
}
