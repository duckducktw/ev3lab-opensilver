using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

public class TextHintAdorner : Adorner
{
	private readonly VisualCollection _visualChildren;

	private UIPosition _position;

	private TextHintVisual _visual;

	public string Hint
	{
		get
		{
			return _visual.Hint;
		}
		set
		{
			_visual.Hint = value;
		}
	}

	public UIPosition Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
			((UIElement)this).InvalidateArrange();
		}
	}

	public Thickness VisualMargin
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((FrameworkElement)_visual).Margin;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((FrameworkElement)_visual).Margin = value;
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	public TextHintAdorner(UIElement element)
		: base(element)
	{
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_visual = new TextHintVisual();
		_visualChildren.Add((UIElement)(object)_visual);
		((UIElement)this).IsHitTestVisible = false;
		((UIElement)_visual).IsHitTestVisible = false;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = default;
		if (Position != null)
		{
			val = adornerTransform.Transform(Position.GetPosition(AdornedElement));
		}
		((UIElement)_visual).Arrange(new Rect(val, ((UIElement)_visual).DesiredSize));
		return finalSize;
	}
}
