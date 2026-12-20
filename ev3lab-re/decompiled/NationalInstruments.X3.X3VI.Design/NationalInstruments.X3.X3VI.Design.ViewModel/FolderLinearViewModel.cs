namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class FolderLinearViewModel : FileFolderLinearViewModel
{
	public DeviceFolderInfoViewModel Parent { get; private set; }

	public override string Name => Parent.Name;

	public bool ReadOnly => Parent.ReadOnly;

	public FolderLinearViewModel(DeviceFolderInfoViewModel parent, int tabCount)
	{
		Parent = parent;
		TabCount = tabCount;
	}
}
