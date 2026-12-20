using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;

namespace NationalInstruments.Internal;

internal class ComplexDoubleConverter : TypeConverter
{
	private static Regex ConvertValueFromStringRegex = new Regex("[(]|[)]");

	private string GetListSeparator(CultureInfo culture)
	{
		if (culture == null)
		{
			culture = Thread.CurrentThread.CurrentCulture;
		}
		return culture.TextInfo.ListSeparator;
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
		if (value is string value2 && CanConvertFrom(context, value.GetType()))
		{
			return ConvertValueFromString(culture, value2);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType == typeof(string))
		{
			return true;
		}
		if ((object)destinationType == typeof(InstanceDescriptor))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (CanConvertTo(context, destinationType) && value != null)
		{
			ComplexDouble complexDouble = (ComplexDouble)value;
			if ((object)destinationType == typeof(string))
			{
				return ConvertValueToString(culture, complexDouble);
			}
			if ((object)destinationType == typeof(InstanceDescriptor))
			{
				return GetInstanceDescriptor(complexDouble);
			}
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}

	private ComplexDouble ConvertValueFromString(CultureInfo culture, string value)
	{
		string listSeparator = GetListSeparator(culture);
		value = ConvertValueFromStringRegex.Replace(value, " ");
		string[] array = Regex.Split(value, listSeparator);
		return new ComplexDouble(double.Parse(array[0], culture), double.Parse(array[1], culture));
	}

	private string ConvertValueToString(CultureInfo culture, ComplexDouble complexData)
	{
		string listSeparator = GetListSeparator(culture);
		return string.Format(culture, "({0}{1}{2})", new object[3] { complexData.Real, listSeparator, complexData.Imaginary });
	}

	private static InstanceDescriptor GetInstanceDescriptor(ComplexDouble value)
	{
		Type[] types = new Type[2]
		{
			typeof(double),
			typeof(double)
		};
		object[] args = new object[2] { value.Real, value.Imaginary };
		ConstructorInfo constructor = typeof(ComplexDouble).GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, types, null);
		return new InstanceDescriptor(constructor, args, b: true);
	}
}
