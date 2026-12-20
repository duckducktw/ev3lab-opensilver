using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class DragLineAdorner : Adorner
{
	private readonly VisualCollection _visualChildren;

	private UIPosition _position = new UIPosition();

	private Rectangle _visual;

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

	protected override int VisualChildrenCount => _visualChildren.Count;

	public DragLineAdorner(UIElement element)
		: base(element)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_visual = new Rectangle();
		((Shape)_visual).Stroke = (Brush)new SolidColorBrush(MovementHelper.HighlightParentColor);
		((Shape)_visual).StrokeThickness = 1.0;
		_visualChildren.Add((UIElement)(object)_visual);
		((UIElement)this).IsHitTestVisible = false;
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = adornerTransform.Transform(Position.GetPosition(AdornedElement));
		Rect val2 = new Rect(val, new Size(visualBoundingRect.Width, 1.0));
		val2.Inflated(-1.0, 0.0);
		((UIElement)_visual).Arrange(val2);
		return finalSize;
	}
}
