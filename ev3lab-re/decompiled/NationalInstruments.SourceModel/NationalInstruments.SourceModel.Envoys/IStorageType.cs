using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Envoys;

public interface IStorageType
{
	ICompositionHost Host { get; }

	IStorageManager CreateStorageManager();
}
