using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Converters;

public sealed class DoubleCollectionDuplicator : IValueConverter
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "This class is stateless and therefore immutable")]
	private static readonly DoubleCollectionDuplicator _duplicatorInstance = new DoubleCollectionDuplicator();

	public static DoubleCollectionDuplicator Instance => _duplicatorInstance;

	public static object Convert(object value)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		DoubleCollection val = value.AssertTypeOrNull<DoubleCollection>(new string[0]);
		if (val != null)
		{
			DoubleCollection val2 = new DoubleCollection();
			((ICollection<double>)val2).AddRange((IEnumerable<double>)val);
			return val2;
		}
		return null;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value);
	}
}
