using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.ShellControls;

public class NumericTypeConverter : TypeConverter
{
	private static readonly Dictionary<string, Type> _mappings;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static NumericTypeConverter()
	{
		_mappings = new Dictionary<string, Type>();
		_mappings.Add("CHAR", typeof(char));
		_mappings.Add("BYTE", typeof(byte));
		_mappings.Add("INT16", typeof(short));
		_mappings.Add("UINT16", typeof(ushort));
		_mappings.Add("INT32", typeof(int));
		_mappings.Add("UINT32", typeof(uint));
		_mappings.Add("INT64", typeof(long));
		_mappings.Add("UINT64", typeof(ulong));
		_mappings.Add("SINGLE", typeof(float));
		_mappings.Add("DOUBLE", typeof(double));
		_mappings.Add("DECIMAL", typeof(decimal));
	}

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
			string key = text.ToUpper(culture);
			if (_mappings.ContainsKey(key))
			{
				return _mappings[key];
			}
		}
		return base.ConvertFrom(context, culture, value);
	}
}
