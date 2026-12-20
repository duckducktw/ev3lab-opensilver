using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PropertyChangedNotifier : FrameworkElement
{
	private FrontPanelRunTimeSupport _runtime;

	private FrameworkElement _frameworkElement;

	private string _propertyName;

	private bool _init;

	public static readonly DependencyProperty ValueNotifierProperty = DependencyProperty.Register("ValueNotifier", typeof(object), typeof(PropertyChangedNotifier), new PropertyMetadata((PropertyChangedCallback)ValueNotifierChanged));

	public bool Enabled { get; set; }

	public object ValueNotifier
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueNotifierProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueNotifierProperty, value);
		}
	}

	public PropertyChangedNotifier(FrontPanelRunTimeSupport runtime, FrameworkElement element, string propertyName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		_init = true;
		Enabled = false;
		_runtime = runtime;
		_frameworkElement = element;
		_propertyName = propertyName;
		Binding val = new Binding();
		val.Source = _frameworkElement;
		val.Path = new PropertyPath(_propertyName, new object[0]);
		val.Mode = (BindingMode)1;
		((FrameworkElement)this).SetBinding(ValueNotifierProperty, val);
		_init = false;
	}

	public static void ValueNotifierChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is PropertyChangedNotifier { Enabled: not false } propertyChangedNotifier)
		{
			propertyChangedNotifier.OnValueNotifierChanged();
		}
	}

	protected void OnValueNotifierChanged()
	{
		if (!_init)
		{
			_runtime.PropertyChanged(_frameworkElement, _propertyName);
		}
	}

	public void ClearBinding()
	{
		((DependencyObject)this).SetValue(ValueNotifierProperty, DependencyProperty.UnsetValue);
	}

	static PropertyChangedNotifier()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
