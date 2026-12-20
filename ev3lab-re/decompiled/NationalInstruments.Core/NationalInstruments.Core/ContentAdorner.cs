using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace NationalInstruments.Core;

public class ContentAdorner : Adorner
{
	private readonly VisualCollection _visualChildren;

	private FrameworkElement _child;

	private TranslateTransform _childTransform = new TranslateTransform();

	public FrameworkElement Child
	{
		get
		{
			return _child;
		}
		set
		{
			_visualChildren.Clear();
			_child = value;
			if (_child != null)
			{
				((UIElement)_child).RenderTransform = (Transform)(object)_childTransform;
				_visualChildren.Add((UIElement)(object)_child);
			}
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
		}
	}

	public Point Position
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return new Point(_childTransform.X, _childTransform.Y);
		}
		set
		{
			_childTransform.X = value.X;
			_childTransform.Y = value.Y;
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	public ContentAdorner(UIElement adornedElement, FrameworkElement adornerControl)
		: base(adornedElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		Child = adornerControl;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_child).Measure(constraint);
		Size desiredSize = ((UIElement)_child).DesiredSize;
		double width = desiredSize.Width;
		Size desiredSize2 = ((UIElement)_child).DesiredSize;
		return new Size(width, desiredSize2.Height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Rect val = new Rect(default(Point), ((UIElement)_child).DesiredSize);
		((UIElement)_child).Arrange(val);
		return finalSize;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}
}
