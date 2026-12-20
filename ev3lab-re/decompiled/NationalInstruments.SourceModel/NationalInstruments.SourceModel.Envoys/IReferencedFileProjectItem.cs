using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;

namespace NationalInstruments.SourceModel.Envoys;

public interface IReferencedFileProjectItem
{
	bool ReferencedFileLoaded { get; }

	bool IsDirty { get; }

	string Name { get; }

	string StoragePath { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Persistent", Justification = "TODO")]
	bool Persistent { get; }

	bool NewlyImported { get; }

	void WriteToStorage(Dispatcher dispatcher, SaveComplete saveComplete);
}
