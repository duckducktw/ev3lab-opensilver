using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class BuddyReferenceDictionaryWrapperConverter : TypeConverter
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
			BuddyReferenceDictionaryWrapper buddyReferenceDictionaryWrapper = new BuddyReferenceDictionaryWrapper();
			string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i += 2)
			{
				string key = array[i];
				string value2 = array[i + 1];
				buddyReferenceDictionaryWrapper.WrappedDictionary.Add(key, value2);
			}
			return buddyReferenceDictionaryWrapper;
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType == typeof(string))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (value is BuddyReferenceDictionaryWrapper)
		{
			return (value as BuddyReferenceDictionaryWrapper).ToString();
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
