using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public sealed class ValuePresenterConverter : TypeConverter
{
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string) && (object)destinationType != typeof(DataTemplate))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string) && (object)sourceType != typeof(DataTemplate))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (value is TemplateValuePresenter templateValuePresenter)
		{
			return templateValuePresenter.Template;
		}
		if (!(value is ValuePresenter valuePresenter))
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}
		return ((object)valuePresenter).ToString();
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string text)
		{
			string text2 = text.Trim();
			if (text2.OrdinalStartsWith("Group:"))
			{
				return ValueFormatterGroupConverter.ConvertFrom(text2);
			}
			return ValueFormatterConverter.ConvertFrom(text2);
		}
		DataTemplate val = (DataTemplate)((value is DataTemplate) ? value : null);
		if (val != null)
		{
			TemplateValuePresenter templateValuePresenter = new TemplateValuePresenter();
			templateValuePresenter.Template = val;
			return templateValuePresenter;
		}
		return base.ConvertFrom(context, culture, value);
	}
}
