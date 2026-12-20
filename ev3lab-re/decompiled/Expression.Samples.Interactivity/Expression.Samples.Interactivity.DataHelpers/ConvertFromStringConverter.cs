using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Expression.Samples.Interactivity.DataHelpers;

public class ConvertFromStringConverter : TypeConverter
{
	private Type type;

	public ConvertFromStringConverter(Type type)
	{
		this.type = type;
	}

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
		if (value is string value2)
		{
			if ((object)type == typeof(bool))
			{
				return bool.Parse(value2);
			}
			if (type.IsEnum)
			{
				return Enum.Parse(type, value2, ignoreCase: false);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ContentControl xmlns='http://schemas.microsoft.com/client/2007' xmlns:c='clr-namespace:" + type.Namespace + ";assembly=" + type.Assembly.FullName.Split(new char[1] { ',' })[0] + "'>\n");
			stringBuilder.Append("<c:" + type.Name + ">\n");
			stringBuilder.Append(value2);
			stringBuilder.Append("</c:" + type.Name + ">\n");
			stringBuilder.Append("</ContentControl>");
			object obj = XamlReader.Load(stringBuilder.ToString());
			ContentControl val = (ContentControl)((obj is ContentControl) ? obj : null);
			if (val != null)
			{
				return val.Content;
			}
		}
		return base.ConvertFrom(context, culture, value);
	}
}
