using System.Collections.Generic;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorFolderViewModel : IFileSelectorDataViewModel
{
	public string Name { get; private set; }

	public FileSelectorFileType FileType => FileSelectorFileType.Folder;

	public bool IsCollapsed { get; set; }

	public List<FileSelectorFolderViewModel> Folders { get; private set; }

	public List<FileSelectorFileViewModel> Files { get; private set; }

	public FileSelectorFolderViewModel(string folderDisplayName)
	{
		IsCollapsed = true;
		Folders = new List<FileSelectorFolderViewModel>();
		Files = new List<FileSelectorFileViewModel>();
		Name = folderDisplayName;
	}
}
