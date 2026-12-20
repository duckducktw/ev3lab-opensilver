using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[TemplateVisualState(Name = "Left", GroupName = "DirectionStates")]
[TemplateVisualState(Name = "Up", GroupName = "DirectionStates")]
[TemplateVisualState(Name = "Down", GroupName = "DirectionStates")]
[TemplateVisualState(Name = "Right", GroupName = "DirectionStates")]
public class ArrowButton : NIButton
{
	public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register("Direction", typeof(ArrowDirection), typeof(ArrowButton), new PropertyMetadata((PropertyChangedCallback)DirectionChanged));

	[Category("Appearance")]
	public ArrowDirection Direction
	{
		get
		{
			return (ArrowDirection)((DependencyObject)this).GetValue(DirectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DirectionProperty, (object)value);
		}
	}

	public ArrowButton()
	{
		base.DefaultStyleKey = typeof(ArrowButton);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		OnDirectionChanged(Direction);
	}

	private static void DirectionChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		ArrowButton arrowButton = (ArrowButton)sender;
		if ((ArrowDirection)args.OldValue != (ArrowDirection)args.NewValue)
		{
			arrowButton.OnDirectionChanged((ArrowDirection)args.NewValue);
		}
	}

	protected virtual void OnDirectionChanged(ArrowDirection newDirection)
	{
		VisualStateManager.GoToState((Control)(object)this, newDirection.ToString(), true);
	}

	static ArrowButton()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
