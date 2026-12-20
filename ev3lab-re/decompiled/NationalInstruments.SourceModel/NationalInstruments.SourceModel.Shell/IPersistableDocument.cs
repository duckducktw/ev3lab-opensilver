using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public interface IPersistableDocument
{
	IReferencedFileProjectItem Envoy { get; }

	string StoragePath { get; set; }

	bool IsDirty { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Persistent", Justification = "TODO")]
	bool Persistent { get; }

	bool NewlyImported { get; }

	bool CanWriteToStorage { get; }

	void WriteToStorage(Dispatcher dispatcher, SaveComplete saveComplete);
}
