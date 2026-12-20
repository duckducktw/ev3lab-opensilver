using System;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

public abstract class ToStringSerializer<T> : TwoWaySerializer<T>
{
	protected override string TypeToString(ITypeDescriptorContext context, CultureInfo culture, T input)
	{
		if (input is IFormattable formattable)
		{
			return formattable.ToString(null, culture);
		}
		return input.ToString();
	}
}
