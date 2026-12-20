using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphPlotsPreviewRibbonGroup : RibbonGroup
{
	private Plot _currentPlot;

	private DoubleAxis _xAxis;

	private DoubleAxis _yAxis;

	public static readonly DependencyProperty PlotProperty = DependencyProperty.Register("Plot", typeof(PlotViewModel), typeof(GraphPlotsPreviewRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnPlotChanged));

	public static readonly DependencyProperty GraphPlotsViewModelProperty = DependencyProperty.Register("GraphPlotsViewModel", typeof(GraphPlotsViewModel), typeof(GraphPlotsPreviewRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphPlotsViewModelChanged));




	public PlotViewModel Plot
	{
		get
		{
			return (PlotViewModel)((DependencyObject)this).GetValue(PlotProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotProperty, (object)value);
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

	public GraphPlotsPreviewRibbonGroup(GraphPlotsViewModel graphPlotsVM)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += GraphPlotsPreviewRibbonGroup_Loaded;
		GraphPlotsViewModel = graphPlotsVM;
	}

	private void GraphPlotsPreviewRibbonGroup_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		int num = 20;
		Random random = new Random();
		Point[] array = new Point[num];
		_xAxis = _graph.Axes.First((ICartesianAxis axis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)axis.Orientation == 1;
		}) as DoubleAxis;
		_yAxis = _graph.Axes.First((ICartesianAxis axis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)axis.Orientation == 0;
		}) as DoubleAxis;
		double minimum = _xAxis.Range.Minimum;
		double maximum = _xAxis.Range.Maximum;
		double minimum2 = _yAxis.Range.Minimum;
		double maximum2 = _yAxis.Range.Maximum;
		for (int num2 = 0; num2 < num; num2++)
		{
			Point val = new Point((maximum - minimum) * ((double)num2 / (double)(num - 1)) + minimum, (maximum2 - minimum2) * random.NextDouble() + minimum2);
			array[num2] = val;
		}
		_graph.DataSource = array;
	}

	private static void OnPlotChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		GraphPlotsPreviewRibbonGroup graphPlotsPreviewRibbonGroup = sender as GraphPlotsPreviewRibbonGroup;
		graphPlotsPreviewRibbonGroup._graph.Plots.Clear();
		if (args.OldValue != null)
		{
			PlotViewModel plotViewModel = args.OldValue as PlotViewModel;
			plotViewModel.PropertyChanged -= graphPlotsPreviewRibbonGroup.Plot_PropertyChanged;
		}
		if (args.NewValue != null)
		{
			graphPlotsPreviewRibbonGroup.Plot.PropertyChanged += graphPlotsPreviewRibbonGroup.Plot_PropertyChanged;
			graphPlotsPreviewRibbonGroup._currentPlot = new Plot();
			graphPlotsPreviewRibbonGroup._currentPlot.Renderer = ((Plot)graphPlotsPreviewRibbonGroup.Plot.Model.ProxiedObject).Renderer;
			graphPlotsPreviewRibbonGroup._currentPlot.HorizontalScale = graphPlotsPreviewRibbonGroup._xAxis;
			graphPlotsPreviewRibbonGroup._currentPlot.VerticalScale = graphPlotsPreviewRibbonGroup._yAxis;
			graphPlotsPreviewRibbonGroup._graph.Plots.Add(graphPlotsPreviewRibbonGroup._currentPlot);
		}
	}

	private static void OnGraphPlotsViewModelChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		GraphPlotsPreviewRibbonGroup graphPlotsPreviewRibbonGroup = sender as GraphPlotsPreviewRibbonGroup;
		((FrameworkElement)graphPlotsPreviewRibbonGroup).DataContext = graphPlotsPreviewRibbonGroup.GraphPlotsViewModel;
		Binding val = new Binding();
		val.Source = graphPlotsPreviewRibbonGroup.GraphPlotsViewModel;
		val.Path = new PropertyPath("SelectedItem", new object[0]);
		((FrameworkElement)graphPlotsPreviewRibbonGroup).SetBinding(PlotProperty, val);
		if (graphPlotsPreviewRibbonGroup.GraphPlotsViewModel.GraphModel.ProxiedObject is Graph source)
		{
			Binding val2 = new Binding();
			val2.Source = source;
			val2.Path = new PropertyPath("PlotAreaBackground", new object[0]);
			((FrameworkElement)graphPlotsPreviewRibbonGroup._graph).SetBinding(LayeredGraph.PlotAreaBackgroundProperty, val2);
		}
	}

	private void Plot_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "Name")
		{
			_graph.Plots.Clear();
			_graph.Plots.Add(_currentPlot);
		}
	}

	[DebuggerNonUserCode]
	static GraphPlotsPreviewRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
