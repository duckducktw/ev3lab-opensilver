using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class GraphPlotsViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private GraphModelElement _graphModel;

	private ListModelElement _plotsModel;

	private PlotViewModelCollection _plotsVM;

	private GraphAxesViewModel _axesVM;

	private readonly CollectionViewSource _xAxesCvs = new CollectionViewSource();

	private readonly CollectionViewSource _yAxesCvs = new CollectionViewSource();

	private readonly HashSet<string> _usedNamesHack = new HashSet<string>();

	private static readonly PropertyIdentifier _plotsPropertyIdentifier = new PropertyIdentifier("Plots");

	private static readonly PropertyIdentifier _rendererPropIdentifier = new PropertyIdentifier("Renderer");

	private static readonly PropertyIdentifier _plotRenderersPropIdentifier = new PropertyIdentifier("PlotRenderers");

	private static readonly PropertyIdentifier _strokePropIdentifier = new PropertyIdentifier("Stroke");

	private static readonly PropertyIdentifier _fillPropIdentifier = new PropertyIdentifier("Fill");

	private static readonly PropertyIdentifier _namePropIdentifier = new PropertyIdentifier("Label");

	private SimpleCommand _addPlotCommand;

	private SimpleCommand _deleteCommand;

	public System.ComponentModel.ICollectionView XAxes => _xAxesCvs.View;

	public System.ComponentModel.ICollectionView YAxes => _yAxesCvs.View;

	public GraphModelElement GraphModel => _graphModel;

	public ICommand AddPlotCommand
	{
		get
		{
			if (_addPlotCommand == null)
			{
				_addPlotCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					AddNewPlot();
				});
			}
			return _addPlotCommand;
		}
	}

	public new ICommand DeleteCommand
	{
		get
		{
			if (_deleteCommand == null)
			{
				_deleteCommand = new SimpleCommand((object c) => Collection.Count > 1, (object c) =>
				{
					RemovePlot();
				});
			}
			return _deleteCommand;
		}
	}

	public GraphPlotsViewModel(GraphModelElement element, GraphAxesViewModel axesVM)
		: base(element, _plotsPropertyIdentifier)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		_graphModel = element;
		_plotsModel = _graphModel.GetReferenceProperty(_plotsPropertyIdentifier, createIfNotExists: true) as ListModelElement;
		_axesVM = axesVM;
		_xAxesCvs.Source = _axesVM.Collection;
		_yAxesCvs.Source = _axesVM.Collection;
		_xAxesCvs.Filter += AxesCVS_Filter;
		_yAxesCvs.Filter += AxesCVS_Filter;
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(_plotsModel, this);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_plotsModel, this);
		PropertyChangedEventManager.AddListener(_graphModel, this, "SelectedPlot");
		InitializeUsedNames();
	}

	private void InitializeUsedNames()
	{
		foreach (XamlElement item2 in _plotsModel)
		{
			if (item2.GetValueProperty(_namePropIdentifier) is string item)
			{
				_usedNamesHack.Add(item);
			}
		}
	}

	private void AxesCVS_Filter(object sender, FilterEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Orientation val = (Orientation)(object.ReferenceEquals(sender, _xAxesCvs) ? 1 : 0);
		AxisViewModel axisViewModel = e.Item as AxisViewModel;
		XamlElement model = axisViewModel.Model;
		DoubleAxis doubleAxis = model.ProxiedObject as DoubleAxis;
		e.Accepted = doubleAxis.Orientation == val;
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		_plotsVM = new PlotViewModelCollection(this, source, _axesVM);
		return _plotsVM;
	}

	protected override void OnCollectionItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionItemsChanged(sender, e);
		_deleteCommand.InvalidateCanExecute();
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_graphModel.SelectedPlot == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _graphModel.SelectedPlot));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem != null)
		{
			_graphModel.SelectedPlot = selectedItem.Model;
		}
		_deleteCommand.InvalidateCanExecute();
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedPlot")
			{
				OnSelectedItemChanged();
			}
			result = true;
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			NotifyCollectionChangedEventArgs e3 = (NotifyCollectionChangedEventArgs)e;
			if (e3.Action == NotifyCollectionChangedAction.Remove)
			{
				_graphModel.SelectedPlot = ((_plotsModel.Count > 0) ? _plotsModel[0] : null);
			}
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_graphModel.GetReferenceProperty(_plotsPropertyIdentifier, createIfNotExists: true);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_graphModel.SelectedPlot = listModelElement[selectedIndex];
		}
	}

	public void AssignUniqueName(PlotViewModel plotModel)
	{
		string prefix = "Plot";
		Graph graph = _graphModel.ProxiedObject as Graph;
		Plot item = plotModel.Model.ProxiedObject as Plot;
		IEnumerable<Plot> ignore = item.MakeEnumerable();
		plotModel.Model.SetValueProperty(_namePropIdentifier, (from i in Enumerable.Range(1, int.MaxValue)
			select prefix + i.ToString(CultureInfo.InvariantCulture) into name
			where !_usedNamesHack.Contains(name) && ((FrameworkElement)graph).FindName(name) == null && !graph.Plots.Except(ignore).Any((Plot a) => name.Equals(a.Label))
			select name).First());
		_usedNamesHack.Add(plotModel.Label);
	}

	private void AddNewPlot()
	{
		Plot item = InitializeNewPlot();
		using IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for associating scale with plot", TransactionPurpose.User);
		using (IActiveTransaction activeTransaction2 = _graphModel.TransactionManager.BeginTransaction("Changing color scale properties", TransactionPurpose.User))
		{
			Collection.Add(item);
			activeTransaction2.Commit();
		}
		int index = Collection.Count - 1;
		using (IActiveTransaction activeTransaction3 = _graphModel.TransactionManager.BeginTransaction("Changing color scale properties", TransactionPurpose.User))
		{
			AssignUniqueName(Collection[index] as PlotViewModel);
			activeTransaction3.Commit();
		}
		_graphModel.SelectedPlot = _plotsModel[Collection.Count - 1];
		Graph graph = _graphModel.ProxiedObject as Graph;
		DoubleAxis objB = graph.Axes.FirstOrDefault((ICartesianAxis p) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)p.Orientation == 1;
		}) as DoubleAxis;
		DoubleAxis objB2 = graph.Axes.FirstOrDefault((ICartesianAxis p) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)p.Orientation == 0;
		}) as DoubleAxis;
		XamlElement selectedPlot = _graphModel.SelectedPlot;
		using (IActiveTransaction activeTransaction4 = _graphModel.TransactionManager.BeginTransaction("Changing color scale properties", TransactionPurpose.User))
		{
			foreach (string key in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key], objB))
				{
					selectedPlot.SetPropertyAsStaticResource(new PropertyIdentifier("HorizontalScale"), key, useTransactions: true);
					break;
				}
			}
			foreach (string key2 in ((FrameworkElement)graph).Resources.Keys)
			{
				if (object.ReferenceEquals(((FrameworkElement)graph).Resources[(object)key2], objB2))
				{
					selectedPlot.SetPropertyAsStaticResource(new PropertyIdentifier("VerticalScale"), key2, useTransactions: true);
					break;
				}
			}
			activeTransaction4.Commit();
		}
		activeTransaction.Commit();
	}

	private void RemovePlot()
	{
		int selectedIndex = SelectedIndex;
		XamlElement model = SelectedItem.Model;
		Collection.Remove(SelectedItem);
		SelectedIndex = selectedIndex - 1;
		Plot plot = model.ProxiedObject as Plot;
		_usedNamesHack.Remove(plot.Label as string);
	}

	private Plot InitializeNewPlot()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		Plot plot = new Plot();
		DoubleAxis horizontalScale = _axesVM.Collection.First((XamlElementViewModel vm) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			return (int)((DoubleAxis)vm.Model.ProxiedObject).Orientation == 1;
		}).Model.ProxiedObject as DoubleAxis;
		DoubleAxis verticalScale = _axesVM.Collection.First((XamlElementViewModel vm) =>
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			return (int)((DoubleAxis)vm.Model.ProxiedObject).Orientation == 0;
		}).Model.ProxiedObject as DoubleAxis;
		plot.HorizontalScale = horizontalScale;
		plot.VerticalScale = verticalScale;
		Color red = Colors.Red;
		PlotRendererGroup plotRendererGroup = new PlotRendererGroup();
		LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
		PointPlotRenderer pointPlotRenderer = new PointPlotRenderer();
		AreaPlotRenderer areaPlotRenderer = new AreaPlotRenderer();
		BarPlotRenderer barPlotRenderer = new BarPlotRenderer();
		barPlotRenderer.Stroke = null;
		barPlotRenderer.Fill = null;
		int count = _plotsModel.Count;
		PlotRendererGroup plotRendererGroup2 = ((Plot)_plotsModel[count - 1].ProxiedObject).Renderer as PlotRendererGroup;
		LinePlotRenderer linePlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<LinePlotRenderer>().FirstOrDefault();
		PointPlotRenderer pointPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<PointPlotRenderer>().FirstOrDefault();
		AreaPlotRenderer areaPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<AreaPlotRenderer>().FirstOrDefault();
		BarPlotRenderer barPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<BarPlotRenderer>().FirstOrDefault();
		if (linePlotRenderer2 != null)
		{
			if (linePlotRenderer2.Stroke != null)
			{
				linePlotRenderer.Stroke = (Brush)new SolidColorBrush(red);
			}
			linePlotRenderer.StrokeDashArray = linePlotRenderer2.StrokeDashArray;
		}
		if (pointPlotRenderer2 != null)
		{
			if (pointPlotRenderer2.Fill != null)
			{
				pointPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
			}
			if (pointPlotRenderer2.Stroke != null)
			{
				pointPlotRenderer.Stroke = pointPlotRenderer2.Stroke;
			}
			pointPlotRenderer.Size = pointPlotRenderer2.Size;
			pointPlotRenderer.Shape = pointPlotRenderer2.Shape;
		}
		if (areaPlotRenderer2 != null)
		{
			if (areaPlotRenderer2.Fill != null)
			{
				areaPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
			}
			areaPlotRenderer.FillBaseline = areaPlotRenderer2.FillBaseline;
		}
		if (barPlotRenderer2 != null)
		{
			if (barPlotRenderer2.Fill != null)
			{
				barPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
			}
			if (barPlotRenderer2.Stroke != null)
			{
				barPlotRenderer.Stroke = barPlotRenderer2.Stroke;
			}
			barPlotRenderer.BarWidth = barPlotRenderer2.BarWidth;
			barPlotRenderer.FillBaseline = barPlotRenderer2.FillBaseline;
		}
		plotRendererGroup.PlotRenderers.Add(areaPlotRenderer);
		plotRendererGroup.PlotRenderers.Add(barPlotRenderer);
		plotRendererGroup.PlotRenderers.Add(linePlotRenderer);
		plotRendererGroup.PlotRenderers.Add(pointPlotRenderer);
		plot.Renderer = plotRendererGroup;
		return plot;
	}
}
