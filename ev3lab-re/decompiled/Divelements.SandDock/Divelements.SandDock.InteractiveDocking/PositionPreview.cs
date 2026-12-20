using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.InteractiveDocking;

[TemplateVisualState(GroupName = "HintType", Name = "TabBottom")]
[TemplateVisualState(GroupName = "HintType", Name = "Solid")]
public class PositionPreview : DockingHintBase
{
	public static readonly DependencyProperty HintTypeProperty;

	public PositionPreviewHintType HintType
	{
		get
		{
			return (PositionPreviewHintType)((DependencyObject)this).GetValue(HintTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HintTypeProperty, (object)value);
		}
	}

	internal Rect x6ae4612a8469678e
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new Rect(Canvas.GetLeft((UIElement)(object)this), Canvas.GetTop((UIElement)(object)this), ((FrameworkElement)this).Width, ((FrameworkElement)this).Height);
		}
		set
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			double x = value.X;
			Point displayOffset = DisplayOffset;
			Canvas.SetLeft((UIElement)(object)this, x + displayOffset.X);
			double y = value.Y;
			Point displayOffset2 = DisplayOffset;
			Canvas.SetTop((UIElement)(object)this, y + displayOffset2.Y);
			((FrameworkElement)this).Width = value.Width;
			((FrameworkElement)this).Height = value.Height;
		}
	}

	static PositionPreview()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		HintTypeProperty = DependencyProperty.Register("HintType", typeof(PositionPreviewHintType), typeof(PositionPreview), new PropertyMetadata((object)PositionPreviewHintType.Solid, (PropertyChangedCallback)x39e61780e488f9fd));
	}

	public PositionPreview(DockSite dockSite, UIElement displayElement)
		: base(dockSite, displayElement)
	{
		base.DefaultStyleKey = typeof(PositionPreview);
		Canvas.SetZIndex((UIElement)(object)this, 1);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x6b9941edab84e0be();
	}

	private void x6b9941edab84e0be()
	{
		VisualStateManager.GoToState((Control)(object)this, HintType.ToString(), false);
	}

	private static void x39e61780e488f9fd(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		PositionPreview positionPreview = (PositionPreview)(object)x4bbc2c453c470189;
		positionPreview.x6b9941edab84e0be();
	}
}
