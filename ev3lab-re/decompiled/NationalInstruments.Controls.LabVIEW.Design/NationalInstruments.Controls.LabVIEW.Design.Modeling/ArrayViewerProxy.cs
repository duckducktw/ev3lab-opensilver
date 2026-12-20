using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Controls.LabVIEW.Design.Adorners;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.ArrayViewer")]
public class ArrayViewerProxy : FrontPanelModelElement, IDesignerParent, IProvidePropertyBindingBehavior
{
	private class ArrayViewerPropertyTypeModerator : IPropertyTypeModerator
	{
		private readonly Type _elementType;

		private readonly int _numDimensions;

		private readonly Type _arrayType;

		private readonly IPropertyTypeModerator _elementModerator;

		private readonly string _elementDefaultPropertyName;

		public ArrayViewerPropertyTypeModerator(Type elementType, int numDimensions, IProvidePropertyBindingBehavior elementBehavior, string elementDefaultPropertyName)
		{
			_elementType = elementType;
			_numDimensions = numDimensions;
			_arrayType = ((numDimensions == 1) ? elementType.MakeArrayType() : elementType.MakeArrayType(numDimensions));
			_elementModerator = elementBehavior?.CreateModerator();
			_elementDefaultPropertyName = elementDefaultPropertyName;
		}

		public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
		{
			if (propertyName.Equals("Value"))
			{
				if (_elementModerator != null)
				{
					PropertyBindingBehavior preferredBehavior = _elementModerator.GetPreferredBehavior(_elementDefaultPropertyName);
					if (preferredBehavior != null)
					{
						return new PropertyBindingBehavior((_numDimensions == 1) ? preferredBehavior.DataType.MakeArrayType() : preferredBehavior.DataType.MakeArrayType(_numDimensions), preferredBehavior.AdaptOnDiagram);
					}
					return new PropertyBindingBehavior(_arrayType);
				}
				return new PropertyBindingBehavior(_arrayType);
			}
			return null;
		}

		public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior behavior)
		{
			if (propertyName == "Value")
			{
				Type dataType = behavior.DataType;
				if (!dataType.IsArray || behavior.BufferSize > 1)
				{
					return PropertyTypeCompatibility.IsNotCompatible;
				}
				if ((object)_arrayType == dataType)
				{
					return PropertyTypeCompatibility.IsCompatible;
				}
				if (_elementModerator != null)
				{
					PropertyBindingBehavior newBehavior = new PropertyBindingBehavior(dataType.GetElementType(), behavior.AdaptOnDiagram);
					PropertyTypeCompatibility propertyTypeCompatibility = _elementModerator.IsCompatibleBehavior(_elementDefaultPropertyName, newBehavior);
					if (propertyTypeCompatibility != PropertyTypeCompatibility.UseCurrentPropertyType)
					{
						return propertyTypeCompatibility;
					}
				}
				return PropertyTypeCompatibility.IsNotCompatible;
			}
			return PropertyTypeCompatibility.UseCurrentPropertyType;
		}

		public IEnumerable<string> GetEntangledProperties(string propertyName)
		{
			return null;
		}

