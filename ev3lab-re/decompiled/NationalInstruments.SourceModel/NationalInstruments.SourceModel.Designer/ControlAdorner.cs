using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public class ControlAdorner : Adorner, IReselectableAdorner
{
	private Point _initialMousePosition;

	private readonly FrameworkElement _child;

	private Placement _placement;

	private readonly VisualCollection _visualChildren;

	public static readonly DependencyProperty CustomTopProperty = DependencyProperty.Register("CustomTop", typeof(double), typeof(ControlAdorner), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnCustomTopChanged));

	public static readonly DependencyProperty CustomLeftProperty = DependencyProperty.Register("CustomLeft", typeof(double), typeof(ControlAdorner), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnCustomTopChanged));

	public double CustomTop
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CustomTopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CustomTopProperty, (object)value);
		}
	}

	public double CustomLeft
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CustomLeftProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CustomLeftProperty, (object)value);
		}
	}

	public Placement Placement
	{
		get
		{
			return _placement;
		}
		set
		{
			_placement = value;
			((UIElement)this).UpdateLayout();
		}
	}

	public Point PlacementOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool ForceOffset { get; set; }

	protected override int VisualChildrenCount => _visualChildren.Count;

	private static void OnCustomTopChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ControlAdorner controlAdorner = d as ControlAdorner;
		((UIElement)controlAdorner).UpdateLayout();
	}

	public ControlAdorner(UIElement adornedElement, FrameworkElement adornerControl)
		: base(adornedElement)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		_placement = Placement.BelowCenter;
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_child = adornerControl;
		_visualChildren.Add((UIElement)(object)_child);
		DesignerNodeHelpers.ApplyAdornerCreateAnimation((UIElement)(object)this);
		_initialMousePosition = Mouse.GetPosition(adornedElement);
		PlacementOffset = new Point(10.0, 10.0);
	}

	public ControlAdorner(UIElement adornedElement, FrameworkElement adornerControl, Placement placement)
		: this(adornedElement, adornerControl)
	{
		_placement = placement;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(0.0, 0.0);
		Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val2 = adornerTransform.Transform(_initialMousePosition);
		if (val2.X > visualBoundingRect.Right)
		{
			val2.X = visualBoundingRect.Right;
		}
		if (val2.X < visualBoundingRect.Left)
		{
			val2.X = visualBoundingRect.Left;
		}
		if (val2.Y < visualBoundingRect.Top)
		{
			val2.Y = visualBoundingRect.Top;
		}
		if (val2.Y > visualBoundingRect.Bottom)
		{
			val2.Y = visualBoundingRect.Bottom;
		}
		FrameworkElement child = _child;
		UIElement adornedElement = AdornedElement;
		val = UIHelpers.GetPreferredRelativePosition(child, (FrameworkElement)(object)this, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), _placement, PlacementOffset, ForceOffset);
		if (_placement == Placement.Custom)
		{
			val = new Point(visualBoundingRect.Left + CustomLeft, visualBoundingRect.Top + CustomTop);
		}
		Rect rect = new Rect(val, ((UIElement)_child).DesiredSize);
		rect = rect.Inflated(100.0, 100.0);
		if (!rect.IntersectsWith(visualBoundingRect) || _placement == Placement.NearMouse)
		{
			double num = Math.Abs(visualBoundingRect.Left - 10.0 - val2.X);
			double num2 = Math.Abs(visualBoundingRect.Right + 10.0 - val2.X);
			double num3 = Math.Abs(visualBoundingRect.Top - 10.0 - val2.Y);
			double val3 = Math.Abs(visualBoundingRect.Bottom + 10.0 - val2.Y);
			double num4 = Math.Min(num, Math.Min(num2, Math.Min(num3, val3)));
			if (num4 == num)
			{
				double left = visualBoundingRect.Left;
				Size desiredSize = ((UIElement)_child).DesiredSize;
				val.X = left - desiredSize.Width - 10.0;
				val.Y = val2.Y;
			}
			else if (num4 == num2)
			{
				val.X = visualBoundingRect.Right + 10.0;
				val.Y = val2.Y;
			}
			else if (num4 == num3)
			{
				val.X = val2.X;
				double top = visualBoundingRect.Top;
				Size desiredSize2 = ((UIElement)_child).DesiredSize;
				val.Y = top - desiredSize2.Height - 10.0;
			}
			else
			{
				val.X = val2.X;
				val.Y = visualBoundingRect.Bottom + 10.0;
			}
			rect = new Rect(val, ((UIElement)_child).DesiredSize);
			rect = rect.Inflated(100.0, 100.0);
			if (!rect.IntersectsWith(visualBoundingRect))
			{
				val = visualBoundingRect.TopLeft();
				val.X += 10.0;
				val.Y += 10.0;
			}
		}
		Rect val4 = new Rect(val, ((UIElement)_child).DesiredSize);
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)this);
		FrameworkElement val5 = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		if (val5 != null)
		{
			Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)val5, (FrameworkElement)(object)this);
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designer != null)
			{
				uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)designer.ScrollViewer, (FrameworkElement)(object)this);
				uIElementRect.Width = designer.ScrollViewer.ViewportWidth;
				uIElementRect.Height = designer.ScrollViewer.ViewportHeight;
			}
			Rect val6 = uIElementRect;
			val6.Union(val4);
			if (val6 != uIElementRect)
			{
				val4.X = Math.Max(uIElementRect.X, val4.X);
				val4.Y = Math.Max(uIElementRect.Y, val4.Y);
				val4.X -= val6.Right - uIElementRect.Right;
				val4.Y -= val6.Bottom - uIElementRect.Bottom;
			}
		}
		((UIElement)_child).Arrange(val4);
		return finalSize;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	public void Reselect()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		_initialMousePosition = Mouse.GetPosition(AdornedElement);
		((UIElement)this).InvalidateArrange();
	}

	static ControlAdorner()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
	}
}
