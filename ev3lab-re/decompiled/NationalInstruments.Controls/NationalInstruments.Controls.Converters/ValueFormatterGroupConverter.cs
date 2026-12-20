using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public sealed class ValueFormatterGroupConverter : TypeConverter
{
	internal const string Prefix = "Group:";

	internal const string Separator = ";";

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (!(value is ValueFormatterGroup valueFormatterGroup))
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}
		return ((object)valueFormatterGroup).ToString();
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			string trimmedValue = text.Trim();
			return ConvertFrom(trimmedValue);
		}
		return base.ConvertFrom(context, culture, value);
	}

	internal static ValueFormatterGroup ConvertFrom(string trimmedValue)
	{
		string text = (trimmedValue.OrdinalStartsWith("Group:") ? trimmedValue.Substring("Group:".Length) : trimmedValue);
		string[] array = text.Split(new string[1] { ";" }, StringSplitOptions.None);
		ValueFormatterGroup valueFormatterGroup = new ValueFormatterGroup();
		if (array.Length > 1)
		{
			ValueFormatterCollection valueFormatterCollection = new ValueFormatterCollection();
			for (int i = 0; i < array.Length - 1; i++)
			{
				string trimmedValue2 = array[i].Trim();
				ValueFormatter item = ValueFormatterConverter.ConvertFrom(trimmedValue2);
				valueFormatterCollection.Add(item);
			}
			valueFormatterGroup.ValueFormatters = valueFormatterCollection;
		}
		string trimmedValue3 = array[^1].Trim();
		valueFormatterGroup.DefaultFormatter = ValueFormatterConverter.ConvertFrom(trimmedValue3);
		return valueFormatterGroup;
	}
}
