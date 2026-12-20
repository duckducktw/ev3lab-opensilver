using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

[TemplateVisualState(GroupName = "OrientationState", Name = "Horizontal")]
[TemplateVisualState(GroupName = "OrientationState", Name = "Vertical")]
public class PagingScrollViewer : ContentControl
{
	private interface x548ad84ca2cecead
	{
		void x1f63a7e1e6ace38f(Size x958cac158df1bb1b);
	}

	public static readonly DependencyProperty ScrollViewerStyleProperty;

	public static readonly DependencyProperty OrientationProperty;

	private Size x3536da51e033e2fe;

	private ScrollViewer x14fde03960ea28bd;

	private Control xba5f49d263653389;

	internal Size x995d59b66869e551
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return x3536da51e033e2fe;
		}
		private set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value != x3536da51e033e2fe)
			{
				x3536da51e033e2fe = value;
				if (x2ee5ca4c54aa03f2 != null)
				{
					x2ee5ca4c54aa03f2(this, EventArgs.Empty);
				}
			}
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	public Style ScrollViewerStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(ScrollViewerStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScrollViewerStyleProperty, (object)value);
		}
	}

	internal event EventHandler x2ee5ca4c54aa03f2;

	static PagingScrollViewer()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		ScrollViewerStyleProperty = DependencyProperty.Register("ScrollViewerStyle", typeof(Style), typeof(PagingScrollViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)x42f066fafc4da2e3));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(PagingScrollViewer), new PropertyMetadata((object)(Orientation)1, (PropertyChangedCallback)x5193d3c3b2eaba0d));
	}

	public PagingScrollViewer()
	{
		base.DefaultStyleKey = typeof(PagingScrollViewer);
	}

	internal static PagingScrollViewer xef4216d8ea5fbde6(UIElement xbd6c57990a2e9312)
	{
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)xbd6c57990a2e9312);
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		while (val != null)
		{
			if (val is PagingScrollViewer result)
			{
				return result;
			}
			DependencyObject parent2 = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent2 is UIElement) ? parent2 : null);
		}
		return null;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		x995d59b66869e551 = availableSize;
		return base.MeasureOverride(availableSize);
	}

	public override void OnApplyTemplate()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (xba5f49d263653389 != null)
		{
			((UIElement)xba5f49d263653389).MouseLeftButtonDown -= x16919e2002dcbac8;
		}
		DependencyObject templateChild = base.GetTemplateChild("ScrollViewer");
		x14fde03960ea28bd = (ScrollViewer)(object)((templateChild is ScrollViewer) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("MouseInterceptor");
		xba5f49d263653389 = (Control)(object)((templateChild2 is Control) ? templateChild2 : null);
		if (xba5f49d263653389 != null)
		{
			((UIElement)xba5f49d263653389).MouseLeftButtonDown += x16919e2002dcbac8;
		}
		x00269c2d4b100fee();
	}

	private void x16919e2002dcbac8(object xe0292b9ed559da7d, MouseButtonEventArgs xfbf34718e704c6bc)
	{
		xfbf34718e704c6bc.Handled = true;
	}

	private void x00269c2d4b100fee()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if ((int)Orientation == 1)
		{
			VisualStateManager.GoToState((Control)(object)this, "Horizontal", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Vertical", false);
		}
		if (x14fde03960ea28bd != null)
		{
			if (DesignerProperties.GetIsInDesignMode((DependencyObject)(object)this))
			{
				x14fde03960ea28bd.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
				x14fde03960ea28bd.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			}
			else if ((int)Orientation == 1)
			{
				x14fde03960ea28bd.HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
				x14fde03960ea28bd.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			}
			else
			{
				x14fde03960ea28bd.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
				x14fde03960ea28bd.VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			}
		}
	}

	private static void x5193d3c3b2eaba0d(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		PagingScrollViewer pagingScrollViewer = (PagingScrollViewer)(object)x4bbc2c453c470189;
		pagingScrollViewer.x00269c2d4b100fee();
	}

	private static void x42f066fafc4da2e3(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		_ = (PagingScrollViewer)(object)x4bbc2c453c470189;
	}
}
