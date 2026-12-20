using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_PlotArea", Type = typeof(PlotArea))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public abstract class LayeredGraph : GraphControl, IQueryableGraph, IGraphBase, ISupportChildren
{
	internal const double MaxPlotHitTestScreenDistance = 2.0;

	private MouseEventHandler _throttledPlotAreaMouseMove;

	private NationalInstruments.Controls.Data.ObjectCollection _internalChildren = new NationalInstruments.Controls.Data.ObjectCollection();

	private readonly NationalInstruments.Controls.Data.ObjectCollection _privateBackingFieldForProperty_Children;

	public static readonly DependencyProperty PositionProperty;

	public static readonly DependencyProperty RenderModeProperty;

	public static readonly DependencyProperty PlotAreaCursorProperty;

	public static readonly DependencyProperty PlotAreaBackgroundProperty;

	public static readonly DependencyProperty PlotAreaBorderBrushProperty;

	public static readonly DependencyProperty HitTestModeProperty;

	private MouseEventHandler _privateBackingFieldForEvent_PlotAreaMouseEnter;

	private MouseEventHandler _privateBackingFieldForEvent_PlotAreaMouseLeave;

	private MouseEventHandler _privateBackingFieldForEvent_PlotAreaMouseMove;

	private MouseButtonEventHandler _privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown;

	private MouseButtonEventHandler _privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp;

	private MouseButtonEventHandler _privateBackingFieldForEvent_PlotAreaMouseRightButtonUp;

	private PlotArea _privateBackingFieldForProperty_PlotArea;

	private bool _privateBackingFieldForProperty_RenderMode_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_HitTestMode_RevertingDependencyPropertyChange_SL;

	public RenderMode ActualRenderMode => PlotArea.GetValueOrDefault((PlotArea p) => p.ActualRenderMode, RenderMode);

	internal PlotArea PlotAreaInternal => PlotArea;

	public abstract PlotObserverCollection AllPlots { get; }

	public abstract ScaleObserverCollection AllScales { get; }

	private NationalInstruments.Controls.Data.ObjectCollection InternalChildren => _internalChildren;

	[Category("Graph")]
	public NationalInstruments.Controls.Data.ObjectCollection Children => _privateBackingFieldForProperty_Children;

	[Category("Graph")]
	public RenderMode RenderMode
	{
		get
		{
			return (RenderMode)((DependencyObject)this).GetValue(RenderModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RenderModeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Cursor PlotAreaCursor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Cursor)((DependencyObject)this).GetValue(PlotAreaCursorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotAreaCursorProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush PlotAreaBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PlotAreaBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotAreaBackgroundProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush PlotAreaBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PlotAreaBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotAreaBorderBrushProperty, (object)value);
		}
	}

	[Category("Graph")]
	public PlotHitTestMode HitTestMode
	{
		get
		{
			return (PlotHitTestMode)((DependencyObject)this).GetValue(HitTestModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HitTestModeProperty, (object)value);
		}
	}

	protected PlotArea PlotArea => _privateBackingFieldForProperty_PlotArea;

	public event MouseEventHandler PlotAreaMouseEnter
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseEnter = (MouseEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseEnter, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseEnter = (MouseEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseEnter, (Delegate?)(object)value);
		}
	}

	public event MouseEventHandler PlotAreaMouseLeave
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeave = (MouseEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeave, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeave = (MouseEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeave, (Delegate?)(object)value);
		}
	}

	public event MouseEventHandler PlotAreaMouseMove
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseMove = (MouseEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseMove, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseMove = (MouseEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseMove, (Delegate?)(object)value);
		}
	}

	public event MouseButtonEventHandler PlotAreaMouseLeftButtonDown
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown = (MouseButtonEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown = (MouseButtonEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown, (Delegate?)(object)value);
		}
	}

	public event MouseButtonEventHandler PlotAreaMouseLeftButtonUp
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp = (MouseButtonEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp = (MouseButtonEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp, (Delegate?)(object)value);
		}
	}

	public event MouseButtonEventHandler PlotAreaMouseRightButtonUp
	{
		add
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseRightButtonUp = (MouseButtonEventHandler)Delegate.Combine((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseRightButtonUp, (Delegate?)(object)value);
		}
		remove
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			_privateBackingFieldForEvent_PlotAreaMouseRightButtonUp = (MouseButtonEventHandler)Delegate.Remove((Delegate?)(object)_privateBackingFieldForEvent_PlotAreaMouseRightButtonUp, (Delegate?)(object)value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Access restricted to interface.")]
	void ISupportChildren.AddDependentChild(object child)
	{
		InternalChildren.Add(child);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Access restricted to interface.")]
	void ISupportChildren.RemoveDependentChild(object child)
	{
		InternalChildren.Remove(child);
	}

	protected void RenderData()
	{
		PlotArea.IfNotNull((PlotArea pa) =>
		{
			pa.RenderData();
		});
	}

	protected virtual void OnPlotAreaChanged(PlotArea oldPlotArea, PlotArea newPlotArea)
	{
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		((Control)this).Focus();
		base.OnMouseLeftButtonDown(e);
	}

	internal abstract bool TryGetRelativeData(int plotIndex, out RelativeDataCollection data);

	public Size GetPlotAreaSize()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetPlotAreaSizeCore();
	}

	public virtual Point RelativeToScreen(Point relativePosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = GetPlotAreaSize();
		double num = relativePosition.X * plotAreaSize.Width;
		double num2 = (1.0 - relativePosition.Y) * plotAreaSize.Height;
		return new Point(num, num2);
	}

	public virtual Point ScreenToRelative(Point screenPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = GetPlotAreaSize();
		double num = screenPosition.X / plotAreaSize.Width;
		double num2 = 1.0 - screenPosition.Y / plotAreaSize.Height;
		return new Point(num, num2);
	}

	public double DataToRelative(IScale scale, object value)
	{
		GuardScale(scale);
		return DataToRelativeCore(scale, value);
	}

	public Point DataToRelative(IPlot plot, IList value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(plot);
		GuardValue(value);
		return DataToRelativeCore(plot, value);
	}

	public Point DataToScreen(IPlot plot, IList value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(plot);
		GuardValue(value);
		Point relativePosition = DataToRelativeCore(plot, value);
		return RelativeToScreen(relativePosition);
	}

	public object RelativeToData(IScale scale, double relativeValue)
	{
		GuardScale(scale);
		GuardRelativeValue(relativeValue);
		return RelativeToDataCore(scale, relativeValue);
	}

	public IList RelativeToData(IPlot plot, Point relativePosition)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(plot);
		GuardRelativePosition(relativePosition);
		return RelativeToDataCore(plot, relativePosition);
	}

	public IList ScreenToData(IPlot plot, Point screenPosition)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(plot);
		GuardScreenPosition(screenPosition);
		Point relativePosition = ScreenToRelative(screenPosition);
		return RelativeToDataCore(plot, relativePosition);
	}

	public PlotValue GetValue(IPlot plot, int dataIndex)
	{
		GuardPlot(plot);
		dataIndex.GuardParam("dataIndex").NonNegative();
		IPlotObserver plot2 = AllPlots[plot.Index];
		return GetValueCore(plot2, dataIndex);
	}

	public IList<IBuffer> FindValues(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive)
	{
		GuardPlot(plot);
		horizontalRange.GuardParam("horizontalRange").Satisfies(horizontalRange != null || verticalRange != null, "Either the horizontal or vertical range must not be null.", new object[0]);
		return FindValuesCore(plot, horizontalRange, verticalRange, isInclusive);
	}

	public PlotValue FindNearestValue(IPlot startingPlot, Point relativePosition, GraphQueryArgs args)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(startingPlot, "startingPlot");
		GuardRelativePosition(relativePosition);
		args.GuardParam("args").NotNull();
		IPlotObserver startingPlot2 = AllPlots[startingPlot.Index];
		return FindNearestValueCore(startingPlot2, relativePosition, args);
	}

	public IEnumerable<PlotValue> FindNearestValues(IScale axis, double relativeValue, GraphQueryArgs args)
	{
		GuardAxis(axis);
		GuardRelativeValue(relativeValue);
		args.GuardParam("args").NotNull();
		return FindNearestValuesCore(axis, relativeValue, args);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	Orientation IQueryableGraph.GetOrientation(IScale axis)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		GuardAxis(axis);
		return GetOrientationCore(axis);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	IEnumerable<IPlotObserver> IQueryableGraph.GetPlots(IScale axis)
	{
		GuardAxis(axis);
		return GetPlotsCore(axis);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	IScaleObserver IQueryableGraph.GetDefaultAxis(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		orientation.GuardParam<Orientation>("orientation").EnumIsDefined<Orientation>();
		return GetDefaultAxisCore(orientation);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	IScaleObserver IQueryableGraph.GetAxis(IPlot plot, Orientation orientation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		GuardPlot(plot);
		orientation.GuardParam<Orientation>("orientation").EnumIsDefined<Orientation>();
		return GetAxisCore(plot, orientation);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	IPlotObserver IQueryableGraph.GetDefaultPlot()
	{
		return GetDefaultPlotCore();
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	bool IQueryableGraph.ContainsAxis(IScale axis)
	{
		if (axis != null)
		{
			return ContainsAxisCore(axis);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	bool IQueryableGraph.ContainsScale(IScale scale)
	{
		if (scale != null)
		{
			return ContainsScaleCore(scale);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Exposed through protected method.")]
	bool IQueryableGraph.ContainsPlot(IPlot plot)
	{
		if (plot != null)
		{
			return ContainsPlotCore(plot);
		}
		return false;
	}

	protected abstract double DataToRelativeCore(IScale axis, object value);

	protected abstract Point DataToRelativeCore(IPlot plot, IList value);

	protected abstract object RelativeToDataCore(IScale axis, double relativeValue);

	protected abstract IList RelativeToDataCore(IPlot plot, Point relativePosition);

	protected abstract PlotValue GetValueCore(IPlotObserver plot, int dataIndex);

	protected abstract IList<IBuffer> FindValuesCore(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive);

	protected abstract PlotValue FindNearestValueCore(IPlotObserver startingPlot, Point relativePosition, GraphQueryArgs args);

	protected abstract IEnumerable<PlotValue> FindNearestValuesCore(IScale axis, double relativeValue, GraphQueryArgs args);

	protected abstract Orientation GetOrientationCore(IScale axis);

	protected abstract IEnumerable<IPlotObserver> GetPlotsCore(IScale axis);

	protected abstract IScaleObserver GetDefaultAxisCore(Orientation orientation);

	protected abstract IScaleObserver GetAxisCore(IPlot plot, Orientation orientation);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	protected abstract IPlotObserver GetDefaultPlotCore();

	protected abstract bool ContainsAxisCore(IScale axis);

	protected virtual bool ContainsScaleCore(IScale scale)
	{
		return AllScales.Contains(scale);
	}

	protected virtual bool ContainsPlotCore(IPlot plot)
	{
		return AllPlots.Contains(plot);
	}

	protected void GuardPlot(IPlot plot)
	{
		GuardPlot(plot, "plot");
	}

	private void GuardPlot(IPlot plot, string parameterName)
	{
		plot.GuardParam(parameterName).NotNull().Satisfies(ContainsPlotCore(plot), "Plot is not contained in the graph.", new object[0]);
	}

	private void GuardAxis(IScale axis)
	{
		axis.GuardParam("axis").NotNull().Satisfies(ContainsAxisCore(axis), "Axis is not contained in the graph.", new object[0]);
	}

	private void GuardScale(IScale scale)
	{
		scale.GuardParam("scale").NotNull().Satisfies(ContainsScaleCore(scale), "Scale is not contained in the graph.", new object[0]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GuardValue(IList value, string parameterName = "value")
	{
		value.GuardParam(parameterName).NotNull().Satisfies(value.Count >= 2, "Value must contain both horizontal and vertical dimensions.", new object[0]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GuardRelativeValue(double relativeValue)
	{
		relativeValue.GuardParam("relativeValue").Satisfies(!double.IsNaN(relativeValue), "Relative value cannot be NaN.", new object[0]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GuardRelativePosition(Point relativePosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		relativePosition.GuardParam<Point>("relativePosition").Satisfies(!double.IsNaN(relativePosition.X) && !double.IsNaN(relativePosition.Y), "Relative position cannot contain NaN values.", new object[0]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GuardScreenPosition(Point screenPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		screenPosition.GuardParam<Point>("screenPosition").Satisfies(!screenPosition.X.IsSpecialValue() && !screenPosition.Y.IsSpecialValue(), "Screen position cannot contain NaN or Infinite values.", new object[0]);
	}

	public IEnumerable<object> GetChildrenAtPoint(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<UIElement> hitTestResults = GetHitTestResults(point);
		Point val = TransformPointToPlotArea(point);
		Point relativePoint = ScreenToRelative(val);
		return GetHitTestedScales(hitTestResults).Cast<object>().Concat(GetHitTestedCursors(hitTestResults).Cast<object>()).Concat(GetPlotsAtCore(hitTestResults, relativePoint, val).Cast<object>())
			.Concat(GetMiscellaneousHitTestedChildren(hitTestResults).Cast<object>());
	}

	public CursorBase GetCursorAt(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<UIElement> hitTestResults = GetHitTestResults(point);
		return GetHitTestedCursors(hitTestResults).FirstOrDefault();
	}

	public IScale GetScaleAt(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return SearchAllAxesForScaleAtPoint(point, null);
	}

	protected virtual IScale SearchAllAxesForScaleAtPoint(Point point, Orientation? orientation)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<UIElement> hitTestResults = GetHitTestResults(point);
		IEnumerable<IScale> source = GetHitTestedScales(hitTestResults);
		if (orientation.HasValue)
		{
			source = source.Where((IScale scale) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				return ContainsAxisCore(scale) && GetOrientationCore(scale) == orientation.Value;
			});
		}
		return source.FirstOrDefault();
	}

	public IPlot GetPlotAt(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Point val = TransformPointToPlotArea(point);
		Point relativePoint = ScreenToRelative(val);
		IEnumerable<UIElement> hitTestResults = GetHitTestResults(point);
		return GetPlotsAtCore(hitTestResults, relativePoint, val).FirstOrDefault();
	}

	internal virtual IEnumerable<UIElement> GetHitTestResults(Point point)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = ((UIElement)this).TransformToVisual(Application.Current.RootVisual);
		Point val2 = val.Transform(new Point(0.0, 0.0));
		Point val3 = new Point(point.X + val2.X, point.Y + val2.Y);
		return VisualTreeHelper.FindElementsInHostCoordinates(val3, (UIElement)(object)this);
	}

	private static IEnumerable<IScale> GetHitTestedScales(IEnumerable<UIElement> hitTestResults)
	{
		foreach (UIElement element in hitTestResults)
		{
			DependencyObject parent = (DependencyObject)(object)element;
			while (parent != null && !(parent is LayeredGraph))
			{
				if (parent is ScalePresenter presenter)
				{
					yield return presenter.Scale;
					break;
				}
				parent = VisualTreeHelper.GetParent(parent);
			}
		}
	}

	private static IEnumerable<CursorBase> GetHitTestedCursors(IEnumerable<UIElement> hitTestResults)
	{
		return hitTestResults.Select((UIElement htr) => VectorRenderTarget.GetRenderer(htr) as CursorBase).WhereNotNull().Distinct();
	}

	private Point TransformPointToPlotArea(Point graphPoint)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform val = ((UIElement)this).TransformToVisual((UIElement)(object)PlotArea);
		Point val2 = val.Transform(new Point(0.0, 0.0));
		return new Point(graphPoint.X + val2.X, graphPoint.Y + val2.Y);
	}

	internal virtual IEnumerable<IPlot> GetPlotsAtCore(IEnumerable<UIElement> hitTestResults, Point relativePoint, Point plotPoint)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtility.IsVisible(relativePoint))
		{
			GraphQueryArgs queryArgs = new GraphQueryArgs(PlotsToSearch.Single, SearchDimensions.HorizontalAndVertical, SearchDirections.ForwardAndReverse, isInclusive: true);
			IEnumerable<IPlot> enumerable = from observer in AllPlots.Reverse().Where((IPlotObserver observer) =>
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					return DoesPlotContainPoint(observer, relativePoint, queryArgs);
				})
				select observer.Value;
			if (HitTestMode == PlotHitTestMode.DataValuesOnly)
			{
				return enumerable;
			}
			return (from plot in enumerable.Concat(GetHitTestedPlotsWithRenderedInterpolation(hitTestResults, plotPoint))
				orderby -plot.Index
				select plot).Distinct();
		}
		return Default<IPlot>.EmptyArray;
	}

	private bool DoesPlotContainPoint(IPlotObserver plotObserver, Point relativePoint, GraphQueryArgs queryArgs)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		PlotValue plotValue = FindNearestValueCore(plotObserver, relativePoint, queryArgs);
		if (plotValue != null)
		{
			Point val = DataToRelativeCore(plotObserver, plotValue.Value);
			double num = Math.Sqrt(Math.Pow(val.X - relativePoint.X, 2.0) + Math.Pow(val.Y - relativePoint.Y, 2.0));
			Size plotAreaSize = GetPlotAreaSize();
			Point val2 = new Point(num * plotAreaSize.Width, num * plotAreaSize.Height);
			if (val2.X <= 2.0)
			{
				return val2.Y <= 2.0;
			}
			return false;
		}
		return false;
	}

	protected abstract IEnumerable<IPlot> GetHitTestedPlotsWithRenderedInterpolation(IEnumerable<UIElement> hitTestResults, Point plotPoint);

	private IEnumerable<object> GetMiscellaneousHitTestedChildren(IEnumerable<UIElement> hitTestResults)
	{
		return hitTestResults.Where((UIElement htr) => Children.Contains(htr)).Cast<object>();
	}

	private void InitializeInstance()
	{
		Children.CollectionChanging += OnChildrenCollectionChanging;
		InternalChildren.CollectionChanging += OnChildrenCollectionChanging;
	}

	internal static PlotRendererCollection CreateDefaultPlotRendererCollection()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		Color[] array = new Color[8]
		{
			Color.FromArgb(byte.MaxValue, (byte)123, (byte)22, (byte)26),
			Color.FromArgb(byte.MaxValue, (byte)32, (byte)83, (byte)38),
			Color.FromArgb(byte.MaxValue, (byte)226, (byte)182, (byte)131),
			Color.FromArgb(byte.MaxValue, (byte)183, (byte)172, (byte)31),
			Color.FromArgb(byte.MaxValue, (byte)174, (byte)220, (byte)239),
			Color.FromArgb(byte.MaxValue, (byte)160, (byte)139, (byte)176),
			Color.FromArgb(byte.MaxValue, (byte)127, (byte)127, (byte)127),
			Color.FromArgb(byte.MaxValue, (byte)60, (byte)7, (byte)38)
		};
		PlotRendererCollection plotRendererCollection = new PlotRendererCollection();
		Color[] array2 = array;
		foreach (Color val in array2)
		{
			LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
			linePlotRenderer.Stroke = (Brush)new SolidColorBrush(val);
			LinePlotRenderer linePlotRenderer2 = linePlotRenderer;
			linePlotRenderer2.SafeFreeze();
			plotRendererCollection.Add(linePlotRenderer2);
		}
		return plotRendererCollection;
	}

	internal virtual Size GetPlotAreaSizeCore()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return PlotArea.GetValueOrDefault<PlotArea, Size>((Func<PlotArea, Size>)((PlotArea a) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return new Size(((FrameworkElement)a).ActualWidth, ((FrameworkElement)a).ActualHeight);
		}), Size.Empty);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializePlotArea(PlotArea oldPlotArea, PlotArea newPlotArea)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		if (oldPlotArea != null)
		{
			oldPlotArea.RedrawNeeded -= OnPlotAreaRedrawNeeded;
			((UIElement)oldPlotArea).MouseEnter -= RaisePlotAreaMouseEnter;
			((UIElement)oldPlotArea).MouseLeave -= RaisePlotAreaMouseLeave;
			((UIElement)oldPlotArea).MouseMove -= _throttledPlotAreaMouseMove;
			((UIElement)oldPlotArea).MouseLeftButtonUp -= RaisePlotAreaMouseLeftButtonUp;
			((UIElement)oldPlotArea).MouseLeftButtonDown -= RaisePlotAreaMouseLeftButtonDown;
			((UIElement)oldPlotArea).MouseRightButtonUp -= RaisePlotAreaMouseRightButtonUp;
		}
		if (newPlotArea != null)
		{
			newPlotArea.RenderMode = RenderMode;
			newPlotArea.RedrawNeeded += OnPlotAreaRedrawNeeded;
			((UIElement)newPlotArea).MouseEnter += RaisePlotAreaMouseEnter;
			((UIElement)newPlotArea).MouseLeave += RaisePlotAreaMouseLeave;
			_throttledPlotAreaMouseMove = Throttle.MouseEvent(RaisePlotAreaMouseMove);
			((UIElement)newPlotArea).MouseMove += _throttledPlotAreaMouseMove;
			((UIElement)newPlotArea).MouseLeftButtonUp += RaisePlotAreaMouseLeftButtonUp;
			((UIElement)newPlotArea).MouseLeftButtonDown += RaisePlotAreaMouseLeftButtonDown;
			((UIElement)newPlotArea).MouseRightButtonUp += RaisePlotAreaMouseRightButtonUp;
			Binding val = this.CreateBinding(PlotAreaCursorProperty);
			val.Mode = (BindingMode)3;
			((FrameworkElement)newPlotArea).SetBinding(FrameworkElement.CursorProperty, val);
		}
		OnPlotAreaChanged(oldPlotArea, newPlotArea);
	}

	private void OnPlotAreaRedrawNeeded(object sender, EventArgs e)
	{
		RemapData(Enumerable.Range(0, AllPlots.Count).ToArray());
	}

	private void InitializeTemplateParts()
	{
		AddChildren(Children);
		AddChildren(InternalChildren);
	}

	private void RaisePlotAreaMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		OnPlotAreaMouseLeftButtonDown(e);
	}

	private void RaisePlotAreaMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		OnPlotAreaMouseLeftButtonUp(e);
	}

	private void RaisePlotAreaMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		OnPlotAreaMouseRightButtonUp(e);
	}

	private void RaisePlotAreaMouseMove(object sender, MouseEventArgs e)
	{
		OnPlotAreaMouseMove(e);
	}

	private void RaisePlotAreaMouseLeave(object sender, MouseEventArgs e)
	{
		OnPlotAreaMouseLeave(e);
	}

	private void RaisePlotAreaMouseEnter(object sender, MouseEventArgs e)
	{
		OnPlotAreaMouseEnter(e);
	}

	private void AddChildren(IEnumerable children)
	{
		foreach (object child in children)
		{
			object obj = child;
			DependencyObject item = (DependencyObject)((obj is DependencyObject) ? obj : null);
			GraphLayerPosition position = item.GetValueOrDefault((DependencyObject d) => GetPosition(d), GraphLayerPosition.BelowPlots);
			PlotArea.IfNotNull((PlotArea a) =>
			{
				a.AddChild(child, position);
			});
		}
	}

	private static void PositionChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private void OnChildrenCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		OnGraphChildrenChanging(sender, e);
		foreach (object item in e.OldItems)
		{
			PlotArea plotArea = PlotArea;
			Action<PlotArea> action = (PlotArea pa) =>
			{
				pa.RemoveChild(item);
			};
			plotArea.IfNotNull(action);
			if (!(item is UIElement))
			{
				((FrameworkElement)(object)this).RemoveLogicalChild(item);
			}
		}
		foreach (object newItem in e.NewItems)
		{
			if (!(newItem is UIElement))
			{
				((FrameworkElement)(object)this).AddLogicalChild(newItem);
			}
		}
		e.AddChangeCompleteCallback(() =>
		{
			AddChildren(e.NewItems);
		});
	}

	protected virtual void OnRenderModeChanged()
	{
		PlotArea.IfNotNull((PlotArea area) =>
		{
			area.RenderMode = RenderMode;
		});
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LayeredGraph()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		PlotAreaCursorProperty = DependencyProperty.Register("PlotAreaCursor", typeof(Cursor), typeof(LayeredGraph), new PropertyMetadata((object)null));
		PositionProperty = DependencyProperty.RegisterAttached("Position", typeof(GraphLayerPosition), typeof(LayeredGraph), new PropertyMetadata((object)GraphLayerPosition.AbovePlots, (PropertyChangedCallback)PositionChangedShim));
		RenderModeProperty = DependencyProperty.Register("RenderMode", typeof(RenderMode), typeof(LayeredGraph), new PropertyMetadata((object)RenderMode.Vector, (PropertyChangedCallback)RenderModeChangedShim));
		PlotAreaBackgroundProperty = DependencyProperty.Register("PlotAreaBackground", typeof(Brush), typeof(LayeredGraph), new PropertyMetadata((object)new SolidColorBrush(Colors.White)));
		PlotAreaBorderBrushProperty = DependencyProperty.Register("PlotAreaBorderBrush", typeof(Brush), typeof(LayeredGraph), new PropertyMetadata((object)new SolidColorBrush(Colors.Black)));
		HitTestModeProperty = DependencyProperty.Register("HitTestMode", typeof(PlotHitTestMode), typeof(LayeredGraph), new PropertyMetadata((object)PlotHitTestMode.DataValuesOnly, (PropertyChangedCallback)HitTestModeChangedShim));
	}

	protected LayeredGraph(DataProcessorBase dataProcessor)
		: base(dataProcessor)
	{
		_privateBackingFieldForProperty_Children = new NationalInstruments.Controls.Data.ObjectCollection();
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		PlotArea plotArea = PlotArea;
		_privateBackingFieldForProperty_PlotArea = base.GetTemplateChild("PART_PlotArea") as PlotArea;
		InitializePlotArea(plotArea, PlotArea);
		InitializeTemplateParts();
	}

	private static void RenderModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LayeredGraph layeredGraph = (LayeredGraph)(object)d;
		if (!layeredGraph._privateBackingFieldForProperty_RenderMode_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<RenderMode>(newValue))
			{
				layeredGraph._privateBackingFieldForProperty_RenderMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)layeredGraph).SetValue(RenderModeProperty, e.OldValue);
				layeredGraph._privateBackingFieldForProperty_RenderMode_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'RenderMode'.", newValue);
			}
			layeredGraph.OnRenderModeChanged();
		}
	}

	private static void HitTestModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LayeredGraph layeredGraph = (LayeredGraph)(object)d;
		if (!layeredGraph._privateBackingFieldForProperty_HitTestMode_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PlotHitTestMode>(newValue))
			{
				layeredGraph._privateBackingFieldForProperty_HitTestMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)layeredGraph).SetValue(HitTestModeProperty, e.OldValue);
				layeredGraph._privateBackingFieldForProperty_HitTestMode_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'HitTestMode'.", newValue);
			}
		}
	}

	protected virtual void OnPlotAreaMouseEnter(MouseEventArgs e)
	{
		e.GuardParam<MouseEventArgs>("e").NotNull();
		MouseEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseEnter, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	protected virtual void OnPlotAreaMouseLeave(MouseEventArgs e)
	{
		e.GuardParam<MouseEventArgs>("e").NotNull();
		MouseEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseLeave, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	protected virtual void OnPlotAreaMouseMove(MouseEventArgs e)
	{
		e.GuardParam<MouseEventArgs>("e").NotNull();
		MouseEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseMove, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	protected virtual void OnPlotAreaMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		e.GuardParam<MouseButtonEventArgs>("e").NotNull();
		MouseButtonEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseLeftButtonDown, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	protected virtual void OnPlotAreaMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		e.GuardParam<MouseButtonEventArgs>("e").NotNull();
		MouseButtonEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseLeftButtonUp, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	protected virtual void OnPlotAreaMouseRightButtonUp(MouseButtonEventArgs e)
	{
		e.GuardParam<MouseButtonEventArgs>("e").NotNull();
		MouseButtonEventHandler val = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PlotAreaMouseRightButtonUp, null, null);
		if (!object.ReferenceEquals(val, null))
		{
			val.Invoke((object)this, e);
		}
	}

	public static GraphLayerPosition GetPosition(DependencyObject element)
	{
		element.GuardParam<DependencyObject>("element").NotNull();
		return (GraphLayerPosition)element.GetValue(PositionProperty);
	}

	public static void SetPosition(DependencyObject element, GraphLayerPosition value)
	{
		element.GuardParam<DependencyObject>("element").NotNull();
		element.SetValue(PositionProperty, (object)value);
	}

	private static void PositionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		object newValue = e.NewValue;
		if (!DependencyPropertyCallbacks.IsValidEnum<GraphLayerPosition>(newValue))
		{
			d.SetValue(PositionProperty, e.OldValue);
			newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Position'.", newValue);
		}
		PositionChanged(d, e);
	}
}
