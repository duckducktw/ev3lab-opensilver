using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "Leave my people alone!")]
public interface IMediaDictionary
{
	string AddFile(string fileName, byte[] data);

	bool ContainsKey(string fileName);

	byte[] GetFileData(string fileName);
}
