using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

public class ShapeBuilderHelperTextAdorner : Adorner
{
	private Canvas _canvas;

	private TextBlock _helperText;

	private TextBlock _posnHelperText;

	private VisualCollection _visuals;

	private Panel _editPanel;

	private Point _helperTextPosition;

	public Point HelperTextPosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _helperTextPosition;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_helperTextPosition = value;
			((UIElement)this).InvalidateArrange();
		}
	}

	protected override int VisualChildrenCount => 1;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "posn", Justification = "TODO")]
	public ShapeBuilderHelperTextAdorner(UIElement element, string helperText, string posnHelperText, Panel editPanel)
		: base(element)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		_editPanel = editPanel;
		_helperText = new TextBlock();
		_helperText.Text = helperText;
		((UIElement)_helperText).IsHitTestVisible = false;
		_posnHelperText = new TextBlock();
		_posnHelperText.Text = posnHelperText;
		((UIElement)_posnHelperText).IsHitTestVisible = false;
		_canvas = new Canvas();
		((Panel)_canvas).Background = (Brush)(object)Brushes.Transparent;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_canvas).Children).Add((UIElement)(object)_helperText);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_canvas).Children).Add((UIElement)(object)_posnHelperText);
		((UIElement)_canvas).IsHitTestVisible = false;
		_visuals = new VisualCollection((UIElement)(object)this);
		_visuals.Add((UIElement)(object)_canvas);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "posn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Posn", Justification = "TODO")]
	public void UpdatePosnHelper(string posnHelperText)
	{
		_posnHelperText.Text = posnHelperText;
		((UIElement)this).InvalidateArrange();
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)((FrameworkElement)this).Parent;
		Point val2 = new Point(_helperTextPosition.X, _helperTextPosition.Y);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, (UIElement)(object)_editPanel);
		val2 = adornerTransform.Transform(val2);
		if (val2.X + ((FrameworkElement)_helperText).ActualWidth > val.ActualWidth)
		{
			val2.X = val.ActualWidth - ((FrameworkElement)_helperText).ActualWidth;
		}
		if (val2.Y + ((FrameworkElement)_helperText).ActualHeight < 0.0)
		{
			val2.Y = 0.0;
		}
		Canvas.SetLeft((UIElement)(object)_helperText, val2.X);
		Canvas.SetTop((UIElement)(object)_helperText, val2.Y - ((FrameworkElement)_helperText).ActualHeight - ((FrameworkElement)_posnHelperText).ActualHeight);
		Canvas.SetLeft((UIElement)(object)_posnHelperText, val2.X);
		Canvas.SetTop((UIElement)(object)_posnHelperText, val2.Y - ((FrameworkElement)_posnHelperText).ActualHeight);
		return base.ArrangeOverride(finalSize);
	}

	protected override UIElement GetVisualChild(int index)
	{
		if (index == 0)
		{
			return (UIElement)(object)_canvas;
		}
		return null;
	}
}
