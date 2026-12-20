using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorFileTypeToImageMouseOverConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is FileSelectorLinearViewModel { FileType: var fileType } fileSelectorLinearViewModel)
		{
			if (fileType == FileSelectorFileType.Folder && ((FileSelectorFolderViewModel)fileSelectorLinearViewModel.Parent).IsCollapsed)
			{
				return "Resources/adorner-file-folder-closed-mouseover.png";
			}
			return fileType switch
			{
				FileSelectorFileType.Folder => (object)"Resources/adorner-file-folder-open-mouseover.png", 
				FileSelectorFileType.Image => "Resources/adorner-file-image-mouseover.png", 
				FileSelectorFileType.Sound => "Resources/adorner-file-sound-mouseover.png", 
				FileSelectorFileType.Wired => "Resources/adorner-file-wired-mouseover.png", 
				_ => "Resources/adorner-file-default-mouseover.png", 
			};
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
