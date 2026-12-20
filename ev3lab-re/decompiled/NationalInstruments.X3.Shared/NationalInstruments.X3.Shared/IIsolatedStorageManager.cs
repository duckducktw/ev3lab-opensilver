using System.Collections.Generic;

namespace NationalInstruments.X3.Shared;

public interface IIsolatedStorageManager
{
	Dictionary<string, object> Settings { get; }

	void InitializeStoragePathWithoutExtension(string storagePathWithoutExtension);

	void Save();
}
