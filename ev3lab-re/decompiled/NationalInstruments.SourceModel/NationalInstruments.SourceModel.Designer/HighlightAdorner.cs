using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

public class HighlightAdorner : Adorner
{
	private readonly VisualCollection _visualChildren;

	private Brush _highlightBrush;

	private Rectangle _highlightRect;

	private Rect _boundingRect;

	private bool _useCustomRect;

	public Brush HighlightBrush
	{
		get
		{
			return _highlightBrush;
		}
		set
		{
			_highlightBrush = value;
			if (_highlightRect != null)
			{
				((Shape)_highlightRect).Stroke = _highlightBrush;
			}
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	public HighlightAdorner(UIElement adornedElement, Brush highlightBrush, Rect customRect)
		: this(adornedElement, highlightBrush)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		_boundingRect = customRect;
		_useCustomRect = true;
	}

	public HighlightAdorner(UIElement adornedElement, Brush highlightBrush)
		: base(adornedElement)
	{
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_highlightBrush = highlightBrush;
		((UIElement)this).IsHitTestVisible = false;
		PlatformInit();
	}

	private void PlatformInit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		_highlightRect = new Rectangle();
		((Shape)_highlightRect).Stroke = _highlightBrush;
		((Shape)_highlightRect).StrokeThickness = 2.0;
		((FrameworkElement)_highlightRect).Width = 1.0;
		((FrameworkElement)_highlightRect).Height = 1.0;
		((UIElement)_highlightRect).IsHitTestVisible = false;
		_visualChildren.Add((UIElement)(object)_highlightRect);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (!_useCustomRect)
		{
			if (AdornedElement is ScrollViewer)
			{
				UIElement adornedElement = AdornedElement;
				ScrollViewer val = (ScrollViewer)(object)((adornedElement is ScrollViewer) ? adornedElement : null);
				GeneralTransform val2 = AdornedElement.TransformToVisual((UIElement)(object)this);
				Point val3 = new Point(0.0, 0.0);
				Point val4 = new Point(val.ViewportWidth, val.ViewportHeight);
				val3 = val2.Transform(val3);
				val4 = val2.Transform(val4);
				_boundingRect = new Rect(val3, val4);
			}
			else
			{
				_boundingRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
			}
		}
		if (_highlightRect != null && _boundingRect.Width < 32000.0 && _boundingRect.Height < 32000.0)
		{
			((FrameworkElement)_highlightRect).Width = _boundingRect.Width;
			((FrameworkElement)_highlightRect).Height = _boundingRect.Height;
			((UIElement)_highlightRect).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		}
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (_highlightRect != null)
		{
			((UIElement)_highlightRect).Arrange(_boundingRect);
		}
		return finalSize;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}
}
