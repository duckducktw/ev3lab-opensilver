using System.Windows;

namespace NationalInstruments.LabVIEW.VI.Design;

public static class BackgroundSetter
{
	public static readonly DependencyProperty TransparentBackgroundProperty = DependencyProperty.RegisterAttached("TransparentBackground", typeof(bool), typeof(BackgroundSetter), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.None));

	public static bool GetTransparentBackground(DependencyObject depObj)
	{
		return (bool)depObj.GetValue(TransparentBackgroundProperty);
	}

	public static void SetTransparentBackground(UIElement element, bool value)
	{
		((DependencyObject)element).SetValue(TransparentBackgroundProperty, (object)value);
	}
}
