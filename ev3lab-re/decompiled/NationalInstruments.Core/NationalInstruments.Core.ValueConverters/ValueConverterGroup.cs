using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace NationalInstruments.Core.ValueConverters;

[ContentProperty("Converters")]
public class ValueConverterGroup : IValueConverter
{
	private readonly ObservableCollection<IValueConverter> _converters = new ObservableCollection<IValueConverter>();

	private readonly Dictionary<IValueConverter, ValueConversionAttribute> _cachedAttributes = new Dictionary<IValueConverter, ValueConversionAttribute>();

	public ObservableCollection<IValueConverter> Converters => _converters;

	public ValueConverterGroup()
	{
		_converters.CollectionChanged += OnConvertersCollectionChanged;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		object obj = value;
		for (int i = 0; i < Converters.Count; i++)
		{
			IValueConverter val = Converters[i];
			Type targetType2 = GetTargetType(i, targetType, convert: true);
			obj = val.Convert(obj, targetType2, parameter, culture);
		}
		return obj;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		object obj = value;
		for (int num = Converters.Count - 1; num > -1; num--)
		{
			IValueConverter val = Converters[num];
			Type targetType2 = GetTargetType(num, targetType, convert: false);
			obj = val.ConvertBack(obj, targetType2, parameter, culture);
		}
		return obj;
	}

	protected virtual Type GetTargetType(int converterIndex, Type finalTargetType, bool convert)
	{
		IValueConverter val = null;
		if (convert)
		{
			if (converterIndex < Converters.Count - 1)
			{
				val = Converters[converterIndex + 1];
			}
		}
		else if (converterIndex > 0)
		{
			val = Converters[converterIndex - 1];
		}
		if (val != null)
		{
			ValueConversionAttribute valueConversionAttribute = _cachedAttributes[val];
			if (!convert)
			{
				return valueConversionAttribute.TargetType;
			}
			return valueConversionAttribute.SourceType;
		}
		return finalTargetType;
	}

	private void OnConvertersCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		IList list = null;
		if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Replace)
		{
			list = e.NewItems;
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			foreach (IValueConverter oldItem in e.OldItems)
			{
				IValueConverter key = oldItem;
				_cachedAttributes.Remove(key);
			}
		}
		else if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			_cachedAttributes.Clear();
			list = _converters;
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (IValueConverter item in list)
		{
			IValueConverter val = item;
			object[] customAttributes = ((object)val).GetType().GetCustomAttributes(typeof(ValueConversionAttribute), inherit: false);
			if (customAttributes.Length != 1)
			{
				throw new InvalidOperationException("All value converters added to a ValueConverterGroup must be decorated with the ValueConversionAttribute attribute exactly once.");
			}
			_cachedAttributes.Add(val, customAttributes[0] as ValueConversionAttribute);
		}
	}
}
