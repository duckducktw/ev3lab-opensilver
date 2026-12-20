using System.IO;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class FileLinearViewModel : FileFolderLinearViewModel
{
	public DeviceFileInfoViewModel Parent { get; private set; }

	public override string Name
	{
		get
		{
			if (IsApplication)
			{
				return Path.GetFileNameWithoutExtension(Parent.Name);
			}
			return Parent.Name;
		}
	}

	public bool IsApplication { get; set; }

	public int Size => Parent.Size;

	public bool ReadOnly => Parent.ReadOnly;

	public FileLinearViewModel(DeviceFileInfoViewModel parent, int tabCount)
	{
		Parent = parent;
		TabCount = tabCount;
	}
}
