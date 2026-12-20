using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PlotViewModel : XamlElementViewModel, IWeakEventListener
{
	private GraphPlotsViewModel _graphPlotsVM;

	private GraphAxesViewModel _graphAxesVM;

	private Brush _lastLineBrush;

	private Brush _lastPointBrush;

	private Brush _lastFillBrush;

	private Brush _lastBarFillBrush;

	private static readonly PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static readonly PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static readonly PropertyIdentifier _namePropIdentifier = new PropertyIdentifier("Label");

	private static readonly PropertyIdentifier _rendererPropIdentifier = new PropertyIdentifier("Renderer");

	private static readonly PropertyIdentifier _plotRenderersPropIdentifier = new PropertyIdentifier("PlotRenderers");

	private static readonly PropertyIdentifier _fillPropIdentifier = new PropertyIdentifier("Fill");

	private static readonly PropertyIdentifier _strokePropIdentifier = new PropertyIdentifier("Stroke");

	private static readonly PropertyIdentifier _strokeThicknessIdentifier = new PropertyIdentifier("StrokeThickness");

	private static readonly PropertyIdentifier _sizeIdentifier = new PropertyIdentifier("Size");

	private static readonly PropertyIdentifier _geometryPropIdentifier = new PropertyIdentifier("Geometry");

	private static readonly PropertyIdentifier _strokeDashArrayPropIdentifier = new PropertyIdentifier("StrokeDashArray");

	private static readonly PropertyIdentifier _barWidthPropIdentifier = new PropertyIdentifier("BarWidth");

	private static readonly PropertyIdentifier _fillBaseLinePropIdentifier = new PropertyIdentifier("FillBaseline");

	private PlotViewModelCollection _owningCollection;

	private SimpleCommand _fillToBaselineCommand;

	private SimpleCommand _plotStyleCommand;

	private PlotViewModelCollection OwningCollection => _owningCollection;

	public string Label
	{
		get
		{
			return Model.GetValueProperty(_namePropIdentifier) as string;
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("editing plot name", TransactionPurpose.User);
			Model.SetValueProperty(_namePropIdentifier, value);
			RaisePropertyChanged("Label");
			activeTransaction.Commit();
		}
	}

	public PlotRenderer Renderer => Model.GetReferenceProperty(_rendererPropIdentifier, createIfNotExists: true).ProxiedObject as PlotRenderer;

	public AxisViewModel XScale
	{
		get
		{
			XamlElement referenceProperty = Model.GetReferenceProperty(_hScalePropIdentifier, createIfNotExists: true);
			if (referenceProperty != null)
			{
				ICartesianAxis scale = referenceProperty.ProxiedObject as ICartesianAxis;
				return _graphAxesVM.GetAxisViewModel(scale);
			}
			return null;
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing plot horizontal axis", TransactionPurpose.User);
			XamlElement owningXamlElement = Model.OwningXamlElement.OwningXamlElement;
			Graph graph = owningXamlElement.ProxiedObject as Graph;
			foreach (string key in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key], value.Model))
				{
					Model.SetPropertyAsStaticResource(_hScalePropIdentifier, key, useTransactions: true);
				}
			}
			activeTransaction.Commit();
		}
	}

	public AxisViewModel YScale
	{
		get
		{
			XamlElement referenceProperty = Model.GetReferenceProperty(_vScalePropIdentifier, createIfNotExists: true);
			if (referenceProperty != null)
			{
				ICartesianAxis scale = referenceProperty.ProxiedObject as ICartesianAxis;
				return _graphAxesVM.GetAxisViewModel(scale);
			}
			return null;
		}
		set
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing plot vertical axis", TransactionPurpose.User);
			XamlElement owningXamlElement = Model.OwningXamlElement.OwningXamlElement;
			Graph graph = owningXamlElement.ProxiedObject as Graph;
			foreach (string key in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key], value.Model))
				{
					Model.SetPropertyAsStaticResource(_vScalePropIdentifier, key, useTransactions: true);
				}
			}
			activeTransaction.Commit();
		}
	}

	public Brush PointFill
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<PointPlotRenderer>(_fillPropIdentifier);
			return (Brush)((rendererPropertyValue is Brush) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<PointPlotRenderer>(_fillPropIdentifier, value);
		}
	}

	public Geometry PointGeometry
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<PointPlotRenderer>(_geometryPropIdentifier);
			return (Geometry)((rendererPropertyValue is Geometry) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<PointPlotRenderer>(_geometryPropIdentifier, value);
		}
	}

	public Brush PointStroke
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<PointPlotRenderer>(_strokePropIdentifier);
			return (Brush)((rendererPropertyValue is Brush) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<PointPlotRenderer>(_strokePropIdentifier, value);
		}
	}

	public Size PointSize
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			object rendererPropertyValue = GetRendererPropertyValue<PointPlotRenderer>(_sizeIdentifier);
			if (rendererPropertyValue != null)
			{
				return (Size)rendererPropertyValue;
			}
			return default;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SetRendererPropertyValue<PointPlotRenderer>(_sizeIdentifier, value);
		}
	}

	public DoubleCollection LineStrokeDashArray
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<LinePlotRenderer>(_strokeDashArrayPropIdentifier);
			return (DoubleCollection)((rendererPropertyValue is DoubleCollection) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<LinePlotRenderer>(_strokeDashArrayPropIdentifier, value);
		}
	}

	public Brush LineStroke
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<LinePlotRenderer>(_strokePropIdentifier);
			return (Brush)((rendererPropertyValue is Brush) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<LinePlotRenderer>(_strokePropIdentifier, value);
		}
	}

	public double LineWidth
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<LinePlotRenderer>(_strokeThicknessIdentifier);
			if (rendererPropertyValue != null)
			{
				return (double)rendererPropertyValue;
			}
			return 1.0;
		}
		set
		{
			SetRendererPropertyValue<LinePlotRenderer>(_strokeThicknessIdentifier, value);
		}
	}

	public Brush AreaFill
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<AreaPlotRenderer>(_fillPropIdentifier);
			return (Brush)((rendererPropertyValue is Brush) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<AreaPlotRenderer>(_fillPropIdentifier, value);
		}
	}

	public double BarWidth
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<BarPlotRenderer>(_barWidthPropIdentifier);
			if (rendererPropertyValue == null)
			{
				return 0.0;
			}
			return (double)rendererPropertyValue;
		}
		set
		{
			SetRendererPropertyValue<BarPlotRenderer>(_barWidthPropIdentifier, value);
		}
	}

	public Brush BarFill
	{
		get
		{
			object rendererPropertyValue = GetRendererPropertyValue<BarPlotRenderer>(_fillPropIdentifier);
			return (Brush)((rendererPropertyValue is Brush) ? rendererPropertyValue : null);
		}
		set
		{
			SetRendererPropertyValue<BarPlotRenderer>(_fillPropIdentifier, value);
		}
	}

	public ICommand FillToBaselineCommand
	{
		get
		{
			if (_fillToBaselineCommand == null)
			{
				_fillToBaselineCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SetFillBaseLine((string)c);
				});
			}
			return _fillToBaselineCommand;
		}
	}

	public ICommand PlotStyleCommand
	{
		get
		{
			if (_plotStyleCommand == null)
			{
				_plotStyleCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SetPlotStyle((string)c);
				});
			}
			return _plotStyleCommand;
		}
	}

	public bool IsFillToZeroChecked
	{
		get
		{
			XamlElement plotRendererModel = GetPlotRendererModel<AreaPlotRenderer>();
			return (FillBaseline)plotRendererModel.GetValueProperty(_fillBaseLinePropIdentifier) == FillBaseline.Zero;
		}
	}

	public bool IsFillToNegativeInfinityChecked
	{
		get
		{
			XamlElement plotRendererModel = GetPlotRendererModel<AreaPlotRenderer>();
			return (FillBaseline)plotRendererModel.GetValueProperty(_fillBaseLinePropIdentifier) == FillBaseline.NegativeInfinity;
		}
	}

	public bool IsFillToInfinityChecked
	{
		get
		{
			XamlElement plotRendererModel = GetPlotRendererModel<AreaPlotRenderer>();
			return (FillBaseline)plotRendererModel.GetValueProperty(_fillBaseLinePropIdentifier) == FillBaseline.PositiveInfinity;
		}
	}

	public PlotViewModel(PlotViewModelCollection owner, XamlElement element, GraphAxesViewModel axesVM)
		: base(element)
	{
		_owningCollection = owner;
		_graphPlotsVM = _owningCollection.Owner as GraphPlotsViewModel;
		_graphAxesVM = axesVM;
		element.Verify((object)element.ReflectedType == typeof(Plot), ExceptionGenerator.Argument, "element");
		PropertyChangedEventManager.RemoveListener(element, this, "HorizontalScale");
		PropertyChangedEventManager.RemoveListener(element, this, "VerticalScale");
		PropertyChangedEventManager.AddListener(element, this, "HorizontalScale");
		PropertyChangedEventManager.AddListener(element, this, "VerticalScale");
	}

	protected override void RegisterForModelChanges()
	{
		base.RegisterForModelChanges();
	}

	public void SetAxesViewModel(GraphAxesViewModel axesVM)
	{
		_graphAxesVM = axesVM;
	}

	private XamlElement GetPlotRendererModel<TRenderer>()
	{
		XamlElement referenceProperty = Model.GetReferenceProperty(_rendererPropIdentifier, createIfNotExists: true);
		if ((object)referenceProperty.ReflectedType != typeof(PlotRendererGroup))
		{
			return null;
		}
		ListModelElement source = referenceProperty.GetReferenceProperty(_plotRenderersPropIdentifier, createIfNotExists: true) as ListModelElement;
		XamlElement xamlElement = source.FirstOrDefault((XamlElement model) => (object)model.ReflectedType == typeof(TRenderer));
		if (xamlElement != null)
		{
			PropertyChangedEventManager.RemoveListener(xamlElement, this, string.Empty);
			PropertyChangedEventManager.AddListener(xamlElement, this, string.Empty);
		}
		return xamlElement;
	}

	private object GetRendererPropertyValue<TRenderer>(PropertyIdentifier property)
	{
		return GetPlotRendererModel<TRenderer>()?.GetValueProperty(property);
	}

	private void SetRendererPropertyValue<TRenderer>(PropertyIdentifier property, object value)
	{
		XamlElement plotRendererModel = GetPlotRendererModel<TRenderer>();
		if (plotRendererModel != null)
		{
			using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Begin transaction for changing renderer property", TransactionPurpose.User))
			{
				plotRendererModel.SetValueProperty(property, value);
				activeTransaction.Commit();
			}
			VirtualInstrument virtualInstrument = Model.GetLogicalAncestors().OfType<VirtualInstrument>().FirstOrDefault();
			if (virtualInstrument != null)
			{
				IVICompilerService compilerService = VICompilerServiceHelper.GetCompilerService(virtualInstrument.File);
				compilerService.IncrementCompileCounter();
			}
		}
	}

	private void SetFillBaseLine(string baseline)
	{
		FillBaseline value = baseline switch
		{
			"FillToZero" => FillBaseline.Zero, 
			"FillToInfinity" => FillBaseline.PositiveInfinity, 
			_ => FillBaseline.NegativeInfinity, 
		};
		SetRendererPropertyValue<AreaPlotRenderer>(_fillBaseLinePropIdentifier, value);
		SetRendererPropertyValue<BarPlotRenderer>(_fillBaseLinePropIdentifier, value);
		RaisePropertyChanged("IsFillToZeroChecked");
		RaisePropertyChanged("IsFillToNegativeInfinityChecked");
		RaisePropertyChanged("IsFillToInfinityChecked");
	}

	private void SetPlotStyle(string style)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected Obj, but got Unknown
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected Obj, but got Unknown
		AreaPlotRenderer areaPlotRenderer = GetPlotRendererModel<AreaPlotRenderer>().ProxiedObject as AreaPlotRenderer;
		PointPlotRenderer pointPlotRenderer = GetPlotRendererModel<PointPlotRenderer>().ProxiedObject as PointPlotRenderer;
		LinePlotRenderer linePlotRenderer = GetPlotRendererModel<LinePlotRenderer>().ProxiedObject as LinePlotRenderer;
		BarPlotRenderer barPlotRenderer = GetPlotRendererModel<BarPlotRenderer>().ProxiedObject as BarPlotRenderer;
		switch (style)
		{
		case "LineStyle":
			if (areaPlotRenderer.Fill != null)
			{
				_lastFillBrush = areaPlotRenderer.Fill;
			}
			if (pointPlotRenderer.Fill != null)
			{
				_lastPointBrush = pointPlotRenderer.Fill;
			}
			if (_lastLineBrush != null)
			{
				linePlotRenderer.Stroke = _lastLineBrush;
			}
			else if (linePlotRenderer.Stroke == null)
			{
				linePlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Black);
			}
			if (barPlotRenderer.Fill != null)
			{
				_lastBarFillBrush = barPlotRenderer.Fill;
			}
			SetPlotStyleBrushes(null, linePlotRenderer.Stroke, null, null);
			break;
		case "PointStyle":
			if (areaPlotRenderer.Fill != null)
			{
				_lastFillBrush = areaPlotRenderer.Fill;
			}
			if (_lastPointBrush != null)
			{
				pointPlotRenderer.Fill = _lastPointBrush;
			}
			else if (pointPlotRenderer.Fill == null)
			{
				pointPlotRenderer.Fill = (Brush)new SolidColorBrush(Colors.Black);
			}
			if (linePlotRenderer.Stroke != null)
			{
				_lastLineBrush = linePlotRenderer.Stroke;
			}
			if (barPlotRenderer.Fill != null)
			{
				_lastBarFillBrush = barPlotRenderer.Fill;
			}
			SetPlotStyleBrushes(pointPlotRenderer.Fill, null, null, null);
			break;
		case "LineAndPointStyle":
			if (areaPlotRenderer.Fill != null)
			{
				_lastFillBrush = areaPlotRenderer.Fill;
			}
			if (_lastPointBrush != null)
			{
				pointPlotRenderer.Fill = _lastPointBrush;
			}
			else if (pointPlotRenderer.Fill == null)
			{
				pointPlotRenderer.Fill = (Brush)new SolidColorBrush(Colors.Black);
			}
			if (linePlotRenderer.Stroke == null)
			{
				linePlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Black);
			}
			else if (_lastLineBrush != null)
			{
				linePlotRenderer.Stroke = _lastLineBrush;
			}
			if (barPlotRenderer.Fill != null)
			{
				_lastBarFillBrush = barPlotRenderer.Fill;
			}
			SetPlotStyleBrushes(pointPlotRenderer.Fill, linePlotRenderer.Stroke, null, null);
			break;
		case "FillStyle":
			if (_lastFillBrush != null)
			{
				areaPlotRenderer.Fill = _lastFillBrush;
			}
			else if (areaPlotRenderer.Fill == null)
			{
				areaPlotRenderer.Fill = (Brush)new SolidColorBrush(Colors.Black);
			}
			if (pointPlotRenderer.Fill != null)
			{
				_lastPointBrush = pointPlotRenderer.Fill;
			}
			if (linePlotRenderer.Stroke != null)
			{
				_lastLineBrush = linePlotRenderer.Stroke;
			}
			if (barPlotRenderer.Fill != null)
			{
				_lastBarFillBrush = barPlotRenderer.Fill;
			}
			SetPlotStyleBrushes(null, null, areaPlotRenderer.Fill, null);
			break;
		case "CombStyle":
			SetRendererPropertyValue<BarPlotRenderer>(_barWidthPropIdentifier, 0.1);
			if (areaPlotRenderer.Fill != null)
			{
				_lastFillBrush = areaPlotRenderer.Fill;
			}
			if (pointPlotRenderer.Fill != null)
			{
				_lastPointBrush = pointPlotRenderer.Fill;
			}
			if (linePlotRenderer.Stroke != null)
			{
				_lastLineBrush = linePlotRenderer.Stroke;
			}
			if (_lastBarFillBrush != null)
			{
				barPlotRenderer.Fill = _lastBarFillBrush;
			}
			else if (barPlotRenderer.Fill == null)
			{
				barPlotRenderer.Fill = (Brush)new SolidColorBrush(Colors.Black);
			}
			SetPlotStyleBrushes(null, null, null, barPlotRenderer.Fill);
			break;
		case "BarStyle":
			SetRendererPropertyValue<BarPlotRenderer>(_barWidthPropIdentifier, 0.75);
			if (areaPlotRenderer.Fill != null)
			{
				_lastFillBrush = areaPlotRenderer.Fill;
			}
			if (pointPlotRenderer.Fill != null)
			{
				_lastPointBrush = pointPlotRenderer.Fill;
			}
			if (linePlotRenderer.Stroke != null)
			{
				_lastLineBrush = linePlotRenderer.Stroke;
			}
			if (_lastBarFillBrush != null)
			{
				barPlotRenderer.Fill = _lastBarFillBrush;
			}
			else if (barPlotRenderer.Fill == null)
			{
				barPlotRenderer.Fill = (Brush)new SolidColorBrush(Colors.Black);
			}
			SetPlotStyleBrushes(null, null, null, barPlotRenderer.Fill);
			break;
		}
	}

	private void SetPlotStyleBrushes(Brush pointFill, Brush lineStroke, Brush areaFill, Brush barFill)
	{
		SetRendererPropertyValue<AreaPlotRenderer>(_fillPropIdentifier, areaFill);
		SetRendererPropertyValue<PointPlotRenderer>(_fillPropIdentifier, pointFill);
		SetRendererPropertyValue<LinePlotRenderer>(_strokePropIdentifier, lineStroke);
		SetRendererPropertyValue<BarPlotRenderer>(_fillPropIdentifier, barFill);
		SetRendererPropertyValue<BarPlotRenderer>(_strokePropIdentifier, null);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "HorizontalScale")
			{
				RaisePropertyChanged("XScale");
			}
			else if (e2.PropertyName == "VerticalScale")
			{
				RaisePropertyChanged("YScale");
			}
			XamlElement xamlElement = sender as XamlElement;
			if (xamlElement != null && (object)xamlElement.ReflectedType == typeof(PointPlotRenderer))
			{
				if (e2.PropertyName == "Stroke")
				{
					RaisePropertyChanged("PointStroke");
				}
				else if (e2.PropertyName == "Fill")
				{
					RaisePropertyChanged("PointFill");
				}
				else if (e2.PropertyName == "Size")
				{
					RaisePropertyChanged("PointSize");
				}
				else if (e2.PropertyName == "Geometry")
				{
					RaisePropertyChanged("PointGeometry");
				}
			}
			else if (xamlElement != null && (object)xamlElement.ReflectedType == typeof(LinePlotRenderer))
			{
				if (e2.PropertyName == "Stroke")
				{
					RaisePropertyChanged("LineStroke");
				}
				else if (e2.PropertyName == "Width")
				{
					RaisePropertyChanged("LineWidth");
				}
				else if (e2.PropertyName == "StrokeDashArray")
				{
					RaisePropertyChanged("LineStrokeDashArray");
				}
			}
			else if (xamlElement != null && (object)xamlElement.ReflectedType == typeof(AreaPlotRenderer))
			{
				if (e2.PropertyName == "Fill")
				{
					RaisePropertyChanged("AreaFill");
				}
			}
			else if (xamlElement != null && (object)xamlElement.ReflectedType == typeof(BarPlotRenderer))
			{
				if (e2.PropertyName == "Fill")
				{
					RaisePropertyChanged("BarFill");
				}
				else if (e2.PropertyName == "Width")
				{
					RaisePropertyChanged("BarWidth");
				}
			}
			result = true;
		}
		return result;
	}
}
