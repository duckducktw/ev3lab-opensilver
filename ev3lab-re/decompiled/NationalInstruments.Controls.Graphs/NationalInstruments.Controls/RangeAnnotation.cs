using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class RangeAnnotation : Annotation
{
	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty HorizontalRangeProperty;

	public static readonly DependencyProperty VerticalRangeProperty;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public static readonly DependencyProperty ArrowHeadAlignmentProperty;

	private IScale _privateBackingFieldForProperty_ActualHorizontalAxis;

	private IScale _privateBackingFieldForProperty_ActualVerticalAxis;

	private RenderTargetOptions _privateBackingFieldForProperty_TargetOptions;

	private static readonly Range<double> _defaultRelativeRange;

	private static readonly IGenericMaker<Func<IDataMapper, Range<double>, IRange>> _getDefaultRangeMaker;

	private static readonly IGenericMaker<Func<IDataMapper, IRange, double, double, IRange>> _shiftRangeMaker;

	private Point _relativeTargetCenter = new Point(0.5, 0.5);

	private VectorRenderTarget _renderTarget;

	private IRange _actualXRange;

	private IRange _actualYRange;

	private AlignmentArgs _arrowHeadAlignmentArgs;

	private Point _dragReferencePoint;

	private bool _isTargetDragging;

	private static readonly RenderTargetOptionsCreator _targetOptionsCreator;

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
		}
	}

	public IRange HorizontalRange
	{
		get
		{
			return (IRange)((DependencyObject)this).GetValue(HorizontalRangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HorizontalRangeProperty, (object)value);
		}
	}

	public IRange VerticalRange
	{
		get
		{
			return (IRange)((DependencyObject)this).GetValue(VerticalRangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VerticalRangeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ArrowHead")]
	public BoundsAlignment ArrowHeadAlignment
	{
		get
		{
			return (BoundsAlignment)((DependencyObject)this).GetValue(ArrowHeadAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrowHeadAlignmentProperty, (object)value);
		}
	}

	private IScale ActualHorizontalAxis
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ActualHorizontalAxis, null))
			{
				ActualHorizontalAxis = HorizontalAxis ?? GraphParent.GetValueOrDefault((IQueryableGraph p) => p.GetDefaultAxis((Orientation)1));
			}
			return _privateBackingFieldForProperty_ActualHorizontalAxis;
		}
		set
		{
			if (!EqualityComparer<IScale>.Default.Equals(_privateBackingFieldForProperty_ActualHorizontalAxis, value))
			{
				IScale privateBackingFieldForProperty_ActualHorizontalAxis = _privateBackingFieldForProperty_ActualHorizontalAxis;
				_privateBackingFieldForProperty_ActualHorizontalAxis = value;
				ActualHorizontalAxisChanged(privateBackingFieldForProperty_ActualHorizontalAxis);
			}
		}
	}

	private IScale ActualVerticalAxis
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ActualVerticalAxis, null))
			{
				ActualVerticalAxis = VerticalAxis ?? GraphParent.GetValueOrDefault((IQueryableGraph p) => p.GetDefaultAxis((Orientation)0));
			}
			return _privateBackingFieldForProperty_ActualVerticalAxis;
		}
		set
		{
			if (!EqualityComparer<IScale>.Default.Equals(_privateBackingFieldForProperty_ActualVerticalAxis, value))
			{
				IScale privateBackingFieldForProperty_ActualVerticalAxis = _privateBackingFieldForProperty_ActualVerticalAxis;
				_privateBackingFieldForProperty_ActualVerticalAxis = value;
				ActualVerticalAxisChanged(privateBackingFieldForProperty_ActualVerticalAxis);
			}
		}
	}

	private RenderTargetOptions TargetOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_TargetOptions, null))
			{
				TargetOptions = _targetOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(AnnotationDraggable.Target));
			}
			return _privateBackingFieldForProperty_TargetOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_TargetOptions, value))
			{
				_privateBackingFieldForProperty_TargetOptions = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeAnnotation()
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected Obj, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected Obj, but got Unknown
		_defaultRelativeRange = new Range<double>(0.4, 0.6);
		_getDefaultRangeMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, Range<double>, IRange>(new Expression<Func<IRange>>[1]
		{
			() => GetDefaultRange<double>(null, default)
		});
		_shiftRangeMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IRange, double, double, IRange>(new Expression<Func<IRange>>[1]
		{
			() => ShiftRange<double, double, DoubleDescriptor>(null, default, 0.0, 0.0)
		});
		_targetOptionsCreator = new RenderTargetOptionsCreator();
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(RangeAnnotation), new PropertyMetadata((object)Brushes.RoyalBlue));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(RangeAnnotation), new PropertyMetadata((object)Brushes.LightBlue));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(RangeAnnotation), new PropertyMetadata((object)1.0, (PropertyChangedCallback)Annotation.OnVisualPropertyChanged));
		HorizontalRangeProperty = DependencyProperty.Register("HorizontalRange", typeof(IRange), typeof(RangeAnnotation), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalRangeChangedShim));
		VerticalRangeProperty = DependencyProperty.Register("VerticalRange", typeof(IRange), typeof(RangeAnnotation), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalRangeChangedShim));
		ArrowHeadAlignmentProperty = DependencyProperty.Register("ArrowHeadAlignment", typeof(BoundsAlignment), typeof(RangeAnnotation), new PropertyMetadata((object)BoundsAlignment.None, (PropertyChangedCallback)ArrowHeadAlignmentChangedShim));
		InitializeType();
	}

	private static void HorizontalRangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeAnnotation rangeAnnotation = (RangeAnnotation)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeAnnotation.HorizontalRangeSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeAnnotation.HorizontalRangeSubpropertyChanged_SL, subscribe: true);
		rangeAnnotation.OnHorizontalRangeChanged();
	}

	private void HorizontalRangeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnHorizontalRangeChanged();
	}

	private static void VerticalRangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeAnnotation rangeAnnotation = (RangeAnnotation)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeAnnotation.VerticalRangeSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeAnnotation.VerticalRangeSubpropertyChanged_SL, subscribe: true);
		rangeAnnotation.OnVerticalRangeChanged();
	}

	private void VerticalRangeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnVerticalRangeChanged();
	}

	private static void ArrowHeadAlignmentChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeAnnotation rangeAnnotation = (RangeAnnotation)(object)d;
		rangeAnnotation.OnArrowHeadAlignmentChanged();
	}

	public RangeAnnotation()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		_actualXRange = new Range<double>(double.NegativeInfinity, double.PositiveInfinity);
		_actualYRange = _defaultRelativeRange;
		_arrowHeadAlignmentArgs = new AlignmentArgs(0.0, 0.0, new Point(0.0, 0.0), Rect.Empty, default);
	}

	protected override Point GetTargetRelativePosition()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return _relativeTargetCenter;
	}

	protected override Point GetArrowHeadRelativePosition()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		return GraphParent.ScreenToRelative(ArrowHeadAlignment.AdjustPosition(_arrowHeadAlignmentArgs));
	}

	protected override void RenderLegendCore(RenderArgs args)
	{
	}

	protected override void RenderGraphCore(RenderArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		_renderTarget = args.RenderTarget as VectorRenderTarget;
		Rect contextBounds = _arrowHeadAlignmentArgs.ContextBounds;
		if (contextBounds.IsEmpty || _arrowHeadAlignmentArgs.ContextBounds != new Rect(new Point(0.0, 0.0), _renderTarget.Size))
		{
			AdjustArrowHeadContextBounds();
		}
		DrawAnnotation();
	}

	protected override void OnDragMoveCore(Point updatedAnnotationRelativePosition, object context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AnnotationDraggable annotationDraggable = (AnnotationDraggable)context;
		Point dragReferencePoint = updatedAnnotationRelativePosition;
		if (annotationDraggable == AnnotationDraggable.Target)
		{
			if (!_isTargetDragging)
			{
				_isTargetDragging = true;
				_dragReferencePoint = _relativeTargetCenter;
			}
			UpdateCaptionReferencePoint(GraphParent.RelativeToScreen(_relativeTargetCenter));
			_actualXRange = ShiftRange(ActualHorizontalAxis, _actualXRange, _dragReferencePoint.X, dragReferencePoint.X);
			_actualYRange = ShiftRange(ActualVerticalAxis, _actualYRange, _dragReferencePoint.Y, dragReferencePoint.Y);
			AdjustArrowHeadContextBounds();
			SetRelativeTargetCenter();
			_dragReferencePoint = dragReferencePoint;
		}
		else
		{
			Point captionScreenCenter = GetCaptionScreenCenter();
			double x = updatedAnnotationRelativePosition.X;
			Size size = _renderTarget.Size;
			double num = x * size.Width;
			double num2 = 1.0 - updatedAnnotationRelativePosition.Y;
			Size size2 = _renderTarget.Size;
			double num3 = num2 * size2.Height;
			double screenXDelta = num - captionScreenCenter.X;
			double screenYDelta = num3 - captionScreenCenter.Y;
			UpdateCaptionOffset(screenXDelta, screenYDelta);
		}
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	protected override void OnDragCompleteCore()
	{
		_isTargetDragging = false;
	}

	protected override void OnParentRegistered()
	{
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
		_actualYRange = VerticalRange ?? GetDefaultRange(ActualVerticalAxis, _defaultRelativeRange);
		Graph item = GraphParent as Graph;
		item.IfNotNull((Graph n) =>
		{
			n.Axes.CollectionChanging += OnAxesCollectionChanging;
		});
		SetRelativeTargetCenter();
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	protected override void OnParentUnregistered(IQueryableGraph oldParent)
	{
		Graph item = oldParent as Graph;
		item.IfNotNull((Graph n) =>
		{
			n.Axes.CollectionChanging += OnAxesCollectionChanging;
		});
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
		TargetOptions = null;
	}

	protected override void OnHorizontalAxisChanged(IScale oldValue, IScale newValue)
	{
		base.OnHorizontalAxisChanged(oldValue, newValue);
		ActualHorizontalAxis = newValue;
	}

	protected override void OnVerticalAxisChanged(IScale oldValue, IScale newValue)
	{
		base.OnVerticalAxisChanged(oldValue, newValue);
		ActualVerticalAxis = newValue;
	}

	protected override void OnArrowHeadSizeChanged(Size oldValue, Size newValue)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		_arrowHeadAlignmentArgs = new AlignmentArgs(_arrowHeadAlignmentArgs.XOffset, _arrowHeadAlignmentArgs.YOffset, _arrowHeadAlignmentArgs.ReferencePoint, _arrowHeadAlignmentArgs.ContextBounds, newValue);
		base.OnArrowHeadSizeChanged(oldValue, newValue);
	}

	private IRange GetDefaultRange(IScale scale, Range<double> relativeRange)
	{
		IDataMapper dataMapper = scale.GetDataMapper(GraphParent);
		Func<IDataMapper, Range<double>, IRange> func = _getDefaultRangeMaker.Make(dataMapper.DataType);
		return func(dataMapper, relativeRange);
	}

	private IRange ShiftRange(IScale scale, IRange range, double oldRelativePosition, double newRelativePosition)
	{
		IDataMapper dataMapper = scale.GetDataMapper(GraphParent);
		Func<IDataMapper, IRange, double, double, IRange> func = _shiftRangeMaker.Make(dataMapper.DataType);
		return func(dataMapper, range, oldRelativePosition, newRelativePosition);
	}

	private static IRange GetDefaultRange<TData>(IDataMapper<TData> dataMapper, Range<double> relativeRange)
	{
		dataMapper.TryInverseMap(relativeRange.Minimum, out var value);
		dataMapper.TryInverseMap(relativeRange.Maximum, out var value2);
		Range<TData> range = new Range<TData>(value, value2);
		return range;
	}

	private static IRange ShiftRange<TData, TOffset, TOperations>(IDataMapper<TData> mapper, Range<TData> range, double oldRelativePosition, double newRelativePosition) where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>
	{
		TOperations val = default;
		mapper.TryInverseMap(oldRelativePosition, out var value);
		mapper.TryInverseMap(newRelativePosition, out var value2);
		TOffset offset = val.Difference(value2, value);
		Range<TData> range2 = new Range<TData>(val.Add(range.Minimum, offset), val.Add(range.Maximum, offset), val);
		return range2;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ActualHorizontalAxisChanged(IScale oldValue)
	{
		if (HasParent)
		{
			IScale actualHorizontalAxis = ActualHorizontalAxis;
			oldValue.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged -= HorizontalAxisDataMapperChanged;
			});
			actualHorizontalAxis.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged += HorizontalAxisDataMapperChanged;
			});
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ActualVerticalAxisChanged(IScale oldValue)
	{
		if (HasParent)
		{
			IScale actualVerticalAxis = ActualVerticalAxis;
			oldValue.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged -= VerticalAxisDataMapperChanged;
			});
			actualVerticalAxis.IfNotNull((IScale o) =>
			{
				o.GetDataMapper(GraphParent).DataMapperChanged += VerticalAxisDataMapperChanged;
			});
		}
	}

	private void HorizontalAxisDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void VerticalAxisDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnHorizontalRangeChanged()
	{
		_actualXRange = HorizontalRange;
		if (ActualHorizontalAxis != null)
		{
			IDataMapper dataMapper = ActualHorizontalAxis.GetDataMapper(GraphParent);
			double num = dataMapper.UnsafeMap(HorizontalRange.GetMinimum());
			double num2 = dataMapper.UnsafeMap(HorizontalRange.GetMaximum());
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num2 > 1.0)
			{
				num2 = 1.0;
			}
			_relativeTargetCenter.X = (num + num2) / 2.0;
			AdjustArrowHeadContextBounds();
		}
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnVerticalRangeChanged()
	{
		_actualYRange = VerticalRange;
		if (ActualVerticalAxis != null)
		{
			IDataMapper dataMapper = ActualVerticalAxis.GetDataMapper(GraphParent);
			double num = dataMapper.UnsafeMap(VerticalRange.GetMinimum());
			double num2 = dataMapper.UnsafeMap(VerticalRange.GetMaximum());
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num2 > 1.0)
			{
				num2 = 1.0;
			}
			_relativeTargetCenter.Y = (num + num2) / 2.0;
			AdjustArrowHeadContextBounds();
		}
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void OnArrowHeadAlignmentChanged()
	{
		OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
	}

	private void AdjustArrowHeadContextBounds()
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		IDataMapper dataMapper = ActualHorizontalAxis.GetDataMapper(GraphParent);
		IDataMapper dataMapper2 = ActualVerticalAxis.GetDataMapper(GraphParent);
		double num = dataMapper.UnsafeMap(_actualXRange.GetMinimum());
		double num2 = dataMapper.UnsafeMap(_actualXRange.GetMaximum());
		double num3 = dataMapper2.UnsafeMap(_actualYRange.GetMinimum());
		double num4 = dataMapper2.UnsafeMap(_actualYRange.GetMaximum());
		if ((!(num3 > 1.0) || !(num4 > 1.0)) && (!(num4 < 0.0) || !(num3 < 0.0)))
		{
			num3 = Math.Max(0.0, num3);
			num4 = Math.Min(1.0, num4);
		}
		else if (num3 > 1.0)
		{
			num4 = num3 + 1.0;
		}
		else
		{
			num3 = num4 - 1.0;
		}
		if ((!(num > 1.0) || !(num2 > 1.0)) && (!(num2 < 0.0) || !(num < 0.0)))
		{
			num = Math.Max(0.0, num);
			num2 = Math.Min(1.0, num2);
		}
		else if (num > 1.0)
		{
			num2 = num + 1.0;
		}
		else
		{
			num = num2 - 1.0;
		}
		Rect contextBounds = _arrowHeadAlignmentArgs.ContextBounds;
		Point val = GraphParent.RelativeToScreen(new Point(num, 0.0));
		double x = val.X;
		x = ((x == double.NegativeInfinity) ? double.MinValue : x);
		Point val2 = GraphParent.RelativeToScreen(new Point(num2, 0.0));
		double x2 = val2.X;
		x2 = ((x2 == double.PositiveInfinity) ? double.MaxValue : x2);
		double num5 = x2 - x;
		Point val3 = GraphParent.RelativeToScreen(new Point(0.0, num4));
		double y = val3.Y;
		y = ((y == double.PositiveInfinity) ? double.MaxValue : y);
		Point val4 = GraphParent.RelativeToScreen(new Point(0.0, num3));
		double y2 = val4.Y;
		y2 = ((y2 == double.NegativeInfinity) ? double.MinValue : y2);
		double num6 = y2 - y;
		num5 = (double.IsInfinity(num5) ? 1.0 : num5);
		num6 = (double.IsInfinity(num6) ? 1.0 : num6);
		_arrowHeadAlignmentArgs = new AlignmentArgs(contextBounds: new Rect(x, y, num5, num6), xOffset: _arrowHeadAlignmentArgs.XOffset, yOffset: _arrowHeadAlignmentArgs.YOffset, referencePoint: new Point((x + x2) / 2.0, (y + y2) / 2.0), itemSize: ArrowHeadSize);
	}

	private double GetRelativeCenter(IScale axis, IRange range)
	{
		IDataMapper dataMapper = axis.GetDataMapper(GraphParent);
		double num = dataMapper.UnsafeMap(range.GetMinimum());
		double num2 = dataMapper.UnsafeMap(range.GetMaximum());
		if (num <= 0.0)
		{
			if (num2 >= 1.0)
			{
				return 0.5;
			}
			return num2 / 2.0;
		}
		if (num2 >= 1.0)
		{
			double num3 = num;
			return (num3 < 0.0) ? 0.5 : ((1.0 + num3) / 2.0);
		}
		return (num + num2) / 2.0;
	}

	private void SetRelativeTargetCenter()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		_relativeTargetCenter = new Point(GetRelativeCenter(ActualHorizontalAxis, _actualXRange), GetRelativeCenter(ActualVerticalAxis, _actualYRange));
	}

	private void OnAxesCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		ActualHorizontalAxis = null;
		ActualVerticalAxis = null;
	}

	private void DrawAnnotation()
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		IDataMapper dataMapper = ActualHorizontalAxis.GetDataMapper(GraphParent);
		IDataMapper dataMapper2 = ActualVerticalAxis.GetDataMapper(GraphParent);
		double val = dataMapper.UnsafeMap(_actualXRange.GetMaximum());
		double val2 = dataMapper.UnsafeMap(_actualXRange.GetMinimum());
		double val3 = dataMapper2.UnsafeMap(_actualYRange.GetMaximum());
		double val4 = dataMapper2.UnsafeMap(_actualYRange.GetMinimum());
		val = Math.Min(1.0, val);
		val2 = Math.Max(0.0, val2);
		val3 = Math.Min(1.0, val3);
		val4 = Math.Max(0.0, val4);
		if (val2 > 1.0)
		{
			val = val2 + 1.0;
		}
		else if (val < 0.0)
		{
			val2 = val - 1.0;
		}
		if (val4 > 1.0)
		{
			val3 = val4 + 1.0;
		}
		else if (val3 < 0.0)
		{
			val4 = val3 - 1.0;
		}
		Point val5 = GraphParent.RelativeToScreen(new Point(val2, val3));
		Point val6 = GraphParent.RelativeToScreen(new Point(val, val4));
		Size screenSize = new Size(val6.X - val5.X, val6.Y - val5.Y);
		_renderTarget.DrawShape(TargetOptions, new Point((val + val2) / 2.0, (val3 + val4) / 2.0), PointShape.Rectangle, screenSize);
	}

	private static void InitializeType()
	{
		_targetOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, FillProperty).AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty).AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty);
	}
}
