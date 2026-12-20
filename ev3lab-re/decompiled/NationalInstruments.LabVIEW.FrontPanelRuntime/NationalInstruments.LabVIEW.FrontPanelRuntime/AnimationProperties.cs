using System.Windows;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public sealed class AnimationProperties
{
	public static readonly DependencyProperty AnimationsProperty = DependencyProperty.RegisterAttached("Animations", typeof(AnimationsContainer), typeof(AnimationProperties), (PropertyMetadata)null);

	private AnimationProperties()
	{
	}

	public static AnimationsContainer GetAnimations(DependencyObject obj)
	{
		return (AnimationsContainer)obj.GetValue(AnimationsProperty);
	}

	public static void SetAnimations(DependencyObject obj, object value)
	{
		obj.SetValue(AnimationsProperty, value);
	}
}
