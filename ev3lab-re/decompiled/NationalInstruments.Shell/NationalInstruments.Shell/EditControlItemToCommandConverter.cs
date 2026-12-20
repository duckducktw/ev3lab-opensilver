using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Shell;

public class EditControlItemToCommandConverter : IValueConverter
{
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public object Convert(object value, Type targetType, object param, CultureInfo info)
	{
		if (value is DocumentEditorItem documentEditorItem)
		{
			return documentEditorItem.Command;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	public object ConvertBack(object value, Type targetType, object param, CultureInfo info)
	{
		throw new NotImplementedException();
	}
}
