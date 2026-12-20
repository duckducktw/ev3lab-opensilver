using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class Annotation : DependencyObject, IRenderable, IGraphChild
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly object _defaultContext;

	private readonly Dictionary<object, GraphChildDragHelper> _dragHelpers = new Dictionary<object, GraphChildDragHelper>();

	private bool _invalidateOnRegister;

	private VectorRenderTarget _graphTarget;

	private Path _arrowHead;

	private Path _arrowTail;

	private ContentPresenter _label = new ContentPresenter();

	private ContentPresenter _arrowHeadContainer = new ContentPresenter();

	private ContentPresenter _arrowTailContainer = new ContentPresenter();

	private bool _isDragging;

	private Point _mouseStart;

	private GraphChildDragHelper.Vector _draggableScreenPosition;

	private Point _captionRelativeCenter;

	private AlignmentArgs _captionAlignmentArgs;

	private static readonly RenderTargetOptionsCreator _arrowHeadOptionsCreator;

	public static readonly DependencyProperty LabelProperty;

	public static readonly DependencyProperty LabelTemplateProperty;

	public static readonly DependencyProperty LabelAlignmentProperty;

	public static readonly DependencyProperty LabelVisibilityProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	public static readonly DependencyProperty ArrowLineStyleProperty;

	public static readonly DependencyProperty ArrowLineWidthProperty;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public static readonly DependencyProperty ArrowHeadBrushProperty;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public static readonly DependencyProperty ArrowHeadShapeProperty;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public static readonly DependencyProperty ArrowHeadSizeProperty;

	public static readonly DependencyProperty ArrowPositionProperty;

	public static readonly DependencyProperty ArrowVisibilityProperty;

	public static readonly DependencyProperty VisibilityProperty;

	public static readonly DependencyProperty HorizontalAxisProperty;

	public static readonly DependencyProperty VerticalAxisProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_ArrowHeadOptions;

	private EventHandler<RenderInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	public SupportedRenderModes SupportedRenderModes => SupportedRenderModes.Vector;

	protected IQueryableGraph GraphParent { get; private set; }

	protected bool HasParent => GraphParent != null;

	public object Label
	{
		get
		{
			return ((DependencyObject)this).GetValue(LabelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelProperty, value);
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(LabelTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelTemplateProperty, (object)value);
		}
	}

	public AnnotationLabelAlignment LabelAlignment
	{
		get
		{
			return (AnnotationLabelAlignment)((DependencyObject)this).GetValue(LabelAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelAlignmentProperty, (object)value);
		}
	}

	public Visibility LabelVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(LabelVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(LabelVisibilityProperty, (object)value);
		}
	}

	public AnnotationInteractionModes InteractionMode
	{
		get
		{
			return (AnnotationInteractionModes)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Following conventions elsewhere in the codebase")]
	public DoubleCollection ArrowLineStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(ArrowLineStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowLineStyleProperty, (object)value);
		}
	}

	public double ArrowLineWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ArrowLineWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowLineWidthProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public Brush ArrowHeadBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ArrowHeadBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowHeadBrushProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public PointShape ArrowHeadShape
	{
		get
		{
			return (PointShape)((DependencyObject)this).GetValue(ArrowHeadShapeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowHeadShapeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public Size ArrowHeadSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(ArrowHeadSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ArrowHeadSizeProperty, (object)value);
		}
	}

	public GraphLayerPosition ArrowPosition
	{
		get
		{
			return (GraphLayerPosition)((DependencyObject)this).GetValue(ArrowPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowPositionProperty, (object)value);
		}
	}

	public Visibility ArrowVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ArrowVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ArrowVisibilityProperty, (object)value);
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(VisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(VisibilityProperty, (object)value);
		}
	}

	public IScale HorizontalAxis
	{
		get
		{
			return (IScale)((DependencyObject)this).GetValue(HorizontalAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalAxisProperty, (object)value);
		}
	}

	public IScale VerticalAxis
	{
		get
		{
			return (IScale)((DependencyObject)this).GetValue(VerticalAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalAxisProperty, (object)value);
		}
	}

	private RenderTargetOptions ArrowHeadOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ArrowHeadOptions, null))
			{
				ArrowHeadOptions = _arrowHeadOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(null));
			}
			return _privateBackingFieldForProperty_ArrowHeadOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_ArrowHeadOptions, value))
			{
				_privateBackingFieldForProperty_ArrowHeadOptions = value;
			}
		}
	}

	public event EventHandler<RenderInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RenderInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	private void InitializeInstance()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		_arrowHead = new Path();
		_arrowTail = new Path();
		_arrowHeadContainer.Content = _arrowHead;
		_arrowTailContainer.Content = _arrowTail;
		RegionPanel.SetZIndex((UIElement)(object)_arrowHeadContainer, 1);
		RegionPanel.SetZIndex((UIElement)(object)_arrowTailContainer, 0);
		RegionPanel.SetZIndex((UIElement)(object)_label, 1);
		Binding val = this.CreateBinding(LabelProperty.GetName(typeof(Annotation)));
		((FrameworkElement)_label).SetBinding(ContentPresenter.ContentProperty, val);
		Binding val2 = this.CreateBinding(LabelTemplateProperty.GetName(typeof(Annotation)));
		((FrameworkElement)_label).SetBinding(ContentPresenter.ContentTemplateProperty, val2);
		Binding val3 = this.CreateBinding(LabelVisibilityProperty.GetName(typeof(Annotation)));
		((FrameworkElement)_label).SetBinding(UIElement.VisibilityProperty, val3);
		((UIElement)_label).MouseLeftButtonDown += CaptionMouseLeftButtonDown;
		((UIElement)_label).MouseMove += CaptionMouseMove;
		((UIElement)_label).MouseLeftButtonUp += CaptionMouseLeftButtonUp;
		((FrameworkElement)_label).SizeChanged += CaptionSizeChanged;
		_captionAlignmentArgs = new AlignmentArgs(0.0, 0.0, new Point(0.0, 0.0), Rect.Empty, default);
		_captionRelativeCenter = default;
	}

	private void CaptionSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		_captionAlignmentArgs = new AlignmentArgs(_captionAlignmentArgs.XOffset, _captionAlignmentArgs.YOffset, _captionAlignmentArgs.ReferencePoint, _captionAlignmentArgs.ContextBounds, new Size(((FrameworkElement)_label).ActualWidth, ((FrameworkElement)_label).ActualHeight));
		_captionRelativeCenter = GraphParent.ScreenToRelative(LabelAlignment.Alignment.AdjustPosition(_captionAlignmentArgs));
		OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}

	private void CaptionMouseMove(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_isDragging)
		{
			Point position = e.GetPosition((UIElement)(object)_graphTarget.Owner);
			Point screenPosition = GraphChildDragHelper.Add(position, _draggableScreenPosition);
			Point updatedAnnotationRelativePosition = GraphParent.ScreenToRelative(screenPosition);
			OnDragMoveCore(updatedAnnotationRelativePosition, AnnotationDraggable.Caption);
		}
	}

	private void CaptionMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((UIElement)_label).ReleaseMouseCapture();
		_isDragging = false;
	}

	private void CaptionMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (InteractionMode.HasFlag(AnnotationInteractionModes.DragLabel))
		{
			((UIElement)_label).CaptureMouse();
			e.Handled = true;
			_isDragging = true;
			_mouseStart = ((MouseEventArgs)e).GetPosition((UIElement)(object)_graphTarget.Owner);
			Point annotationDragStartScreenPosition = GetAnnotationDragStartScreenPosition(_mouseStart, AnnotationDraggable.Caption);
			_draggableScreenPosition = GraphChildDragHelper.Subtract(annotationDragStartScreenPosition, _mouseStart);
		}
	}

	protected static void OnVisualPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		sender.AssertType<Annotation>(new string[0]).OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
	}

	private void OnLabelAlignmentChanged()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		_captionAlignmentArgs = new AlignmentArgs(LabelAlignment.XOffset, LabelAlignment.YOffset, _captionAlignmentArgs.ReferencePoint, _captionAlignmentArgs.ContextBounds, _captionAlignmentArgs.ItemSize);
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected abstract Point GetArrowHeadRelativePosition();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected Point GetCaptionScreenCenter()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Point result = LabelAlignment.Alignment.AdjustPosition(_captionAlignmentArgs);
		double x = result.X;
		Size itemSize = _captionAlignmentArgs.ItemSize;
		result.X = x + itemSize.Width / 2.0;
		double y = result.Y;
		Size itemSize2 = _captionAlignmentArgs.ItemSize;
		result.Y = y + itemSize2.Height / 2.0;
		return result;
	}

	protected void UpdateCaptionOffset(double screenXDelta, double screenYDelta)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		_captionAlignmentArgs = new AlignmentArgs(_captionAlignmentArgs.XOffset + screenXDelta, _captionAlignmentArgs.YOffset + screenYDelta, _captionAlignmentArgs.ReferencePoint, _captionAlignmentArgs.ContextBounds, _captionAlignmentArgs.ItemSize);
		_captionRelativeCenter = GraphParent.ScreenToRelative(LabelAlignment.Alignment.AdjustPosition(_captionAlignmentArgs));
	}

	protected void UpdateCaptionReferencePoint(Point screenReference)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		_captionAlignmentArgs = new AlignmentArgs(_captionAlignmentArgs.XOffset, _captionAlignmentArgs.YOffset, screenReference, _captionAlignmentArgs.ContextBounds, _captionAlignmentArgs.ItemSize);
		_captionRelativeCenter = GraphParent.ScreenToRelative(LabelAlignment.Alignment.AdjustPosition(_captionAlignmentArgs));
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected Point GetArrowTailRelativePosition()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		double arrowRotationAngle = GetArrowRotationAngle();
		Point screenPosition = default;
		Point captionScreenCenter = GetCaptionScreenCenter();
		Point targetIntercept = GetTargetIntercept(arrowRotationAngle + Math.PI, new Size(((FrameworkElement)_label).ActualWidth, ((FrameworkElement)_label).ActualHeight));
		screenPosition.X = captionScreenCenter.X + targetIntercept.X;
		screenPosition.Y = captionScreenCenter.Y + targetIntercept.Y;
		return GraphParent.ScreenToRelative(screenPosition);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected double GetArrowRotationAngle()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Size size = _graphTarget.Size;
		if (size.Height > 1.0 && size.Width > 1.0)
		{
			Point val = GraphParent.ScreenToRelative(GetCaptionScreenCenter());
			Point targetRelativePosition = GetTargetRelativePosition();
			double num = Math.Abs(targetRelativePosition.X - val.X);
			double num2 = Math.Abs(targetRelativePosition.Y - val.Y);
			double num3 = size.Width * num;
			double num4 = size.Height * num2;
			bool flag = targetRelativePosition.Y >= val.Y;
			bool flag2 = targetRelativePosition.X >= val.X;
			double num5 = 0.0;
			if (flag && flag2)
			{
				if (num4 == 0.0)
				{
					return Math.PI / 2.0;
				}
				return Math.Atan(num3 / num4);
			}
			if (flag && !flag2)
			{
				if (num4 == 0.0)
				{
					return -Math.PI / 2.0;
				}
				return 0.0 - Math.Atan(num3 / num4);
			}
			if (!flag && flag2)
			{
				if (num3 == 0.0)
				{
					return Math.PI;
				}
				return Math.PI / 2.0 + Math.Atan(num4 / num3);
			}
			if (num4 == 0.0)
			{
				return -Math.PI / 2.0;
			}
			return Math.PI + Math.Atan(num3 / num4);
		}
		return 0.0;
	}

	protected static Point GetTargetIntercept(double angle, Size targetSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		angle += Math.PI;
		angle %= Math.PI * 2.0;
		double num = Math.Atan(targetSize.Width / 2.0 / (targetSize.Height / 2.0));
		double num2 = Math.PI / 2.0 + Math.Atan(targetSize.Height / 2.0 / (targetSize.Width / 2.0));
		double num3 = Math.PI + Math.Atan(targetSize.Width / 2.0 / (targetSize.Height / 2.0));
		double num4 = 4.71238898038469 + Math.Atan(targetSize.Height / 2.0 / (targetSize.Width / 2.0));
		if (angle >= 0.0 && angle <= num)
		{
			result.Y = 0.0 - targetSize.Height / 2.0;
			result.X = ((angle != 0.0) ? (targetSize.Height / 2.0 * Math.Tan(angle)) : 0.0);
		}
		else if (angle > num && angle <= Math.PI / 2.0)
		{
			result.X = targetSize.Width / 2.0;
			result.Y = 0.0 - Math.Tan(Math.PI / 2.0 - angle) * (targetSize.Width / 2.0);
		}
		else if (angle > Math.PI / 2.0 && angle <= num2)
		{
			result.X = targetSize.Width / 2.0;
			result.Y = Math.Tan(angle - Math.PI / 2.0) * (targetSize.Width / 2.0);
		}
		else if (angle > num2 && angle <= Math.PI)
		{
			result.Y = targetSize.Height / 2.0;
			result.X = ((angle != Math.PI) ? (targetSize.Height / 2.0 * Math.Tan(Math.PI - angle)) : 0.0);
		}
		else if (angle > Math.PI && angle <= num3)
		{
			result.Y = targetSize.Height / 2.0;
			result.X = 0.0 - targetSize.Height / 2.0 * Math.Tan(angle - Math.PI);
		}
		else if (angle > num3 && angle <= 4.71238898038469)
		{
			result.X = 0.0 - targetSize.Width / 2.0;
			result.Y = Math.Tan(4.71238898038469 - angle) * (targetSize.Width / 2.0);
		}
		else if (angle > 4.71238898038469 && angle <= num4)
		{
			result.X = 0.0 - targetSize.Width / 2.0;
			result.Y = 0.0 - Math.Tan(angle - 4.71238898038469) * (targetSize.Width / 2.0);
		}
		else if (angle > num4 && angle < Math.PI * 2.0)
		{
			result.Y = 0.0 - targetSize.Height / 2.0;
			result.X = 0.0 - targetSize.Height / 2.0 * Math.Tan(Math.PI * 2.0 - angle);
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected abstract Point GetTargetRelativePosition();

	protected abstract void RenderLegendCore(RenderArgs args);

	protected abstract void RenderGraphCore(RenderArgs args);

	public void CancelDrag()
	{
		_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
		{
			helper.CancelDrag();
		});
	}

	protected abstract void OnDragMoveCore(Point updatedAnnotationRelativePosition, object context);

	protected abstract void OnDragCompleteCore();

	protected RenderTargetOption[] GetRenderTargetOptionsMouseCallbacks(object context)
	{
		if ((context != null && (((AnnotationDraggable)context == AnnotationDraggable.Target && !InteractionMode.HasFlag(AnnotationInteractionModes.DragTarget)) || ((AnnotationDraggable)context == AnnotationDraggable.Caption && !InteractionMode.HasFlag(AnnotationInteractionModes.DragLabel)))) || context == null)
		{
			return null;
		}
		if (!_dragHelpers.TryGetValue(context, out var value))
		{
			value = new GraphChildDragHelper(GetAnnotationDragStartScreenPosition, OnDragMove, OnDragComplete, context);
			value.Target = _graphTarget;
			_dragHelpers.Add(context, value);
		}
		return value.GetMouseCallbacks();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void Render(RenderArgs args)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		args.GuardParam("renderArgs").NotNull();
		args.RenderMode.GuardParam("renderArgs").IsEqualTo(RenderMode.Vector, "only vector rendering is supported", new object[0]);
		if (args is LegendRenderArgs args2)
		{
			RenderLegendCore(args2);
		}
		else if (HasParent)
		{
			if ((int)Visibility != 0)
			{
				_graphTarget = null;
				_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
				{
					helper.Target = null;
				});
				return;
			}
			if (!object.ReferenceEquals(_graphTarget, args.RenderTarget))
			{
				_graphTarget = args.RenderTarget as VectorRenderTarget;
				_dragHelpers.Values.ForEach((GraphChildDragHelper helper) =>
				{
					helper.Target = _graphTarget;
				});
			}
			Size plotAreaSize = GraphParent.GetPlotAreaSize();
			if (plotAreaSize.Width > 1.0 && plotAreaSize.Height > 1.0)
			{
				Rect contextBounds = _captionAlignmentArgs.ContextBounds;
				if (contextBounds.IsEmpty || _captionAlignmentArgs.ContextBounds != new Rect(new Point(0.0, 0.0), plotAreaSize))
				{
					_captionAlignmentArgs = new AlignmentArgs(_captionAlignmentArgs.XOffset, _captionAlignmentArgs.YOffset, _captionAlignmentArgs.ReferencePoint, new Rect(new Point(0.0, 0.0), plotAreaSize), _captionAlignmentArgs.ItemSize);
				}
				UpdateCaptionReferencePoint(GraphParent.RelativeToScreen(GetTargetRelativePosition()));
				RenderGraphCore(args);
				DrawLabel();
				DrawArrow();
			}
		}
		else
		{
			_invalidateOnRegister = true;
		}
	}

	protected abstract void OnParentRegistered();

	protected abstract void OnParentUnregistered(IQueryableGraph oldParent);

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.RegisterParent(IGraphBase parent)
	{
		Guard<Graph> guard = parent.GuardParam("parent").NotNull().Is<Graph>();
		GraphParent.GuardValue("parent").ParentNotRegistered();
		GraphParent = guard.Value;
		OnParentRegistered();
		if (_invalidateOnRegister)
		{
			_invalidateOnRegister = false;
			OnInvalidated(RenderInvalidatedEventArgs.VisualChange);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.Initialize()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "By design")]
	void IGraphChild.UnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		GraphParent.GuardValue("parent").SameParentRegistered(parent as IQueryableGraph);
		IQueryableGraph graphParent = GraphParent;
		GraphParent = null;
		OnParentUnregistered(graphParent);
	}

	private void OnDragMove(Point cursorScreenCurrentPosition, object context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Point updatedAnnotationRelativePosition = _graphTarget.ScreenToRelative(cursorScreenCurrentPosition);
		OnDragMoveCore(updatedAnnotationRelativePosition, context);
	}

	private void OnDragComplete()
	{
		OnDragCompleteCore();
	}

	private void DrawArrow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ArrowVisibility == 0)
		{
			BuildArrowShapes();
			_graphTarget.AddUIElement((UIElement)(object)_arrowHeadContainer);
			_graphTarget.AddUIElement((UIElement)(object)_arrowTailContainer);
			Point arrowHeadRelativePosition = GetArrowHeadRelativePosition();
			((DependencyObject)_arrowHeadContainer).SetValue(RegionPanel.RelativeVerticalPositionProperty, (object)arrowHeadRelativePosition.Y);
			((DependencyObject)_arrowHeadContainer).SetValue(RegionPanel.RelativeVerticalAlignmentProperty, (object)RelativeAlignment.Center);
			((DependencyObject)_arrowHeadContainer).SetValue(RegionPanel.RelativeHorizontalPositionProperty, (object)arrowHeadRelativePosition.X);
			((DependencyObject)_arrowHeadContainer).SetValue(RegionPanel.RelativeHorizontalAlignmentProperty, (object)RelativeAlignment.Center);
			Point arrowTailRelativePosition = GetArrowTailRelativePosition();
			((DependencyObject)_arrowTailContainer).SetValue(RegionPanel.RelativeVerticalPositionProperty, (object)arrowTailRelativePosition.Y);
			((DependencyObject)_arrowTailContainer).SetValue(RegionPanel.RelativeVerticalAlignmentProperty, (object)RelativeAlignment.Center);
			((DependencyObject)_arrowTailContainer).SetValue(RegionPanel.RelativeHorizontalPositionProperty, (object)arrowTailRelativePosition.X);
			((DependencyObject)_arrowTailContainer).SetValue(RegionPanel.RelativeHorizontalAlignmentProperty, (object)RelativeAlignment.Center);
			_graphTarget.DrawLine(ArrowHeadOptions, arrowHeadRelativePosition, arrowTailRelativePosition);
			double arrowRotationAngle = GetArrowRotationAngle();
			double num = arrowRotationAngle - Math.PI;
			RotateTransform val = new RotateTransform();
			val.Angle = arrowRotationAngle * (180.0 / Math.PI);
			val.CenterX = 0.5;
			val.CenterY = 0.5;
			RotateTransform val2 = new RotateTransform();
			val2.Angle = num * (180.0 / Math.PI);
			val2.CenterX = 0.5;
			val2.CenterY = 0.5;
			((UIElement)_arrowHead).RenderTransformOrigin = new Point(0.5, 0.5);
			((UIElement)_arrowHead).RenderTransform = (Transform)(object)val;
			((UIElement)_arrowTail).RenderTransform = (Transform)(object)val2;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Windows.Rect", Justification = "TODO")]
	private void DrawLabel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		_graphTarget.AddUIElement((UIElement)(object)_label);
		GraphParent.RelativeToScreen(GetTargetRelativePosition());
		Size size = _graphTarget.Size;
		new Rect(0.0, 0.0, size.Width, size.Height);
		Point screenPosition = LabelAlignment.Alignment.AdjustPosition(_captionAlignmentArgs);
		screenPosition = GraphParent.ScreenToRelative(screenPosition);
		RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)_label, RelativeAlignment.Near);
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)_label, RelativeAlignment.Far);
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)_label, screenPosition.X);
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)_label, screenPosition.Y);
	}

	private void BuildArrowShapes()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (ArrowHeadShape != null)
		{
			PathFigure val = ArrowHeadShape.CreateFigure(new Rect(new Point(0.0, 0.0), ArrowHeadSize));
			PathGeometry val2 = new PathGeometry();
			((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Add(val);
			_arrowHead.Data = (Geometry)(object)val2;
			((Shape)_arrowHead).Fill = ArrowHeadBrush;
		}
	}

	private Point GetAnnotationDragStartScreenPosition(Point mouseScreenStartPosition, object context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		AnnotationDraggable annotationDraggable = (AnnotationDraggable)context;
		Point val = default;
		if (annotationDraggable == AnnotationDraggable.Caption)
		{
			return GetCaptionScreenCenter();
		}
		return GraphParent.RelativeToScreen(GetTargetRelativePosition());
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newModes", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldModes", Justification = "TODO")]
	private void OnInteractionModeChanged(AnnotationInteractionModes oldModes, AnnotationInteractionModes newModes)
	{
		if (HasParent)
		{
			CancelDrag();
		}
	}

	private static void VisibilityChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		Annotation annotation = (Annotation)(object)sender;
		annotation.OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private static void ArrowVisibilityChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		Annotation annotation = (Annotation)(object)sender;
		annotation.OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnHorizontalAxisChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnVerticalAxisChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnArrowHeadSizeChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private static void InitializeType()
	{
		_arrowHeadOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, ArrowHeadBrushProperty).AddProperty(RenderTargetOptionsProperty.Stroke, ArrowHeadBrushProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, ArrowLineStyleProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, ArrowLineWidthProperty)
			.AddSetting(RenderTargetOptionsSetting.ZIndex, 1);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Annotation()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected Obj, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected Obj, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Expected Obj, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected Obj, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected Obj, but got Unknown
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Expected Obj, but got Unknown
		_defaultContext = new object();
		_arrowHeadOptionsCreator = new RenderTargetOptionsCreator();
		LabelProperty = DependencyProperty.Register("Label", typeof(object), typeof(Annotation), new PropertyMetadata((object)null, (PropertyChangedCallback)OnVisualPropertyChanged));
		LabelTemplateProperty = DependencyProperty.Register("LabelTemplate", typeof(DataTemplate), typeof(Annotation), new PropertyMetadata((object)null, (PropertyChangedCallback)OnVisualPropertyChanged));
		LabelVisibilityProperty = DependencyProperty.Register("LabelVisibility", typeof(Visibility), typeof(Annotation), new PropertyMetadata((object)(Visibility)0));
		ArrowLineStyleProperty = DependencyProperty.Register("ArrowLineStyle", typeof(DoubleCollection), typeof(Annotation), new PropertyMetadata((object)null));
		ArrowLineWidthProperty = DependencyProperty.Register("ArrowLineWidth", typeof(double), typeof(Annotation), new PropertyMetadata((object)2.0, (PropertyChangedCallback)OnVisualPropertyChanged));
		ArrowHeadBrushProperty = DependencyProperty.Register("ArrowHeadBrush", typeof(Brush), typeof(Annotation), new PropertyMetadata((object)Brushes.Black));
		ArrowHeadShapeProperty = DependencyProperty.Register("ArrowHeadShape", typeof(PointShape), typeof(Annotation), new PropertyMetadata((object)PointShape.InwardTriangle, (PropertyChangedCallback)OnVisualPropertyChanged));
		ArrowPositionProperty = DependencyProperty.Register("ArrowPosition", typeof(GraphLayerPosition), typeof(Annotation), new PropertyMetadata((object)GraphLayerPosition.BelowPlots));
		ArrowVisibilityProperty = DependencyProperty.Register("ArrowVisibility", typeof(Visibility), typeof(Annotation), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)ArrowVisibilityChanged));
		VisibilityProperty = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(Annotation), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)VisibilityChanged));
		LabelAlignmentProperty = DependencyProperty.Register("LabelAlignment", typeof(AnnotationLabelAlignment), typeof(Annotation), new PropertyMetadata((object)new AnnotationLabelAlignment(BoundsAlignment.None, 0.0, 25.0), (PropertyChangedCallback)LabelAlignmentChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(AnnotationInteractionModes), typeof(Annotation), new PropertyMetadata((object)AnnotationInteractionModes.DragLabel, (PropertyChangedCallback)InteractionModeChangedShim));
		ArrowHeadSizeProperty = DependencyProperty.Register("ArrowHeadSize", typeof(Size), typeof(Annotation), new PropertyMetadata((object)new Size(10.0, 10.0), (PropertyChangedCallback)ArrowHeadSizeChangedShim));
		HorizontalAxisProperty = DependencyProperty.Register("HorizontalAxis", typeof(IScale), typeof(Annotation), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalAxisChangedShim));
		VerticalAxisProperty = DependencyProperty.Register("VerticalAxis", typeof(IScale), typeof(Annotation), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalAxisChangedShim));
		InitializeType();
	}

	protected Annotation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		LayeredGraph.SetPosition((DependencyObject)(object)this, GraphLayerPosition.BelowPlots);
		InitializeInstance();
	}

	private static void LabelAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Annotation annotation = (Annotation)(object)d;
		annotation.OnLabelAlignmentChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Annotation annotation = (Annotation)(object)d;
		annotation.OnInteractionModeChanged((AnnotationInteractionModes)e.OldValue, (AnnotationInteractionModes)e.NewValue);
	}

	private static void ArrowHeadSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Annotation annotation = (Annotation)(object)d;
		annotation.OnArrowHeadSizeChanged((Size)e.OldValue, (Size)e.NewValue);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	protected virtual void OnArrowHeadSizeChanged(Size oldValue, Size newValue)
	{
		OnArrowHeadSizeChanged();
	}

	protected virtual void OnHorizontalAxisChanged(IScale oldValue, IScale newValue)
	{
		OnHorizontalAxisChanged();
	}

	private static void HorizontalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Annotation annotation = (Annotation)(object)d;
		e.OldValue.SafeSubpropertyChanged(annotation.HorizontalAxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(annotation.HorizontalAxisSubpropertyChanged_SL, subscribe: true);
		annotation.OnHorizontalAxisChanged((IScale)e.OldValue, (IScale)e.NewValue);
	}

	private void HorizontalAxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IScale horizontalAxis = HorizontalAxis;
		OnHorizontalAxisChanged(horizontalAxis, horizontalAxis);
	}

	protected virtual void OnVerticalAxisChanged(IScale oldValue, IScale newValue)
	{
		OnVerticalAxisChanged();
	}

	private static void VerticalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Annotation annotation = (Annotation)(object)d;
		e.OldValue.SafeSubpropertyChanged(annotation.VerticalAxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(annotation.VerticalAxisSubpropertyChanged_SL, subscribe: true);
		annotation.OnVerticalAxisChanged((IScale)e.OldValue, (IScale)e.NewValue);
	}

	private void VerticalAxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IScale verticalAxis = VerticalAxis;
		OnVerticalAxisChanged(verticalAxis, verticalAxis);
	}

	protected virtual void OnInvalidated(RenderInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RenderInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
