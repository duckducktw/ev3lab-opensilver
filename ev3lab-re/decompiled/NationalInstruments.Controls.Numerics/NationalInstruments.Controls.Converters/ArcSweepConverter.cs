using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Converters;

public class ArcSweepConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string value2 && ArcSweep.TryParse(value2, culture, out var arcSweep))
		{
			return arcSweep;
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (value is ArcSweep arcSweep)
		{
			if ((object)destinationType == typeof(string))
			{
				return arcSweep.ToString("R", culture);
			}
			if (ConversionUtility.TryConvertToType(arcSweep, destinationType, out var result) != ConversionResult.LossOfIdentity)
			{
				return result;
			}
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
