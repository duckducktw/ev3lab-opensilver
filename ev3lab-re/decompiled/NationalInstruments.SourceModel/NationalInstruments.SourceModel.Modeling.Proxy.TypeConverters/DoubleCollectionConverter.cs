using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[ExportMetadata("ConvertedType", typeof(DoubleCollection))]
[Export(typeof(TypeConverter))]
public class DoubleCollectionConverter : TwoWaySerializer<DoubleCollection>
{
	protected override DoubleCollection StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		string[] array = input.Split(new char[2] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
		DoubleCollection val = new DoubleCollection();
		string[] array2 = array;
		foreach (string s in array2)
		{
			double num = double.Parse(s, culture);
			((PresentationFrameworkCollection<double>)(object)val).Add(num);
		}
		return val;
	}

	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, DoubleCollection input)
	{
		return string.Join(", ", ((IEnumerable<double>)input).Select((double n) => n.ToString(culture)).ToArray());
	}
}
