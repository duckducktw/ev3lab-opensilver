using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.X3.SharingInterfaces;

public interface IProjectSharer
{
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	void ShowShareProjectDialog(string filename, Stream stream, string editorLanguage);
}
