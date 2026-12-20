using System;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DataPoint : DependencyObject
{
	public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(DataPoint), new PropertyMetadata((object)true));

	public static readonly DependencyProperty TimeProperty = DependencyProperty.Register("Time", typeof(double), typeof(DataPoint), new PropertyMetadata((object)(-1.0)));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(DataPoint), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)OnValueChanged));

	public static readonly DependencyProperty DatalogDataSetProperty = DependencyProperty.Register("Value", typeof(DatalogDataSet), typeof(DataPoint), (PropertyMetadata)null);

	public bool IsReadOnly
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsReadOnlyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsReadOnlyProperty, (object)value);
		}
	}

	public double Time
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TimeProperty, (object)value);
		}
	}

	public string Value
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public DatalogDataSet DatalogDataSet
	{
		get
		{
			return (DatalogDataSet)((DependencyObject)this).GetValue(DatalogDataSetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DatalogDataSetProperty, (object)value);
		}
	}

	public static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private bool IsValidValue(object value)
	{
		if ((string)value == string.Empty || (string)value == "-")
		{
			return true;
		}
		if (DateTime.TryParse((string)value, out var _))
		{
			return true;
		}
		if (ConfiguredValueUtilities.TryParseUserValueString((string)value, BuiltinDataType.Double, out var _))
		{
			return true;
		}
		return false;
	}

	static DataPoint()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
	}
}
