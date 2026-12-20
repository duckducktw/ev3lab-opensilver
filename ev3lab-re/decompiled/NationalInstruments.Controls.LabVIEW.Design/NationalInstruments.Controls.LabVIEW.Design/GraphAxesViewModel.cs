using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class GraphAxesViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private GraphModelElement _graphModel;

	private ListModelElement _axesModel;

	private AxisViewModelCollection _axesVM;

	private readonly Dictionary<string, bool> _usedNamesHack = new Dictionary<string, bool>();

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _orientationPropIdentifier = new PropertyIdentifier("Orientation");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _strokePropertyIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	private static readonly PropertyIdentifier _axesPropertyIdentifier = new PropertyIdentifier("Axes");

	private SimpleCommand _addXAxisCommand;

	private SimpleCommand _addYAxisCommand;

	private SimpleCommand _swapCommand;

	private SimpleCommand _deleteCommand;

	public ICommand AddXAxisCommand
	{
		get
		{
			if (_addXAxisCommand == null)
			{
				_addXAxisCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					AddNewAxisAndUpdateSelectedAxis((Orientation)1);
				});
			}
			return _addXAxisCommand;
		}
	}

	public ICommand AddYAxisCommand
	{
		get
		{
			if (_addYAxisCommand == null)
			{
				_addYAxisCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					AddNewAxisAndUpdateSelectedAxis((Orientation)0);
				});
			}
			return _addYAxisCommand;
		}
	}

	public ICommand SwapCommand
	{
		get
		{
			if (_swapCommand == null)
			{
				_swapCommand = new SimpleCommand((object c) => true, (object c) =>
				{
					SwapAxisLocation();
				});
			}
			return _swapCommand;
		}
	}

	public new ICommand DeleteCommand
	{
		get
		{
			if (_deleteCommand == null)
			{
				_deleteCommand = new SimpleCommand((object c) => CheckForDelete(), (object c) =>
				{
					RemoveAxis();
				});
			}
			return _deleteCommand;
		}
	}

	public GraphAxesViewModel(GraphModelElement element)
		: base(element, _axesPropertyIdentifier)
	{
		_graphModel = element;
		_axesModel = _graphModel.GetReferenceProperty(_axesPropertyIdentifier, createIfNotExists: true) as ListModelElement;
		foreach (AxisViewModel item in Collection)
		{
			_usedNamesHack[item.Label] = true;
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(_axesModel, this);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_axesModel, this);
		PropertyChangedEventManager.AddListener(_graphModel, this, "SelectedAxis");
		InitializeUsedNames();
	}

	private void InitializeUsedNames()
	{
		foreach (XamlElement item in _axesModel)
		{
			string key = (string)item.GetValueProperty(_labelPropIdentifier);
			_usedNamesHack[key] = true;
		}
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		_axesVM = new AxisViewModelCollection(this, source);
		return _axesVM;
	}

	protected override void OnCollectionItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionItemsChanged(sender, e);
		_deleteCommand.InvalidateCanExecute();
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_graphModel.SelectedAxis == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _graphModel.SelectedAxis));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem != null)
		{
			_graphModel.SelectedAxis = selectedItem.Model;
		}
		_deleteCommand.InvalidateCanExecute();
	}

	public AxisViewModel GetAxisViewModel(ICartesianAxis scale)
	{
		foreach (AxisViewModel item in Collection)
		{
			XamlElement model = item.Model;
			DoubleAxis objA = model.ProxiedObject as DoubleAxis;
			if (object.ReferenceEquals(objA, scale))
			{
				return item;
			}
		}
		return null;
	}

	public void AssignUniqueName(AxisViewModel newAxis)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		string prefix = (((int)newAxis.Orientation == 1) ? "X" : "Y");
		DoubleAxis item = newAxis.Model.ProxiedObject as DoubleAxis;
		Graph graph = _graphModel.ProxiedObject as Graph;
		IEnumerable<ICartesianAxis> ignore = ((ICartesianAxis)item).MakeEnumerable();
		newAxis.Model.SetValueProperty(_labelPropIdentifier, (from i in Enumerable.Range(1, int.MaxValue)
			select prefix + i.ToString(CultureInfo.InvariantCulture) into name
			where !_usedNamesHack.ContainsKey(name) && ((FrameworkElement)graph).FindName(name) == null && !graph.Axes.Except(ignore).Any((ICartesianAxis a) => name.OrdinalEqual(((DoubleAxis)a).Label as string))
			select name).First());
		_usedNamesHack[newAxis.Label] = true;
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedAxis")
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
				_graphModel.SelectedAxis = ((_axesModel.Count > 0) ? _axesModel[0] : null);
			}
			else if (e3.Action == NotifyCollectionChangedAction.Add)
			{
				_graphModel.SelectedAxis = (XamlElement)e3.NewItems[0];
			}
			_deleteCommand.InvalidateCanExecute();
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_graphModel.GetReferenceProperty(_axesPropertyIdentifier, createIfNotExists: true);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_graphModel.SelectedAxis = listModelElement[selectedIndex];
		}
	}

	public void ModifySelectedAxisRange(Range<double> newRange)
	{
		using IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for changing axis properties", TransactionPurpose.User);
		XamlElement selectedAxis = _graphModel.SelectedAxis;
		selectedAxis.SetValueProperty(_rangePropIdentifier, newRange);
		activeTransaction.Commit();
	}

	private DoubleAxis InitializeNewAxis(Orientation orientation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Orientation = orientation;
		doubleAxis.MajorDivisions = new RangeLabeledDivisions();
		doubleAxis.MajorGridLines = new GridLines();
		return doubleAxis;
	}

	private void RemoveAxis()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		DoubleAxis axisToRemove = SelectedItem.Model.ProxiedObject as DoubleAxis;
		_usedNamesHack.Remove(axisToRemove.Label as string);
		Orientation orientation = axisToRemove.Orientation;
		DoubleAxis axisForReplace = _axesModel.Select((XamlElement model) => (DoubleAxis)model.ProxiedObject).First((DoubleAxis axis) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return axis.Orientation == orientation && !object.ReferenceEquals(axis, axisToRemove);
		});
		ListModelElement listModelElement = _graphModel.GetReferenceProperty(_plotsPropIdentifier, createIfNotExists: true) as ListModelElement;
		using (IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for changing plot axis associations", TransactionPurpose.User))
		{
			Graph graph = _graphModel.ProxiedObject as Graph;
			string key = ((IEnumerable<KeyValuePair<object, object>>)((FrameworkElement)graph).Resources).First((KeyValuePair<object, object> kvp) => object.ReferenceEquals(kvp.Value, axisToRemove)).Key as string;
			using (IActiveTransaction activeTransaction2 = _graphModel.TransactionManager.BeginTransaction("Resettig plot scale associations because axis was removed", TransactionPurpose.User))
			{
				_graphModel.RemoveResource(key);
				PropertyIdentifier propertyIdentifier = (((int)orientation == 1) ? _hScalePropIdentifier : _vScalePropIdentifier);
				string key2 = ((IEnumerable<KeyValuePair<object, object>>)((FrameworkElement)graph).Resources).First((KeyValuePair<object, object> kvp) => object.ReferenceEquals(kvp.Value, axisForReplace)).Key as string;
				foreach (XamlElement item in listModelElement)
				{
					_ = item.ProxiedObject;
					ICartesianAxis objA = item.GetReferenceProperty(propertyIdentifier, createIfNotExists: true).ProxiedObject as ICartesianAxis;
					if (object.ReferenceEquals(objA, axisToRemove))
					{
						item.SetPropertyAsStaticResource(propertyIdentifier, key2, useTransactions: true);
					}
				}
				activeTransaction2.Commit();
			}
			using (IActiveTransaction activeTransaction3 = _graphModel.TransactionManager.BeginTransaction("Removing axis", TransactionPurpose.User))
			{
				int num = 0;
				num = ((SelectedIndex != Collection.Count - 1) ? (SelectedIndex + 1) : (SelectedIndex - 1));
				XamlElementViewModel selectedItem = SelectedItem;
				SelectedIndex = num;
				Collection.Remove(selectedItem);
				activeTransaction3.Commit();
			}
			activeTransaction.Commit();
		}
		_deleteCommand.InvalidateCanExecute();
	}

	private bool CheckForDelete()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedItem == null)
		{
			return false;
		}
		DoubleAxis doubleAxis = SelectedItem.Model.ProxiedObject as DoubleAxis;
		int num = 0;
		foreach (XamlElement item in _axesModel)
		{
			if ((Orientation)item.GetValueProperty(_orientationPropIdentifier) == doubleAxis.Orientation)
			{
				num++;
			}
		}
		if (num <= 1)
		{
			return false;
		}
		return true;
	}

	private void AddNewAxisAndUpdateSelectedAxis(Orientation orientation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		using (IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Changing axis properties", TransactionPurpose.User))
		{
			DoubleAxis doubleAxis = InitializeNewAxis(orientation);
			XamlElementFactory exportedValue = _graphModel.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
			XamlElement xamlElement = exportedValue.FromType(typeof(DoubleAxis), new object[0]);
			XamlElement value = exportedValue.FromType(typeof(RangeLabeledDivisions), new object[0]);
			xamlElement.SetValueProperty(_majDivisionPropIdentifier, value);
			XamlElement value2 = exportedValue.FromType(typeof(GridLines), new object[0]);
			xamlElement.SetValueProperty(_majGridLinesPropIdentifier, value2);
			xamlElement.SetValueProperty(_orientationPropIdentifier, doubleAxis.Orientation);
			xamlElement.SetValueProperty(_locationPropIdentifier, doubleAxis.Location);
			xamlElement.SetValueProperty(_labelPropIdentifier, doubleAxis.Label);
			xamlElement.SetValueProperty(_scaleKindPropIdentifier, doubleAxis.ScaleKind);
			_graphModel.SelectedAxis = xamlElement;
			string key = Guid.NewGuid().ToString();
			using (IActiveTransaction activeTransaction2 = _graphModel.TransactionManager.BeginTransaction("Adding axis to resources", TransactionPurpose.User))
			{
				_graphModel.AddResource(key, xamlElement);
				StaticResourceModelElement item = exportedValue.CreateStaticResourceModel(key);
				ListModelElement listModelElement = _graphModel.GetReferenceProperty(_axesPropertyIdentifier, createIfNotExists: true) as ListModelElement;
				listModelElement.Add(item);
				activeTransaction2.Commit();
			}
			using (IActiveTransaction activeTransaction3 = _graphModel.TransactionManager.BeginTransaction("Giving axis unique name", TransactionPurpose.User))
			{
				AssignUniqueName(Collection[Collection.Count - 1] as AxisViewModel);
				activeTransaction3.Commit();
			}
			activeTransaction.Commit();
		}
		_deleteCommand.InvalidateCanExecute();
	}

	private void SwapAxisLocation()
	{
		DoubleAxis doubleAxis = _graphModel.SelectedAxis.ProxiedObject as DoubleAxis;
		using IActiveTransaction activeTransaction = _graphModel.TransactionManager.BeginTransaction("Begin transaction for changing axis location", TransactionPurpose.User);
		if (doubleAxis.Location == RelativeLocation.Far)
		{
			_graphModel.SelectedAxis.SetValueProperty(_locationPropIdentifier, RelativeLocation.Near);
		}
		else
		{
			_graphModel.SelectedAxis.SetValueProperty(_locationPropIdentifier, RelativeLocation.Far);
		}
		activeTransaction.Commit();
	}
}