		public Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName)
		{
			throw new NotSupportedException("This controls supports no entangled properties.");
		}

		public string GetDefaultProperty()
		{
			return "Value";
		}
	}

	private static readonly IDataType _voidArrayType = BuiltinDataType.FromType(typeof(Array));

	private static readonly PropertyIdentifier _elementTemplateIdentifier = new PropertyIdentifier("ElementTemplate");

	private static readonly PropertyIdentifier _elementDefaultIdentifier = new PropertyIdentifier("ElementDefaultValueProvider");

	private static readonly PropertyIdentifier _arrayDataIdentifier = new PropertyIdentifier("ArrayData");

	private static readonly PropertyIdentifier _arrayRankIdentifier = new PropertyIdentifier("ArrayRank");

	private static readonly PropertyIdentifier _elementTypeIdentifier = new PropertyIdentifier("ElementType");

	private static readonly PropertyIdentifier _selectableIdentifier = new PropertyIdentifier("SelectableTemplate", typeof(DesignerNodeProperties));

	private static readonly PropertyIdentifier _microsoftPropertyIdentifier = new PropertyIdentifier("Row", typeof(Grid));

	private static readonly PropertyIdentifier _visibleRowsIdentifier = new PropertyIdentifier("VisibleRows");

	private static readonly PropertyIdentifier _visibleColumnsIdentifier = new PropertyIdentifier("VisibleColumns");

	private static readonly PropertyIdentifier _orientationIdentifier = new PropertyIdentifier("Orientation");

	private static readonly PropertyIdentifier _valueIdentifier = new PropertyIdentifier("Value");

	private ArrayViewerProxyDefaultElementTemplateProvider _defaultElementTemplateProvider;

	private int _numDimensions = 1;

	private Type _elementType = typeof(void);

	private string _elementDefaultPropertyName = "Value";

	private DataTemplateRefresher _refresher;

	private static readonly PropertyIdentifier _contextIdIdentifier = new PropertyIdentifier("ContextID", typeof(DataTemplateProxy));

	private readonly WeakReference _lastReparentingInfo = new WeakReference(null);

	public override bool Resizable => false;

	public int NumDimensions
	{
		get
		{
			return (int)GetValueProperty(_arrayRankIdentifier);
		}
		set
		{
			int numDimensions = NumDimensions;
			if (numDimensions != value)
			{
				value.Verify(value > 0, (string param0) =>
				{
					throw new ArgumentException("value out of range");
				}, "value");
				_numDimensions = value;
				SetArrayType(ElementType, value);
			}
		}
	}

	public Type ElementType
	{
		get
		{
			return (Type)GetValueProperty(_elementTypeIdentifier);
		}
		set
		{
			if ((object)value != ElementType)
			{
				value.VerifyArgumentIsNotNull("value");
				_elementType = value;
				SetArrayType(value, NumDimensions);
			}
		}
	}

	private DataTemplate ElementTemplate
	{
		get
		{
			object propertyExpression = GetPropertyExpression(_elementTemplateIdentifier);
			if (propertyExpression is ModelExpression { Model: not null } modelExpression && !modelExpression.Model.IsPureModel && TryGetValueProperty<DataTemplate>(_elementTemplateIdentifier, out var value))
			{
				return value;
			}
			return null;
		}
	}

	internal DataTemplateProxy ElementTemplateProxy
	{
		get
		{
			object propertyExpression = GetPropertyExpression(_elementTemplateIdentifier);
			if (propertyExpression is ModelExpression)
			{
				XamlElement referenceProperty = GetReferenceProperty(_elementTemplateIdentifier);
				return referenceProperty as DataTemplateProxy;
			}
			return null;
		}
	}

	public XamlElement ElementVisual => ElementTemplateProxy?.VisualTree;

	public bool BadArraySpec => (object)(Type)GetValueProperty(_elementTypeIdentifier) == typeof(void);

	public bool ShowStandardSelectionAdorner => true;

	public ReparentingStyle ReparentingStyle => ReparentingStyle.OnDrop;

	public ArrayViewerProxy()
	{
		_defaultElementTemplateProvider = new ArrayViewerProxyDefaultElementTemplateProvider();
		_refresher = new DataTemplateRefresher(this, _elementTemplateIdentifier);
	}

	protected override void OnViewAdded(ProxiedElementEntry entry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.OnViewAdded(entry);
		if (entry.ProxiedElement is ArrayViewer arrayViewer)
		{
			((FrameworkElement)arrayViewer).Loaded += OnViewLoaded;
			if (GetValueProperty(_elementTemplateIdentifier) == null)
			{
				arrayViewer.ElementTemplate = _defaultElementTemplateProvider.DataTemplate;
			}
			else if (Children.Count == 0)
			{
				Children.Add(ElementTemplateProxy);
			}
		}
	}

	protected override void OnViewRemoved(ProxiedElementEntry entry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.OnViewRemoved(entry);
		if (entry.ProxiedElement is ArrayViewer arrayViewer)
		{
			((FrameworkElement)arrayViewer).Loaded -= OnViewLoaded;
		}
	}

	private void OnViewLoaded(object sender, RoutedEventArgs e)
	{
		((Control)(ArrayViewer)sender).ApplyTemplate();
	}

	private void SetArrayType(Type elementType, int dimensions)
	{
		if (!UpdateArrayTerminal(elementType, dimensions) || (object)elementType == typeof(void))
		{
			SetValueProperty(_valueIdentifier, null);
		}
		SetValueProperty(_elementTypeIdentifier, elementType);
		SetValueProperty(_arrayRankIdentifier, dimensions);
	}

	internal void RefreshElementTemplate()
	{
		DataTemplate elementTemplate = ElementTemplate;
		if (elementTemplate != null)
		{
			foreach (ArrayViewer proxiedObject in ProxiedObjects)
			{
				proxiedObject.ElementTemplate = elementTemplate;
			}
		}
		bool? flag = IsControl();
		if (flag.HasValue)
		{
			bool toIndicator = !flag.Value;
			FrontPanelHelpers.ChangeParameterDirection(this, toIndicator);
		}
	}

	internal void SetupElement(XamlElement childElement)
	{
		Type elementType = ((!childElement.TryGetDefaultDependencyProperty(out var info)) ? typeof(void) : info.PropertyType);
		SetArrayType(elementType, _numDimensions);
		RemoveElementFromDiagram(childElement);
		CreateElementDataTemplate(childElement);
		RefreshElementTemplate();
		SetValueProperty(PropertyIdentifier.Width, double.NaN);
		SetValueProperty(PropertyIdentifier.Height, double.NaN);
	}

	private void RemoveElementFromDiagram(XamlElement visualTree)
	{
		VirtualInstrument.GetVirtualInstrument(this)?.BindingManager.ClearBindings(visualTree);
	}

	private void CreateElementDataTemplate(XamlElement visualTree)
	{
		visualTree.SetValueProperty(_microsoftPropertyIdentifier, 0);
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		DataTemplateProxy dataTemplateProxy = (DataTemplateProxy)exportedValue.FromType(typeof(DataTemplate), new object[0]);
		_refresher.DataTemplateProxy = dataTemplateProxy;
		SetValueProperty(_elementTemplateIdentifier, dataTemplateProxy);
		Children.Add(dataTemplateProxy);
		dataTemplateProxy.VisualTree = visualTree;
		_elementDefaultPropertyName = null;
		if (visualTree.TryGetDefaultDependencyProperty(out var info))
		{
			_elementDefaultPropertyName = info.PropertyName.Name;
		}
		VirtualInstrument.GetVirtualInstrument(visualTree)?.BindingManager.ClearBindings(visualTree);
		if (_elementDefaultPropertyName != null)
		{
			BindingExpression expression = new BindingExpression(null, "Value");
			visualTree.SetPropertyFromPropertyExpression(info.PropertyName, expression, useTransactions: true);
		}
	}

	internal void RemoveElement()
	{
		XamlElement elementVisual = ElementVisual;
		if (elementVisual != null)
		{
			if (_elementDefaultPropertyName != null)
			{
				elementVisual.ClearValueProperty(new PropertyIdentifier(_elementDefaultPropertyName));
			}
			elementVisual.Remove();
		}
		Children.Clear();
		SetValueProperty(_elementTemplateIdentifier, null);
		foreach (ArrayViewer proxiedObject in ProxiedObjects)
		{
			proxiedObject.ElementTemplate = _defaultElementTemplateProvider.DataTemplate;
		}
		SetArrayType(typeof(void), NumDimensions);
		SetValueProperty(_visibleRowsIdentifier, 1);
		SetValueProperty(_visibleColumnsIdentifier, 1);
	}

	public void ReplaceElementWithType(Type newControlType)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		ArrayViewerProxy arrayViewerProxy = Host.GetExportedValue<XamlElementFactory>().FromXamlElement(this, ReflectedType, new object[0]) as ArrayViewerProxy;
		XamlElement xamlElement = Host.GetExportedValue<XamlElementFactory>().FromXamlElement(ElementVisual, newControlType, new object[0]);
		xamlElement.ClearValueProperty(_contextIdIdentifier);
		List<DataItemBinding> bindings = this.BoundProperties().ToList();
		virtualInstrument.BindingManager.ClearBindings(this);
		arrayViewerProxy.SetupElement(xamlElement);
		Replace(arrayViewerProxy);
		ElementVisual.UpdateDataItemsAfterReplace(Enumerable.Empty<DataItemBinding>(), xamlElement, "Value", virtualInstrument);
		this.UpdateDataItemsAfterReplace(bindings, arrayViewerProxy, "Value", virtualInstrument);
	}

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		if (propIdent.Name == "ArrayRank" && useTransactions && !UpdateArrayTerminal(ElementType, (int)value))
		{
			SetValueProperty(_valueIdentifier, null);
		}
		base.SetValueProperty(propIdent, value, useTransactions);
	}

	internal void RevertElementValueChange()
	{
		object newValue = ((ArrayViewer)ProxiedObject).Value;
		object oldValue = null;
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		if (virtualInstrument != null)
		{
			DataItemBinding dataItemBinding = this.BoundProperties().FirstOrDefault((DataItemBinding t) => t.Property == _valueIdentifier);
			if (dataItemBinding != null)
			{
				DataItem dataItem = dataItemBinding.DataItem;
				oldValue = dataItem.CurrentValue;
			}
		}
		TransactionRecruiter.EnlistPropertyItem(this, _valueIdentifier.Name, oldValue, newValue, (object v, TransactionItemCallbackReason r) =>
		{
			SetValueProperty(_valueIdentifier, newValue, useTransactions: false);
		}, TransactionHints.None);
	}

	internal bool UpdateArrayTerminal(Type elementType, int numDimensions)
	{
		bool result = false;
		IDataType dataType = BuiltinDataType.FromType(elementType);
		IDataType dataType2 = dataType.MakeArrayDataType(numDimensions);
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		if (virtualInstrument != null)
		{
			DataItemBinding dataItemBinding = this.BoundProperties().FirstOrDefault((DataItemBinding t) => t.Property == _valueIdentifier);
			if (dataItemBinding != null)
			{
				DataItem dataItem = dataItemBinding.DataItem;
				if (dataItem != null)
				{
					result = true;
					if ((object)elementType == typeof(void))
					{
						dataItem.DefaultValue = null;
					}
					dataItem.AdaptToDiagramType = false;
					dataItem.DataType = dataType2;
					if (dataItem.DefaultValue == null && (object)elementType != typeof(void))
					{
						dataItem.DefaultValue = dataType2.CreateDefaultValue();
					}
				}
			}
		}
		return result;
	}

	protected override void OnPropertyPushed(ProxiedElementEntry entry, PropertyIdentifier identifier, object value)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		if (identifier == _elementTemplateIdentifier)
		{
			ArrayViewer arrayViewer = (ArrayViewer)entry.ProxiedElement;
			DataTemplate val = (DataTemplate)value;
			DataTemplate val2 = val;
			if (val == null)
			{
				val2 = _defaultElementTemplateProvider.DataTemplate;
			}
			DataTemplate elementTemplate = val2;
			arrayViewer.ElementTemplate = elementTemplate;
		}
	}

	protected override PropertyExpression CreatePropertyExpression(PropertyIdentifier propIdent, object value)
	{
		if (propIdent == _arrayRankIdentifier)
		{
			_numDimensions = (value as int?) ?? 1;
		}
		else if (propIdent == _elementTypeIdentifier)
		{
			_elementType = value as Type;
		}
		if (propIdent == _elementTemplateIdentifier)
		{
			_refresher.DataTemplateProxy = value as DataTemplateProxy;
		}
		else if (propIdent.Name == "FontSize" || propIdent.Name == "Foreground")
		{
			foreach (ArrayViewer proxiedObject in ProxiedObjects)
			{
				((DependencyObject)proxiedObject).ClearValue(Control.TemplateProperty);
			}
		}
		return base.CreatePropertyExpression(propIdent, value);
	}

	public override object GetValueProperty(PropertyIdentifier propIdent)
	{
		object valueProperty = base.GetValueProperty(propIdent);
		if (propIdent == _elementTemplateIdentifier && object.ReferenceEquals(valueProperty, _defaultElementTemplateProvider.DataTemplate))
		{
			return null;
		}
		return valueProperty;
	}

	public override bool? IsControl()
	{
		if (ElementVisual != null)
		{
			return ((FrontPanelModelElement)ElementVisual).IsControl();
		}
		return null;
	}

	public override bool SwitchControlAndIndicator(bool toIndicator)
	{
		bool? flag = false;
		if (ElementVisual != null)
		{
			flag = ((FrontPanelModelElement)ElementVisual).IsControl() == false;
		}
		bool? flag2 = flag;
		if (flag2 != true || !flag2.HasValue || toIndicator)
		{
			bool? flag3 = flag;
			if (flag3 == true || !flag3.HasValue || !toIndicator)
			{
				return false;
			}
		}
		return FrontPanelHelpers.SwitchControlAndIndicator((FrontPanelModelElement)ElementVisual, toIndicator);
	}

	public override IDataType GetPropertyIDataType(PropertyIdentifier property)
	{
		if (property.Name == "Value")
		{
			return BuiltinDataType.FromType(ElementType).MakeArrayDataType((int)GetValueProperty(_arrayRankIdentifier));
		}
		return base.GetPropertyIDataType(property);
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public void Deselect()
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		Collection<Adorner> collection = new Collection<Adorner>();
		if (ProxiedObject is ArrayViewer adornedElement)
		{
			Adorner item = new ArrayGrowAdorner(adornedElement);
			collection.Add(item);
		}
		return collection;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return new Collection<Adorner>();
	}

	private static bool IsLabel(Element element)
	{
		Element element2 = ((!(element is FrontPanelModelElement frontPanelModelElement)) ? null : frontPanelModelElement.GetOwnerElement());
		return element2 != null;
	}

	private static ReparentingInformation GetReparentingInfo(IEnumerable<ReparentingInformation> infos)
	{
		ReparentingInformation[] array = infos.Where((ReparentingInformation info) => !IsLabel(info.Element)).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}

	public void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (CanAddChildren(infos))
		{
			ReparentingInformation reparentingInfo = GetReparentingInfo(infos);
			SetupElement((XamlElement)reparentingInfo.Element);
		}
	}

	public bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		ReparentingInformation reparentingInfo = GetReparentingInfo(infos);
		if (reparentingInfo == null || object.ReferenceEquals(reparentingInfo, _lastReparentingInfo.Target))
		{
			return false;
		}
		object valueProperty = GetValueProperty(_elementTemplateIdentifier);
		DataTemplate val = (DataTemplate)((valueProperty is DataTemplate) ? valueProperty : null);
		if ((val == null || object.ReferenceEquals(val, _defaultElementTemplateProvider.DataTemplate)) && reparentingInfo.Element is XamlElement xamlElement)
		{
			if ((object)xamlElement.ReflectedType == typeof(LVTabControl) || (object)xamlElement.ReflectedType == typeof(ListBox) || typeof(GraphControl).IsAssignableFrom(xamlElement.ReflectedType))
			{
				return false;
			}
			if (xamlElement.TryGetDefaultDependencyProperty(out var info))
			{
				IDataType propertyIDataType = xamlElement.GetPropertyIDataType(info.PropertyName);
				return propertyIDataType != null && !propertyIDataType.IsArray;
			}
		}
		return false;
	}

	public bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (CanRemoveChildren(infos))
		{
			RemoveElement();
			ReparentingInformation reparentingInformation = infos.First();
			_lastReparentingInfo.Target = reparentingInformation;
			reparentingInformation.MovementContext.CanRevertLastMovement = false;
		}
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
	}

	public IPropertyTypeModerator CreateModerator()
	{
		IProvidePropertyBindingBehavior elementBehavior = ElementVisual as IProvidePropertyBindingBehavior;
		return new ArrayViewerPropertyTypeModerator(_elementType, _numDimensions, elementBehavior, _elementDefaultPropertyName);
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}
}
