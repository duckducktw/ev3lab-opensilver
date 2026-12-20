using System;
using System.ComponentModel;
using System.Globalization;

namespace Divelements.SandRibbon;

internal class x8a61dbc7c038faad : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			string[] array = text.Split(new string[1] { CultureInfo.InvariantCulture.TextInfo.ListSeparator }, StringSplitOptions.None);
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = int.Parse(array[i]);
			}
			return array2;
		}
		return base.ConvertFrom(context, culture, value);
	}
}
