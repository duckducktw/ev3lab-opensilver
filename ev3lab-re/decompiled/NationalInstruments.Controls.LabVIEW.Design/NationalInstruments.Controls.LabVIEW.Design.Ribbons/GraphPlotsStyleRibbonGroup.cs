using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphPlotsStyleRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup, IAsyncTransactionCreator, IWeakEventListener
{
	private bool _initializing = true;

	private GraphModelElement _graphModel;

	private EditPlotDialog _dlg;

	private Brush _recentPointFillBrush;

	private Brush _recentLineColorBrush;

	private Brush _recentAreaFillBrush;

	private Brush _recentBarFillBrush;

	public static readonly DependencyProperty GraphPlotsViewModelProperty = DependencyProperty.Register("GraphPlotsViewModel", typeof(GraphPlotsViewModel), typeof(GraphPlotsStyleRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphPlotsViewModelChanged));


























	public GraphModelElement GraphModel
	{
		get
		{
			return _graphModel;
		}
		set
		{
			if (_graphModel != null)
			{
				_graphModel.PropertyChanged -= GraphModel_PropertyChanged;
			}
			if (_graphModel != value)
			{
				_graphModel = value;
				if (_graphModel != null)
				{
					_graphModel.PropertyChanged += GraphModel_PropertyChanged;
				}
			}
		}
	}

	public GraphPlotsViewModel GraphPlotsViewModel
	{
		get
		{
			return (GraphPlotsViewModel)((DependencyObject)this).GetValue(GraphPlotsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphPlotsViewModelProperty, (object)value);
		}
	}

	public ITransactionManager TransactionManager
	{
		get
		{
			if (GraphModel != null)
			{
				return GraphModel.TransactionManager;
			}
			return null;
		}
	}

	public GraphPlotsStyleRibbonGroup(GraphModelElement graphModel, GraphPlotsViewModel graphPlotsVM)
	{
		GraphModel = graphModel;
		((FrameworkElement)this).DataContext = graphPlotsVM;
		InitializeComponent();
		_pointFillColorPicker.BrushPicked += PointFillColorPicker_BrushPicked;
		_lineStrokeColorPicker.BrushPicked += LineStrokeColorPicker_BrushPicked;
		_areaFillColorPicker.BrushPicked += AreaFillColorPicker_BrushPicked;
		_barFillColorPicker.BrushPicked += BarFillColorPicker_BrushPicked;
		GraphPlotsViewModel = graphPlotsVM;
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel plotViewModel)
		{
			((Shape)_pointFillRect).Fill = plotViewModel.PointFill;
			((Shape)_lineColorRect).Fill = plotViewModel.LineStroke;
			((Shape)_areaFillRect).Fill = plotViewModel.AreaFill;
			((Shape)_barFillRect).Fill = plotViewModel.BarFill;
		}
	}

	private void BarFillColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentBarFillBrush = _barFillColorPicker.Brush;
		((Shape)_barFillRect).Fill = _recentBarFillBrush;
	}

	private void AreaFillColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentAreaFillBrush = _areaFillColorPicker.Brush;
		((Shape)_areaFillRect).Fill = _recentAreaFillBrush;
	}

	private void LineStrokeColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentLineColorBrush = _lineStrokeColorPicker.Brush;
		((Shape)_lineColorRect).Fill = _recentLineColorBrush;
	}

	private void PointFillColorPicker_BrushPicked(object sender, BrushEventArgs e)
	{
		_recentPointFillBrush = _pointFillColorPicker.Brush;
		((Shape)_pointFillRect).Fill = _recentPointFillBrush;
	}

	private void InitializePointSizeSelector()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel { PointSize: var pointSize })
		{
			if (pointSize.Height == 4.0)
			{
				((Selector)_plotPointSizeSelector).SelectedIndex = 0;
			}
			else if (pointSize.Height == 6.0)
			{
				((Selector)_plotPointSizeSelector).SelectedIndex = 1;
			}
			else if (pointSize.Height == 8.0)
			{
				((Selector)_plotPointSizeSelector).SelectedIndex = 2;
			}
			else
			{
				((Selector)_plotPointSizeSelector).SelectedIndex = 3;
			}
		}
	}

	private void InitializePointGeometrySelector()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel { PointGeometry: var pointGeometry })
		{
			if (pointGeometry is EllipseGeometry)
			{
				((Selector)_plotPointStyleSelector).SelectedIndex = 0;
			}
			else if (pointGeometry is RectangleGeometry && ((RectangleGeometry)pointGeometry).RadiusX == 0.0)
			{
				((Selector)_plotPointStyleSelector).SelectedIndex = 1;
			}
			else if (pointGeometry is RectangleGeometry)
			{
				((Selector)_plotPointStyleSelector).SelectedIndex = 2;
			}
			else
			{
				((Selector)_plotPointStyleSelector).SelectedIndex = 3;
			}
		}
	}

	private void InitializeLineWidthSelector()
	{
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel { LineWidth: var lineWidth })
		{
			if (lineWidth == 1.0)
			{
				((Selector)_plotLineWidthSelector).SelectedIndex = 0;
			}
			else if (lineWidth == 2.0)
			{
				((Selector)_plotLineWidthSelector).SelectedIndex = 1;
			}
			else if (lineWidth == 4.0)
			{
				((Selector)_plotLineWidthSelector).SelectedIndex = 2;
			}
			else if (lineWidth == 6.0)
			{
				((Selector)_plotLineWidthSelector).SelectedIndex = 3;
			}
		}
	}

	private void PointStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		PlotViewModel plotViewModel = GraphPlotsViewModel.SelectedItem as PlotViewModel;
		object? obj = e.AddedItems[0];
		Path val = (Path)((obj is Path) ? obj : null);
		if (!_initializing)
		{
			plotViewModel.PointGeometry = val.Data;
		}
	}

	private void PointSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PlotViewModel plotViewModel = GraphPlotsViewModel.SelectedItem as PlotViewModel;
		if (!_initializing)
		{
			plotViewModel.PointSize = (Size)((Selector)_plotPointSizeSelector).SelectedItem;
		}
	}

	private void LineWidth_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		PlotViewModel plotViewModel = GraphPlotsViewModel.SelectedItem as PlotViewModel;
		if (!_initializing)
		{
			plotViewModel.LineWidth = (double)((Selector)_plotLineWidthSelector).SelectedItem;
		}
	}

	private void InitiazlizeLineStyleSelector()
	{
		if (!(GraphPlotsViewModel.SelectedItem is PlotViewModel { Renderer: PlotRendererGroup renderer }))
		{
			return;
		}
		LinePlotRenderer linePlotRenderer = renderer.PlotRenderers.OfType<LinePlotRenderer>().FirstOrDefault();
		DoubleCollection rendererDashes = linePlotRenderer.StrokeDashArray;
		if (object.ReferenceEquals(rendererDashes, null))
		{
			((Selector)_plotLineStyleSelector).SelectedItem = ((IEnumerable)((ItemsControl)_plotLineStyleSelector).Items).Cast<Line>().FirstOrDefault((Line l) => object.ReferenceEquals(((Shape)l).StrokeDashArray, null) || ((PresentationFrameworkCollection<double>)(object)((Shape)l).StrokeDashArray).Count == 0);
			return;
		}
		Line val = (from Line l in (IEnumerable)((ItemsControl)_plotLineStyleSelector).Items
			where !object.ReferenceEquals(((Shape)l).StrokeDashArray, null)
			select l).FirstOrDefault((Line l) => ((IEnumerable<double>)((Shape)l).StrokeDashArray).SequenceEqual((IEnumerable<double>)rendererDashes));
		if (!object.ReferenceEquals(val, null))
		{
			((Selector)_plotLineStyleSelector).SelectedItem = val;
		}
	}

	private void LineStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		PlotViewModel plotViewModel = GraphPlotsViewModel.SelectedItem as PlotViewModel;
		object? obj = e.AddedItems[0];
		Line val = (Line)((obj is Line) ? obj : null);
		if (!_initializing)
		{
			plotViewModel.LineStrokeDashArray = ((Shape)val).StrokeDashArray;
		}
	}

	private void RibbonGroupLaunchDialog(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (FrameworkElement)sender;
		if (GraphModel != null)
		{
			GraphModel.TransactionManager.BeginAsyncTransaction("Configuring axis options through ribbon", this);
			_dlg = new EditPlotDialog(GraphModel.SelectedPlot);
			_dlg.ShowModal((DependencyObject)(object)this, PlotDialogCloseHandler, GraphModel.SelectedPlot);
		}
	}

	private void PlotDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dlg.DialogOK)
		{
			CompleteTransaction(cancel: true);
		}
		else
		{
			CompleteTransaction(cancel: false);
		}
	}

	private static void OnGraphPlotsViewModelChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		GraphPlotsStyleRibbonGroup graphPlotsStyleRibbonGroup = sender as GraphPlotsStyleRibbonGroup;
		graphPlotsStyleRibbonGroup._initializing = true;
		((FrameworkElement)graphPlotsStyleRibbonGroup).DataContext = graphPlotsStyleRibbonGroup.GraphPlotsViewModel;
		GraphPlotsViewModel graphPlotsViewModel = graphPlotsStyleRibbonGroup.GraphPlotsViewModel;
		if (args.OldValue is GraphPlotsViewModel graphPlotsViewModel2)
		{
			foreach (PlotViewModel item in graphPlotsViewModel2.Collection)
			{
				PropertyChangedEventManager.RemoveListener(item, graphPlotsStyleRibbonGroup, string.Empty);
			}
		}
		foreach (PlotViewModel item2 in graphPlotsViewModel.Collection)
		{
			PropertyChangedEventManager.AddListener(item2, graphPlotsStyleRibbonGroup, string.Empty);
		}
		graphPlotsStyleRibbonGroup.InitializePointGeometrySelector();
		graphPlotsStyleRibbonGroup.InitiazlizeLineStyleSelector();
		graphPlotsStyleRibbonGroup.InitializePointSizeSelector();
		graphPlotsStyleRibbonGroup.InitializeLineWidthSelector();
		graphPlotsStyleRibbonGroup._initializing = false;
	}

	private void GraphModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "SelectedPlot"))
		{
			return;
		}
		if (GraphModel != null && GraphModel.SelectedPlot != null)
		{
			ShowDialogLauncher = true;
			if (GraphPlotsViewModel.SelectedItem is PlotViewModel sender2)
			{
				PropertyChangedEventManager.RemoveListener(sender2, this, string.Empty);
				PropertyChangedEventManager.AddListener(sender2, this, string.Empty);
			}
			_initializing = true;
			InitiazlizeLineStyleSelector();
			InitializePointSizeSelector();
			InitializeLineWidthSelector();
			InitializePointGeometrySelector();
			_initializing = false;
		}
		else
		{
			ShowDialogLauncher = false;
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			_initializing = true;
			switch (e2.PropertyName)
			{
			case "PointSize":
				InitializePointSizeSelector();
				break;
			case "LineStrokeDashArray":
				InitiazlizeLineStyleSelector();
				break;
			case "PointGeometry":
				InitializePointGeometrySelector();
				break;
			case "LineWidth":
				InitializeLineWidthSelector();
				break;
			}
			_initializing = false;
		}
		return result;
	}

	private void RecentBarFill_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel plotViewModel)
		{
			plotViewModel.BarFill = _recentBarFillBrush;
		}
	}

	private void RecentAreaFill_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel plotViewModel)
		{
			plotViewModel.AreaFill = _recentAreaFillBrush;
		}
	}

	private void RecentLineColor_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel plotViewModel)
		{
			plotViewModel.LineStroke = _recentLineColorBrush;
		}
	}

	private void RecentPointFill_Activate(object sender, ActivateEventArgs e)
	{
		if (GraphPlotsViewModel.SelectedItem is PlotViewModel plotViewModel)
		{
			plotViewModel.PointFill = _recentPointFillBrush;
		}
	}

	[DebuggerNonUserCode]
	static GraphPlotsStyleRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
