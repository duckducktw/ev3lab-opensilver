using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Converters;

internal class AnnotationAlignmentConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			string listSeparator = ConversionUtility.GetListSeparator(culture);
			string[] array = text.Split(new string[1] { listSeparator }, StringSplitOptions.RemoveEmptyEntries);
			double xOffset = 0.0;
			double yOffset = 0.0;
			BoundsAlignment boundsAlignment;
			switch (array.Length)
			{
			case 1:
				boundsAlignment = EnumObject.Parse(typeof(BoundsAlignment), array[0]).AssertType<BoundsAlignment>(new string[0]);
				break;
			case 3:
				boundsAlignment = EnumObject.Parse(typeof(BoundsAlignment), array[0]).AssertType<BoundsAlignment>(new string[0]);
				xOffset = double.Parse(array[1], culture);
				yOffset = double.Parse(array[2], culture);
				break;
			default:
				return base.ConvertFrom(context, culture, value);
			}
			return new AnnotationLabelAlignment(boundsAlignment, xOffset, yOffset);
		}
		return base.ConvertFrom(context, culture, value);
	}
}
