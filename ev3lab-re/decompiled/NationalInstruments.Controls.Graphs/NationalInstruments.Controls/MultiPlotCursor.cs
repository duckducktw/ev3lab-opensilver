using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "Multi is OK")]
public class MultiPlotCursor : CursorBase
{
	private const int NonValuesIndex = -1;

	private bool _invalidAxis;

	private bool _updatingAxisValue;

	private Orientation _cursorOrientation;

	private double _relativeValue = 0.5;

	private CursorDataTypeHelper _helper = CursorDataTypeHelper.NullImplementation;

	private static readonly RenderTargetOptionsCreator _mouseOptionsCreator;

	private static readonly RenderTargetOptionsCreator _displayOptionsCreator;

	public static readonly DependencyProperty AxisProperty;

	public static readonly DependencyProperty AxisValueProperty;

	public static readonly DependencyProperty TargetBrushProperty;

	public static readonly DependencyProperty TargetSizeProperty;

	public static readonly DependencyProperty TargetShapeProperty;

	private RenderTargetOptions _privateBackingFieldForProperty_MouseOptions;

	private RenderTargetOptions _privateBackingFieldForProperty_DisplayOptions;

	private Dictionary<int, FrameworkElement> _privateBackingFieldForProperty_ValueDisplayElements;

	private static readonly DependencyProperty ActualAxisPropertyKey;

	internal static readonly DependencyProperty ActualAxisProperty;

	private static readonly DependencyProperty ValuesPropertyKey;

	internal static readonly DependencyProperty ValuesProperty;

	public IScale Axis
	{
		get
		{
			return (IScale)((DependencyObject)this).GetValue(AxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxisProperty, (object)value);
		}
	}

	public IScaleObserver ActualAxis
	{
		get
		{
			return (IScaleObserver)((DependencyObject)this).GetValue(ActualAxisProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualAxisPropertyKey, (object)value);
		}
	}

