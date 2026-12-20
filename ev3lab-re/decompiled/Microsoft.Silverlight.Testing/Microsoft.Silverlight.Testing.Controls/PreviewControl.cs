using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Controls;

[TemplatePart(Name = "HorizontalTemplate", Type = typeof(FrameworkElement))]
[TemplatePart(Name = "VerticalTemplate", Type = typeof(FrameworkElement))]
internal class PreviewControl : Control
{
	internal const string ElementHorizontalTemplateName = "HorizontalTemplate";

	internal const string ElementVerticalTemplateName = "VerticalTemplate";

	private GridSplitter.GridResizeDirection _currentGridResizeDirection;

	private Point _gridSplitterOrigin;

	internal FrameworkElement ElementHorizontalTemplateFrameworkElement { get; set; }

	internal FrameworkElement ElementVerticalTemplateFrameworkElement { get; set; }

	public double OffsetX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(Canvas.LeftProperty) - _gridSplitterOrigin.X;
		}
		set
		{
			((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(_gridSplitterOrigin.X + value));
		}
	}

	public double OffsetY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(Canvas.TopProperty) - _gridSplitterOrigin.Y;
		}
		set
		{
			((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(_gridSplitterOrigin.Y + value));
		}
	}

	public PreviewControl()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		_gridSplitterOrigin = default;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("HorizontalTemplate");
		ElementHorizontalTemplateFrameworkElement = (FrameworkElement)(object)((templateChild is FrameworkElement) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("VerticalTemplate");
		ElementVerticalTemplateFrameworkElement = (FrameworkElement)(object)((templateChild2 is FrameworkElement) ? templateChild2 : null);
		if (_currentGridResizeDirection == GridSplitter.GridResizeDirection.Columns)
		{
			if (ElementHorizontalTemplateFrameworkElement != null)
			{
				((UIElement)ElementHorizontalTemplateFrameworkElement).Visibility = (Visibility)1;
			}
			if (ElementVerticalTemplateFrameworkElement != null)
			{
				((UIElement)ElementVerticalTemplateFrameworkElement).Visibility = (Visibility)0;
			}
		}
		else
		{
			if (ElementHorizontalTemplateFrameworkElement != null)
			{
				((UIElement)ElementHorizontalTemplateFrameworkElement).Visibility = (Visibility)0;
			}
			if (ElementVerticalTemplateFrameworkElement != null)
			{
				((UIElement)ElementVerticalTemplateFrameworkElement).Visibility = (Visibility)1;
			}
		}
	}

	public void Bind(GridSplitter gridSplitter)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).Style = gridSplitter.PreviewStyle;
		((FrameworkElement)this).Height = ((FrameworkElement)gridSplitter).ActualHeight;
		((FrameworkElement)this).Width = ((FrameworkElement)gridSplitter).ActualWidth;
		if (gridSplitter.ResizeDataInternal != null)
		{
			_currentGridResizeDirection = gridSplitter.ResizeDataInternal.ResizeDirection;
		}
		GeneralTransform val = ((UIElement)gridSplitter).TransformToVisual((UIElement)((FrameworkElement)gridSplitter).Parent);
		Point val2 = new Point(0.0, 0.0);
		val2 = val.Transform(val2);
		_gridSplitterOrigin.X = val2.X;
		_gridSplitterOrigin.Y = val2.Y;
		((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)_gridSplitterOrigin.X);
		((DependencyObject)this).SetValue(Canvas.TopProperty, (object)_gridSplitterOrigin.Y);
	}
}
