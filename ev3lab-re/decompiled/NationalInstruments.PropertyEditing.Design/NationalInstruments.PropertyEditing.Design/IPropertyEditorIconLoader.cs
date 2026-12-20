using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.PropertyEditing.Design;

public interface IPropertyEditorIconLoader
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Stream GetPropertyEditorIconStream();
}