	public object AxisValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(AxisValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxisValueProperty, value);
		}
	}

	public IEnumerable<PlotValue> Values
	{
		get
		{
			return (IEnumerable<PlotValue>)((DependencyObject)this).GetValue(ValuesProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ValuesPropertyKey, (object)value);
		}
	}

	public Brush TargetBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TargetBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetBrushProperty, (object)value);
		}
	}

	public Size TargetSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(TargetSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(TargetSizeProperty, (object)value);
		}
	}

	public PointShape TargetShape
	{
		get
		{
			return (PointShape)((DependencyObject)this).GetValue(TargetShapeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetShapeProperty, (object)value);
		}
	}

	private RenderTargetOptions MouseOptions
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MouseOptions, null))
			{
				MouseOptions = _mouseOptionsCreator.CreateOptions((DependencyObject)(object)this, GetRenderTargetOptionsMouseCallbacks(null));
			}
			return _privateBackingFieldForProperty_MouseOptions;
		}
		set
		{
			if (!EqualityComparer<RenderTargetOptions>.Default.Equals(_privateBackingFieldForProperty_MouseOptions, value))
			{
				_privateBackingFieldForProperty_MouseOptions = value;
			}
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

	private Dictionary<int, FrameworkElement> ValueDisplayElements
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_ValueDisplayElements, null))
			{
				ValueDisplayElements = new Dictionary<int, FrameworkElement>();
			}
			return _privateBackingFieldForProperty_ValueDisplayElements;
		}
		set
		{
			if (!EqualityComparer<Dictionary<int, FrameworkElement>>.Default.Equals(_privateBackingFieldForProperty_ValueDisplayElements, value))
			{
				_privateBackingFieldForProperty_ValueDisplayElements = value;
			}
		}
	}

	public void MoveToIndex(IPlot plot, int dataIndex)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		IScaleObserver actualAxis = ActualAxis;
		GuardHasParent();
		int num = GraphParent.AllPlots.IndexOf(plot);
		plot.GuardParam("plot").NotNull().Satisfies(num >= 0 && GraphParent.GetPlots(actualAxis).Contains(GraphParent.AllPlots[num]), "The plot must use the current axis", new object[0]);
		dataIndex.GuardParam("dataIndex").IsInRange(dataIndex >= 0, "must be >= 0", new object[0]);
		PlotValue value = GraphParent.GetValue(plot, dataIndex);
		if (value != null)
		{
			Point relativePosition = value.GetRelativePosition();
			_relativeValue = GetRelativeValue(relativePosition);
			GraphQueryArgs args = new GraphQueryArgs(PlotsToSearch.Any, SearchDimensions.HorizontalAndVertical, SearchDirections.None, isInclusive: true);
			IEnumerable<PlotValue> values = GraphParent.FindNearestValues(actualAxis, _relativeValue, args);
			SetAxisValueInternal(GraphParent.RelativeToData(actualAxis, _relativeValue));
			Values = values;
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			OnPositionChanged(EventArgs.Empty);
		}
	}

	public void MoveNext()
	{
		GuardHasParentAndInvalidAxis();
		Move(SearchDirections.Forward);
	}

	public void MovePrevious()
	{
		GuardHasParentAndInvalidAxis();
		Move(SearchDirections.Reverse);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design - this is used rarely and should not be exposed for bindings")]
	public double GetRelativePosition()
	{
		GuardHasParentAndInvalidAxis();
		return _relativeValue;
	}

	public void SetRelativePosition(double relativePosition)
	{
		GuardHasParentAndInvalidAxis();
		relativePosition.GuardParam("position").NotSpecialValue();
		UpdateFromRelativeValueChange(relativePosition);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design - this is used rarely and should not be exposed for bindings")]
	public Point GetScreenPosition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidAxis();
		Point relativePosition = (_cursorOrientation.IsVertical() ? new Point(_relativeValue, 0.5) : new Point(0.5, _relativeValue));
		return GraphParent.RelativeToScreen(relativePosition);
	}

	public void SetScreenPosition(Point screenPosition)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		GuardHasParentAndInvalidAxis();
		screenPosition.X.GuardParam("screenPosition").NotSpecialValue();
		screenPosition.Y.GuardParam("screenPosition").NotSpecialValue();
		Point relativePosition = GraphParent.ScreenToRelative(screenPosition);
		double relativeValue = GetRelativeValue(relativePosition);
		UpdateFromRelativeValueChange(relativeValue);
	}

	protected override void OnParentRegistered()
	{
		GraphParent.AllScales.CollectionChanging += OnParentScalesChanging;
		GraphParent.DataProcessed += OnParentDataProcessed;
		UpdateFromAxisChange();
	}

	protected override void OnParentUnregistered(IQueryableGraph oldParent)
	{
		oldParent.AllScales.CollectionChanging -= OnParentScalesChanging;
		oldParent.DataProcessed -= OnParentDataProcessed;
		ActualAxis = null;
		Values = Enumerable.Empty<PlotValue>();
		ValueDisplayElements = null;
	}

	protected override void RenderGraphCore(RenderArgs args)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (_invalidAxis)
		{
			return;
		}
		Point[] array = Values.Select((PlotValue pv) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return pv.GetRelativePosition();
		}).ToArray();
		Point[] relativePositions = (_cursorOrientation.IsVertical() ? array.OrderBy((Point pt) => pt.Y).ToArray() : array.OrderBy((Point pt) => pt.X).ToArray());
		Size targetSize = TargetSize;
		IRenderTarget renderTarget = args.RenderTarget;
		DrawLinesAndTargets(relativePositions, _relativeValue, renderTarget, targetSize, isLegend: false);
		if (!(renderTarget is IVectorRenderTarget target))
		{
			return;
		}
		PresentLabel(target);
		if (array.Length == 0)
		{
			Point relativeCenter = (_cursorOrientation.IsVertical() ? new Point(_relativeValue, 1.0) : new Point(0.0, _relativeValue));
			PresentValue(target, -1, relativeCenter);
			return;
		}
		for (int num = 0; num < array.Length; num++)
		{
			PresentValue(target, num, array[num]);
		}
	}

	protected override void RenderLegendCore(LegendRenderArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Point[] relativePositions = (_cursorOrientation.IsVertical() ? new Point[2]
		{
			new Point(0.5, 17.0 / 60.0),
			new Point(0.5, 43.0 / 60.0)
		} : new Point[2]
		{
			new Point(17.0 / 60.0, 0.5),
			new Point(43.0 / 60.0, 0.5)
		});
		Size legendShapeSize = CursorBase.GetLegendShapeSize(args.GlyphSize, TargetSize, 0.3);
		IRenderTarget renderTarget = args.RenderTarget;
		DrawLinesAndTargets(relativePositions, 0.5, renderTarget, legendShapeSize, isLegend: true);
	}

	protected override void OnSnapToDataChangedCore(bool oldValue, bool newValue)
	{
		UpdateFromDataChange(axisOrientationChanged: false);
	}

	protected override Point GetCursorDragStartScreenPosition(Point mouseScreenStartPosition, object context)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return mouseScreenStartPosition;
	}

	protected override void OnDragMoveCore(Point updatedCursorRelativePosition, object context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		double relativeValue = GetRelativeValue(updatedCursorRelativePosition);
		UpdateFromRelativeValueChange(relativeValue);
	}

	protected override void OnDragCompleteCore()
	{
		OnDragCompleted(EventArgs.Empty);
	}

	private void GuardHasParent()
	{
		HasParent.GuardValue("HasParent").IsEqualTo(expected: true, "Cursor must be assigned to a graph", new object[0]);
	}

	private void GuardHasParentAndInvalidAxis()
	{
		GuardHasParent();
		_invalidAxis.GuardValue("_invalidAxis").IsEqualTo(expected: false, "Cursor must have a null or valid Axis", new object[0]);
	}

	private double GetRelativeValue(Point relativePosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!_cursorOrientation.IsVertical())
		{
			return relativePosition.Y;
		}
		return relativePosition.X;
	}

	private void SetAxisValueInternal(object value)
	{
		_updatingAxisValue = true;
		AxisValue = value;
		_updatingAxisValue = false;
	}

	private void UpdateFromAxisChange()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		IScale scale = Axis;
		_invalidAxis = scale != null && !GraphParent.ContainsAxis(scale);
		if (_invalidAxis)
		{
			return;
		}
		bool flag = ActualAxis == null;
		if (scale != null)
		{
			int index = GraphParent.AllScales.IndexOf(scale);
			ActualAxis = GraphParent.AllScales[index];
		}
		else
		{
			scale = ActualAxis;
			if (scale == null || !GraphParent.ContainsAxis(scale))
			{
				Orientation orientation = _cursorOrientation.IsVertical() ? Orientation.Vertical : Orientation.Horizontal;
				ActualAxis = GraphParent.GetDefaultAxis(orientation);
				scale = ActualAxis.Value;
			}
		}
		Orientation cursorOrientation = _cursorOrientation;
		Orientation orientation2 = GraphParent.GetOrientation(scale);
		_cursorOrientation = ((!orientation2.IsHorizontal()) ? Orientation.Vertical : Orientation.Horizontal);
		bool flag2 = !flag && cursorOrientation != _cursorOrientation;
		if (CursorDataTypeHelper.TryChangeHelperAndValue(GraphParent, scale, AxisValue, _helper, out var newValue, out _helper) && !flag2)
		{
			SetAxisValueInternal(newValue);
		}
		UpdateFromDataChange(flag2);
	}

	private void UpdateFromDataChange(bool axisOrientationChanged)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (_invalidAxis)
		{
			return;
		}
		IScaleObserver actualAxis = ActualAxis;
		object obj = AxisValue;
		bool flag = obj == null || axisOrientationChanged;
		if (flag)
		{
			obj = GraphParent.RelativeToData(actualAxis, _relativeValue);
		}
		bool flag2 = false;
		if (SnapToData)
		{
			GraphQueryArgs args = new GraphQueryArgs(PlotsToSearch.Any, SearchDimensions.HorizontalAndVertical, SearchDirections.ForwardAndReverse, isInclusive: true);
			double relativeValue = (flag ? _relativeValue : GraphParent.DataToRelative(actualAxis, obj));
			IEnumerable<PlotValue> enumerable = GraphParent.FindNearestValues(actualAxis, relativeValue, args);
			PlotValue plotValue = enumerable.FirstOrDefault();
			if (plotValue != null)
			{
				Point relativePosition = plotValue.GetRelativePosition();
				_relativeValue = GetRelativeValue(relativePosition);
				object axisValueInternal = GraphParent.RelativeToData(actualAxis, _relativeValue);
				SetAxisValueInternal(axisValueInternal);
				Values = enumerable;
				flag2 = true;
			}
		}
		if (!flag2)
		{
			Values = Enumerable.Empty<PlotValue>();
			if (flag)
			{
				SetAxisValueInternal(obj);
			}
			else
			{
				_relativeValue = GraphParent.DataToRelative(actualAxis, obj);
			}
		}
		RenderInvalidatedEventArgs e = (axisOrientationChanged ? RenderInvalidatedEventArgs.VisualChange : RenderInvalidatedEventArgs.PositionalChange);
		OnInvalidated(e);
		OnPositionChanged(EventArgs.Empty);
	}

	private void Move(SearchDirections direction)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IScaleObserver actualAxis = ActualAxis;
		GraphQueryArgs args = new GraphQueryArgs(PlotsToSearch.Any, SearchDimensions.HorizontalAndVertical, direction, isInclusive: false);
		IEnumerable<PlotValue> enumerable = GraphParent.FindNearestValues(actualAxis, _relativeValue, args);
		PlotValue plotValue = enumerable.FirstOrDefault();
		if (plotValue != null)
		{
			Point relativePosition = plotValue.GetRelativePosition();
			_relativeValue = GetRelativeValue(relativePosition);
			object axisValueInternal = GraphParent.RelativeToData(actualAxis, _relativeValue);
			SetAxisValueInternal(axisValueInternal);
			Values = enumerable;
		}
	}

	private void UpdateFromRelativeValueChange(double targetRelativeValue)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		IScale actualAxis = ActualAxis;
		bool flag = false;
		double relativeValue = _relativeValue;
		if (SnapToData)
		{
			GraphQueryArgs args = new GraphQueryArgs(PlotsToSearch.Any, SearchDimensions.HorizontalAndVertical, SearchDirections.ForwardAndReverse, isInclusive: true);
			IEnumerable<PlotValue> enumerable = GraphParent.FindNearestValues(actualAxis, targetRelativeValue, args);
			PlotValue plotValue = enumerable.FirstOrDefault();
			if (plotValue != null)
			{
				Point relativePosition = plotValue.GetRelativePosition();
				_relativeValue = GetRelativeValue(relativePosition);
				object axisValueInternal = GraphParent.RelativeToData(actualAxis, _relativeValue);
				SetAxisValueInternal(axisValueInternal);
				Values = enumerable;
				flag = true;
			}
		}
		if (!flag)
		{
			_relativeValue = targetRelativeValue;
			object axisValueInternal2 = GraphParent.RelativeToData(actualAxis, targetRelativeValue);
			SetAxisValueInternal(axisValueInternal2);
			Values = Enumerable.Empty<PlotValue>();
		}
		if (relativeValue != _relativeValue)
		{
			OnInvalidated(RenderInvalidatedEventArgs.PositionalChange);
			OnPositionChanged(EventArgs.Empty);
		}
	}

	private Thickness GetLabelMargin()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		double num = 2.0;
		double num2 = 0.0;
		if (_cursorOrientation.IsVertical())
		{
			double crosshairThickness = CrosshairThickness;
			Size targetSize = TargetSize;
			num = Math.Max(crosshairThickness, targetSize.Width) / 2.0 + 2.0;
		}
		else
		{
			double crosshairThickness2 = CrosshairThickness;
			Size targetSize2 = TargetSize;
			num2 = Math.Max(crosshairThickness2, targetSize2.Height) / 2.0 + 2.0;
		}
		return new Thickness(num, num2, num, num2);
	}

	private void DrawLinesAndTargets(Point[] relativePositions, double relativeValue, IRenderTarget renderTarget, Size shapeSize, bool isLegend)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (relativePositions.Length == 0 || (shapeSize.Height <= 0.0 && shapeSize.Width <= 0.0))
		{
			renderTarget.DrawConstantLine(DisplayOptions, _cursorOrientation, relativeValue);
			if (!isLegend && IsMouseEnabled)
			{
				renderTarget.DrawConstantLine(MouseOptions, _cursorOrientation, relativeValue);
			}
			return;
		}
		PointShape targetShape = TargetShape;
		bool isVertical = _cursorOrientation.IsVertical();
		DrawConstantLines(relativePositions, relativeValue, renderTarget, DisplayOptions, isVertical, shapeSize);
		DrawTargets(relativePositions, renderTarget, DisplayOptions, isVertical, shapeSize, targetShape);
		if (!isLegend && IsMouseEnabled)
		{
			Size hitTestSize = CursorBase.GetHitTestSize(shapeSize);
			DrawTargets(relativePositions, renderTarget, MouseOptions, isVertical, hitTestSize, targetShape ?? PointShape.Rectangle);
			renderTarget.DrawConstantLine(MouseOptions, _cursorOrientation, relativeValue);
		}
	}

	private void DrawConstantLines(Point[] relativePositions, double relativeValue, IRenderTarget renderTarget, RenderTargetOptions options, bool isVertical, Size shapeSize)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		double num = (isVertical ? shapeSize.Height : shapeSize.Width) / 2.0;
		Point val = (isVertical ? new Point(relativeValue, 0.0) : new Point(0.0, relativeValue));
		double startScreenOffset = 0.0;
		Point val2;
		double relativeLength;
		for (int i = 0; i < relativePositions.Length; i++)
		{
			val2 = relativePositions[i];
			relativeLength = Subtract(val2, val, isVertical);
			renderTarget.DrawConstantLine(options, _cursorOrientation, val, relativeLength, startScreenOffset, num);
			val = val2;
			startScreenOffset = num;
		}
		val2 = (isVertical ? new Point(relativeValue, 1.0) : new Point(1.0, relativeValue));
		relativeLength = Subtract(val2, val, isVertical);
		renderTarget.DrawConstantLine(options, _cursorOrientation, val, relativeLength, startScreenOffset, 0.0);
	}

	private static double Subtract(Point end, Point start, bool isVertical)
	{
		if (!isVertical)
		{
			return end.X - start.X;
		}
		return end.Y - start.Y;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isVertical", Justification = "TODO")]
	private static void DrawTargets(Point[] relativePositions, IRenderTarget renderTarget, RenderTargetOptions options, bool isVertical, Size shapeSize, PointShape shape)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (shape != null)
		{
			for (int i = 0; i < relativePositions.Length; i++)
			{
				renderTarget.DrawShape(options, relativePositions[i], shape, shapeSize);
			}
		}
	}

	private void PresentLabel(IVectorRenderTarget target)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (target != null && (int)LabelVisibility == 0)
		{
			((FrameworkElement)LabelPresenter).Margin = GetLabelMargin();
			if (_cursorOrientation.IsHorizontal())
			{
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)LabelPresenter, _relativeValue);
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)LabelPresenter, 0.0);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Near);
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Near);
			}
			else
			{
				RegionPanel.SetRelativeVerticalPosition((UIElement)(object)LabelPresenter, 1.0);
				RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)LabelPresenter, _relativeValue);
				RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Far);
				RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)LabelPresenter, RelativeAlignment.Far);
			}
			target.AddUIElement((UIElement)(object)LabelPresenter);
		}
	}

	private void PresentValue(IVectorRenderTarget target, int index, Point relativeCenter)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (target != null && (int)ValueLabelVisibility == 0)
		{
			if (!ValueDisplayElements.TryGetValue(index, out var value))
			{
				value = (FrameworkElement)(object)CreateSingleValuePresenter(index);
				ValueDisplayElements.Add(index, value);
			}
			value.Margin = GetLabelMargin();
			target.AddUIElement((UIElement)(object)value);
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)value, RelativeAlignment.Near);
			RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)value, RelativeAlignment.Far);
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)value, relativeCenter.X);
			RegionPanel.SetRelativeVerticalPosition((UIElement)(object)value, relativeCenter.Y);
		}
	}

	private SingleValuePresenter CreateSingleValuePresenter(int index)
	{
		string propertyName = ((index == -1) ? "AxisValue" : string.Format(CultureInfo.InvariantCulture, "Values[{0}].Value", new object[1] { index }));
		SingleValuePresenter singleValuePresenter = new SingleValuePresenter();
		((UIElement)singleValuePresenter).IsHitTestVisible = false;
		SingleValuePresenter singleValuePresenter2 = singleValuePresenter;
		((FrameworkElement)singleValuePresenter2).SetBinding(SingleValuePresenter.ValueProperty, this.CreateBinding(propertyName));
		((FrameworkElement)singleValuePresenter2).SetBinding(SingleValuePresenter.ValuePresenterProperty, this.CreateBinding(CursorBase.ValuePresenterProperty));
		return singleValuePresenter2;
	}

	private void OnAxisChanged()
	{
		if (HasParent)
		{
			UpdateFromAxisChange();
		}
	}

	private void OnAxisValueChanged()
	{
		if (!_updatingAxisValue && HasParent)
		{
			UpdateFromDataChange(axisOrientationChanged: false);
		}
	}

	private void OnParentScalesChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(UpdateFromAxisChange);
	}

	private void OnParentDataProcessed(object sender, DataProcessedEventArgs e)
	{
		UpdateFromDataChange(axisOrientationChanged: false);
	}

	private void OnActualAxisChanged(IScaleObserver oldObserver, IScaleObserver newObserver)
	{
		oldObserver.IfNotNull((IScaleObserver r) =>
		{
			r.Change -= OnActualAxisObserverChange;
		});
		newObserver.IfNotNull((IScaleObserver r) =>
		{
			r.Change += OnActualAxisObserverChange;
		});
	}

	private void OnActualAxisObserverChange(object sender, ObservedChangeEventArgs e)
	{
		if (e.Source == ObservedChangeSource.ObserverProperty)
		{
			UpdateFromAxisChange();
		}
	}

	private static void InitializeType()
	{
		_mouseOptionsCreator.AddSetting(RenderTargetOptionsSetting.EnableHitTesting, false).AddProperty(RenderTargetOptionsProperty.Cursor, CursorBase.CursorProperty).AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.HitTestCrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.Stroke, Brushes.Transparent)
			.AddValue(RenderTargetOptionsProperty.Fill, Brushes.Transparent)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1);
		_displayOptionsCreator.AddProperty(RenderTargetOptionsProperty.Fill, TargetBrushProperty).AddProperty(RenderTargetOptionsProperty.Stroke, CursorBase.CrosshairBrushProperty).AddProperty(RenderTargetOptionsProperty.StrokeDashArray, CursorBase.CrosshairDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, CursorBase.CrosshairThicknessProperty)
			.AddValue(RenderTargetOptionsProperty.StrokeStartLineCap, (object)(PenLineCap)1)
			.AddValue(RenderTargetOptionsProperty.StrokeEndLineCap, (object)(PenLineCap)1);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static MultiPlotCursor()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		_mouseOptionsCreator = new RenderTargetOptionsCreator();
		_displayOptionsCreator = new RenderTargetOptionsCreator();
		TargetBrushProperty = DependencyProperty.Register("TargetBrush", typeof(Brush), typeof(MultiPlotCursor), new PropertyMetadata((object)null));
		TargetSizeProperty = DependencyProperty.Register("TargetSize", typeof(Size), typeof(MultiPlotCursor), new PropertyMetadata((object)new Size(9.0, 9.0), (PropertyChangedCallback)CursorBase.OnVisualPropertyChanged));
		TargetShapeProperty = DependencyProperty.Register("TargetShape", typeof(PointShape), typeof(MultiPlotCursor), new PropertyMetadata((object)PointShape.Ellipse, (PropertyChangedCallback)CursorBase.OnVisualPropertyChanged));
		AxisProperty = DependencyProperty.Register("Axis", typeof(IScale), typeof(MultiPlotCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)AxisChangedShim));
		ActualAxisPropertyKey = DependencyProperty.Register("ActualAxis", typeof(IScaleObserver), typeof(MultiPlotCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)ActualAxisChangedShim));
		ActualAxisProperty = ActualAxisPropertyKey;
		AxisValueProperty = DependencyProperty.Register("AxisValue", typeof(object), typeof(MultiPlotCursor), new PropertyMetadata((object)null, (PropertyChangedCallback)AxisValueChangedShim));
		ValuesPropertyKey = DependencyProperty.Register("Values", typeof(IEnumerable<PlotValue>), typeof(MultiPlotCursor), new PropertyMetadata((object)Enumerable.Empty<PlotValue>()));
		ValuesProperty = ValuesPropertyKey;
		InitializeType();
	}

	private static void AxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiPlotCursor multiPlotCursor = (MultiPlotCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(multiPlotCursor.AxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(multiPlotCursor.AxisSubpropertyChanged_SL, subscribe: true);
		multiPlotCursor.OnAxisChanged();
	}

	private void AxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnAxisChanged();
	}

	private static void ActualAxisChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiPlotCursor multiPlotCursor = (MultiPlotCursor)(object)d;
		e.OldValue.SafeSubpropertyChanged(multiPlotCursor.ActualAxisSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(multiPlotCursor.ActualAxisSubpropertyChanged_SL, subscribe: true);
		multiPlotCursor.OnActualAxisChanged((IScaleObserver)e.OldValue, (IScaleObserver)e.NewValue);
	}

	private void ActualAxisSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IScaleObserver actualAxis = ActualAxis;
		OnActualAxisChanged(actualAxis, actualAxis);
	}

	private static void AxisValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MultiPlotCursor multiPlotCursor = (MultiPlotCursor)(object)d;
		multiPlotCursor.OnAxisValueChanged();
	}
}
