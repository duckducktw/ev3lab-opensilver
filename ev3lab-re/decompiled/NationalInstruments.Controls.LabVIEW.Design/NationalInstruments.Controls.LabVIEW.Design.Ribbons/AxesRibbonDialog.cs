using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Core.Platform;
using NationalInstruments.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class AxesRibbonDialog : BaseWindow
{
	private Graph _graph;

	private GraphModelElement _graphProxy;

	private ListModelElement _axesProxy;

	private XamlElement _currentAxisModel;

	private int _selectedXAxisIndex;

	private int _selectedYAxisIndex;

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	public static readonly DependencyProperty AxesProperty = DependencyProperty.Register("Axes", typeof(AxisCollection), typeof(AxesRibbonDialog), (PropertyMetadata)null);










	public bool DialogOK { get; set; }

	public AxisCollection Axes
	{
		get
		{
			return (AxisCollection)((DependencyObject)this).GetValue(AxesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxesProperty, (object)value);
		}
	}

	public AxesRibbonDialog(Graph graph)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		InitializeComponent();
		_graph = graph;
		DialogOK = false;
		_graphProxy = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_graph) as GraphModelElement;
		_axesProxy = _graphProxy.GetReferenceProperty(new PropertyIdentifier("Axes"), createIfNotExists: true) as ListModelElement;
		_currentAxisModel = _axesProxy[0];
		DoubleAxis doubleAxis = graph.Axes[0] as DoubleAxis;
		if ((int)doubleAxis.Orientation == 1)
		{
			((Selector)_xAxesList).SelectedItem = doubleAxis;
		}
		else
		{
			((Selector)_yAxesList).SelectedItem = doubleAxis;
		}
		Binding val = new Binding();
		val.Source = this;
		val.Path = new PropertyPath("Axes", new object[0]);
		((FrameworkElement)_xAxesList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Source = this;
		val2.Path = new PropertyPath("Axes", new object[0]);
		((FrameworkElement)_yAxesList).SetBinding(ItemsControl.ItemsSourceProperty, val2);
		if (_graph.Axes.Count > 0)
		{
			if ((int)doubleAxis.Orientation == 1)
			{
				((Selector)_xAxesList).SelectedIndex = 0;
			}
			else
			{
				((Selector)_yAxesList).SelectedIndex = 0;
			}
			_axisOptions.SetAxis(_currentAxisModel);
		}
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis xaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)xaxis.Orientation == 1;
		}) < 2)
		{
			((Control)_RemoveXAxisButton).IsEnabled = false;
		}
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis yaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)yaxis.Orientation == 0;
		}) < 2)
		{
			((Control)_RemoveYAxisButton).IsEnabled = false;
		}
		((Selector)_xAxesList).SelectionChanged += XAxesList_SelectionChanged;
		((Selector)_yAxesList).SelectionChanged += YAxesList_SelectionChanged;
	}

	private void XAxesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0)
		{
			DoubleAxis doubleAxis = e.AddedItems[0] as DoubleAxis;
			ListBox objA = (ListBox)((sender is ListBox) ? sender : null);
			if (doubleAxis != null && object.ReferenceEquals(objA, _xAxesList) && ((Selector)_xAxesList).SelectedIndex >= 0)
			{
				XamlElement axis = _axesProxy[_axesProxy.IndexOfObject(doubleAxis)];
				_axisOptions.SetAxis(axis);
				_selectedXAxisIndex = ((Selector)_xAxesList).SelectedIndex;
				((Selector)_yAxesList).SelectedIndex = -1;
			}
		}
	}

	private void YAxesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0)
		{
			DoubleAxis doubleAxis = e.AddedItems[0] as DoubleAxis;
			ListBox objA = (ListBox)((sender is ListBox) ? sender : null);
			if (doubleAxis != null && object.ReferenceEquals(objA, _yAxesList) && ((Selector)_yAxesList).SelectedIndex >= 0)
			{
				XamlElement axis = _axesProxy[_axesProxy.IndexOfObject(doubleAxis)];
				_axisOptions.SetAxis(axis);
				_selectedYAxisIndex = ((Selector)_yAxesList).SelectedIndex;
				((Selector)_xAxesList).SelectedIndex = -1;
			}
		}
	}

	private DoubleAxis InitializeNewAxis(Orientation orientation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Orientation = orientation;
		doubleAxis.MajorDivisions = new RangeLabeledDivisions();
		doubleAxis.MajorGridLines = new GridLines();
		using (IActiveTransaction activeTransaction = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
		{
			_axesProxy.AddObject(doubleAxis);
			activeTransaction.Commit();
		}
		AxisCollection axisCollection = new AxisCollection();
		axisCollection.AddRange(Axes);
		axisCollection.Add(doubleAxis);
		Axes = axisCollection;
		int index = _axesProxy.IndexOfObject(doubleAxis);
		XamlElement xamlElement = _axesProxy[index];
		using IActiveTransaction activeTransaction2 = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User);
		xamlElement.SetValueProperty(new PropertyIdentifier("MajorDivisions"), doubleAxis.MajorDivisions);
		xamlElement.SetValueProperty(new PropertyIdentifier("MinorDivisions"), doubleAxis.MinorDivisions);
		xamlElement.SetValueProperty(new PropertyIdentifier("MajorGridLines"), doubleAxis.MajorGridLines);
		xamlElement.SetValueProperty(new PropertyIdentifier("Orientation"), doubleAxis.Orientation);
		activeTransaction2.Commit();
		return doubleAxis;
	}

	private void AddXAxis_Click(object sender, RoutedEventArgs e)
	{
		DoubleAxis value = InitializeNewAxis((Orientation)1);
		if (Axes.Count == 1)
		{
			_selectedXAxisIndex = 0;
		}
		else
		{
			_selectedXAxisIndex = Axes.Where((ICartesianAxis axis) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)axis.Orientation == 1;
			}).IndexOf(value);
		}
		((Selector)_xAxesList).SelectedIndex = _selectedXAxisIndex;
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis xaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)xaxis.Orientation == 1;
		}) > 1)
		{
			((Control)_RemoveXAxisButton).IsEnabled = true;
		}
	}

	private void MinusXAxis_Click(object sender, RoutedEventArgs e)
	{
		DoubleAxis axis = ((Selector)_xAxesList).SelectedItem as DoubleAxis;
		if (axis != null)
		{
			using (IActiveTransaction activeTransaction = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
			{
				foreach (string key in ((FrameworkElement)_graph).Resources.Keys)
				{
					if (object.ReferenceEquals(((FrameworkElement)_graph).Resources[(object)key], axis))
					{
						_graphProxy.RemoveResource(key);
						break;
					}
				}
				activeTransaction.Commit();
			}
			using (IActiveTransaction activeTransaction2 = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
			{
				_axesProxy.RemoveObject(axis);
				activeTransaction2.Commit();
			}
			AxisCollection axisCollection = new AxisCollection();
			axisCollection.AddRange(Axes);
			axisCollection.Remove(axis);
			Axes = axisCollection;
			if (Axes.Count == 0)
			{
				_selectedXAxisIndex = -1;
				((Selector)_xAxesList).SelectedIndex = _selectedXAxisIndex;
			}
			using IActiveTransaction activeTransaction3 = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User);
			ListModelElement list = _graphProxy.GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
			XamlElement xamlElement = list.Find((XamlElement p) => object.ReferenceEquals(((Plot)p.ProxiedObject).HorizontalScale, axis));
			if (xamlElement != null)
			{
				if (Axes.FirstOrDefault((ICartesianAxis a) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Invalid comparison between Unknown and I4
					return (int)a.Orientation == 1;
				}) is DoubleAxis doubleAxis)
				{
					xamlElement.SetPropertyAsStaticResource(new PropertyIdentifier("HorizontalScale"), string.Concat(doubleAxis.Label, "Scale"), useTransactions: true);
				}
				else
				{
					xamlElement.ClearValueProperty(new PropertyIdentifier("HorizontalScale"));
				}
			}
			activeTransaction3.Commit();
		}
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis xaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)xaxis.Orientation == 1;
		}) < 2)
		{
			((Control)_RemoveXAxisButton).IsEnabled = false;
		}
	}

	private void AddYAxis_Click(object sender, RoutedEventArgs e)
	{
		DoubleAxis value = InitializeNewAxis((Orientation)0);
		if (Axes.Count == 1)
		{
			_selectedYAxisIndex = 0;
		}
		else
		{
			_selectedYAxisIndex = Axes.Where((ICartesianAxis axis) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Invalid comparison between Unknown and I4
				return (int)axis.Orientation == 0;
			}).IndexOf(value);
		}
		((Selector)_yAxesList).SelectedIndex = _selectedYAxisIndex;
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis yaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)yaxis.Orientation == 0;
		}) > 1)
		{
			((Control)_RemoveYAxisButton).IsEnabled = true;
		}
	}

	private void MinusYAxis_Click(object sender, RoutedEventArgs e)
	{
		DoubleAxis axis = ((Selector)_yAxesList).SelectedItem as DoubleAxis;
		if (axis != null)
		{
			using (IActiveTransaction activeTransaction = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
			{
				foreach (string key2 in ((FrameworkElement)_graph).Resources.Keys)
				{
					if (object.ReferenceEquals(((FrameworkElement)_graph).Resources[(object)key2], axis))
					{
						_graphProxy.RemoveResource(key2);
						break;
					}
				}
				activeTransaction.Commit();
			}
			using (IActiveTransaction activeTransaction2 = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
			{
				_axesProxy.RemoveObject(axis);
				activeTransaction2.Commit();
			}
			AxisCollection axisCollection = new AxisCollection();
			axisCollection.AddRange(Axes);
			axisCollection.Remove(axis);
			Axes = axisCollection;
			if (Axes.Count == 0)
			{
				_selectedXAxisIndex = -1;
				((Selector)_xAxesList).SelectedIndex = _selectedXAxisIndex;
			}
			using IActiveTransaction activeTransaction3 = _graphProxy.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User);
			ListModelElement list = _graphProxy.GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
			XamlElement xamlElement = list.Find((XamlElement p) => object.ReferenceEquals(((Plot)p.ProxiedObject).VerticalScale, axis));
			if (xamlElement != null)
			{
				if (Axes.FirstOrDefault((ICartesianAxis a) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Invalid comparison between Unknown and I4
					return (int)a.Orientation == 0;
				}) is DoubleAxis objB)
				{
					string key = string.Empty;
					foreach (string key3 in ((FrameworkElement)_graph).Resources.Keys)
					{
						if (object.ReferenceEquals(((FrameworkElement)_graph).Resources[(object)key3], objB))
						{
							key = key3;
							break;
						}
					}
					xamlElement.SetPropertyAsStaticResource(new PropertyIdentifier("VerticalScale"), key, useTransactions: true);
				}
				else
				{
					xamlElement.ClearValueProperty(new PropertyIdentifier("VerticalScale"));
				}
			}
			activeTransaction3.Commit();
		}
		if (Enumerable.Count(_graph.Axes, (ICartesianAxis yaxis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)yaxis.Orientation == 0;
		}) < 2)
		{
			((Control)_RemoveYAxisButton).IsEnabled = false;
		}
	}

	private void UpdateGraphResources()
	{
		DoubleAxis axis = _currentAxisModel.ProxiedObject as DoubleAxis;
		using IActiveTransaction activeTransaction = _currentAxisModel.TransactionManager.BeginTransaction("Begin transaction for changing axis properties", TransactionPurpose.User);
		_ = _graph.Plots;
		foreach (string key in ((FrameworkElement)_graph).Resources.Keys)
		{
			if (!object.ReferenceEquals(((FrameworkElement)_graph).Resources[(object)key], axis))
			{
				continue;
			}
			ListModelElement source = _graphProxy.GetReferenceProperty(_plotsPropIdentifier, createIfNotExists: true) as ListModelElement;
			_graphProxy.RemoveResource(key);
			_graphProxy.AddResource((string)axis.Label + "Scale", _currentAxisModel);
			foreach (XamlElement item in source.Where((XamlElement p) => object.ReferenceEquals(((Plot)p.ProxiedObject).HorizontalScale, axis)))
			{
				item.SetPropertyAsStaticResource(_hScalePropIdentifier, (string)axis.Label + "Scale", useTransactions: true);
			}
			foreach (XamlElement item2 in source.Where((XamlElement p) => object.ReferenceEquals(((Plot)p.ProxiedObject).VerticalScale, axis)))
			{
				item2.SetPropertyAsStaticResource(_vScalePropIdentifier, (string)axis.Label + "Scale", useTransactions: true);
			}
			break;
		}
		activeTransaction.Commit();
	}

	private void OKButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		_axisOptions.UnregisterEventHandlers();
		Close();
	}

	private void CancelButtonClick(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		_axisOptions.UnregisterEventHandlers();
		Close();
	}

}
