using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public class BindableValue : FrameworkElement, INotifyPropertyChanged
{
	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(BindableValue), (PropertyMetadata)(object)new FrameworkPropertyMetadata(StaticValuePropertyChanged));

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Standard Practice")]
	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	public Action<object> ValueChanged { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	private static void StaticValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((BindableValue)(object)d).ValuePropertyChanged(d, new PropertyChangedEventArgs("Value"));
	}

	private void ValuePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(e.PropertyName);
		if (ValueChanged != null)
		{
			ValueChanged(Value);
		}
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	static BindableValue()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
	}
}
