using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class ListFilesResponse : BrickServerResponse
{
	public List<DeviceFileFolderInfo> FileList { get; set; }

	public bool Error { get; set; }
}
