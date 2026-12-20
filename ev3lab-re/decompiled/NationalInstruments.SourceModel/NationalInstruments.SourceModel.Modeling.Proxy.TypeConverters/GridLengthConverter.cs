using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(GridLength))]
[Export(typeof(TypeConverter))]
public class GridLengthConverter : TwoWaySerializer<GridLength>
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	protected override GridLength StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(input))
		{
			input = input.Trim();
			GridUnitType val;
			double num;
			if (string.Compare(input, "Auto", StringComparison.OrdinalIgnoreCase) == 0)
			{
				val = (GridUnitType)0;
				num = 1.0;
			}
			else if (input.EndsWith("*", StringComparison.Ordinal))
			{
				val = (GridUnitType)2;
				string s = input.Substring(0, input.Length - 1);
				num = double.Parse(s, culture);
			}
			else
			{
				val = (GridUnitType)1;
				num = double.Parse(input, culture);
			}
			return new GridLength(num, val);
		}
		throw new NotSupportedException("unsupported format");
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, GridLength input)
	{
		return ((object)input/*cast due to constrained. prefix*/).ToString();
	}
}
