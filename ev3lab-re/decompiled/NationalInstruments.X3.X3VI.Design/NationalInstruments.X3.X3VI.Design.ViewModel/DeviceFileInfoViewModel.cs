using NationalInstruments.X3.BrickServerShared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class DeviceFileInfoViewModel : DeviceInfoViewModel
{
	public string Name { get; set; }

	public bool ReadOnly => DeviceFileFolderInfo.ReadOnly;

	public int Size { get; set; }

	public DeviceFileFolderInfo DeviceFileFolderInfo { get; set; }
}
