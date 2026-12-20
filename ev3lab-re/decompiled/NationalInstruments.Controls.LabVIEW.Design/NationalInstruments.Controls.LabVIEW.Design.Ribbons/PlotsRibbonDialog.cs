using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class PlotsRibbonDialog : BaseWindow
{
	private Graph _graph;

	private GraphModelElement _graphProxy;

	private ListModelElement _plotsProxy;

	private PlotCollection _plots;

	private int _selectedPlotIndex;







	public bool DialogOK { get; set; }

	public PlotsRibbonDialog(Graph graph)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		InitializeComponent();
		DialogOK = false;
		_graph = graph;
		_graphProxy = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_graph) as GraphModelElement;
		_plotsProxy = _graphProxy.GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
		_plots = _graph.Plots;
		Binding val = new Binding();
		val.Source = _graph;
		val.Path = new PropertyPath("Plots", new object[0]);
		((FrameworkElement)_plotList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		((Selector)_plotList).SelectedItem = _graph.Plots[0];
		_plotOptions.SetPlot(_plotsProxy[0]);
		if (_graph.Plots.Count == 1)
		{
			((Control)_RemoveButton).IsEnabled = false;
		}
		((Selector)_plotList).SelectionChanged += PlotsSelectionChanged;
	}

	private void PlotsSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)_plotList).SelectedItem is Plot item && _plotsProxy.ContainsObject(item))
		{
			int index = (_selectedPlotIndex = _plotsProxy.IndexOfObject(item));
			_plotOptions.SetPlot(_plotsProxy[index]);
		}
	}

	private static string GetUniqueName(IEnumerable<Plot> plots)
	{
		HashSet<string> hashSet = new HashSet<string>(plots.Select((Plot c) => (string)c.Label));
		string text = "Plot";
		int num = 1;
		string text2;
		while (true)
		{
			text2 = text + num;
			if (!hashSet.Contains(text2))
			{
				break;
			}
			num++;
		}
		return text2;
	}

	private void AddButton_Click(object sender, RoutedEventArgs e)
	{
		Plot plot = new Plot();
		plot.Label = GetUniqueName(_plots.AsEnumerable());
		Plot plot2 = plot;
		PlotRenderer renderer = plot2.Renderer;
		_plotsProxy.AddObject(plot2);
		int num = _plotsProxy.IndexOfObject(plot2);
		XamlElement xamlElement = _plotsProxy[num];
		xamlElement.SetValueProperty(new PropertyIdentifier("Renderer"), renderer);
		_selectedPlotIndex = num;
		((Control)_RemoveButton).IsEnabled = true;
		_plotOptions.SetPlot(_plotsProxy[num]);
		((Selector)_plotList).SelectedIndex = _selectedPlotIndex;
	}

	private void MinusButton_Click(object sender, RoutedEventArgs e)
	{
		if (((Selector)_plotList).SelectedItem is Plot item)
		{
			_selectedPlotIndex = _plotsProxy.IndexOfObject(item) - 1;
			_plotsProxy.RemoveObject(item);
			((Selector)_plotList).SelectedIndex = _selectedPlotIndex;
			if (_plots.Count == 1)
			{
				((Control)_RemoveButton).IsEnabled = false;
			}
		}
	}

	private void OKButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	private void CancelButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		Close();
	}

}
