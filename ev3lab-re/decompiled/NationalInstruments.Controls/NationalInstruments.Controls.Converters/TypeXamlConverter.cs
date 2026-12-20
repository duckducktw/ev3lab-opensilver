using System;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.Controls.Converters;

public class TypeXamlConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (typeof(string).IsAssignableFrom(sourceType))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (typeof(string).IsAssignableFrom(destinationType))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		string text = value as string;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Type.GetType(text);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (typeof(string).IsAssignableFrom(destinationType))
		{
			if (value is Type type)
			{
				return type.AssemblyQualifiedName;
			}
			return string.Empty;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
