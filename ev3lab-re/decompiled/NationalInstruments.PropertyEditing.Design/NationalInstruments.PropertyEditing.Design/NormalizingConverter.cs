using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.ShellControls;

namespace NationalInstruments.PropertyEditing.Design;

public class NormalizingConverter : IValueConverter
{
	private double _range;

	private bool _invert;

	public double Range
	{
		get
		{
			return _range;
		}
		set
		{
			_range = value;
		}
	}

	public bool Invert
	{
		get
		{
			return _invert;
		}
		set
		{
			_invert = value;
		}
	}

	public NormalizingConverter()
	{
		_range = 10.0;
		_invert = false;
	}

	public NormalizingConverter(double range, bool invert)
	{
		_range = range;
		_invert = invert;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public object ConvertBack(object value, Type type, object param, CultureInfo info)
	{
		if (Range == 0.0 || double.IsInfinity(Range) || double.IsNaN(Range))
		{
			return 0.0;
		}
		double proposed = (double)value;
		proposed = MathExtensions.Pin(proposed, 0.0, Range);
		if (_invert)
		{
			return 1.0 - proposed / Range;
		}
		return proposed / Range;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "3#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public object Convert(object value, Type type, object param, CultureInfo info)
	{
		if (Range == 0.0 || double.IsInfinity(Range) || double.IsNaN(Range))
		{
			return 0.0;
		}
		double num = (double)value;
		double proposed = ((!Invert) ? num : (1.0 - num));
		proposed = MathExtensions.Pin(proposed, 0.0, 1.0);
		return proposed * Range;
	}
}
