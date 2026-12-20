using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class PlotOptions : UserControl
{
	private BrushContainer _lineBrushContainer = new BrushContainer();

	private BrushContainer _pointStrokeContainer = new BrushContainer();

	private BrushContainer _pointFillContainer = new BrushContainer();

	private BrushContainer _fillContainer = new BrushContainer();

	private BrushContainer _barStrokeContainer = new BrushContainer();

	private BrushContainer _barFillContainer = new BrushContainer();

	private static readonly PropertyIdentifier _barWidthIdentifier = new PropertyIdentifier("BarWidth");

	private static readonly PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static readonly PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static readonly PropertyIdentifier _namePropIdentifier = new PropertyIdentifier("Name");

	private static readonly PropertyIdentifier _rendererPropIdentifier = new PropertyIdentifier("Renderer");

	private static readonly PropertyIdentifier _plotRenderersPropIdentifier = new PropertyIdentifier("PlotRenderers");

	private static readonly PropertyIdentifier _fillPropIdentifier = new PropertyIdentifier("Fill");

	private static readonly PropertyIdentifier _strokePropIdentifier = new PropertyIdentifier("Stroke");

	private static readonly PropertyIdentifier _strokeThicknessIdentifier = new PropertyIdentifier("StrokeThickness");

	private static readonly PropertyIdentifier _sizeIdentifier = new PropertyIdentifier("Size");

	private static readonly PropertyIdentifier _shapePropIdentifier = new PropertyIdentifier("Shape");

	private static readonly PropertyIdentifier _strokeDashArrayPropIdentifier = new PropertyIdentifier("StrokeDashArray");

	private static readonly PropertyIdentifier _fillBaseLinePropIdentifier = new PropertyIdentifier("FillBaseline");

	private XamlElement _graphModel;

	private Plot _plot;

	private XamlElement _plotProxy;

	private ListModelElement _rendererListProxy;

	private XamlElement _areaRendererProxy;

	private XamlElement _barRendererProxy;

	private XamlElement _lineRendererProxy;

	private XamlElement _pointRendererProxy;

	private AxisCollection _xAxes;

	private AxisCollection _yAxes;

	private bool _initializing;

	internal PlotOptionsInteractor Interactor;

	private static readonly PointShape[] _pointShapesField = EnumObject.GetValues(typeof(PointShape)).Cast<PointShape>().ToArray();

























	internal XamlElement PlotModel => _plotProxy;

	internal XamlElement GraphModel => _graphModel;

	internal XamlElement LineRendererModel => _lineRendererProxy;

	internal XamlElement PointRendererModel => _pointRendererProxy;

	internal XamlElement BarRendererModel => _barRendererProxy;

	internal XamlElement AreaRendererModel => _areaRendererProxy;

	public static IEnumerable<PointShape> PointShapes => _pointShapesField;

	public PlotOptions()
	{
		InitializeComponent();
		Initialize();
		_lineBrushContainer.BrushChanged += LineBrushContainer_BrushChanged;
		((ContentControl)_lineStroke).Content = _lineBrushContainer;
		_lineStroke.Header = _lineBrushContainer;
		_pointStrokeContainer.BrushChanged += PointStrokeContainer_BrushChanged;
		((ContentControl)_pointOutline).Content = _pointStrokeContainer;
		_pointOutline.Header = _pointStrokeContainer;
		_pointFillContainer.BrushChanged += PointFillContainer_BrushChanged;
		((ContentControl)_pointFill).Content = _pointFillContainer;
		_pointFill.Header = _pointFillContainer;
		_fillContainer.BrushChanged += FillContainer_BrushChanged;
		((ContentControl)_areaFill).Content = _fillContainer;
		_areaFill.Header = _fillContainer;
		((ContentControl)_barStroke).Content = _barStrokeContainer;
		_barStroke.Header = _barStrokeContainer;
		_barStrokeContainer.BrushChanged += BarStrokeContainer_BrushChanged;
		((ContentControl)_barFill).Content = _barFillContainer;
		_barFill.Header = _barFillContainer;
		_barFillContainer.BrushChanged += BarFillContainer_BrushChanged;
	}

	private void FillContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_areaRendererProxy.SetValueProperty(new PropertyIdentifier("Fill"), _fillContainer.Brush);
		}
	}

	private void PointFillContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_pointRendererProxy.SetValueProperty(new PropertyIdentifier("Fill"), _pointFillContainer.Brush);
		}
	}

	private void PointStrokeContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_pointRendererProxy.SetValueProperty(new PropertyIdentifier("Stroke"), _pointStrokeContainer.Brush);
		}
	}

	private void LineBrushContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_lineRendererProxy.SetValueProperty(new PropertyIdentifier("Stroke"), _lineBrushContainer.Brush);
		}
	}

	private void BarStrokeContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_barRendererProxy.SetValueProperty(new PropertyIdentifier("Stroke"), _barStrokeContainer.Brush);
		}
	}

	private void BarFillContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			_barRendererProxy.SetValueProperty(new PropertyIdentifier("Fill"), _barFillContainer.Brush);
		}
	}

	private void UpdateInterface()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		_LineWidth.Value = (double)_lineRendererProxy.GetValueProperty(_strokeThicknessIdentifier);
		BrushContainer lineBrushContainer = _lineBrushContainer;
		object valueProperty = _lineRendererProxy.GetValueProperty(_strokePropIdentifier);
		lineBrushContainer.Brush = (Brush)((valueProperty is Brush) ? valueProperty : null);
		BrushContainer pointFillContainer = _pointFillContainer;
		object valueProperty2 = _pointRendererProxy.GetValueProperty(_fillPropIdentifier);
		pointFillContainer.Brush = (Brush)((valueProperty2 is Brush) ? valueProperty2 : null);
		BrushContainer pointStrokeContainer = _pointStrokeContainer;
		object valueProperty3 = _pointRendererProxy.GetValueProperty(_strokePropIdentifier);
		pointStrokeContainer.Brush = (Brush)((valueProperty3 is Brush) ? valueProperty3 : null);
		BrushContainer fillContainer = _fillContainer;
		object valueProperty4 = _areaRendererProxy.GetValueProperty(_fillPropIdentifier);
		fillContainer.Brush = (Brush)((valueProperty4 is Brush) ? valueProperty4 : null);
		BrushContainer barFillContainer = _barFillContainer;
		object valueProperty5 = _barRendererProxy.GetValueProperty(_fillPropIdentifier);
		barFillContainer.Brush = (Brush)((valueProperty5 is Brush) ? valueProperty5 : null);
		BrushContainer barStrokeContainer = _barStrokeContainer;
		object valueProperty6 = _barRendererProxy.GetValueProperty(_strokePropIdentifier);
		barStrokeContainer.Brush = (Brush)((valueProperty6 is Brush) ? valueProperty6 : null);
		_PointSize.SizeValue = (Size)_pointRendererProxy.GetValueProperty(_sizeIdentifier);
		_BarStrokeWidth.Value = (double)_barRendererProxy.GetValueProperty(_strokeThicknessIdentifier);
		_BarWidth.Value = (double)_barRendererProxy.GetValueProperty(_barWidthIdentifier);
		InitLineStyleSelector();
		InitPointShapeSelector();
		SetLineBrushBinding();
		SetPointBrushBindings();
		SetAreaBrushBindings();
		SetBarBrushBindings();
		SetAxesBindings();
		SetFillBaseLine((_areaRendererProxy.GetValueProperty(_fillBaseLinePropIdentifier) as FillBaseline) ?? FillBaseline.NegativeInfinity, _AreaFillTypeSelector, _AreaPlotIndex);
		SetFillBaseLine((_barRendererProxy.GetValueProperty(_fillBaseLinePropIdentifier) as FillBaseline) ?? FillBaseline.NegativeInfinity, _BarFillTypeSelector, _BarPlotIndex);
	}

	private void SetLineBrushBinding()
	{
		((FrameworkElement)_lineStroke).DataContext = _lineBrushContainer;
	}

	private void SetPointBrushBindings()
	{
		((FrameworkElement)_pointFill).DataContext = _pointFillContainer;
		((FrameworkElement)_pointOutline).DataContext = _pointStrokeContainer;
	}

	private void SetAreaBrushBindings()
	{
		((FrameworkElement)_areaFill).DataContext = _fillContainer;
	}

	private void SetBarBrushBindings()
	{
		((FrameworkElement)_barStroke).DataContext = _barStrokeContainer;
		((FrameworkElement)_barFill).DataContext = _barFillContainer;
	}

	public void Initialize()
	{
		Interactor = new PlotOptionsInteractor(this);
	}

	public void SetPlot(XamlElement plot)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		_initializing = true;
		_plotProxy = plot;
		_graphModel = GetGraphProxy(_plotProxy);
		_plot = _plotProxy.ProxiedObject as Plot;
		XamlElement referenceProperty = _plotProxy.GetReferenceProperty(new PropertyIdentifier("Renderer"), createIfNotExists: true);
		_rendererListProxy = referenceProperty.GetReferenceProperty(new PropertyIdentifier("PlotRenderers"), createIfNotExists: true) as ListModelElement;
		int index = _rendererListProxy.FindIndex((XamlElement xe) => (object)xe.ReflectedType == typeof(LinePlotRenderer));
		int index2 = _rendererListProxy.FindIndex((XamlElement xe) => (object)xe.ReflectedType == typeof(PointPlotRenderer));
		int index3 = _rendererListProxy.FindIndex((XamlElement xe) => (object)xe.ReflectedType == typeof(AreaPlotRenderer));
		int index4 = _rendererListProxy.FindIndex((XamlElement xe) => (object)xe.ReflectedType == typeof(BarPlotRenderer));
		_lineRendererProxy = _rendererListProxy[index];
		_pointRendererProxy = _rendererListProxy[index2];
		_areaRendererProxy = _rendererListProxy[index3];
		_barRendererProxy = _rendererListProxy[index4];
		((Selector)_XAxisSelector).SelectionChanged += _XAxisSelector_SelectionChanged;
		((Selector)_YAxisSelector).SelectionChanged += _YAxisSelector_SelectionChanged;
		((Selector)_PointShapeSelector).SelectionChanged += _PointShapeSelector_SelectionChanged;
		_LineWidth.ValueChanged += _LineWidth_ValueChanged;
		_PointSize.SizeChanged += _PointSize_SizeChanged;
		_xAxes = new AxisCollection();
		_yAxes = new AxisCollection();
		FrameworkElementModel graphProxy = GetGraphProxy(_plotProxy);
		if (graphProxy.ProxiedObject is Graph graph)
		{
			_xAxes.AddRange(graph.Axes.Where((ICartesianAxis p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)p.Orientation == 1;
			}));
			_yAxes.AddRange(graph.Axes.Where((ICartesianAxis p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)p.Orientation == 0;
			}));
		}
		UpdateInterface();
		_initializing = false;
	}

	private void SetFillBaseLine(FillBaseline baseline, ComboBox selector, Int32NumericTextBox indexTextBox)
	{
		((UIElement)indexTextBox).Visibility = (Visibility)1;
		if (FillBaseline.NegativeInfinity.Equals(baseline))
		{
			((Selector)selector).SelectedIndex = 0;
		}
		else if (FillBaseline.PositiveInfinity.Equals(baseline))
		{
			((Selector)selector).SelectedIndex = 1;
		}
		else if (FillBaseline.Zero.Equals(baseline))
		{
			((Selector)selector).SelectedIndex = 2;
		}
		else if (baseline.PlotIndex.HasValue)
		{
			((Selector)selector).SelectedIndex = 3;
			((UIElement)indexTextBox).Visibility = (Visibility)0;
			indexTextBox.Value = baseline.PlotIndex.Value;
		}
	}

	private FrameworkElementModel GetGraphProxy(XamlElement childProxy)
	{
		XamlElement owningXamlElement = childProxy.OwningXamlElement;
		if (owningXamlElement.ProxiedObject is Graph)
		{
			return owningXamlElement as FrameworkElementModel;
		}
		return GetGraphProxy(owningXamlElement);
	}

	private void SetAxesBindings()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		Binding val = new Binding();
		val.Converter = (IValueConverter)(object)new XAxisListConverter();
		val.Source = _xAxes;
		((FrameworkElement)_XAxisSelector).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Converter = (IValueConverter)(object)new YAxisListConverter();
		val2.Source = _yAxes;
		((FrameworkElement)_YAxisSelector).SetBinding(ItemsControl.ItemsSourceProperty, val2);
		int selectedIndex = _xAxes.FindIndex((ICartesianAxis axis) => object.ReferenceEquals(axis, _plot.HorizontalScale));
		int selectedIndex2 = _yAxes.FindIndex((ICartesianAxis axis) => object.ReferenceEquals(axis, _plot.VerticalScale));
		((Selector)_XAxisSelector).SelectedIndex = selectedIndex;
		((Selector)_YAxisSelector).SelectedIndex = selectedIndex2;
	}

	private void _YAxisSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0 && _plotProxy != null && !_initializing)
		{
			Interactor.ChangeAxis(((AxisObject)e.AddedItems[0]).Axis);
		}
	}

	private void _XAxisSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0 && _plotProxy != null && !_initializing)
		{
			Interactor.ChangeAxis(((AxisObject)e.AddedItems[0]).Axis);
		}
	}

	private void _PlotIndex_ValueChanged(object sender, ValueChangedEventArgs<int> e)
	{
	}

	private void _PointSize_SizeChanged(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Interactor.SetProperty(_pointRendererProxy, _sizeIdentifier, _PointSize.SizeValue, _initializing);
	}

	private void _LineWidth_ValueChanged(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.SetProperty(_lineRendererProxy, _strokeThicknessIdentifier, e.NewValue, _initializing);
	}

	private void _BarWidth_ValueChanged(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.SetProperty(_barRendererProxy, _barWidthIdentifier, e.NewValue, _initializing);
	}

	private void _BarStrokeWidth_ValueChanged(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.SetProperty(_barRendererProxy, _strokeThicknessIdentifier, e.NewValue, _initializing);
	}

	private void _PointShapeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_plotProxy != null && !_initializing)
		{
			_pointRendererProxy.SetValueProperty(new PropertyIdentifier("Shape"), e.AddedItems[0]);
		}
	}

	private void FillBaseline_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_plotProxy == null || _initializing)
		{
			return;
		}
		XamlElement xamlElement;
		int selectedIndex;
		Int32NumericTextBox int32NumericTextBox;
		if (sender.Equals(_AreaFillTypeSelector))
		{
			xamlElement = _areaRendererProxy;
			selectedIndex = ((Selector)_AreaFillTypeSelector).SelectedIndex;
			int32NumericTextBox = _AreaPlotIndex;
		}
		else
		{
			if (!sender.Equals(_BarFillTypeSelector))
			{
				throw new InvalidOperationException();
			}
			xamlElement = _barRendererProxy;
			selectedIndex = ((Selector)_BarFillTypeSelector).SelectedIndex;
			int32NumericTextBox = _BarPlotIndex;
		}
		PropertyIdentifier identifier = new PropertyIdentifier("FillBaseline");
		((UIElement)int32NumericTextBox).Visibility = (Visibility)1;
		switch (selectedIndex)
		{
		case 0:
			xamlElement.SetValueProperty(identifier, FillBaseline.NegativeInfinity);
			break;
		case 1:
			xamlElement.SetValueProperty(identifier, FillBaseline.PositiveInfinity);
			break;
		case 2:
			xamlElement.SetValueProperty(identifier, FillBaseline.Zero);
			break;
		case 3:
			((UIElement)int32NumericTextBox).Visibility = (Visibility)0;
			break;
		default:
			xamlElement.SetValueProperty(identifier, FillBaseline.NegativeInfinity);
			break;
		}
	}

	private void InitLineStyleSelector()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		object valueProperty = _lineRendererProxy.GetValueProperty(_strokeDashArrayPropIdentifier);
		DoubleCollection rendererDashes = (DoubleCollection)((valueProperty is DoubleCollection) ? valueProperty : null);
		if (object.ReferenceEquals(rendererDashes, null))
		{
			((Selector)_LineStyleSelector).SelectedItem = ((IEnumerable)((ItemsControl)_LineStyleSelector).Items).Cast<Line>().FirstOrDefault((Line l) => object.ReferenceEquals(((Shape)l).StrokeDashArray, null) || ((PresentationFrameworkCollection<double>)(object)((Shape)l).StrokeDashArray).Count == 0);
		}
		else
		{
			Line val = (from Line l in (IEnumerable)((ItemsControl)_LineStyleSelector).Items
				where !object.ReferenceEquals(((Shape)l).StrokeDashArray, null)
				select l).FirstOrDefault((Line l) => ((IEnumerable<double>)((Shape)l).StrokeDashArray).SequenceEqual((IEnumerable<double>)rendererDashes));
			if (!object.ReferenceEquals(val, null))
			{
				((Selector)_LineStyleSelector).SelectedItem = val;
			}
		}
		((Selector)_LineStyleSelector).SelectionChanged += LineStyleSelector_SelectionChanged;
	}

	private void LineStyleSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (!_initializing)
		{
			object? obj = e.AddedItems[0];
			Line val = (Line)((obj is Line) ? obj : null);
			DoubleCollection strokeDashArray = ((Shape)val).StrokeDashArray;
			DoubleCollection val2 = null;
			if (!object.ReferenceEquals(strokeDashArray, null))
			{
				val2 = new DoubleCollection();
				((ICollection<double>)val2).AddRange((IEnumerable<double>)strokeDashArray);
			}
			_lineRendererProxy.SetValueProperty(new PropertyIdentifier("StrokeDashArray"), val2);
		}
	}

	private void InitPointShapeSelector()
	{
		PointShape selectedItem = _pointRendererProxy.GetValueProperty(_shapePropIdentifier) as PointShape;
		((Selector)_PointShapeSelector).SelectedItem = selectedItem;
	}

}
