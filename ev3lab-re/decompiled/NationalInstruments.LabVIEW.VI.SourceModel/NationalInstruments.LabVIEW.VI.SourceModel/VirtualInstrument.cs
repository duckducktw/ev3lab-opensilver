using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel.Data;
using NationalInstruments.LabVIEW.VI.SourceModel.Rules;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[Export(typeof(Definition))]
[Export(typeof(VirtualInstrument))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public sealed class VirtualInstrument : Definition, IModel, IMergeTarget, IMethodInfo, IMethodBase, IMemberInfo, IPartImportsSatisfiedNotification, IEditDataContext
{
	[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
	private class NameResolveInfo
	{
		public IPropertyResolver NameOwner { get; set; }

		public IQualifiedScope ResolvingScope { get; set; }

		public Func<string, string> Transform { get; set; }

		public string Placeholder { get; set; }

		public bool UseAsBase { get; set; }
	}

	internal enum LoadState
	{
		Typeless,
		Ready
	}

	public const string VIDocumentTypeIdentifier = "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument";

	public const string SemanticAnalysisTagName = "SemanticAnalysisTransaction";

	private MethodCallSignature _signature;

	private TypeFilteredCollection<DataItem, Element> _dataItems;

	private QualifiedName _iconName;

	private QualifiedName _geometryName;

	private ParameterGeometry _geoemetry;

	private string _loadedFromString;

	private Version _loadedFromVersion;

	public static readonly string DefaultDescription = string.Empty;

	private string _description = DefaultDescription;

	private bool _isTopLevel;

	private bool _isReentrant;

	private bool _isReserved;

	private TypelessXamlElement _typelessFrontPanel;

	private LoadState _frontPanelLoadState = LoadState.Ready;

	private TypelessXamlElement _typelessIcon;

	private LoadState _iconLoadState = LoadState.Ready;

	public FrontPanelBindingManager BindingManager { get; private set; }

	public string LoadedFromVersionString
	{
		get
		{
			return _loadedFromString;
		}
		internal set
		{
			_loadedFromString = value;
			if (!string.IsNullOrEmpty(_loadedFromString))
			{
				_loadedFromVersion = new Version(_loadedFromString);
			}
			else
			{
				_loadedFromVersion = new Version(0, 0);
			}
		}
	}

	public Version LoadedFromVersion => _loadedFromVersion;

	public bool IsTopLevel
	{
		get
		{
			return _isTopLevel;
		}
		set
		{
			if (IsTopLevel != value)
			{
				_isTopLevel = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsTopLevel", !value, value, (bool f, TransactionItemCallbackReason _) =>
				{
					_isTopLevel = f;
				}, TransactionHints.Visual);
			}
		}
	}

	public bool IsReentrant
	{
		get
		{
			return _isReentrant;
		}
		set
		{
			if (IsReentrant != value)
			{
				_isReentrant = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsReentrant", !value, value, (bool f, TransactionItemCallbackReason _) =>
				{
					_isReentrant = f;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool IsReserved
	{
		get
		{
			return _isReserved;
		}
		set
		{
			if (_isReserved != value)
			{
				_isReserved = value;
				OnPropertyChanged("IsReserved");
			}
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			if (Description != value)
			{
				string description = Description;
				_description = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Description", description, value, (string s, TransactionItemCallbackReason _) =>
				{
					_description = s;
				}, TransactionHints.None);
			}
		}
	}

	public MethodCallSignature Signature => _signature;

	[Import("VirtualInstrumentManhattanWiringBehavior")]
	public IWiringBehavior VIWiringBehavior { get; set; }

	[Import("X3ManhattanWiringBehavior", typeof(IWiringBehavior))]
	public IWiringBehavior X3WiringBehavior { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			if (File != null && File.Envoy != null)
			{
				return File.Envoy.QueryService<IWiringBehavior>().First();
			}
			if (Path.GetExtension(Name.ToString()) == ".ev3p")
			{
				return X3WiringBehavior;
			}
			return VIWiringBehavior;
		}
	}

	public IList<ModelBatchRule> ModelBatchRules
	{
		get
		{
			List<ModelBatchRule> list = new List<ModelBatchRule>();
			list.Add(new CoreBatchRule());
			list.Add(new ProxiedObjectBatchRule());
			list.Add(new VerticalGrowNodeBoundsRule());
			list.Add(new LoopBatchRule());
			list.Add(new CaseStructureBatchRule());
			list.Add(new FlatSequenceBatchRule());
			list.Add(new DataAccessorBatchRule());
			list.Add(new DataItemBatchRule());
			list.Add(new MethodCallBatchRule());
			list.Add(new VirtualInstrumentBatchRule());
			list.Add(new CommentBatchRule());
			list.Add(new WiringBatchRule());
			return list;
		}
	}

	public string ModelName => "VirtualInstrument";

	public IParameterInfo ReturnParameter => null;

	public IDataType ReturnType => null;

	public ICustomAttributeProvider ReturnTypeCustomAttributes => null;

	public MethodAttributes Attributes => MethodAttributes.Public | MethodAttributes.Static;

	public CallingConventions CallingConvention => CallingConventions.Any;

	public MethodBase CompiledMethod
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public bool ContainsGenericParameters => false;

	public bool IsAbstract => false;

	public bool IsAssembly => false;

	public bool IsCompiled => false;

	public bool IsConstructor => false;

	public bool IsFamily => false;

	public bool IsFamilyAndAssembly => false;

	public bool IsFamilyOrAssembly => false;

	public bool IsFinal => false;

	public bool IsGenericMethod => false;

	public bool IsGenericMethodDefinition => false;

	public bool IsHideBySig => false;

	public bool IsPrivate => false;

	public bool IsPublic => true;

	public bool IsSpecialName => false;

	public bool IsStatic => true;

	public bool IsVirtual => false;

	public bool IsVirtualInstrument => true;

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "TODO - Remove this suppression when this gets implemented")]
	public IDataType DeclaringType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public MemberTypes MemberType => MemberTypes.Method;

	public string MemberName => _signature.MethodName.ToString();

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "TODO - Remove suppression when this gets implemented")]
	public IDataType ReflectedType
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[Import]
	public ICompositionHost Host { get; set; }

	public QualifiedName IconName
	{
		get
		{
			return _iconName;
		}
		set
		{
			_iconName = value;
		}
	}

	public Icon Icon
	{
		get
		{
			return Children.OfType<Icon>().SingleOrDefault();
		}
		set
		{
			Icon icon = Children.OfType<Icon>().SingleOrDefault();
			if (icon != null)
			{
				Children.Remove(icon);
			}
			if (value != null)
			{
				Children.Add(value);
			}
		}
	}

	public QualifiedName GeometryName
	{
		get
		{
			return _geometryName;
		}
		set
		{
			_geometryName = value;
		}
	}

	public ParameterGeometry Geometry
	{
		get
		{
			return _geoemetry;
		}
		set
		{
			_geoemetry = value;
		}
	}

	public Namespace Namespace => (Namespace)Parent;

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "TODO")]
	public IList<DataItem> DataItems
	{
		get
		{
			if (_dataItems == null)
			{
				_dataItems = new TypeFilteredCollection<DataItem, Element>(Children);
			}
			return _dataItems;
		}
	}

	public IEnumerable<DataItem> Inputs => DataItems.Where((DataItem dataItem) => dataItem.IsInOrInOut);

	public IEnumerable<DataItem> Outputs => DataItems.Where((DataItem dataItem) => dataItem.IsOutOrInOut);

	internal TypelessXamlElement TypelessFrontPanel
	{
		get
		{
			return _typelessFrontPanel;
		}
		set
		{
			_typelessFrontPanel = value;
			_frontPanelLoadState = LoadState.Typeless;
			InitializeIconAndPanel();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
	public TypelessXamlElement TypelessIcon
	{
		get
		{
			return _typelessIcon;
		}
		set
		{
			_typelessIcon = value;
			_iconLoadState = LoadState.Typeless;
			InitializeIconAndPanel();
		}
	}

	public FrontPanel FrontPanel
	{
		get
		{
			return Children.OfType<FrontPanel>().SingleOrDefault();
		}
		set
		{
			FrontPanel frontPanel = Children.OfType<FrontPanel>().SingleOrDefault();
			if (frontPanel != null)
			{
				Children.Remove(frontPanel);
			}
			if (value != null)
			{
				Children.Add(value);
			}
		}
	}

	public BlockDiagram BlockDiagram
	{
		get
		{
			return Children.OfType<BlockDiagram>().SingleOrDefault();
		}
		set
		{
			BlockDiagram blockDiagram = Children.OfType<BlockDiagram>().SingleOrDefault();
			if (blockDiagram != null)
			{
				Children.Remove(blockDiagram);
			}
			Children.Add(value);
		}
	}

	public bool? IsSemanticallyValid { get; set; }

	IEnumerable<string> IEditDataContext.PropertyNames => DataItems.Select((DataItem dataItem) => dataItem.CompiledName);

	public VirtualInstrument()
	{
		InitializeDiagram();
		IconName = new QualifiedName("DefaultIcon");
		GeometryName = new QualifiedName("One");
		_signature = new MethodCallSignature();
		UpdateSignatureMethodName();
		IsSemanticallyValid = null;
		LoadedFromVersionString = "1.0.2.0";
		BindingManager = new FrontPanelBindingManager(this);
	}

	private void InitializeDiagram()
	{
		BlockDiagram = new BlockDiagram();
	}

	private void TransactionManager_TransactionStateChanged(object sender, TransactionEventArgs e)
	{
		if ((from t in e.Transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is VirtualInstrument && t.PropertyName == "Signature"
			select t).Any() && (from t in e.Transactions.OfType<PropertyTransactionItem>()
			where t.TargetElement is DataItem && (t.PropertyName == "CallIndex" || t.PropertyName == "CallDirection")
			select t).Any())
		{
			TransactionManager.DiscardCommittedTransactionsThroughTransaction(e.TransactionInfo as ICompletedTransaction);
		}
	}

	private void InitializeIconAndPanel()
	{
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		if (!Host.CheckAccess())
		{
			return;
		}
		if (FrontPanel == null)
		{
			FrontPanel = Host.GetExportedValue<XamlElementFactory>().FromType(typeof(FrontPanelCanvas), createProxiedObject: false, new object[0]) as FrontPanel;
			FrontPanel.SetValueProperty(new PropertyIdentifier("CanSnapToObjects", typeof(DesignerSurfaceProperties)), true, useTransactions: false);
			FrontPanel.SetValueProperty(new PropertyIdentifier("SnapToObjects", typeof(DesignerSurfaceProperties)), PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelSnapToObjects", defaultValue: true), useTransactions: false);
			FrontPanel.SetValueProperty(new PropertyIdentifier("ShowSnaplines", typeof(DesignerSurfaceProperties)), PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelShowSnaplines", defaultValue: true), useTransactions: false);
			FrontPanel.SetValueProperty(new PropertyIdentifier("ShowControlAdorners", typeof(DesignerSurfaceProperties)), PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "PanelShowAdorners", defaultValue: true), useTransactions: false);
			FrontPanel.SetValueProperty(PropertyIdentifier.Width, PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "DefaultPanelWidth", 640.0), useTransactions: false);
			FrontPanel.SetValueProperty(PropertyIdentifier.Height, PreferencesHelper.GetPreference(typeof(FrontPanelCanvas), "DefaultPanelHeight", 480.0), useTransactions: false);
			FrontPanel.SetValueProperty(new PropertyIdentifier("SnapToGridSize", typeof(DesignerSurfaceProperties)), (object)new Size(1.0, 1.0), useTransactions: false);
		}
		Icon icon;
		if (Icon == null)
		{
			icon = Host.CompositionContainer.CreateInstance<Icon>();
			icon.InitIconCanvas(Host);
			if (_iconLoadState == LoadState.Ready)
			{
				Icon = icon;
			}
		}
		else
		{
			icon = Icon;
		}
		if (_iconLoadState != LoadState.Ready)
		{
			icon.CreateCanvasFromTypeless(TypelessIcon);
			if (_loadedFromVersion.CompareTo(new Version("1.0.0.358")) >= 0 || icon.IconCanvasProxy.Children.Count > 0)
			{
				icon.IsDefault = false;
			}
			_iconLoadState = LoadState.Ready;
			Icon = icon;
		}
		if (Icon.IsDefault)
		{
			Icon.ResetToDefault();
		}
		if (_frontPanelLoadState != LoadState.Typeless)
		{
			return;
		}
		TypelessToPureModelVisitor exportedValue = Host.CompositionContainer.GetExportedValue<TypelessToPureModelVisitor>();
		exportedValue.TopLevelProxy = FrontPanel;
		exportedValue.TransformTypelessRoot(TypelessFrontPanel);
		_frontPanelLoadState = LoadState.Ready;
		FrontPanelBindingExpressionVisitor.VisitXamlElement(FrontPanel);
		Dictionary<string, FrontPanelModelElement> dictionary = new Dictionary<string, FrontPanelModelElement>();
		List<FrontPanelModelElement> list = FrontPanel.GetSelfAndDescendantsBreadthFirst(null).OfType<FrontPanelModelElement>().ToList();
		foreach (FrontPanelModelElement item in list)
		{
			if (!string.IsNullOrEmpty(item.Name.Leaf))
			{
				dictionary.Add(item.XamlName, item);
			}
		}
		foreach (FrontPanelModelElement item2 in list)
		{
			item2.OnFrontPanelLoaded(dictionary);
		}
	}

	internal bool UpdateSignatureMethodName()
	{
		bool result = false;
		if (_signature.MethodName != this.MakeAbsoluteQualifiedName())
		{
			_signature.MethodName = this.MakeAbsoluteQualifiedName();
			result = true;
		}
		return result;
	}

	internal void UpdateSignature()
	{
		MethodCallSignature signature = _signature;
		_signature = new MethodCallSignature(_signature.MethodName.ToString(), _signature.IconName, _signature.GeometryName);
		bool flag = UpdateSignatureMethodName();
		foreach (DataItem dataItem in DataItems)
		{
			dataItem.EnsureCallState();
			flag = true;
		}
		if (flag)
		{
			TransactionRecruiter.EnlistPropertyItem(this, "Signature", signature, _signature, (MethodCallSignature val, TransactionItemCallbackReason _) =>
			{
				_signature = val;
			}, TransactionHints.None);
			TransactionRecruiter.EnlistPropertyChanged(this, "Inputs");
			TransactionRecruiter.EnlistPropertyChanged(this, "Outputs");
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitVirtualInstrument(this);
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

	public IModelGenerator CreateGenerator()
	{
		return File.Host.CreateInstance<VirtualInstrumentGenerator>();
	}

	public MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge)
	{
		Children.AddRange(toMerge);
		MergeResult mergeResult = new MergeResult();
		mergeResult.ElementsAdded = toMerge.ToList();
		return mergeResult;
	}

	public IMethodInfo GetBaseDefinition()
	{
		return null;
	}

	public IMethodInfo GetGenericMethodDefinition()
	{
		return null;
	}

	public IMethodInfo MakeGenericMethod(params IDataType[] typeArguments)
	{
		return null;
	}

	public IDataType[] GetGenericArguments()
	{
		return null;
	}

	public MethodImplAttributes GetMethodImplementationFlags()
	{
		return MethodImplAttributes.IL;
	}

	public IParameterInfo[] GetParameters()
	{
		return GetParameterDataItems().Cast<IParameterInfo>().ToArray();
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return new object[0];
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return new object[0];
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		throw new NotImplementedException();
	}

	public void OnImportsSatisfied()
	{
		InitializeIconAndPanel();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IList<DataItem> GetParameterDataItems()
	{
		return (from di in DataItems
			where di.ForCall
			orderby di.Position
			orderby di.IsOut
			select di).ToList();
	}

	protected override void OnSourceFileBackgroundLoadComplete()
	{
		base.OnSourceFileBackgroundLoadComplete();
		InitializeIconAndPanel();
		InitializeDataItemDefaultValuesFromXaml();
	}

	internal void InitializeDataItemDefaultValuesFromXaml()
	{
		if (!Host.CheckAccess())
		{
			return;
		}
		List<DataItem> list = DataItems.Where((DataItem dataItem) => dataItem.DefaultValueForDeferredLoad != null).ToList();
		TypelessToPureModelVisitor exportedValue = Host.CompositionContainer.GetExportedValue<TypelessToPureModelVisitor>();
		foreach (DataItem item in list)
		{
			DataItemDefaultValueInfo defaultValueForDeferredLoad = item.DefaultValueForDeferredLoad;
			switch (defaultValueForDeferredLoad.Format)
			{
			case DataItemDefaultValueFormat.Inline:
			{
				object obj3 = exportedValue.ConvertValue(defaultValueForDeferredLoad.ValueString, item.DataType.CompiledType);
				if (obj3 != null)
				{
					object currentValue2 = (item.DefaultValue = obj3);
					item.CurrentValue = currentValue2;
				}
				break;
			}
			case DataItemDefaultValueFormat.NestedXaml:
			{
				object obj = XamlReader.Load(defaultValueForDeferredLoad.ValueString);
				object currentValue = (item.DefaultValue = obj);
				item.CurrentValue = currentValue;
				break;
			}
			}
			item.DefaultValueForDeferredLoad = null;
		}
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		RuleRegistrar.RegisterTouchRule(typeof(VirtualInstrumentTouchRule), this);
		TransactionManager.TransactionStateChanged += TransactionManager_TransactionStateChanged;
	}

	protected override void OnDetach(ContentState oldState)
	{
		base.OnDetach(oldState);
		TransactionManager.TransactionStateChanged -= TransactionManager_TransactionStateChanged;
	}

	public void GiveXamlElementUniqueName(XamlElement proxy, IQualifiedScope scope)
	{
		if (proxy.Name == QualifiedName.Empty)
		{
			PropertyIdentifier propertyIdentifier = new PropertyIdentifier("BaseName", typeof(DesignerNodeProperties));
			string text = (proxy.IsValuePropertySet(propertyIdentifier) ? ((string)proxy.GetValueProperty(propertyIdentifier)) : string.Empty);
			string text2 = text;
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text;
				proxy.ClearValueProperty(propertyIdentifier);
			}
			else
			{
				text2 = proxy.ReflectedType.Name;
			}
			DataItem dataItem = proxy.GetDefaultPropertyDataItem();
			QualifiedName qualifiedName = new QualifiedName(text2);
			if (this.Resolve(qualifiedName).Any((IQualifiedObject d) => d != dataItem) || FrontPanel.Resolve(qualifiedName).Any((IQualifiedObject f) => f != proxy))
			{
				qualifiedName = new QualifiedName(new IQualifiedScope[2] { this, scope }.GetUniqueName(text2));
			}
			proxy.Name = qualifiedName;
		}
	}

	public override string ToString()
	{
		return Name.ToString();
	}

	public DataItem GetDataItem(string name)
	{
		return DataItems.FirstOrDefault((DataItem d) => QualifiedName.ToStringOrDefault(d.Name) == name);
	}

	public static VirtualInstrument GetVirtualInstrument(Element child)
	{
		if (child == null)
		{
			return null;
		}
		return child.GetLogicalAncestors().OfType<VirtualInstrument>().FirstOrDefault();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEditDataContext GetCurrentDataSet()
	{
		return new VICurrentDataSet(this);
	}

	IDataType IEditDataContext.GetPropertyType(string propertyName)
	{
		return DataItems.Find((DataItem d) => d.CompiledName == propertyName)?.GetBindingType();
	}

	object IEditDataContext.GetPropertyValue(string propertyName)
	{
		return DataItems.Find((DataItem d) => d.CompiledName == propertyName)?.DefaultValue;
	}

	void IEditDataContext.SetPropertyValue(string propertyName, object value)
	{
		DataItem dataItem = DataItems.Find((DataItem d) => d.CompiledName == propertyName);
		if (dataItem != null)
		{
			dataItem.DefaultValue = DataServices.ConvertData(value, dataItem.GetBindingType());
		}
	}
}
