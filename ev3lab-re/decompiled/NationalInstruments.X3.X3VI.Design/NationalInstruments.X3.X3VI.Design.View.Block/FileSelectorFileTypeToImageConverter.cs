using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorFileTypeToImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is FileSelectorLinearViewModel { FileType: var fileType } fileSelectorLinearViewModel)
		{
			if (fileType == FileSelectorFileType.Folder && ((FileSelectorFolderViewModel)fileSelectorLinearViewModel.Parent).IsCollapsed)
			{
				return "Resources/adorner-file-folder-closed.png";
			}
			return fileType switch
			{
				FileSelectorFileType.Folder => (object)"Resources/adorner-file-folder-open.png", 
				FileSelectorFileType.Image => "Resources/adorner-file-image.png", 
				FileSelectorFileType.Sound => "Resources/adorner-file-sound.png", 
				FileSelectorFileType.Wired => "Resources/adorner-file-wired.png", 
				_ => "Resources/adorner-file-default.png", 
			};
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
