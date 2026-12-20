using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class DataItemEditor : ElementViewModel, IDataTypeEditor
{
	private IDataType _allModelsDataType;

	private bool _allModelsDataTypeNotComputed = true;

	private IVICompilerService _compiler;

	private PropertyInfo _runtimeProperty;

	private HashSet<Type> _selectedDataTypes;

	private VirtualInstrument _vi;

	private IDataContext _viDataContext;

	public bool AdaptToDiagramType
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((DataItem model) => model.AdaptToDiagramType));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Adapt to diagram type", TransactionPurpose.User);
			activeTransaction.AddTag(new BasicTag(DataItem.AdaptToDiagramChangeTag));
			Execute((DataItem model) =>
			{
				model.AdaptToDiagramType = value;
			});
			activeTransaction.Commit();
		}
	}

	public IDataType AllModelsDataType
	{
		get
		{
			if (_allModelsDataTypeNotComputed)
			{
				_allModelsDataTypeNotComputed = false;
				_allModelsDataType = DataItem.DataType;
				if (DataItems != null)
				{
					foreach (DataItem dataItem in DataItems)
					{
						if (!dataItem.DataType.Equals(_allModelsDataType))
						{
							_allModelsDataType = null;
							break;
						}
					}
				}
			}
			return _allModelsDataType;
		}
	}

	public string BufferSize
	{
		get
		{
			return (string)GetProperty((DataItem model) => model.BufferSize.ToString(CultureInfo.CurrentCulture));
		}
		set
		{
			int i = 0;
			if (!int.TryParse(value, out i))
			{
				return;
			}
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set buffer size", TransactionPurpose.User);
			Execute((DataItem model) =>
			{
				model.BufferSize = i;
			});
			activeTransaction.Commit();
		}
	}

	public bool CanFindControls => DataItems.Any((DataItem model) => model.DPBindings().Any() || model.GetControlCreator() != null);

	public bool CanFindTerminals => DataItem.DataAccessors.Any();

	public bool CanMoveDown
	{
		get
		{
			if (VI != null)
			{
				return VI.DataItems.Last() != DataItem;
			}
			return false;
		}
	}

	public bool CanMoveUp
	{
		get
		{
			if (VI != null)
			{
				return VI.DataItems.First() != DataItem;
			}
			return false;
		}
	}

	public object CurrentValue
	{
		get
		{
			if (DataItem.VirtualInstrument != null && DataItem.VirtualInstrument.IsReserved && (object)_runtimeProperty != null && VIDataContext != null)
			{
				return _runtimeProperty.GetValue(VIDataContext, null);
			}
			return DataItem.CurrentValue;
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Current Value", TransactionPurpose.User);
			Execute((DataItem model) =>
			{
				model.CurrentValue = value;
			});
			activeTransaction.Commit();
		}
	}

	public DataItem DataItem => (DataItem)Element;

	public string DataItemName
	{
		get
		{
			if (IsMultiViewModel)
			{
				return "Multiple Items";
			}
			return QualifiedName.ToStringOrDefault(DataItem.Name);
		}
		set
		{
			if (IsMultiViewModel)
			{
				throw new InvalidOperationException("Cannot set same data item name on multiple data items at same time.");
			}
			QualifiedName other = new QualifiedName(value);
			if (!DataItem.Name.Equals(other))
			{
				using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Name", TransactionPurpose.User))
				{
					DataItem.Name = new QualifiedName(value);
					activeTransaction.Commit();
				}
			}
		}
	}

	public IEnumerable<DataItem> DataItems => Elements.Cast<DataItem>();

	public IDataType DataType
	{
		get
		{
			return DataItem.DataType;
		}
		set
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
			{
				Execute((DataItem model) =>
				{
					model.AdaptToDiagramType = false;
					model.DataType = value;
				});
				activeTransaction.Commit();
			}
			InvalidateDataTypeCaches();
		}
	}

	public object DefaultValue => DataItem.DefaultValue;

	public IEnumerable<DataItemDPBinding> DPBindings
	{
		get
		{
			if (IsSingleViewModel)
			{
				return DataItem.DPBindingsView;
			}
			return null;
		}
	}

	public IDataTypeEditor GalleryEditor => this;

	public bool IsBuffered
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((DataItem model) => model.IsBuffered));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Keep history of values", TransactionPurpose.User);
			Execute((DataItem model) =>
			{
				model.IsBuffered = value;
			});
			activeTransaction.Commit();
		}
	}

	public bool IsDisconnected => ConvertToDefault((bool?)GetProperty((DataItem model) => model.CallDirection == ParameterCallDirection.None));

	public bool IsIn => ConvertToDefault((bool?)GetProperty((DataItem model) => model.IsIn));

	public bool IsInOrInOut
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((DataItem model) => model.IsInOrInOut));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Modify Connector Pane", TransactionPurpose.User);
			Execute((DataItem model) =>
			{
				ParameterCallDirection callDirection = model.CallDirection;
				callDirection = ((!value) ? (callDirection & ~ParameterCallDirection.Input) : (callDirection | ParameterCallDirection.Input));
				model.CallDirection = callDirection;
			});
			activeTransaction.Commit();
		}
	}

	public bool IsInOut => ConvertToDefault((bool?)GetProperty((DataItem model) => model.CallDirection == ParameterCallDirection.Passthrough));

	public bool IsOut => ConvertToDefault((bool?)GetProperty((DataItem model) => model.IsOut));

	public bool IsOutOrInOut
	{
		get
		{
			return DataItem.IsOutOrInOut;
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Modify Connector Pane", TransactionPurpose.User);
			Execute((DataItem model) =>
			{
				ParameterCallDirection callDirection = model.CallDirection;
				callDirection = ((!value) ? (callDirection & ~ParameterCallDirection.Output) : (callDirection | ParameterCallDirection.Output));
				model.CallDirection = callDirection;
			});
			activeTransaction.Commit();
		}
	}

	public HashSet<Type> SelectedDataTypes
	{
		get
		{
			if (_selectedDataTypes == null)
			{
				_selectedDataTypes = new HashSet<Type>();
				foreach (DataItem dataItem in DataItems)
				{
					_selectedDataTypes.Add(dataItem.DataType.CompiledType);
				}
			}
			return _selectedDataTypes;
		}
	}

	public DataItemDPBinding SingleBinding
	{
		get
		{
			return DataItem.SingleBinding;
		}
		set
		{
		}
	}

	public VirtualInstrument VI => DataItem.VirtualInstrument;

	private IDataContext VIDataContext
	{
		get
		{
			return _viDataContext;
		}
		set
		{
			if (_viDataContext is INotifyPropertyChanged sender)
			{
				PropertyChangedEventManager.RemoveListener(sender, this, string.Empty);
			}
			_viDataContext = value;
			_runtimeProperty = null;
			if (_viDataContext != null)
			{
				_runtimeProperty = VIDataContext.GetType().GetProperties().FirstOrDefault((PropertyInfo prop) => prop.Name == DataItem.CompiledName);
			}
			if (_viDataContext is INotifyPropertyChanged sender2)
			{
				PropertyChangedEventManager.AddListener(sender2, this, string.Empty);
			}
		}
	}

	public DataItemEditor(DataItem dataItem)
		: base(dataItem)
	{
		WatchCompiler();
	}

	public DataItemEditor(IEnumerable<DataItem> dataItems)
		: base(dataItems.Cast<Element>())
	{
		WatchCompiler();
	}

	public bool AddBinding(XamlElement control)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Parameter Binding", TransactionPurpose.User))
		{
			IEnumerable<PropertyEntry> availablePropertiesForBinding = GetAvailablePropertiesForBinding(new DataItemDPBinding(control, PropertyIdentifier.Empty));
			PropertyIdentifier propertyIdentifier = ChoosePropertyForNewControl(control, availablePropertiesForBinding, null);
			if (propertyIdentifier != null)
			{
				AddBindingToControl(control, propertyIdentifier);
			}
			MakeDefaultName(DataItem.DPBindings().Count() > 2);
			activeTransaction.Commit();
		}
		return true;
	}

	public new void AddCommandBindings(UIElement visual)
	{
		visual.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemConnectorPaneCommand, CommandHelpers.HandleNoop));
		visual.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemDeleteControlOnlyCommand, HandleDeleteControlsOnly, HandleCanDeleteControlOnly));
		visual.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemDeleteTerminalsOnlyCommand, HandleDeleteTerminalsOnly, HandleCanDeleteTerminalsOnly));
		visual.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemNotConnectedCommand, HandleDisconnect, HandleCanDisconnect));
		visual.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemConnectedCommand, HandleConnect, HandleCanConnect));
	}

	public bool ChangeControl(DataItemDPBinding binding, XamlElement newControl)
	{
		if (binding.Control != newControl)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Parameter Binding", TransactionPurpose.User))
			{
				binding.Control.RemoveBinding(binding.PropertyIdentifier);
				IEnumerable<PropertyEntry> availablePropertiesForBinding = GetAvailablePropertiesForBinding(new DataItemDPBinding(newControl, PropertyIdentifier.Empty));
				PropertyIdentifier propertyIdentifier = ChoosePropertyForNewControl(newControl, availablePropertiesForBinding, binding.PropertyIdentifier);
				if (propertyIdentifier != null)
				{
					AddBindingToControl(newControl, propertyIdentifier);
				}
				MakeDefaultName(DataItem.DPBindings().Count() > 1);
				activeTransaction.Commit();
			}
			return true;
		}
		return false;
	}

	public bool ChangeProperty(DataItemDPBinding binding, string newProperty)
	{
		if (binding.PropertyIdentifier.ToString() != newProperty)
		{
			using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Parameter Binding", TransactionPurpose.User))
			{
				binding.Control.RemoveBinding(binding.PropertyIdentifier);
				AddBindingToControl(binding.Control, binding.Control.PropertyIdentifierFromString(newProperty));
				MakeDefaultName(DataItem.DPBindings().Count() > 1);
				activeTransaction.Commit();
			}
			return true;
		}
		return false;
	}

	public PropertyIdentifier ChoosePropertyForNewControl(XamlElement control, IEnumerable<PropertyEntry> availableProperties, PropertyIdentifier previousProperty)
	{
		if (control == null)
		{
			return null;
		}
		PropertyIdentifier propertyIdentifier = null;
		if (previousProperty != null)
		{
			PropertyEntry propertyEntry = availableProperties.FirstOrDefault((PropertyEntry entry) => entry.PropertyName == previousProperty.ToString());
			if (propertyEntry != null)
			{
				propertyIdentifier = control.PropertyIdentifierFromPropertyEntry(propertyEntry);
			}
		}
		if (propertyIdentifier == null)
		{
			control.TryGetDefaultDependencyProperty(out var dependencyPropertyInfo);
			bool flag = true;
			if (DataItem.DPBindings().Any())
			{
				flag = DataItem.DataType == BuiltinDataType.FromType(dependencyPropertyInfo.PropertyType);
			}
			if (dependencyPropertyInfo.PropertyName != null && flag && availableProperties.Any((PropertyEntry entry) => entry.PropertyName == dependencyPropertyInfo.PropertyName.ToString()))
			{
				propertyIdentifier = dependencyPropertyInfo.PropertyName;
			}
		}
		if (propertyIdentifier == null)
		{
			PropertyEntry propertyEntry2 = availableProperties.FirstOrDefault();
			if (DataItem.DPBindings().Any())
			{
				propertyEntry2 = availableProperties.FirstOrDefault((PropertyEntry prop) => DataItem.DataType == BuiltinDataType.FromType(prop.PropertyType));
			}
			if (propertyEntry2 != null)
			{
				propertyIdentifier = control.PropertyIdentifierFromPropertyEntry(propertyEntry2);
			}
		}
		return propertyIdentifier;
	}

	public static DataItem CreateNewLocalDataItem()
	{
		DataItem dataItem = new DataItem();
		dataItem.DataType = BuiltinDataType.Double;
		dataItem.AdaptToDiagramType = true;
		dataItem.Name = new QualifiedName("Local");
		return dataItem;
	}

	public void Delete()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Data Item", TransactionPurpose.User);
		DataItem.Delete();
		activeTransaction.Commit();
	}

	public void DeleteControlsOnly()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Controls Only", TransactionPurpose.User);
		Execute((DataItem model) =>
		{
			model.DeleteControlsOnly();
		});
		activeTransaction.Commit();
	}

	public void DeleteTerminalsOnly()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete Terminals Only", TransactionPurpose.User);
		Execute((DataItem model) =>
		{
			model.DeleteTerminalsOnly();
		});
		activeTransaction.Commit();
	}

	public static XamlElement FindControl(VirtualInstrument vi, string controlName)
	{
		if (string.IsNullOrEmpty(controlName))
		{
			return null;
		}
		controlName = controlName.Trim();
		if (controlName == QualifiedName.ToStringOrDefault(vi.FrontPanel.Name))
		{
			return vi.FrontPanel;
		}
		return (from child in vi.FrontPanel.GetDescendantsBreadthFirst(null).OfType<XamlElement>()
			where QualifiedName.ToStringOrDefault(child.Name) == controlName
			select child).FirstOrDefault();
	}

	public void FindControls(FrameworkElement forWho)
	{
		IEnumerable<XamlElement> enumerable = (from binding in DataItem.DPBindings()
			select binding.Control).Distinct();
		XamlElement xamlElement = enumerable.FirstOrDefault();
		DocumentEditSite site = DocumentEditSite.GetEditSite((DependencyObject)(object)forWho);
		if (site == null)
		{
			return;
		}
		if (xamlElement != null)
		{
			foreach (XamlElement item in enumerable)
			{
				site.FindFrameworkElementForModelElement(item, select: true, item == xamlElement, highlight: true, null);
			}
			return;
		}
		DataItem dataItem = DataItem;
		site.SwitchToEditor(typeof(VIPanelControl));
		((DependencyObject)forWho).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (site.UserInterface.ActiveDocumentEditor is VIPanelControl vIPanelControl)
			{
				vIPanelControl.ShowUnplacedItem(dataItem);
			}
		}));
	}

	public void FindDataItem(FrameworkElement forWho)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)forWho)?.FindFrameworkElementForModelElement(DataItem, select: true, clearSelectionFirst: true, highlight: true, null);
	}

	public void FindTerminals(FrameworkElement forWho)
	{
		IEnumerable<DataAccessor> dataAccessors = DataItem.DataAccessors;
		DataAccessor dataAccessor = dataAccessors.FirstOrDefault();
		DocumentEditSite site = DocumentEditSite.GetEditSite((DependencyObject)(object)forWho);
		if (site == null)
		{
			return;
		}
		if (dataAccessors.Any())
		{
			foreach (DataAccessor item in dataAccessors)
			{
				site.FindFrameworkElementForModelElement(item, select: true, item == dataAccessor, highlight: true, null);
			}
			return;
		}
		DataItem dataItem = DataItem;
		site.SwitchToEditor(typeof(VIDiagramControl));
		((DependencyObject)forWho).Dispatcher.BeginInvoke((Action)(() =>
		{
			if (site.UserInterface.ActiveDocumentEditor is VIDiagramControl vIDiagramControl)
			{
				vIDiagramControl.ShowUnplacedTerminal(dataItem);
			}
		}));
	}

	public IEnumerable<PropertyEntry> GetAvailablePropertiesForBinding(DataItemDPBinding binding)
	{
		List<PropertyEntry> list = new List<PropertyEntry>();
		foreach (PropertyEntry p in GetBindablePropertyList(binding.Control))
		{
			IEnumerable<DataItemBinding> source = binding.Control.BoundProperties();
			Func<DataItemBinding, bool> predicate = (DataItemBinding boundProperty) => boundProperty.Property.ToString() == p.PropertyName;
			if ((!source.Any(predicate) || !(p.PropertyName != binding.PropertyIdentifier.ToString())) && (DataItem.DPBindings().Count() <= 1 || DataItem.DataType.Equals(BuiltinDataType.FromType(p.PropertyType))))
			{
				list.Add(p);
			}
		}
		return list;
	}

	public static IEnumerable<PropertyEntry> GetBindablePropertyList(XamlElement control)
	{
		return control.Properties.Where((PropertyEntry entry) => entry.Browsable == EditorBrowsableState.Always && !entry.IsReadOnly && control.IsDependencyProperty(entry.PropertyName) && DataItemHelpers.IsTypeSupportedByBinding(BuiltinDataType.FromType(entry.PropertyType)));
	}

	public IEnumerable<string> GetIndentedControls()
	{
		IEnumerable<string> result = new List<string>();
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(DataItem);
		if (virtualInstrument != null && virtualInstrument.FrontPanel != null)
		{
			IEnumerable<XamlElement> hierarchicalControlList = virtualInstrument.FrontPanel.GetHierarchicalControlList(includeOwnedItems: false, sortNames: true);
			result = hierarchicalControlList.Select((XamlElement c) => c.IndentedControlName());
		}
		return result;
	}

	public PropertyTypeCompatibility IsCompatibleType(Type type)
	{
		IDataType allModelsDataType = AllModelsDataType;
		if (allModelsDataType != null)
		{
			if ((object)allModelsDataType.CompiledType == type)
			{
				return PropertyTypeCompatibility.IsCompatible;
			}
			if (allModelsDataType.IsArray)
			{
				IDataType elementType = allModelsDataType.GetElementType();
				if ((object)elementType.CompiledType == type)
				{
					return PropertyTypeCompatibility.IsCompatible;
				}
			}
		}
		bool flag = false;
		bool flag2 = true;
		foreach (DataItem dataItem in DataItems)
		{
			if ((object)dataItem.DataType.CompiledType == type)
			{
				flag = true;
				break;
			}
			if (dataItem.DataType.IsArray)
			{
				IDataType elementType2 = dataItem.DataType.GetElementType();
				if ((object)elementType2.CompiledType == type)
				{
					flag = true;
					break;
				}
			}
		}
		foreach (DataItem item in DataItems.Where((DataItem t) => (object)t.DataType.CompiledType != type))
		{
			IEnumerable<Tuple<IPropertyTypeModerator, PropertyIdentifier>> enumerable = (from binding in item.DPBindings()
				select Tuple.Create(XamlElementToModerator(binding.Control), binding.PropertyIdentifier)).Distinct();
			Tuple<IPropertyTypeModerator, PropertyIdentifier> tuple = enumerable.FirstOrDefault();
			if (tuple != null)
			{
				foreach (Tuple<IPropertyTypeModerator, PropertyIdentifier> item2 in enumerable)
				{
					if (item2.Item1 == null)
					{
						return (!flag) ? PropertyTypeCompatibility.IsNotCompatible : PropertyTypeCompatibility.UseCurrentPropertyType;
					}
				}
				bool flag3 = true;
				PropertyBindingBehavior newBehavior = new PropertyBindingBehavior(item.DataType.IsArray ? type.CreateArrayDataType(item.DataType.GetArrayRank()) : type);
				foreach (Tuple<IPropertyTypeModerator, PropertyIdentifier> item3 in enumerable)
				{
					if (item3.Item1.IsCompatibleBehavior(item3.Item2.Name, newBehavior) != PropertyTypeCompatibility.IsCompatible)
					{
						flag3 = false;
						break;
					}
				}
				if (flag3)
				{
					flag = true;
				}
				else
				{
					flag2 = false;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return PropertyTypeCompatibility.IsNotCompatible;
		}
		if (!flag2)
		{
			return PropertyTypeCompatibility.UseCurrentPropertyType;
		}
		return PropertyTypeCompatibility.IsCompatible;
	}

	public void MergeWithDataItem(DataItem newItem)
	{
		if (IsMultiViewModel)
		{
			throw new InvalidOperationException("Don't support merging groups of data items.");
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Merge two Data Items.", TransactionPurpose.User);
		bool wasMultiBound = DataItem.DPBindings().Count() > 1;
		DataItem.DataType = newItem.DataType;
		DataItem.AdaptToDiagramType = newItem.AdaptToDiagramType;
		DataItem.BufferSize = newItem.BufferSize;
		DataItem.IsLatched = newItem.IsLatched;
		DataItem.CurrentValue = newItem.CurrentValue;
		DataItem.DefaultValue = newItem.DefaultValue;
		DataItem.CallUsage = newItem.CallUsage;
		DataItem.CallIndex = newItem.CallIndex;
		newItem.MergeWithDataItem(DataItem);
		if (DataItem.DPBindings().Count() == 1)
		{
			DataItem.Name = newItem.Name;
		}
		else
		{
			MakeDefaultName(wasMultiBound);
		}
		activeTransaction.Commit();
	}

	public void MoveDown()
	{
		SetIndex(DataItem.CallIndex + 1);
	}

	public void MoveUp()
	{
		SetIndex(Math.Max(0, DataItem.CallIndex - 1));
	}

	public override bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			IVICompilerService iVICompilerService = sender as IVICompilerService;
			IDataContext dataContext = sender as IDataContext;
			VirtualInstrument virtualInstrument = sender as VirtualInstrument;
			if (iVICompilerService != null)
			{
				HandleCompilerPropertyChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
			if (virtualInstrument != null)
			{
				HandleVIPropertyChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
			if (dataContext != null)
			{
				HandleRuntimePropertyChanged(sender, (PropertyChangedEventArgs)e);
				return true;
			}
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}

	public void RemoveBinding(DataItemDPBinding bindingToRemove)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Change Parameter Binding", TransactionPurpose.User);
		bindingToRemove.Control.RemoveBinding(bindingToRemove.PropertyIdentifier);
		MakeDefaultName(DataItem.DPBindings().Count() > 0);
		activeTransaction.Commit();
	}

	public void SetArrayMinimumRank1()
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(DataItem.DataTypeChangeTag));
			Execute((DataItem model) =>
			{
				model.AdaptToDiagramType = false;
				if (!model.DataType.IsArray)
				{
					model.DataType = model.DataType.MakeArrayDataType();
				}
			});
			activeTransaction.Commit();
		}
		InvalidateDataTypeCaches();
	}

	public void SetArrayRank(int rank)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(DataItem.DataTypeChangeTag));
			Execute((DataItem model) =>
			{
				model.AdaptToDiagramType = false;
				IDataType baseType = (model.DataType.IsArray ? model.DataType.GetElementType() : model.DataType);
				model.DataType = baseType.MakeArrayOrScalar(rank);
			});
			activeTransaction.Commit();
		}
		InvalidateDataTypeCaches();
	}

	public void SetDataItemConnected(bool connected)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Modify Connector Pane", TransactionPurpose.User);
		Execute((DataItem model) =>
		{
			model.CallDirection = (connected ? model.GetConnectedDirectionDefault() : ParameterCallDirection.None);
		});
		activeTransaction.Commit();
	}

	public void SetElementDataType(IDataType elementType)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Set Data Type", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(DataItem.DataTypeChangeTag));
			Execute((DataItem model) =>
			{
				model.AdaptToDiagramType = false;
				if (model.DataType.IsArray)
				{
					IDataType dataType = elementType.MakeArrayDataType(model.DataType.GetArrayRank());
					model.DataType = dataType;
				}
				else
				{
					model.DataType = elementType;
				}
			});
			activeTransaction.Commit();
		}
		InvalidateDataTypeCaches();
	}

	public void SetIndex(int index)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Reorder VI Terminals", TransactionPurpose.User);
		DataItem.CallIndex = index;
		activeTransaction.Commit();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Name")
		{
			NotifyPropertyChanged("DataItemName");
			NotifyPropertyChanged("DPBindings");
		}
		if (propertyName == "DPBindingsView")
		{
			NotifyPropertyChanged("DPBindings");
		}
		if (propertyName == "DPBindings")
		{
			NotifyPropertyChanged("SingleBinding");
		}
		if (propertyName == "DataType")
		{
			InvalidateDataTypeCaches();
			NotifyPropertyChanged("AllModelsDataType");
			NotifyPropertyChanged("SelectedDataTypes");
		}
		NotifyPropertyChanged(propertyName);
	}

	private void AddBindingToControl(XamlElement control, PropertyIdentifier property)
	{
		if (control.BoundProperties().Any((DataItemBinding kvp) => kvp.Property == property))
		{
			throw new InvalidOperationException("Should not be able to replace an existing binding.");
		}
		if (!DataItem.DPBindings().Any())
		{
			DataItem.UpdateDataItemProperties(control, property);
		}
		control.SetBinding(property, DataItem);
	}

	private void InvalidateDataTypeCaches()
	{
		_allModelsDataTypeNotComputed = true;
		_allModelsDataType = null;
		_selectedDataTypes = null;
	}

	private void MakeDefaultName(bool wasMultiBound)
	{
		if (!wasMultiBound || DataItem.DPBindings().Count() <= 1)
		{
			string text = DataItem.MakeDefaultName();
			if (QualifiedName.ToStringOrDefault(DataItem.Name) != text)
			{
				text = DataItem.VirtualInstrument.GetUniqueName(text);
				DataItem.Name = new QualifiedName(text);
			}
		}
	}

	private static IPropertyTypeModerator XamlElementToModerator(XamlElement element)
	{
		if (!(element is IProvidePropertyBindingBehavior providePropertyBindingBehavior))
		{
			return null;
		}
		return providePropertyBindingBehavior.CreateModerator();
	}

	private void HandleDeleteControlsOnly(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteControlsOnly();
	}

	private void HandleCanDeleteControlOnly(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = DataItems.Any((DataItem model) => model.DataAccessors.Any() && model.DPBindings().Any());
	}

	private void HandleDeleteTerminalsOnly(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteTerminalsOnly();
	}

	private void HandleCanDeleteTerminalsOnly(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = DataItems.Any((DataItem model) => model.DataAccessors.Any() && model.DPBindings().Any());
	}

	internal void HandleDisconnect(object sender, ExecutedRoutedEventArgs e)
	{
		SetDataItemConnected(connected: false);
	}

	internal void HandleCanDisconnect(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = IsDisconnected;
		}
	}

	internal void HandleConnect(object sender, ExecutedRoutedEventArgs e)
	{
		SetDataItemConnected(connected: true);
	}

	internal void HandleCanConnect(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = !IsDisconnected;
		}
	}

	private void WatchCompiler()
	{
		if (DataItem.File != null)
		{
			Envoy envoy = DataItem.File.Envoy;
			if (envoy != null)
			{
				_compiler = VICompilerServiceHelper.GetCompilerService(DataItem.File);
				if (_compiler != null)
				{
					PropertyChangedEventManager.AddListener(_compiler, this, string.Empty);
					VIDataContext = _compiler.VIDataContext;
				}
			}
		}
		if (DataItem.VirtualInstrument != null)
		{
			_vi = DataItem.VirtualInstrument;
			PropertyChangedEventManager.AddListener(_vi, this, string.Empty);
		}
	}

	private void HandleCompilerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "VIDataContext")
		{
			VIDataContext = ((IVICompilerService)sender).VIDataContext;
		}
	}

	private void HandleRuntimePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == DataItem.CompiledName)
		{
			NotifyPropertyChanged("CurrentValue");
		}
	}

	private void HandleVIPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsReserved")
		{
			NotifyPropertyChanged("CurrentValue");
		}
	}
}
