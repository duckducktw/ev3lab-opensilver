using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

public class DoubleCollectionToStringConverter : IValueConverter
{
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public object Convert(object value, Type t, object param, CultureInfo culture)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		if (value == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		DoubleCollection val = (DoubleCollection)value;
		foreach (double item in (PresentationFrameworkCollection<double>)(object)val)
		{
			double num = item;
			stringBuilder.Append(string.Format(culture, "{0:F2}", new object[1] { num }) + "\n");
		}
		return stringBuilder.ToString();
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Double.TryParse(System.String, System.Globalization.NumberStyles, System.IFormatProvider, System.Double@)", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Double.TryParse(System.String,System.Globalization.NumberStyles,System.IFormatProvider,System.Double@)", Justification = "TODO")]
	public object ConvertBack(object value, Type t, object param, CultureInfo culture)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected Obj, but got Unknown
		if (value == null)
		{
			return (object)new DoubleCollection();
		}
		string text = (string)value;
		string[] array = text.Split(new char[4] { ' ', '\t', '\r', '\n' });
		DoubleCollection val = new DoubleCollection();
		for (int i = 0; i < array.Count(); i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				double result = 0.0;
				double.TryParse(array[i], NumberStyles.Any, culture, out result);
				((PresentationFrameworkCollection<double>)(object)val).Add(result);
			}
		}
		return val;
	}
}
