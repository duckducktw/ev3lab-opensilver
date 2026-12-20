using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Text;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(Thickness))]
public class ThicknessConverter : TwoWaySerializer<Thickness>
{
	protected override Thickness StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (culture == null)
		{
			culture = CultureInfo.CurrentCulture;
		}
		if (!string.IsNullOrEmpty(input))
		{
			string[] separator = new string[2] { ",", " " };
			string[] array = input.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			double result;
			double result2;
			switch (array.Length)
			{
			case 1:
				if (double.TryParse(array[0].Trim(), NumberStyles.Float, culture.NumberFormat, out result))
				{
					return new Thickness(result);
				}
				break;
			case 2:
				if (double.TryParse(array[0], NumberStyles.Float, culture.NumberFormat, out result) && double.TryParse(array[1], NumberStyles.Float, culture.NumberFormat, out result2))
				{
					return new Thickness(result, result2, result, result2);
				}
				break;
			case 4:
			{
				if (double.TryParse(array[0], NumberStyles.Float, culture.NumberFormat, out result) && double.TryParse(array[1].Trim(), NumberStyles.Float, culture.NumberFormat, out result2) && double.TryParse(array[2].Trim(), NumberStyles.Float, culture.NumberFormat, out var result3) && double.TryParse(array[3].Trim(), NumberStyles.Float, culture.NumberFormat, out var result4))
				{
					return new Thickness(result, result2, result3, result4);
				}
				break;
			}
			}
		}
		throw new NotSupportedException("Cannot convert input string \"" + input + "\" to Thickness");
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, Thickness input)
	{
		if (culture == null)
		{
			culture = CultureInfo.CurrentCulture;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (input.Top == input.Bottom && input.Left == input.Right)
		{
			if (input.Top == input.Left)
			{
				return input.Left.ToString(culture);
			}
			return stringBuilder.AppendFormat(culture, "{0}, {1}", new object[2] { input.Left, input.Top }).ToString();
		}
		return stringBuilder.AppendFormat(culture, "{0}, {1}, {2}, {3}", new object[4] { input.Left, input.Top, input.Right, input.Bottom }).ToString();
	}
}
