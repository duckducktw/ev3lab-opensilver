using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DataItem : Content, IQualifiedObject, IParameterInfo, IPropertyResolver
{
	public const string IsSelfSustainingPropertyName = "IsSelfSustaining";

	private int _callIndex = -1;

	private ParameterCallUsage _callUsage;

	private ParameterCallDirection _callDirection;

	private bool _isLatched;

	private int _bufferSize = 1;

	private string _compiledName = string.Empty;

	private IDataType _dataType;

	private object _defaultValue;

	private object _currentValue;

	private EmbeddedQualifiedObject _nameHelper;

	private bool _adaptToDiagramType;

	private ObservableCollection<DataAccessor> _dataAccessors = new ObservableCollection<DataAccessor>();

	private Direction _defaultTerminalDirection = Direction.Unknown;

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Dont", Justification = "TODO")]
	public static readonly string DontCleanupReferences = "DataItemDontCleanupReferences";

	private bool _isSelfSustaining;

	public DataItemBindingObservableView DPBindingsView { get; private set; }

	public VirtualInstrument VirtualInstrument => Parent as VirtualInstrument;

	public bool IsSelfSustaining
	{
		get
		{
			return _isSelfSustaining;
		}
		set
		{
			if (value != _isSelfSustaining)
			{
				_isSelfSustaining = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsSelfSustaining", !_isSelfSustaining, _isSelfSustaining, (bool t, TransactionItemCallbackReason _) =>
				{
					_isSelfSustaining = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public DataItemUsage Usage
	{
		get
		{
			DataItemUsage dataItemUsage = DataItemUsage.None;
			if (VirtualInstrument != null && this.DPBindings().Any())
			{
				dataItemUsage |= DataItemUsage.Binding;
			}
			if ((CallDirection & ParameterCallDirection.Passthrough) != 0)
			{
				dataItemUsage |= DataItemUsage.Call;
			}
			return dataItemUsage;
		}
	}

	public static string DataTypeChangeTag => "data item change data type";

	public static string AdaptToDiagramChangeTag => "adapt to diagram change";

	public ParameterCallUsage CallUsage
	{
		get
		{
			return _callUsage;
		}
		set
		{
			ParameterCallUsage callUsage = _callUsage;
			_callUsage = value;
			TransactionRecruiter.EnlistPropertyItem(this, "CallUsage", callUsage, _callUsage, (ParameterCallUsage c, TransactionItemCallbackReason _) =>
			{
				_callUsage = c;
			}, TransactionHints.Semantic);
		}
	}

	public ParameterCallDirection CallDirection
	{
		get
		{
			return _callDirection;
		}
		set
		{
			if (_callDirection != value)
			{
				TransactionRecruiter.EnlistPropertyItem(this, "CallDirection", _callDirection, value, (ParameterCallDirection v, TransactionItemCallbackReason _) =>
				{
					UpdateCallDirection(v);
				}, TransactionHints.Semantic);
				UpdateCallDirection(value);
			}
		}
	}

	public bool IsLatched
	{
		get
		{
			return _isLatched;
		}
		set
		{
			if (_isLatched != value)
			{
				_isLatched = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsLatched", !value, value, (bool b, TransactionItemCallbackReason _) =>
				{
					_isLatched = b;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsBuffered
	{
		get
		{
			return _bufferSize > 1;
		}
		set
		{
			if (IsBuffered != value)
			{
				if (value)
				{
					BufferSize = 1024;
				}
				else
				{
					BufferSize = 1;
				}
			}
		}
	}

	public int BufferSize
	{
		get
		{
			return _bufferSize;
		}
		set
		{
			if (_bufferSize != value)
			{
				bool isBuffered = IsBuffered;
				int bufferSize = _bufferSize;
				_bufferSize = value;
				TransactionRecruiter.EnlistPropertyItem(this, "BufferSize", bufferSize, value, (int v, TransactionItemCallbackReason _) =>
				{
					_bufferSize = v;
				}, TransactionHints.Semantic);
				if (isBuffered != IsBuffered)
				{
					UpdateValuesToType();
				}
			}
		}
	}

	public string CompiledName
	{
		get
		{
			return _compiledName;
		}
		set
		{
			if (_compiledName != value)
			{
				_compiledName = value;
				OnPropertyChanged("CompiledName");
			}
		}
	}

	public IDataType DataType
	{
		get
		{
			return _dataType;
		}
		set
		{
			if (_dataType != value)
			{
				IDataType dataType = _dataType;
				_dataType = value;
				TransactionRecruiter.EnlistPropertyItem(this, "DataType", dataType, _dataType, (IDataType d, TransactionItemCallbackReason _) =>
				{
					_dataType = d;
				}, TransactionHints.Semantic);
				UpdateValuesToType();
			}
		}
	}

	public int CallIndex
	{
		get
		{
			return _callIndex;
		}
		set
		{
			int callIndex = _callIndex;
			_callIndex = value;
			if (callIndex != value)
			{
				TransactionRecruiter.EnlistPropertyItem(this, "CallIndex", callIndex, _callIndex, (int index, TransactionItemCallbackReason _) =>
				{
					_callIndex = index;
				}, TransactionHints.Semantic);
			}
		}
	}

	public object DefaultValue
	{
		get
		{
			return _defaultValue;
		}
		set
		{
			bool flag = DataType != null && DataType.IsArray && DataType.GetElementType().TypeCode == TypeCode.Object;
			if (IsBuffered || flag)
			{
				value = null;
			}
			if (!object.Equals(_defaultValue, value))
			{
				object defaultValue = _defaultValue;
				_defaultValue = ((value != null) ? DataServices.ConvertData(value, GetBindingType()) : null);
				TransactionRecruiter.EnlistPropertyItem(this, "DefaultValue", defaultValue, _defaultValue, (object d, TransactionItemCallbackReason _) =>
				{
					_defaultValue = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public object CurrentValue
	{
		get
		{
			return _currentValue;
		}
		set
		{
			if (!object.Equals(_currentValue, value))
			{
				object currentValue = _currentValue;
				object obj = ((value != null) ? DataServices.ConvertData(value, GetBindingType()) : null);
				UpdateCurrentValue(obj);
				TransactionRecruiter.EnlistPropertyItem(this, "CurrentValue", currentValue, obj, (object d, TransactionItemCallbackReason _) =>
				{
					UpdateCurrentValue(d);
				}, TransactionHints.None);
			}
		}
	}

	public bool ForCall => (Usage & DataItemUsage.Call) == DataItemUsage.Call;

	public bool AdaptToDiagramType
	{
		get
		{
			return _adaptToDiagramType;
		}
		set
		{
			if (_adaptToDiagramType != value)
			{
				_adaptToDiagramType = value;
				TransactionRecruiter.EnlistPropertyItem(this, "AdaptToDiagramType", !value, value, (bool b, TransactionItemCallbackReason _) =>
				{
					_adaptToDiagramType = b;
				}, TransactionHints.Semantic);
			}
		}
	}

	public IEnumerable<DataAccessor> DataAccessors => _dataAccessors;

	public DataItemDPBinding SingleBinding
	{
		get
		{
			IEnumerable<DataItemDPBinding> source = this.DPBindings();
			if (source.Count() == 1)
			{
				return source.First();
			}
			return null;
		}
	}

	public Direction DefaultTerminalDirection
	{
		get
		{
			Direction direction = _defaultTerminalDirection;
			if (direction == Direction.Unknown)
			{
				direction = Direction.Output;
				if (IsOut)
				{
					direction = Direction.Input;
				}
			}
			return direction;
		}
		set
		{
			TransactionRecruiter.EnlistPropertyItem(this, "DefaultTerminalDirection", _defaultTerminalDirection, value, (Direction b, TransactionItemCallbackReason _) =>
			{
				_defaultTerminalDirection = b;
			}, TransactionHints.Visual);
			_defaultTerminalDirection = value;
			TransactionRecruiter.EnlistPropertyChanged(this, "DefaultDataAccessor");
		}
	}

	public DataAccessor DefaultDataAccessor
	{
		get
		{
			DataAccessor dataAccessor = new DataAccessor();
			dataAccessor.DataItem = this;
			dataAccessor.Direction = DefaultTerminalDirection;
			return dataAccessor;
		}
	}

	public QualifiedName Name
	{
		get
		{
			return _nameHelper.Name;
		}
		set
		{
			_nameHelper.Name = value;
		}
	}

	public IQualifiedScope ParentScope => this.GetParentScope();

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "TODO - Take out suppression when this gets implemented")]
	public ParameterAttributes Attributes
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsIn => (CallDirection & ParameterCallDirection.Passthrough) == ParameterCallDirection.Input;

	public bool IsInOrInOut => (CallDirection & ParameterCallDirection.Input) == ParameterCallDirection.Input;

	public bool IsLcid => false;

	public bool IsOptional
	{
		get
		{
			if (_callUsage != ParameterCallUsage.Optional)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsOut => (CallDirection & ParameterCallDirection.Passthrough) == ParameterCallDirection.Output;

	public bool IsOutOrInOut => (CallDirection & ParameterCallDirection.Output) == ParameterCallDirection.Output;

	public bool IsRetval => false;

	public IMemberInfo Member => VirtualInstrument;

	string IParameterInfo.Name => _nameHelper.Name.ToString();

	public IDataType ParameterType
	{
		get
		{
			if (IsOutOrInOut)
			{
				return _dataType.MakeByRefDataType();
			}
			return _dataType;
		}
	}

	public int Position => _callIndex;

	public object RawDefaultValue => null;

	internal DataItemDefaultValueInfo DefaultValueForDeferredLoad { get; set; }

	public DataItem()
	{
		_nameHelper = new EmbeddedQualifiedObject(this);
		DefaultValueForDeferredLoad = null;
		DPBindingsView = new DataItemBindingObservableView(this);
	}

	public static T Create<T>(VirtualInstrument vi, string name, IDataType dataType, bool isInput, object defaultValue, object currentValue) where T : DataItem, new()
	{
		if (string.IsNullOrEmpty(name))
		{
			name = ((!isInput) ? "Output" : "Input");
		}
		T val = new T();
		QualifiedName name2 = new QualifiedName(vi.GetUniqueName(name));
		val.Name = name2;
		val.DataType = dataType;
		object defaultValue2 = defaultValue ?? dataType.CreateDefaultValue();
		val.DefaultValue = defaultValue2;
		object currentValue2 = currentValue ?? dataType.CreateDefaultValue();
		val.CurrentValue = currentValue2;
		vi.DataItems.Add(val);
		return val;
	}

	public static DataItem Create(VirtualInstrument vi, string name, IDataType dataType, bool isInput, object defaultValue, object currentValue)
	{
		return Create<DataItem>(vi, name, dataType, isInput, defaultValue, currentValue);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public ParameterCallDirection GetConnectedDirectionDefault()
	{
		ParameterCallDirection parameterCallDirection = ParameterCallDirection.Input;
		if (this.DPBindings().Count() == 1 && this.DPBindings().First().IsDefaultProperty)
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)this.DPBindings().First().Control;
			bool? flag = frontPanelModelElement.IsControl();
			if (flag.HasValue && flag == true)
			{
				return ParameterCallDirection.Input;
			}
			return ParameterCallDirection.Output;
		}
		if (DataAccessors.Count() == 1)
		{
			DataAccessor dataAccessor = DataAccessors.First();
			if (dataAccessor.Direction == Direction.Output)
			{
				return ParameterCallDirection.Input;
			}
			return ParameterCallDirection.Output;
		}
		return ParameterCallDirection.Input;
	}

	private bool CallIndexHasConflicts()
	{
		return CallIndexConflicts().Any();
	}

	internal IEnumerable<DataItem> CallIndexConflicts()
	{
		if (VirtualInstrument == null || !ForCall)
		{
			return new DataItem[0];
		}
		IEnumerable<DataItem> source = VirtualInstrument.Inputs;
		if (CallDirection == ParameterCallDirection.Output)
		{
			source = VirtualInstrument.Outputs;
		}
		else if (CallDirection == ParameterCallDirection.Passthrough)
		{
			source = VirtualInstrument.DataItems;
		}
		return source.Where((DataItem d) => d.CallIndex == CallIndex && d != this).ToArray();
	}

	private void UpdateValuesToType()
	{
		if (DefaultValue != null)
		{
			try
			{
				DefaultValue = DataServices.ConvertData(DefaultValue, GetBindingType());
			}
			catch (ArgumentException)
			{
				DefaultValue = GetBindingType().CreateDefaultValue();
			}
		}
		if (CurrentValue != null)
		{
			try
			{
				CurrentValue = DataServices.ConvertData(CurrentValue, GetBindingType());
			}
			catch (ArgumentException)
			{
				CurrentValue = GetBindingType().CreateDefaultValue();
			}
		}
	}

	internal IDataType GetBindingType()
	{
		if (IsBuffered)
		{
			return (DataType.IsArray ? DataType.GetArrayRank() : 0) switch
			{
				2 => BuiltinDataType.FromType(typeof(I2DHistoryBuffer<>).MakeGenericType(DataType.GetElementType().CompiledType)), 
				1 => BuiltinDataType.FromType(typeof(IHistoryBuffer<>).MakeGenericType(DataType.GetElementType().CompiledType)), 
				_ => BuiltinDataType.FromType(typeof(IHistoryBuffer<>).MakeGenericType(DataType.CompiledType)), 
			};
		}
		return DataType;
	}

	internal void EnsureCallState()
	{
		if (CallDirection == ParameterCallDirection.None)
		{
			CallIndex = -1;
		}
		else if (VirtualInstrument != null && (CallIndexHasConflicts() || CallIndex < 0))
		{
			IEnumerable<DataItem> source = VirtualInstrument.Inputs;
			if (CallDirection == ParameterCallDirection.Output)
			{
				source = VirtualInstrument.Outputs;
			}
			if (CallDirection == ParameterCallDirection.Passthrough)
			{
				source = VirtualInstrument.DataItems;
			}
			int index;
			for (index = 0; source.FirstOrDefault((DataItem d) => d.CallIndex == index) != null; index++)
			{
			}
			CallIndex = index;
		}
	}

	private void UpdateCurrentValue(object currentValue)
	{
		_currentValue = currentValue;
		OnPropertyChanged("CurrentValue");
	}

	public string UpdateDataItemProperties(XamlElement proxy, PropertyIdentifier property)
	{
		Type type = null;
		if (property == null)
		{
			if (!proxy.TryGetDefaultDependencyProperty(out var info))
			{
				return null;
			}
			property = info.PropertyName;
			type = info.PropertyType;
		}
		Type type2 = null;
		bool isLatched = false;
		int bufferSize = 1;
		bool adaptToDiagramType = false;
		if (proxy is IProvidePropertyBindingBehavior providePropertyBindingBehavior)
		{
			IPropertyTypeModerator propertyTypeModerator = providePropertyBindingBehavior.CreateModerator();
			if (propertyTypeModerator != null)
			{
				PropertyBindingBehavior preferredBehavior = propertyTypeModerator.GetPreferredBehavior(property.FullName);
				if (preferredBehavior != null)
				{
					type2 = preferredBehavior.DataType;
					isLatched = preferredBehavior.IsLatched;
					bufferSize = preferredBehavior.BufferSize;
					adaptToDiagramType = preferredBehavior.AdaptOnDiagram;
				}
			}
		}
		IDataType dataType = null;
		if ((object)type2 == null)
		{
			dataType = (((object)type == null) ? proxy.GetPropertyIDataType(property) : BuiltinDataType.FromType(type));
			if (dataType == null)
			{
				dataType = BuiltinDataType.Void;
			}
		}
		else
		{
			dataType = BuiltinDataType.FromType(type2);
		}
		DataType = dataType;
		IsLatched = isLatched;
		BufferSize = bufferSize;
		AdaptToDiagramType = adaptToDiagramType;
		if (!proxy.IsPureModel)
		{
			SetDefaultValueFromProperty(proxy, property);
		}
		return property.FullName;
	}

	public void SetBufferedLatchedAdaptableFromProperty(XamlElement proxy, PropertyIdentifier propertyName)
	{
		bool isLatched = false;
		int bufferSize = 1;
		bool adaptToDiagramType = false;
		if (proxy is IProvidePropertyBindingBehavior providePropertyBindingBehavior)
		{
			IPropertyTypeModerator propertyTypeModerator = providePropertyBindingBehavior.CreateModerator();
			if (propertyTypeModerator != null)
			{
				PropertyBindingBehavior preferredBehavior = propertyTypeModerator.GetPreferredBehavior(propertyName.Name);
				if (preferredBehavior != null)
				{
					isLatched = preferredBehavior.IsLatched;
					bufferSize = preferredBehavior.BufferSize;
					adaptToDiagramType = preferredBehavior.AdaptOnDiagram;
				}
			}
		}
		IsLatched = isLatched;
		BufferSize = bufferSize;
		AdaptToDiagramType = adaptToDiagramType;
	}

	public bool SetDefaultValueFromProperty(XamlElement proxy, PropertyIdentifier propertyName)
	{
		object valueProperty = proxy.GetValueProperty(propertyName);
		try
		{
			valueProperty = (DefaultValue = DataServices.ConvertData(valueProperty, DataType));
			CurrentValue = valueProperty;
			return true;
		}
		catch (ArgumentException)
		{
		}
		return false;
	}

	public object GetDefaultValueFromProperty(XamlElement proxy, string propertyName)
	{
		object obj = null;
		PropertyEntry propertyEntry = proxy.GetPropertyEntry(propertyName);
		if (propertyEntry != null)
		{
			try
			{
				obj = proxy.GetPropertyValue(propertyEntry).Value;
			}
			catch (PureModelException)
			{
			}
			if (obj != null)
			{
				try
				{
					obj = DataServices.ConvertData(obj, DataType);
				}
				catch (ArgumentException)
				{
					obj = null;
				}
			}
		}
		return obj;
	}

	public string MakeDefaultName()
	{
		VirtualInstrument virtualInstrument = VirtualInstrument;
		string text = QualifiedName.ToStringOrDefault(Name);
		string text2 = text;
		IEnumerable<DataItemDPBinding> source = this.DPBindings();
		if (!source.Any())
		{
			if (IsIn)
			{
				text2 = "Input";
			}
			else if (IsOut)
			{
				text2 = "Output";
			}
			else
			{
				text2 = ((!IsInOrInOut) ? "Local" : "Reference");
			}
		}
		else if (source.Count() > 1)
		{
			text2 = "Multibinding";
		}
		else
		{
			DataItemDPBinding dataItemDPBinding = source.First();
			text2 = dataItemDPBinding.Control.Name.ToString();
			if (!dataItemDPBinding.IsDefaultProperty)
			{
				string name = dataItemDPBinding.PropertyIdentifier.Name;
				text2 = text2 + "_" + name;
			}
		}
		if (text2 != text && virtualInstrument != null)
		{
			QualifiedName targetName = new QualifiedName(text2);
			if (virtualInstrument.Resolve(targetName).Any((IQualifiedObject d) => d != this) || virtualInstrument.FrontPanel.Resolve(targetName).OfType<XamlElement>().Any((XamlElement c) => c.GetDefaultPropertyDataItem() != this))
			{
				text2 = new IQualifiedScope[2] { virtualInstrument, virtualInstrument.FrontPanel }.GetUniqueName(text2);
			}
		}
		return text2;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitDataItem(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == "BufferSize")
		{
			OnPropertyChanged("IsBuffered");
		}
	}

	public void MergeWithDataItem(DataItem other)
	{
		other.CallDirection |= CallDirection;
		DataItemDPBinding[] array = this.DPBindings().ToArray();
		DataItemDPBinding[] array2 = array;
		foreach (DataItemDPBinding dataItemDPBinding in array2)
		{
			dataItemDPBinding.Control.SetBinding(dataItemDPBinding.PropertyIdentifier, other);
		}
		DataAccessor[] array3 = DataAccessors.ToArray();
		foreach (DataAccessor dataAccessor in array3)
		{
			dataAccessor.DataItem = other;
		}
		Remove();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public ControlCreationInfo GetControlCreator()
	{
		if (File == null)
		{
			return null;
		}
		ControlCreationInfo info = new ControlCreationInfo();
		DataAccessor accessor = DataAccessors.FirstOrDefault();
		if (accessor != null)
		{
			info.Indicator = accessor.Direction == Direction.Input;
			Connectable connectable = accessor.EnumerateBreadthFirstGraph().FirstOrDefault((Connectable connectable2) => connectable2 != accessor && connectable2 is Node);
			info.ControlCreator = connectable as ICreateControls;
			if (info.ControlCreator != null)
			{
				info.PaletteElement = info.ControlCreator.GetControlsForType(DataType, info.Indicator).OfType<PaletteElementLeaf>().FirstOrDefault();
				if (info.PaletteElement != null)
				{
					return info;
				}
			}
		}
		IEnumerable<ICreateControls> exportedValues = File.Host.CompositionContainer.GetExportedValues<ICreateControls>();
		info.ControlCreator = exportedValues.FirstOrDefault((ICreateControls creator) => creator.GetControlsForType(DataType, info.Indicator).Any());
		if (info.ControlCreator != null)
		{
			info.PaletteElement = info.ControlCreator.GetControlsForType(DataType, info.Indicator).OfType<PaletteElementLeaf>().FirstOrDefault();
			if (info.PaletteElement != null)
			{
				return info;
			}
		}
		return null;
	}

	public XamlElement CreateDefaultXamlElement()
	{
		ControlCreationInfo controlCreator = GetControlCreator();
		if (controlCreator == null || File == null)
		{
			return null;
		}
		XamlElement xamlElement = controlCreator.ControlCreator.CreateXamlElement(controlCreator.PaletteElement, DataType, controlCreator.Indicator, VirtualInstrument.FrontPanel);
		if (xamlElement != null)
		{
			IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
			DataItem defaultPropertyDataItem = xamlElement.GetDefaultPropertyDataItem();
			if (defaultPropertyDataItem != null)
			{
				defaultPropertyDataItem.MergeWithDataItem(this);
				if (defaultPropertyDataItem.IsLatched)
				{
					CallDirection = ParameterCallDirection.None;
					IsLatched = true;
				}
				if (defaultPropertyDataItem.IsBuffered)
				{
					BufferSize = defaultPropertyDataItem.BufferSize;
				}
			}
			xamlElement.Name = new QualifiedName(Name.ToString());
			activeTransaction.Commit();
		}
		return xamlElement;
	}

	public void DeleteTerminalsOnly()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		DataAccessor[] array = DataAccessors.ToArray();
		foreach (DataAccessor dataAccessor in array)
		{
			RemoveLinkedDataAccessor(dataAccessor);
			dataAccessor.DataItem = null;
			dataAccessor.Delete();
		}
		if (SingleBinding == null || !SingleBinding.IsDefaultProperty)
		{
			DataItemDPBinding[] array2 = this.DPBindings().ToArray();
			foreach (DataItemDPBinding dataItemDPBinding in array2)
			{
				dataItemDPBinding.Control.RemoveBinding(dataItemDPBinding.PropertyIdentifier);
			}
			Remove();
		}
		activeTransaction.Commit();
	}

	public void DeleteControlsOnly()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		if (activeTransaction.GetTag(DontCleanupReferences) == null)
		{
			activeTransaction.AddTag(new BasicTag(DontCleanupReferences));
		}
		DataItemDPBinding[] array = this.DPBindings().ToArray();
		foreach (DataItemDPBinding dataItemDPBinding in array)
		{
			if (dataItemDPBinding.Control.State == ContentState.Attached)
			{
				VirtualInstrument.BindingManager.ClearBindings(dataItemDPBinding.Control);
				dataItemDPBinding.Control.Remove();
			}
		}
		activeTransaction.Commit();
	}

	public static bool TryResolveDataItem(string name, IQualifiedScope scope, out DataItem dataItem)
	{
		dataItem = null;
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (scope == null)
		{
			return false;
		}
		IEnumerable<DataItem> source = from p in scope.Resolve(new QualifiedName(name))
			where p is DataItem
			select (DataItem)p;
		if (source.Count() != 1)
		{
			return false;
		}
		dataItem = source.First();
		return true;
	}

	public static ParameterCallDirection ParameterCallDirectionFromDirection(Direction dir)
	{
		ParameterCallDirection parameterCallDirection = ParameterCallDirection.None;
		switch (dir)
		{
		case Direction.Input:
			parameterCallDirection |= ParameterCallDirection.Input;
			break;
		case Direction.Output:
			parameterCallDirection |= ParameterCallDirection.Output;
			break;
		}
		return parameterCallDirection;
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
	}

	protected override void OnDeleting()
	{
		if (VirtualInstrument != null)
		{
			DataItemDPBinding[] array = this.DPBindings().ToArray();
			foreach (DataItemDPBinding dataItemDPBinding in array)
			{
				dataItemDPBinding.Control.RemoveBinding(dataItemDPBinding.PropertyIdentifier);
			}
		}
		DataAccessor[] array2 = DataAccessors.ToArray();
		foreach (DataAccessor dataAccessor in array2)
		{
			RemoveLinkedDataAccessor(dataAccessor);
			dataAccessor.Disconnect();
			dataAccessor.Delete();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "dataAccessor", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DataItem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "AddLinkedDataAccessor", Justification = "TODO")]
	internal void AddLinkedDataAccessor(DataAccessor dataAccessor)
	{
		if (dataAccessor.DataItem != this)
		{
			throw new InvalidOperationException("AddLinkedDataAccessor must be passed dataAccessor whose DataItem is this");
		}
		if (!_dataAccessors.Contains(dataAccessor))
		{
			_dataAccessors.Add(dataAccessor);
			TransactionRecruiter.EnlistCollectionItem(this, _dataAccessors, CollectionChangeTypes.Add, dataAccessor, TransactionHints.Semantic);
		}
	}

	internal bool RemoveLinkedDataAccessor(DataAccessor dataAccessor)
	{
		bool flag = _dataAccessors.Remove(dataAccessor);
		if (flag)
		{
			TransactionRecruiter.EnlistCollectionItem(this, _dataAccessors, CollectionChangeTypes.Remove, dataAccessor, TransactionHints.Semantic);
		}
		return flag;
	}

	private void UpdateCallDirection(ParameterCallDirection value)
	{
		bool isIn = IsIn;
		bool isInOrInOut = IsInOrInOut;
		bool isOut = IsOut;
		bool isOutOrInOut = IsOutOrInOut;
		bool forCall = ForCall;
		DataItemUsage usage = Usage;
		_callDirection = value;
		if (isIn != IsIn)
		{
			OnPropertyChanged("IsIn");
		}
		if (isInOrInOut != IsInOrInOut)
		{
			OnPropertyChanged("IsInOrInOut");
		}
		if (isOut != IsOut)
		{
			OnPropertyChanged("IsOut");
		}
		if (isOutOrInOut != IsOutOrInOut)
		{
			OnPropertyChanged("IsOutOrInOut");
		}
		if (forCall != ForCall)
		{
			OnPropertyChanged("ForCall");
		}
		if (usage != Usage)
		{
			OnPropertyChanged("Usage");
		}
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return new object[0];
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return new object[0];
	}

	public IDataType[] GetOptionalCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public IDataType[] GetRequiredCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		throw new NotImplementedException();
	}

	public void ResolveProperty(PropertyIdentifier property, object value)
	{
		if (property.Name.Equals("Name"))
		{
			Name = QualifiedName.Parse((string)value);
		}
	}

	public override string ToString()
	{
		return QualifiedName.ToStringOrDefault(Name);
	}
}
