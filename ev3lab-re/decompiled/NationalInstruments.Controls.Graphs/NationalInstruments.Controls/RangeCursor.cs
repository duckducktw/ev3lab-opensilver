using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class RangeCursor : CursorBase
{
	private enum MouseInteractionArea
	{
		Fill,
		Top,
		Bottom,
		Left,
		Right
	}

	internal const double DefaultRelativeMin = 0.4;

	internal const double DefaultRelativeMax = 0.6;

	private double _relativeLeft = double.NaN;

	private double _relativeRight = double.NaN;

	private double _relativeTop = double.NaN;

	private double _relativeBottom = double.NaN;

	private double _dragStartRelativeLeft;

	private double _dragStartRelativeRight;

	private double _dragStartRelativeTop;

	private double _dragStartRelativeBottom;

	private Point _dragStartRelativePosition;

	private bool _validAxes;

	private bool _isVertical;

	private bool _isHorizontal;

	private CursorDataTypeHelper _horizontalHelper = CursorDataTypeHelper.NullImplementation;

	private CursorDataTypeHelper _verticalHelper = CursorDataTypeHelper.NullImplementation;

	private SingleValuePresenter _horizontalPresenter;

	private SingleValuePresenter _verticalPresenter;

	private static readonly RenderTargetOptionsCreator _mouseBorderOptionsCreator;

	private static readonly RenderTargetOptionsCreator _mouseFillOptionsCreator;

	private static readonly RenderTargetOptionsCreator _displayOptionsCreator;

	public static readonly DependencyProperty HorizontalAxisProperty;

	public static readonly DependencyProperty VerticalAxisProperty;

	public static readonly DependencyProperty HorizontalRangeProperty;

	public static readonly DependencyProperty VerticalRangeProperty;

	public static readonly DependencyProperty IsFillHitTestVisibleProperty;

	public static readonly DependencyProperty FillBrushProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_DisplayOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseFillOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseTopOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseBottomOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseLeftOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseRightOptions;

	private static readonly DependencyProperty ActualHorizontalAxisPropertyKey;

	internal static readonly DependencyProperty ActualHorizontalAxisProperty;

	private static readonly DependencyProperty ActualVerticalAxisPropertyKey;

	internal static readonly DependencyProperty ActualVerticalAxisProperty;

	private static readonly DependencyProperty ActualHorizontalRangePropertyKey;

	internal static readonly DependencyProperty ActualHorizontalRangeProperty;

	private static readonly DependencyProperty ActualVerticalRangePropertyKey;

	internal static readonly DependencyProperty ActualVerticalRangeProperty;

	public IScaleObserver ActualHorizontalAxis
	{
		get
		{
			return (IScaleObserver)((DependencyObject)this).GetValue(ActualHorizontalAxisProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualHorizontalAxisPropertyKey, (object)value);
		}
	}

	public IScaleObserver ActualVerticalAxis
	{
		get
		{
			return (IScaleObserver)((DependencyObject)this).GetValue(ActualVerticalAxisProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualVerticalAxisPropertyKey, (object)value);
		}
	}

	public IRange ActualHorizontalRange
	{
		get
		{
			return (IRange)((DependencyObject)this).GetValue(ActualHorizontalRangeProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualHorizontalRangePropertyKey, (object)value);
		}
	}

	public IRange ActualVerticalRange
	{
		get
		{
			return (IRange)((DependencyObject)this).GetValue(ActualVerticalRangeProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualVerticalRangePropertyKey, (object)value);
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

	public bool IsFillHitTestVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsFillHitTestVisibleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsFillHitTestVisibleProperty, (object)value);
		}
	}

	public Brush FillBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillBrushProperty, (object)value);
		}
	}

	private RenderTargetOptions DisplayOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DisplayOptions, null))
			{
				DisplayOptions = _displayOptionsCreator.CreateOptions((DependencyObject)(object)this);
			}
			return _privateBackingFieldForProperty_DisplayOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_DisplayOptions, value))
			{
				_privateBackingFieldForProperty_DisplayOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseFillOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseFillOptions, null))
			{
				MouseFillOptions = _mouseFillOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(MouseInteractionArea.Fill));
			}
			return _privateBackingFieldForProperty_MouseFillOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseFillOptions, value))
			{
				_privateBackingFieldForProperty_MouseFillOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseTopOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseTopOptions, null))
			{
				MouseTopOptions = _mouseBorderOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(MouseInteractionArea.Top));
			}
			return _privateBackingFieldForProperty_MouseTopOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseTopOptions, value))
			{
				_privateBackingFieldForProperty_MouseTopOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseBottomOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseBottomOptions, null))
			{
				MouseBottomOptions = _mouseBorderOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(MouseInteractionArea.Bottom));
			}
			return _privateBackingFieldForProperty_MouseBottomOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseBottomOptions, value))
			{
				_privateBackingFieldForProperty_MouseBottomOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseLeftOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseLeftOptions, null))
			{
				MouseLeftOptions = _mouseBorderOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(MouseInteractionArea.Left));
			}
			return _privateBackingFieldForProperty_MouseLeftOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseLeftOptions, value))
			{
				_privateBackingFieldForProperty_MouseLeftOptions = value;
			}
		}
	}

	private RenderTargetOptions MouseRightOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseRightOptions, null))
			{
				MouseRightOptions = _mouseBorderOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(MouseInteractionArea.Right));
			}
			return _privateBackingFieldForProperty_MouseRightOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseRightOptions, value))
			{
				_privateBackingFieldForProperty_MouseRightOptions = value;
			}
		}
	}

	public IList<IBuffer> RetrieveValues(IPlot plot)
	{
		GuardHasParentAndInvalidAxis();
		IScaleObserver actualHorizontalAxis = ActualHorizontalAxis;
		IScaleObserver actualVerticalAxis = ActualVerticalAxis;
		int num = GraphParent.AllPlots.IndexOf(plot);
		plot.GuardParam("plot").NotNull().Satisfies(num >= 0, "Parent must contain the plot", new object[0])
			.Satisfies(actualHorizontalAxis == null || GraphParent.GetPlots(actualHorizontalAxis).Contains(GraphParent.AllPlots[num]), "plot must contain the ActualHorizontalAxis", new object[0])
			.Satisfies(actualVerticalAxis == null || GraphParent.GetPlots(actualVerticalAxis).Contains(GraphParent.AllPlots[num]), "plot must contain the ActualVerticalAxis", new object[0]);
		return GraphParent.FindValues(plot, ActualHorizontalRange, ActualVerticalRange, isInclusive: true);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Not an issue")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	public Range<double>? GetRelativeHorizontalRange()
	{
		GuardHasParentAndInvalidAxis();
		if (!double.IsNaN(_relativeLeft))
		{
			return new Range<double>(_relativeLeft, _relativeRight);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Not an issue")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	public Range<double>? GetRelativeVerticalRange()
	{
		GuardHasParentAndInvalidAxis();
		if (!double.IsNaN(_relativeBottom))
		{
			return new Range<double>(_relativeBottom, _relativeTop);
		}
		return null;
	}

	public void SetRelativeHorizontalRange(Range<double> range)
	{
		GuardHasParentAndInvalidAxis();
		_relativeLeft = range.Minimum;
		_relativeRight = range.Maximum;
		UpdateFromRelativePositionChange(SearchDimensions.Horizontal);
	}

	public void SetRelativeVerticalRange(Range<double> range)
	{
		GuardHasParentAndInvalidAxis();
		_relativeBottom = range.Minimum;
		_relativeTop = range.Maximum;
		UpdateFromRelativePositionChange(SearchDimensions.Vertical);
	}

	public void SetRelativeRanges(Range<double> horizontalRange, Range<double> verticalRange)
	{
		GuardHasParentAndInvalidAxis();
		_relativeLeft = horizontalRange.Minimum;
		_relativeRight = horizontalRange.Maximum;
		_relativeBottom = verticalRange.Minimum;
		_relativeTop = verticalRange.Maximum;
		UpdateFromRelativePositionChange(SearchDimensions.HorizontalAndVertical);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Point GetScreenMinimumPosition()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidAxis();
		return GetScreenPosition((IEnumerable<double> values) => values.Min());
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Point GetScreenMaximumPosition()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidAxis();
		return GetScreenPosition((IEnumerable<double> values) => values.Max());
	}

	public void SetScreenRange(Point minimum, Point maximum)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidAxis();
		Point[] source = new Point[2]
		{
			GraphParent.ScreenToRelative(minimum),
			GraphParent.ScreenToRelative(maximum)
		};
		if (_isHorizontal)
		{
			_relativeLeft = source.Select((Point pt) => pt.X).Min();
			_relativeRight = source.Select((Point pt) => pt.X).Max();
		}
		if (_isVertical)
		{
			_relativeBottom = source.Select((Point pt) => pt.Y).Min();
			_relativeTop = source.Select((Point pt) => pt.Y).Max();
		}
		UpdateFromRelativePositionChange(SearchDimensions.None);
	}

	protected override void OnParentRegistered()
	{
		GraphParent.GuardParam("parent").Satisfies(!(GraphParent is PolarGraph), "PolarGraph not supported", new object[0]);
		GraphParent.AllScales.CollectionChanging += OnParentScalesChanging;
		GraphParent.DataProcessed += OnParentDataProcessed;
		ActualHorizontalRange = HorizontalRange;
		ActualVerticalRange = VerticalRange;
		UpdateFromAxisChanges();
	}

	protected override void OnParentUnregistered(IQueryableGraph oldParent)
	{
		oldParent.AllScales.CollectionChanging -= OnParentScalesChanging;
		oldParent.DataProcessed -= OnParentDataProcessed;
		ActualHorizontalAxis = null;
		ActualHorizontalRange = null;
		ActualVerticalAxis = null;
		ActualVerticalRange = null;
		_horizontalPresenter = null;
		_verticalPresenter = null;
	}

	protected override void RenderGraphCore(RenderArgs args)
	{
		if (_validAxes)
		{
			double actualRelativeValue = GetActualRelativeValue(_relativeLeft, -0.5);
			double actualRelativeValue2 = GetActualRelativeValue(_relativeRight, 1.5);
			double actualRelativeValue3 = GetActualRelativeValue(_relativeTop, -0.5);
			double actualRelativeValue4 = GetActualRelativeValue(_relativeBottom, 1.5);
			Buffer<double> xRelativeValues = new double[4] { actualRelativeValue, actualRelativeValue, actualRelativeValue2, actualRelativeValue2 }.ToBuffer();
			Buffer<double> yRelativeValues = new double[4] { actualRelativeValue4, actualRelativeValue3, actualRelativeValue3, actualRelativeValue4 }.ToBuffer();
			IRenderTarget renderTarget = args.RenderTarget;
			renderTarget.DrawArea(IsMouseEnabled ? MouseFillOptions : DisplayOptions, xRelativeValues, yRelativeValues);
			if (IsMouseEnabled)
			{
				DrawLines(renderTarget, actualRelativeValue, actualRelativeValue3, actualRelativeValue2, actualRelativeValue4);
			}
			IVectorRenderTarget target = renderTarget as IVectorRenderTarget;
			DrawLabel(target, actualRelativeValue, actualRelativeValue3, actualRelativeValue2, actualRelativeValue4);
			DrawRanges(target, actualRelativeValue, actualRelativeValue3, actualRelativeValue2, actualRelativeValue4);
		}
	}

	protected override void RenderLegendCore(LegendRenderArgs args)
	{
		Buffer<double> xRelativeValues = (_isHorizontal ? new double[4] { 0.25, 0.25, 0.75, 0.75 }.ToBuffer() : new double[4] { -1.0, -1.0, 2.0, 2.0 }.ToBuffer());
		Buffer<double> yRelativeValues = (_isVertical ? new double[4] { 0.25, 0.75, 0.75, 0.25 }.ToBuffer() : new double[4] { -1.0, 2.0, 2.0, -1.0 }.ToBuffer());
		_ = args.RenderTarget;
		args.RenderTarget.DrawArea(DisplayOptions, xRelativeValues, yRelativeValues);
	}

	protected override void OnSnapToDataChangedCore(bool oldValue, bool newValue)
	{
		UpdateFromDataChange(rangesChanged: false);
	}

	protected override Point GetCursorDragStartScreenPosition(Point mouseScreenStartPosition, object context)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((MouseInteractionArea)context == MouseInteractionArea.Fill)
		{
			_dragStartRelativePosition = GraphParent.ScreenToRelative(mouseScreenStartPosition);
			_dragStartRelativeLeft = _relativeLeft;
			_dragStartRelativeRight = _relativeRight;
			_dragStartRelativeTop = _relativeTop;
			_dragStartRelativeBottom = _relativeBottom;
		}
		return mouseScreenStartPosition;
	}

	protected override void OnDragMoveCore(Point updatedCursorRelativePosition, object context)
	{
		switch ((MouseInteractionArea)context)
		{
		case MouseInteractionArea.Left:
			_relativeLeft = updatedCursorRelativePosition.X;
			break;
		case MouseInteractionArea.Right:
			_relativeRight = updatedCursorRelativePosition.X;
			break;
		case MouseInteractionArea.Top:
			_relativeTop = updatedCursorRelativePosition.Y;
			break;
		case MouseInteractionArea.Bottom:
			_relativeBottom = updatedCursorRelativePosition.Y;
			break;
		case MouseInteractionArea.Fill:
			if (_isHorizontal)
			{
				double num = updatedCursorRelativePosition.X - _dragStartRelativePosition.X;
				_relativeLeft = _dragStartRelativeLeft + num;
				_relativeRight = _dragStartRelativeRight + num;
			}
			if (_isVertical)
			{
				double num2 = updatedCursorRelativePosition.Y - _dragStartRelativePosition.Y;
				_relativeBottom = _dragStartRelativeBottom + num2;
				_relativeTop = _dragStartRelativeTop + num2;
			}
			break;
		}
		UpdateFromRelativePositionChange(SearchDimensions.None);
	}

	protected override void OnDragCompleteCore()
	{
		OnDragCompleted(EventArgs.Empty);
	}

	private void GuardHasParentAndInvalidAxis()
	{
		HasParent.GuardValue("HasParent").IsEqualTo(expected: true, "Cursor must be a child of a graph", new object[0]);
		_validAxes.GuardValue("_validAxes").IsEqualTo(expected: true, "HorizontalAxis and VerticalAxis must be null or belong to graph.", new object[0]);
	}

	private bool IsValidAxis(IScale axis, Orientation expectedOrientation)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (axis == null)
		{
			return true;
		}
		if (GraphParent.ContainsAxis(axis))
		{
			return GraphParent.GetOrientation(axis) == expectedOrientation;
		}
		return false;
	}

	private void UpdateFromAxisChanges()
	{
		IScale horizontalAxis = HorizontalAxis;
		IScale verticalAxis = VerticalAxis;
		_validAxes = IsValidAxis(horizontalAxis, (Orientation)1) && IsValidAxis(verticalAxis, (Orientation)0);
		if (_validAxes)
		{
			_isVertical = verticalAxis != null || VerticalRange != null;
			if (_isVertical)
			{
				ActualVerticalAxis = GetActualAxis((Orientation)0, verticalAxis);
				verticalAxis = ActualVerticalAxis.Value;
				_verticalHelper = CursorDataTypeHelper.ChangeHelper(GraphParent, verticalAxis, _verticalHelper);
				TrySetActualVerticalRangeInternal(_verticalHelper.ConvertRange(ActualVerticalRange));
			}
			else
			{
				ActualVerticalAxis = null;
				_verticalHelper = CursorDataTypeHelper.NullImplementation;
				ActualVerticalRange = null;
			}
			_isHorizontal = !_isVertical || horizontalAxis != null || HorizontalRange != null;
			if (_isHorizontal)
			{
				ActualHorizontalAxis = GetActualAxis((Orientation)1, horizontalAxis);
				horizontalAxis = ActualHorizontalAxis.Value;
				_horizontalHelper = CursorDataTypeHelper.ChangeHelper(GraphParent, horizontalAxis, _horizontalHelper);
				TrySetActualHorizontalRangeInternal(_horizontalHelper.ConvertRange(ActualHorizontalRange));
			}
			else
			{
				ActualHorizontalAxis = null;
				_horizontalHelper = CursorDataTypeHelper.NullImplementation;
				ActualHorizontalRange = null;
			}
			UpdateFromDataChange(rangesChanged: true);
		}
		else
		{
			ActualHorizontalAxis = null;
			ActualHorizontalRange = null;
			ActualVerticalAxis = null;
			ActualVerticalRange = null;
		}
	}

	private IScaleObserver GetActualAxis(Orientation orientation, IScale userDeclaredAxis)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int num = GraphParent.AllScales.IndexOf(userDeclaredAxis);
		IScaleObserver scaleObserver;
		if (num >= 0)
		{
			scaleObserver = GraphParent.AllScales[num];
		}
		else
		{
			scaleObserver = (orientation.IsVertical() ? ActualVerticalAxis : ActualHorizontalAxis);
			if (scaleObserver == null || !IsValidAxis(scaleObserver, orientation))
			{
				scaleObserver = GraphParent.GetDefaultAxis(orientation);
			}
		}
		return scaleObserver;
	}

	private void UpdateFromDataChange(bool rangesChanged)
	{
		if (_validAxes)
		{
			IRange range = AdjustRange(SearchDimensions.Horizontal, ActualHorizontalRange);
			IScale actualHorizontalAxis = ActualHorizontalAxis;
			bool rangeChanged = TrySetActualHorizontalRangeInternal(range) || rangesChanged;
			_relativeLeft = GetRelativeValue(range, actualHorizontalAxis, _relativeLeft, rangeChanged, useRangeMin: true);
			_relativeRight = GetRelativeValue(range, actualHorizontalAxis, _relativeRight, rangeChanged, useRangeMin: false);
			IRange range2 = AdjustRange(SearchDimensions.Vertical, ActualVerticalRange);
			IScale actualVerticalAxis = ActualVerticalAxis;
			bool rangeChanged2 = TrySetActualVerticalRangeInternal(range2) || rangesChanged;
			_relativeBottom = GetRelativeValue(range2, actualVerticalAxis, _relativeBottom, rangeChanged2, useRangeMin: true);
			_relativeTop = GetRelativeValue(range2, actualVerticalAxis, _relativeTop, rangeChanged2, useRangeMin: false);
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			OnPositionChanged(EventArgs.Empty);
		}
	}

	private double GetRelativeValue(IRange range, IScale axis, double fallbackValue, bool rangeChanged, bool useRangeMin)
	{
		if (!rangeChanged)
		{
			return fallbackValue;
		}
		if (range == null)
		{
			return double.NaN;
		}
		return GraphParent.DataToRelative(axis, useRangeMin ? range.GetMinimum() : range.GetMaximum());
	}

	private void UpdateFromRelativePositionChange(SearchDimensions dimensionsToAlwaysSet)
	{
		IRange newRange = (((dimensionsToAlwaysSet & SearchDimensions.Horizontal) == SearchDimensions.Horizontal || _isHorizontal) ? GetDataRange(SearchDimensions.Horizontal, ref _relativeLeft, ref _relativeRight) : null);
		bool flag = TrySetActualHorizontalRangeInternal(newRange);
		IRange newRange2 = (((dimensionsToAlwaysSet & SearchDimensions.Vertical) == SearchDimensions.Vertical || _isVertical) ? GetDataRange(SearchDimensions.Vertical, ref _relativeBottom, ref _relativeTop) : null);
		bool flag2 = TrySetActualVerticalRangeInternal(newRange2);
		if (flag || flag2)
		{
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			OnPositionChanged(EventArgs.Empty);
		}
	}

	private IRange GetDataRange(SearchDimensions dimension, ref double relativeMin, ref double relativeMax)
	{
		IScale scale = ((dimension == SearchDimensions.Horizontal) ? ActualHorizontalAxis : ActualVerticalAxis);
		CursorDataTypeHelper cursorDataTypeHelper = ((dimension == SearchDimensions.Horizontal) ? _horizontalHelper : _verticalHelper);
		if (relativeMin > relativeMax)
		{
			double num = relativeMax;
			relativeMax = relativeMin;
			relativeMin = num;
		}
		object dataMin = GraphParent.RelativeToData(scale, relativeMin);
		object dataMax = GraphParent.RelativeToData(scale, relativeMax);
		IRange range = AdjustRange(dimension, cursorDataTypeHelper.CreateRange(dataMin, dataMax));
		relativeMin = GraphParent.DataToRelative(scale, range.GetMinimum());
		relativeMax = GraphParent.DataToRelative(scale, range.GetMaximum());
		return range;
	}

	private IEnumerable<PlotValue> FindNearestValues(IScale axis, object startingDataValue, GraphQueryArgs args)
	{
		double relativeValue = GraphParent.DataToRelative(axis, startingDataValue);
		return GraphParent.FindNearestValues(axis, relativeValue, args);
	}

	private IRange AdjustRange(SearchDimensions dimension, IRange startingDataRange)
	{
		bool flag = dimension == SearchDimensions.Horizontal;
		IScale scale = (flag ? ActualHorizontalAxis : ActualVerticalAxis);
		if (scale == null)
		{
			return startingDataRange;
		}
		if (startingDataRange == null)
		{
			double num = (flag ? _relativeLeft : _relativeBottom);
			double num2 = (flag ? _relativeRight : _relativeTop);
			object dataMin = GraphParent.RelativeToData(scale, double.IsNaN(num) ? 0.4 : num);
			object dataMax = GraphParent.RelativeToData(scale, double.IsNaN(num2) ? 0.6 : num2);
			CursorDataTypeHelper cursorDataTypeHelper = (flag ? _horizontalHelper : _verticalHelper);
			startingDataRange = cursorDataTypeHelper.CreateRange(dataMin, dataMax);
		}
		IRange range = null;
		if (SnapToData)
		{
			GraphQueryArgs args = new GraphQueryArgs(PlotsToSearch.Any, dimension, SearchDirections.ForwardAndReverse, isInclusive: true);
			PlotValue plotValue = FindNearestValues(scale, startingDataRange.GetMinimum(), args).FirstOrDefault();
			if (plotValue != null)
			{
				PlotValue plotValue2 = FindNearestValues(scale, startingDataRange.GetMaximum(), args).First();
				int index = ((!flag) ? 1 : 0);
				range = Range.Create(plotValue.Value[index], plotValue2.Value[index]);
			}
		}
		return range ?? startingDataRange;
	}

	private bool TrySetActualHorizontalRangeInternal(IRange newRange)
	{
		bool flag = !object.Equals(ActualHorizontalRange, newRange);
		if (flag)
		{
			ActualHorizontalRange = newRange;
		}
		return flag;
	}

	private bool TrySetActualVerticalRangeInternal(IRange newRange)
	{
		bool flag = !object.Equals(ActualVerticalRange, newRange);
		if (flag)
		{
			ActualVerticalRange = newRange;
		}
		return flag;
	}

	private static double GetActualRelativeValue(double originalRelativeValue, double fallbackValue)
	{
		if (!double.IsNaN(originalRelativeValue))
		{
			return originalRelativeValue;
		}
		return fallbackValue;
	}

	private Point GetScreenPosition(Func<IEnumerable<double>, double> selector)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		double actualRelativeValue = GetActualRelativeValue(_relativeLeft, 0.0);
		double actualRelativeValue2 = GetActualRelativeValue(_relativeRight, 1.0);
		double actualRelativeValue3 = GetActualRelativeValue(_relativeTop, 0.0);
		double actualRelativeValue4 = GetActualRelativeValue(_relativeBottom, 1.0);
		Point[] source = new Point[4]
		{
			GraphParent.RelativeToScreen(new Point(actualRelativeValue, actualRelativeValue3)),
			GraphParent.RelativeToScreen(new Point(actualRelativeValue2, actualRelativeValue3)),
			GraphParent.RelativeToScreen(new Point(actualRelativeValue, actualRelativeValue4)),
			GraphParent.RelativeToScreen(new Point(actualRelativeValue2, actualRelativeValue4))
		};
		double num = selector(source.Select((Point pt) => pt.X));
		double num2 = selector(source.Select((Point pt) => pt.Y));
		return new Point(num, num2);
	}

	private void OnParentScalesChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(UpdateFromAxisChanges);
	}

	private void OnParentDataProcessed(object sender, DataProcessedEventArgs e)
	{
		UpdateFromDataChange(rangesChanged: true);
	}

	private void OnHorizontalAxisChanged()
	{
		if (HasParent)
		{
			ActualHorizontalAxis = null;
			UpdateFromAxisChanges();
		}
	}

	private void OnVerticalAxisChanged()
	{
		if (HasParent)
		{
			ActualVerticalAxis = null;
			UpdateFromAxisChanges();
		}
	}

	private void OnHorizontalRangeChanged()
	{
		if (HasParent)
		{
			ActualHorizontalRange = HorizontalRange;
			UpdateFromAxisChanges();
		}
	}

	private void OnVerticalRangeChanged()
	{
		if (HasParent)
		{
			ActualVerticalRange = VerticalRange;
			UpdateFromAxisChanges();
		}
	}

	private static void OnActualAxisChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeCursor self = d.AssertType<RangeCursor>(new string[0]);
		IScaleObserver item = e.OldValue.AssertTypeOrNull<IScaleObserver>(new string[0]);
		IScaleObserver item2 = e.NewValue.AssertTypeOrNull<IScaleObserver>(new string[0]);
		item.IfNotNull((IScaleObserver r) =>
		{
			r.Change -= self.OnActualAxisReferenceChange;
		});
		item2.IfNotNull((IScaleObserver r) =>
		{
			r.Change += self.OnActualAxisReferenceChange;
		});
	}

	private void OnActualAxisReferenceChange(object sender, ObservedChangeEventArgs e)
	{
		if (e.Source == ObservedChangeSource.ObserverProperty)
		{
			UpdateFromAxisChanges();
		}
	}

	private void DrawLines(IRenderTarget target, double left, double top, double right, double bottom)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Point relativeStart = new Point(left, top);
		Point val = new Point(right, top);
		Point val2 = new Point(left, bottom);
		Point relativeEnd = new Point(right, bottom);
		if (_isHorizontal)
		{
			target.DrawLine(MouseLeftOptions, relativeStart, val2);
			target.DrawLine(MouseRightOptions, val, relativeEnd);
		}
		if (_isVertical)
		{
			target.DrawLine(MouseTopOptions, relativeStart, val);
			target.DrawLine(MouseBottomOptions, val2, relativeEnd);
		}
	}

	private void DrawLabel(IVectorRenderTarget target, double left, double top, double right, double bottom)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (target != null && (int)LabelVisibility == 0)
		{
			((FrameworkElement)LabelPresenter).Margin = GetLabelMargin();
			if (_isHorizontal)
			{
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Near);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Center);
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)LabelPresenter, (top + bottom) / 2.0);
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)LabelPresenter, left);
			}
			else
			{
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Center);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Near);
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)LabelPresenter, top);
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)LabelPresenter, (left + right) / 2.0);
			}
			target.AddUIElement((UIElement)(object)LabelPresenter);
		}
	}

	private void DrawRanges(IVectorRenderTarget target, double left, double top, double right, double bottom)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (target == null || (int)ValueLabelVisibility != 0)
		{
			return;
		}
		if (_isHorizontal)
		{
			if (_horizontalPresenter == null)
			{
				_horizontalPresenter = CreateSingleValuePresenter("ActualHorizontalRange");
			}
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)_horizontalPresenter, RelativeAlignment.Near);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)_horizontalPresenter, RelativeAlignment.Center);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)_horizontalPresenter, right);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)_horizontalPresenter, (top + bottom) / 2.0);
			target.AddUIElement((UIElement)(object)_horizontalPresenter);
		}
		if (_isVertical)
		{
			if (_verticalPresenter == null)
			{
				_verticalPresenter = CreateSingleValuePresenter("ActualVerticalRange");
			}
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)_horizontalPresenter, RelativeAlignment.Center);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)_horizontalPresenter, RelativeAlignment.Far);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)_horizontalPresenter, (left + right) / 2.0);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)_horizontalPresenter, bottom);
			target.AddUIElement((UIElement)(object)_verticalPresenter);
		}
	}

	private SingleValuePresenter CreateSingleValuePresenter(string valuePath)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SingleValuePresenter singleValuePresenter = new SingleValuePresenter();
		((UIElement)singleValuePresenter).IsHitTestVisible = false;
		((FrameworkElement)singleValuePresenter).Margin = GetLabelMargin();
		SingleValuePresenter singleValuePresenter2 = singleValuePresenter;
		((FrameworkElement)singleValuePresenter2).SetBinding(SingleValuePresenter.ValueProperty, this.CreateBinding(valuePath));
		((FrameworkElement)singleValuePresenter2).SetBinding(SingleValuePresenter.ValuePresenterProperty, this.CreateBinding(CursorBase.ValuePresenterProperty));
		return singleValuePresenter2;
	}

	private Thickness GetLabelMargin()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		double num = CrosshairThickness / 2.0 + 2.0;
		double num2 = CrosshairThickness / 2.0 + 2.0;
		return new Thickness(num, num2, num, num2);
	}

	private static void InitializeType()
	{
		_mouseBorderOptionsCreator.AddSetting(RenderTargetOptionsSetting.EnableHitTesting, false).AddProperty(RenderTargetOptionsProperty.Cursor, CursorBase.CursorProperty).AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.HitTestCrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.Stroke, Brushes.Transparent)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1)
			.AddSetting(RenderTargetOptionsSetting.IsClosed, true);
		_mouseFillOptionsCreator.AddProperty(RenderTargetOptionsProperty.Cursor, CursorBase.CursorProperty).AddProperty(RenderTargetOptionsProperty.IsHitTestVisible, IsFillHitTestVisibleProperty).AddProperty(RenderTargetOptionsProperty.Fill, FillBrushProperty)
			.AddProperty(RenderTargetOptionsProperty.Stroke, CursorBase.CrosshairBrushProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashArray, CursorBase.CrosshairDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.CrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1)
			.AddSetting(RenderTargetOptionsSetting.IsClosed, true);
		_displayOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, FillBrushProperty).AddProperty(RenderTargetOptionsProperty.Stroke, CursorBase.CrosshairBrushProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, CursorBase.CrosshairDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.CrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1)
			.AddSetting(RenderTargetOptionsSetting.IsClosed, true);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeCursor()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		_mouseBorderOptionsCreator = new RenderTargetOptionsCreator();
		_mouseFillOptionsCreator = new RenderTargetOptionsCreator();
		_displayOptionsCreator = new RenderTargetOptionsCreator();
		IsFillHitTestVisibleProperty = DependencyProperty.Register("IsFillHitTestVisible", typeof(bool), typeof(RangeCursor), new PropertyMetadata((object)true));
		FillBrushProperty = DependencyProperty.Register("FillBrush", typeof(Brush), typeof(RangeCursor), new PropertyMetadata((object)null));
		ActualHorizontalAxisPropertyKey = DependencyProperty.Register("ActualHorizontalAxis", typeof(IScaleObserver), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)OnActualAxisChanged));
		ActualHorizontalAxisProperty = ActualHorizontalAxisPropertyKey;
		ActualVerticalAxisPropertyKey = DependencyProperty.Register("ActualVerticalAxis", typeof(IScaleObserver), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)OnActualAxisChanged));
		ActualVerticalAxisProperty = ActualVerticalAxisPropertyKey;
		ActualHorizontalRangePropertyKey = DependencyProperty.Register("ActualHorizontalRange", typeof(IRange), typeof(RangeCursor), new PropertyMetadata((object)null));
		ActualHorizontalRangeProperty = ActualHorizontalRangePropertyKey;
		ActualVerticalRangePropertyKey = DependencyProperty.Register("ActualVerticalRange", typeof(IRange), typeof(RangeCursor), new PropertyMetadata((object)null));
		ActualVerticalRangeProperty = ActualVerticalRangePropertyKey;
		HorizontalAxisProperty = DependencyProperty.Register("HorizontalAxis", typeof(IScale), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalAxisChangedShim));
		VerticalAxisProperty = DependencyProperty.Register("VerticalAxis", typeof(IScale), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalAxisChangedShim));
		HorizontalRangeProperty = DependencyProperty.Register("HorizontalRange", typeof(IRange), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)HorizontalRangeChangedShim));
		VerticalRangeProperty = DependencyProperty.Register("VerticalRange", typeof(IRange), typeof(RangeCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)VerticalRangeChangedShim));
		InitializeType();
	}

	public RangeCursor()
	{
		SnapToData = false;
	}

	private static void HorizontalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeCursor rangeCursor = (RangeCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeCursor.HorizontalAxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeCursor.HorizontalAxisSubpropertyChanged_SL, subscribe: true);
		rangeCursor.OnHorizontalAxisChanged();
	}

	private void HorizontalAxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnHorizontalAxisChanged();
	}

	private static void VerticalAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeCursor rangeCursor = (RangeCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeCursor.VerticalAxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeCursor.VerticalAxisSubpropertyChanged_SL, subscribe: true);
		rangeCursor.OnVerticalAxisChanged();
	}

	private void VerticalAxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnVerticalAxisChanged();
	}

	private static void HorizontalRangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeCursor rangeCursor = (RangeCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeCursor.HorizontalRangeSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeCursor.HorizontalRangeSubpropertyChanged_SL, subscribe: true);
		rangeCursor.OnHorizontalRangeChanged();
	}

	private void HorizontalRangeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnHorizontalRangeChanged();
	}

	private static void VerticalRangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeCursor rangeCursor = (RangeCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(rangeCursor.VerticalRangeSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(rangeCursor.VerticalRangeSubpropertyChanged_SL, subscribe: true);
		rangeCursor.OnVerticalRangeChanged();
	}

	private void VerticalRangeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnVerticalRangeChanged();
	}
}
