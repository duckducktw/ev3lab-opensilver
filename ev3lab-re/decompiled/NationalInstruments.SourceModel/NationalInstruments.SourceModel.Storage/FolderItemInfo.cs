using System.Windows.Media;

namespace NationalInstruments.SourceModel.Storage;

public class FolderItemInfo
{
	public string Name { get; set; }

	public bool IsFile { get; set; }

	public ImageSource Image
	{
		get
		{
			if (IsFile)
			{
				return FolderInfo.FileImage;
			}
			return FolderInfo.FolderImage;
		}
	}

	public FolderItemInfo(string name, bool isFile)
	{
		Name = name;
		IsFile = isFile;
	}
}
