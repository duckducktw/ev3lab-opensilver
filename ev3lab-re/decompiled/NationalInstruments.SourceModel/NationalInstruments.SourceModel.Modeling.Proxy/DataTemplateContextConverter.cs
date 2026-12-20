using System;
using System.ComponentModel;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class DataTemplateContextConverter : TypeConverter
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
		if (value is string g)
		{
			Guid value2 = new Guid(g);
			return new DataTemplateProxyContext(value2);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (value is DataTemplateProxyContext dataTemplateProxyContext)
		{
			return dataTemplateProxyContext.ToString();
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
