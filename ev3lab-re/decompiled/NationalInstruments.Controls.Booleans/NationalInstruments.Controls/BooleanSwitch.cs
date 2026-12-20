using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_LayoutRoot", Type = typeof(Panel))]
[TemplatePart(Name = "PART_HorizontalSlider", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "PART_VerticalSlider", Type = typeof(FrameworkElement))]
public abstract class BooleanSwitch : BooleanContentButton
{
	private FrameworkElement _horizontalPart;

	private FrameworkElement _verticalPart;

	private Panel _layoutRoot;

	public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register("Direction", typeof(SwitchDirection), typeof(BooleanSwitch), new PropertyMetadata((object)SwitchDirection.Vertical, (PropertyChangedCallback)DirectionChanged));

	[Category("Layout")]
	public SwitchDirection Direction
	{
		get
		{
			return (SwitchDirection)((DependencyObject)this).GetValue(DirectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DirectionProperty, (object)value);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_LayoutRoot");
		_layoutRoot = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("PART_HorizontalSlider");
		_horizontalPart = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		DependencyObject templateChild3 = base.GetTemplateChild("PART_VerticalSlider");
		_verticalPart = (FrameworkElement)(object)((templateChild3 is FrameworkElement) ? templateChild3 : null);
		OnDirectionChanged(Direction);
	}

	private static void DirectionChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		BooleanSwitch booleanSwitch = (BooleanSwitch)sender;
		if ((SwitchDirection)args.OldValue != (SwitchDirection)args.NewValue)
		{
			booleanSwitch.OnDirectionChanged((SwitchDirection)args.NewValue);
		}
	}

	protected virtual void OnDirectionChanged(SwitchDirection direction)
	{
		if (_layoutRoot == null || _horizontalPart == null || _verticalPart == null)
		{
			return;
		}
		if (direction == SwitchDirection.Horizontal)
		{
			if (!((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Contains((UIElement)(object)_horizontalPart))
			{
				((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Add((UIElement)(object)_horizontalPart);
			}
			((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Remove((UIElement)(object)_verticalPart);
		}
		else
		{
			if (!((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Contains((UIElement)(object)_verticalPart))
			{
				((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Add((UIElement)(object)_verticalPart);
			}
			((PresentationFrameworkCollection<UIElement>)(object)_layoutRoot.Children).Remove((UIElement)(object)_horizontalPart);
		}
	}

	static BooleanSwitch()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
