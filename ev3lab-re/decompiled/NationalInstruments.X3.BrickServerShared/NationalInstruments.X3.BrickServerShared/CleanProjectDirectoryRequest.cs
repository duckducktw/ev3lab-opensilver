using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class CleanProjectDirectoryRequest : BrickServerRequest
{
	public string ProjectDirectory { get; set; }

	public FileStorageLocation? StorageLocation { get; set; }

	public List<string> FileNames { get; set; }
}
