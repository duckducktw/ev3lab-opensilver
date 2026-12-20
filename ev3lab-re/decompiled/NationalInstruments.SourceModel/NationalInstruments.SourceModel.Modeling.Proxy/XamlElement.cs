using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class XamlElement : Content, IPropertyEdit, INotifyPropertyChanged, INameable, IQualifiedObject, IPropertyResolver, IEditingElementPropertyDiscriminator
{
	[SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "TODO")]
	private class DelayedPropertyEntry
	{
		public PropertyIdentifier Identifier { get; set; }

		public object Value { get; set; }

		public bool FavorDependencyProperty { get; set; }
	}

	internal class DeferredEditingElement
	{
		private FrameworkElement _proxiedElement;

		private XamlElement _model;

		internal DeferredEditingElement(XamlElement model, FrameworkElement proxiedObject)
		{
			_model = model;
			_proxiedElement = proxiedObject;
			proxiedObject.LayoutUpdated += HandleLayoutUpdated;
		}

		private void HandleLayoutUpdated(object sender, EventArgs e)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			Grid editingElement = (Grid)VisualTreeWalker.GetParent((DependencyObject)(object)_proxiedElement);
			_model.UpdateEditingElement(_proxiedElement, (DependencyObject)(object)editingElement);
			_proxiedElement.LayoutUpdated -= HandleLayoutUpdated;
		}
	}

	private static readonly Regex _xamlNameRegex = new Regex("^[A-Za-z_][A-Za-z_0-9]*$");

	private readonly Dictionary<PropertyIdentifier, PropertyExpression> _setProperties = new Dictionary<PropertyIdentifier, PropertyExpression>();

	private Type _receivedType;

	private XamlElement _owningProxy;

	private EmbeddedQualifiedObject _nameHelper;

	private string _xamlName;

	private bool _pendingInvalidateArrange;

	public override IModel Model
	{
		get
		{
			Element element = OwningXamlElement ?? Parent;
			IModel model = element as IModel;
			if (element != null)
			{
				return model ?? element.Model;
			}
			return null;
		}
	}

	[Todo("Ben Leedom", "Need to ditch _owningProxy and set up property-owner relationships via parent-child.")]
	public XamlElement OwningXamlElement
	{
		get
		{
			return _owningProxy;
		}
		protected internal set
		{
			_owningProxy = value;
			ITransactionRecruiter transactionRecruiter = ReleaseUnattachedRecruiter();
			if (transactionRecruiter != null)
			{
				_owningProxy.TransactionRecruiter.MergeRecruiter(transactionRecruiter);
			}
		}
	}

	internal Type ReceivedType
	{
		get
		{
			return _receivedType;
		}
		set
		{
			_receivedType = value;
		}
	}

	public ICompositionHost Host { get; set; }

	internal XamlElementFactory Factory { get; set; }

	public override ITransactionRecruiter TransactionRecruiter
	{
		get
		{
			if (_owningProxy != null)
			{
				return _owningProxy.TransactionRecruiter;
			}
			if (Parent != null)
			{
				return Parent.TransactionRecruiter;
			}
			return base.TransactionRecruiter;
		}
	}

	public override ITransactionManager TransactionManager
	{
		get
		{
			if (_owningProxy != null)
			{
				return _owningProxy.TransactionManager;
			}
			if (Parent != null)
			{
				return Parent.TransactionManager;
			}
			return null;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public IProxiedObjectManager ProxiedObjectManager { get; internal set; }

	[Obsolete("The ProxiedObject property is no longer supported.")]
	public virtual object ProxiedObject => ProxiedObjects.FirstOrDefault();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected internal IEnumerable<object> ProxiedObjects => ProxiedObjectManager.ProxiedEntries.Select((ProxiedElementEntry e) => e.ProxiedElement);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected internal IEnumerable<ProxiedElementEntry> ProxiedEntries => ProxiedObjectManager.ProxiedEntries;

	public bool IsPureModel => !ProxiedObjectManager.ProxiedEntries.Any();

	internal virtual string ElementName
	{
		get
		{
			return ReflectedType.Name;
		}
		set
		{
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
			string text = MakeValidIdentifier(value.ToString());
			if (string.IsNullOrEmpty(text))
			{
				text = ReflectedType.Name;
			}
			if (XamlScope != null)
			{
				text = XamlScope.MakeUniqueName(text);
			}
			if (_nameHelper.Name != value)
			{
				SetQualifiedName(value);
				SetXamlName(text);
			}
		}
	}

	public string XamlName
	{
		get
		{
			return _xamlName;
		}
		set
		{
			if (IsValidXamlName(value))
			{
				SetXamlName(value);
				SetQualifiedName(new QualifiedName(value));
				return;
			}
			throw new ArgumentException("Argument must be a valid XAML identifier.");
		}
	}

	public IQualifiedScope ParentScope => _nameHelper.ParentScope;

	public IXamlScope XamlScope => GetFirstSelfAndAncestorOfType<IXamlScope>();

	public string Key { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<KeyValuePair<PropertyIdentifier, PropertyExpression>> SetProperties => _setProperties;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "XAML", Justification = "TODO")]
	protected internal virtual string EditingPresenterXAMLName => "Grid";

	public virtual Type ReflectedType => _receivedType;

	protected internal virtual Type CompileTimeType => ReflectedType;

	public bool NoSave { get; set; }

	public virtual IEnumerable<PropertyEntry> Properties => XamlHelpers.GetCLRPropertyEntriesForType(ReflectedType, Host).Concat(GetAvailableAttachedProperties());

	public XamlElement()
	{
		InitMembers();
	}

	private void InitMembers()
	{
		_receivedType = null;
		_owningProxy = null;
		_nameHelper = new EmbeddedQualifiedObject(this);
		ProxiedObjectManager = new NullProxiedObjectManager();
		NoSave = false;
		Children.CollectionChanged += OnChildrenChanged;
		RequiresAncestorDeleting = true;
	}

	public virtual void InitializeFromXamlElement(XamlElement source)
	{
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> setProperty in source._setProperties)
		{
			if (setProperty.Value is ValueExpression { IsValueUnset: false, Value: var newValue } valueExpression)
			{
				Type propertyType = GetPropertyType(setProperty.Key);
				bool flag = true;
				if ((object)propertyType == null)
				{
					flag = false;
				}
				else if (newValue == null)
				{
					flag = propertyType.IsByRef;
				}
				else
				{
					Type type = newValue.GetType();
					if (!propertyType.IsAssignableFrom(type))
					{
						flag = TryConvertPropertyValue(valueExpression.Value, setProperty.Key, propertyType, source, out newValue);
					}
				}
				if (flag)
				{
					SetValueProperty(setProperty.Key, newValue, useTransactions: false);
				}
			}
			else if (setProperty.Value is ModelExpression modelExpression)
			{
				XamlElement xamlElement = CopyModelAndChildren(source.Host, modelExpression.Model, source, setProperty.Key.FullName);
				if (xamlElement != null)
				{
					ModelExpression value = new ModelExpression(xamlElement);
					_setProperties[setProperty.Key] = value;
				}
			}
			else
			{
				_setProperties[setProperty.Key] = setProperty.Value;
			}
		}
		Name = source.Name;
		Key = source.Key;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public virtual void RecursiveCreateModelElement(object item, Dictionary<object, XamlElement> previousElements)
	{
		foreach (PropertyInfo item2 in ReflectionHelpers.GetPropertiesForType(item.GetType()))
		{
			if (item2.PropertyType.IsValueType || item2.PropertyType.IsPrimitive || item2.PropertyType.IsInterface || (object)item2.PropertyType == typeof(string) || item2.PropertyType.Namespace.Contains("System") || ReflectionHelpers.GetTypeConverterAttributeForType(item2.PropertyType) != null || (object)item2.GetSetMethod() == null)
			{
				continue;
			}
			object value = item2.GetValue(item, null);
			if (value == null || previousElements.ContainsKey(value))
			{
				continue;
			}
			PropertyIdentifier propertyIdentifier = new PropertyIdentifier(item2.Name);
			XamlElement xamlElement = CurrentPropertyValue(propertyIdentifier) as XamlElement;
			if (xamlElement == null)
			{
				if (!item2.CanWrite)
				{
					xamlElement = GetReferenceProperty(propertyIdentifier, createIfNotExists: true);
				}
				else
				{
					xamlElement = Factory.CreateModelElement(value);
					SetValueProperty(propertyIdentifier, xamlElement);
				}
			}
			if (xamlElement is ListModelElement)
			{
				ListModelElement listModelElement = xamlElement as ListModelElement;
				IList list = value as IList;
				if (list.Count > 0)
				{
					List<object> list2 = new List<object>();
					foreach (object item3 in list)
					{
						if (!item3.GetType().IsValueType)
						{
							list2.Add(item3);
							continue;
						}
						break;
					}
					foreach (object item4 in list2)
					{
						listModelElement.AddObject(item4);
					}
				}
			}
			else
			{
				xamlElement.RecursiveCreateModelElement(value, previousElements);
			}
			previousElements[value] = xamlElement;
		}
	}

	protected XamlElement CopyModelAndChildren(ICompositionHost host, XamlElement oldModel, XamlElement source, string propertyFullName)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "    ";
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		XmlWriterSettings settings = xmlWriterSettings;
		bool flag = propertyFullName == "EventProperties.Events";
		StringWriter stringWriter = null;
		string text;
		try
		{
			StringWriter stringWriter2 = (stringWriter = new StringWriter(CultureInfo.InvariantCulture));
			using XmlWriter xmlWriter = XmlWriter.Create(stringWriter2, settings);
			stringWriter = null;
			XamlModelGenerator exportedValue = host.GetExportedValue<XamlModelGenerator>();
			exportedValue.Initialize(xmlWriter, XamlGeneratorOption.DesignTime, PropertyContext.EmptyContext);
			exportedValue.GenerateXamlElement(oldModel, XamlGeneratingHints.WriteDescendantNamespaces | XamlGeneratingHints.DesignTime);
			xmlWriter.Flush();
			text = stringWriter2.ToString();
		}
		finally
		{
			stringWriter?.Dispose();
		}
		if (flag)
		{
			Regex regex = new Regex("^\\s*<[^>]+>(.+)</[^>]+>\\s*$", RegexOptions.Singleline);
			string input = text;
			text = regex.Replace(input, "$1");
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			XamlModelParser xamlModelParser = host.CreateInstance<XamlModelParser>();
			ModelParserOptions modelParserOptions = new ModelParserOptions
			{
				LoadingLevel = ModelLoadingLevel.PureModel
			};
			xamlModelParser.Initialize(text);
			XamlElement xamlElement = xamlModelParser.ParseXamlElement();
			xamlElement.OwningXamlElement = source;
			xamlElement.InitializeFromXamlElementModelProperty(host, oldModel);
			xamlElement.OwningXamlElement = this;
			return xamlElement;
		}
		return null;
	}

	protected virtual void InitializeFromXamlElementModelProperty(ICompositionHost host, XamlElement oldModel)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1007:UseGenericsWhereAppropriate", Justification = "Notappropriatehere.")]
	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	protected virtual bool TryConvertPropertyValue(object propertyValue, PropertyIdentifier property, Type destinationType, XamlElement source, out object newValue)
	{
		try
		{
			newValue = Convert.ChangeType(propertyValue, destinationType, CultureInfo.InvariantCulture);
			return true;
		}
		catch (InvalidCastException)
		{
			newValue = null;
		}
		catch (FormatException)
		{
			newValue = null;
		}
		catch (OverflowException)
		{
			newValue = null;
		}
		catch (ArgumentNullException)
		{
			newValue = null;
		}
		return false;
	}

	internal void DoFinishInitializing()
	{
		FinishInitializing();
	}

	protected virtual void FinishInitializing()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public virtual object ProxiedObjectFromReference(object reference)
	{
		return ProxiedObjectManager.ProxiedEntries.FirstOrDefault((ProxiedElementEntry entry) => entry.EditingElement == reference || entry.ProxiedElement == reference)?.ProxiedElement;
	}

	public virtual object EditingElementFromReference(object reference)
	{
		return ProxiedObjectManager.ProxiedEntries.FirstOrDefault((ProxiedElementEntry entry) => entry.EditingElement == reference || entry.ProxiedElement == reference)?.EditingElement;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected internal ProxiedElementEntry GetProxiedEntryById(int id)
	{
		return ProxiedObjectManager.GetProxiedEntry(id);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected internal ProxiedElementEntry GetProxiedEntryById(int id, bool createIfNotExists)
	{
		if (createIfNotExists && !ProxiedObjectManager.ProxiedEntries.Any((ProxiedElementEntry entry) => entry.Id == id))
		{
			AddProxiedObject(id);
		}
		return GetProxiedEntryById(id);
	}

	internal virtual void DoAddProxiedObject(ProxiedElementEntry entry)
	{
		if (entry.ProxiedElement != null && !(Parent is DataTemplateProxy))
		{
			PushKnownProperties(entry);
		}
	}

	protected internal virtual void OnViewAdded(ProxiedElementEntry entry)
	{
	}

	protected internal virtual void OnViewRemoved(ProxiedElementEntry entry)
	{
	}

	public void RemoveView(DependencyObject view)
	{
		if (view == null)
		{
			return;
		}
		ProxiedElementEntry proxiedElementEntry = ProxiedObjectManager.ProxiedEntries.FirstOrDefault((ProxiedElementEntry entry) =>
		{
			if (entry.ProxiedElement is DependencyObject)
			{
				object editingElement = entry.EditingElement;
				return VisualTreeWalker.GetParent((DependencyObject)((editingElement is DependencyObject) ? editingElement : null)) == view;
			}
			return false;
		});
		if (proxiedElementEntry != null)
		{
			RemoveProxiedEntryById(proxiedElementEntry.Id);
		}
	}

	protected internal virtual void RemoveProxiedEntryById(int id)
	{
		ProxiedObjectManager.RemoveProxiedObject(id);
		foreach (XamlElement item in Children.OfType<XamlElement>())
		{
			item.RemoveProxiedEntryById(id);
		}
		foreach (ModelExpression item2 in _setProperties.Values.OfType<ModelExpression>())
		{
			if (item2.Model != null && item2.Model.ProxiedObjectManager.ProxiedEntries.Count() == ProxiedObjectManager.ProxiedEntries.Count() + 1)
			{
				item2.Model.RemoveProxiedEntryById(id);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected void ClearProxiedObjects()
	{
		ProxiedObjectManager.ClearProxiedObjects();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected virtual ProxiedElementEntry CreateProxiedObject(int proxiedEntryId)
	{
		ProxiedElementEntry proxiedElementEntry = XamlElementFactory.CreateProxyInstance(this, ReflectedType);
		proxiedElementEntry.Id = proxiedEntryId;
		return proxiedElementEntry;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public virtual ProxiedElementEntry AddProxiedObject()
	{
		return AddProxiedObject(ProxiedObjectManager.ProxiedEntries.Count());
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected internal virtual ProxiedElementEntry AddProxiedObject(int proxiedObjectId)
	{
		try
		{
			ProxiedElementEntry proxiedElementEntry = CreateProxiedObject(proxiedObjectId);
			ProxiedObjectManager.AddProxiedObject(proxiedElementEntry);
			return proxiedElementEntry;
		}
		catch (MissingMethodException)
		{
			XamlElement xamlElement = (Parent ?? OwningXamlElement) as XamlElement;
			PropertyIdentifier key = xamlElement._setProperties.Single((KeyValuePair<PropertyIdentifier, PropertyExpression> kvp) => kvp.Value is ModelExpression && (kvp.Value as ModelExpression).Model == this).Key;
			ProxiedElementEntry proxiedElementEntry2 = CreateProxyEntry(xamlElement.GetValueProperty(key), fromTemplate: false, proxiedObjectId);
			ProxiedObjectManager.AddProxiedObject(proxiedElementEntry2);
			return proxiedElementEntry2;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object", Justification = "We'llrenametheproxiedobjectconceptanyway.")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	public void AddProxiedObject(object proxiedObject)
	{
		AddProxiedObject(proxiedObject, fromTemplate: false, ProxiedObjectManager.ProxiedEntries.Count());
	}

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "object", Justification = "We'llrenametheproxiedobjectconceptanyway.")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	protected internal void AddProxiedObject(object proxiedObject, bool fromTemplate, int proxiedObjectId)
	{
		ProxiedElementEntry entry = CreateProxyEntry(proxiedObject, fromTemplate, proxiedObjectId);
		if (ReflectedType.IsAssignableFrom(proxiedObject.GetType()))
		{
			ProxiedObjectManager.AddProxiedObject(entry);
			return;
		}
		throw new ArgumentException(string.Concat("Cannot add a proxied object of type ", proxiedObject.GetType(), "."));
	}

	internal void RefreshProperty(PropertyIdentifier property)
	{
		if (IsPureModel)
		{
			return;
		}
		XamlElement xamlElement = GetReferenceProperty(property);
		if (xamlElement != null)
		{
			_setProperties[property] = new ModelExpression(xamlElement);
			ProxiedObjectManager.PushPropertyToAll(property, favorDependencyProperty: false, (ProxiedElementEntry entry) => xamlElement.GetProxiedEntryById(entry.Id, createIfNotExists: true).ProxiedElement);
		}
		else
		{
			_setProperties.Remove(property);
			ProxiedObjectManager.PushPropertyToAll(new PropertyPushInfo
			{
				Property = property,
				Value = null,
				FavorDependencyProperty = false
			});
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	protected internal virtual void OnPropertyPushed(ProxiedElementEntry entry, PropertyIdentifier property, object propertyValue)
	{
	}

	bool IEditingElementPropertyDiscriminator.ShouldPushPropertyToProxyElement(PropertyIdentifier identifier, ProxiedElementEntry entry)
	{
		return ShouldPushPropertyToProxyElement(identifier, entry);
	}

	bool IEditingElementPropertyDiscriminator.ShouldPushPropertyToEditingElement(PropertyIdentifier identifier, ProxiedElementEntry entry)
	{
		return ShouldPushPropertyToEditingElement(identifier, entry);
	}

	protected virtual bool ShouldPushPropertyToProxyElement(PropertyIdentifier identifier, ProxiedElementEntry entry)
	{
		if (identifier == PropertyIdentifier.NameIdentifier)
		{
			if (identifier.GetPropertyObject(ReflectedType, favorDependencyProperty: false) is PropertyInfo propertyInfo && (object)propertyInfo.DeclaringType == typeof(FrameworkElement))
			{
				return false;
			}
			return true;
		}
		if (entry.EditingElement == entry.ProxiedElement)
		{
			return true;
		}
		if ((object)identifier.AttachedType == typeof(DataTemplateProxy))
		{
			return true;
		}
		if ((object)identifier.AttachedType == ReflectedType)
		{
			return true;
		}
		if ((object)identifier.AttachedType != null)
		{
			return false;
		}
		if (identifier == PropertyIdentifier.Margin)
		{
			return false;
		}
		if (identifier == PropertyIdentifier.HorizontalAlignment || identifier == PropertyIdentifier.VeritcalAlignment)
		{
			return false;
		}
		if (identifier == PropertyIdentifier.RenderTransform || identifier == PropertyIdentifier.LayoutTransform)
		{
			return false;
		}
		return true;
	}

	protected virtual bool ShouldPushPropertyToEditingElement(PropertyIdentifier identifier, ProxiedElementEntry entry)
	{
		if (identifier == PropertyIdentifier.NameIdentifier)
		{
			return false;
		}
		if (entry.EditingElement == entry.ProxiedElement)
		{
			return false;
		}
		if ((object)identifier.AttachedType == typeof(DataTemplateProxy))
		{
			return false;
		}
		if ((object)identifier.AttachedType == ReflectedType)
		{
			return false;
		}
		if ((object)identifier.AttachedType != null)
		{
			return true;
		}
		if (identifier == PropertyIdentifier.Margin)
		{
			return true;
		}
		if (identifier == PropertyIdentifier.HorizontalAlignment || identifier == PropertyIdentifier.VeritcalAlignment)
		{
			return true;
		}
		if (identifier == PropertyIdentifier.RenderTransform || identifier == PropertyIdentifier.LayoutTransform)
		{
			return true;
		}
		return false;
	}

	private void PushKnownProperties(ProxiedElementEntry entry)
	{
		HasResource(string.Empty);
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> setProperty in _setProperties)
		{
			setProperty.Value.UpdateProxiedEntry(this, entry, setProperty.Key, isNew: true);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected internal override void OnAncestorChanged(Element newAncestor, Element oldAncestor)
	{
		base.OnAncestorChanged(newAncestor, oldAncestor);
		IXamlScope xamlScope = ((oldAncestor is XamlElement) ? (oldAncestor as XamlElement).XamlScope : null);
		if (xamlScope != null && !string.IsNullOrEmpty(XamlName))
		{
			xamlScope.UnregisterName(XamlName);
		}
		if (XamlScope == null)
		{
			return;
		}
		if (xamlScope == null && !string.IsNullOrEmpty(XamlName))
		{
			XamlElement xamlElement = XamlScope.FindName(XamlName);
			if (xamlElement != null && xamlElement != this)
			{
				XamlName = XamlScope.MakeUniqueName(XamlName);
			}
		}
		if (!string.IsNullOrEmpty(XamlName) && XamlScope.FindName(XamlName) != this)
		{
			XamlScope.RegisterName(this, XamlName);
		}
		IEnumerable<KeyValuePair<PropertyIdentifier, PropertyExpression>> enumerable = _setProperties.Where((KeyValuePair<PropertyIdentifier, PropertyExpression> kvp) => kvp.Value is BindingExpression && (kvp.Value as BindingExpression).BindingSource == null);
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> item in enumerable)
		{
			BindingExpression bindingExpression = item.Value as BindingExpression;
			bindingExpression.BindingSource = XamlScope.FindName(bindingExpression.ElementName);
			if (bindingExpression.BindingSource == null)
			{
				continue;
			}
			object propertyObject = item.Key.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
			DependencyProperty val = (DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null);
			if (val == null)
			{
				continue;
			}
			foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
			{
				SetElementNameBinding(bindingExpression, proxiedEntry, val);
			}
		}
	}

	protected override void OnDiscard()
	{
		while (ProxiedEntries.Any())
		{
			RemoveProxiedEntryById(ProxiedEntries.First().Id);
		}
		base.OnDiscard();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetElementNameBinding(BindingExpression expr, ProxiedElementEntry entry, DependencyProperty property)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		object proxiedElement = entry.ProxiedElement;
		FrameworkElement val = (FrameworkElement)((proxiedElement is FrameworkElement) ? proxiedElement : null);
		if (expr.BindingSource != null && !expr.BindingSource.IsPureModel)
		{
			Binding val2 = new Binding();
			val2.Source = expr.BindingSource.GetProxiedEntryById(entry.Id).ProxiedElement;
			val2.Path = new PropertyPath(expr.Path, new object[0]);
			val.SetBinding(property, val2);
		}
	}

	public void UpdateElementNameBindings(string oldElementName, string newElementName)
	{
		if (string.IsNullOrEmpty(newElementName))
		{
			return;
		}
		IEnumerable<KeyValuePair<PropertyIdentifier, PropertyExpression>> enumerable = _setProperties.Where((KeyValuePair<PropertyIdentifier, PropertyExpression> kvp) => kvp.Value is BindingExpression && (kvp.Value as BindingExpression).ElementName == oldElementName);
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> item in enumerable)
		{
			BindingExpression bindingExpression = item.Value as BindingExpression;
			bindingExpression.ElementName = newElementName;
			object propertyObject = item.Key.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
			DependencyProperty property = (DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null);
			foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
			{
				SetElementNameBinding(bindingExpression, proxiedEntry, property);
			}
		}
	}

	public void ClearElementNameBindings()
	{
		List<KeyValuePair<PropertyIdentifier, PropertyExpression>> list = _setProperties.Where((KeyValuePair<PropertyIdentifier, PropertyExpression> kvp) => kvp.Value is BindingExpression).ToList();
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> item in list)
		{
			ClearValueProperty(item.Key, useTransactions: true);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	protected virtual object CurrentPropertyValue(PropertyIdentifier propIdent)
	{
		if (_setProperties.TryGetValue(propIdent, out var value))
		{
			return value.CurrentValue;
		}
		return IsPureModel ? GetPropertyType(propIdent).DefaultValue() : GetValueProperty(propIdent);
	}

	protected virtual void SetModelProperty(PropertyIdentifier propertyIdentifier, object value)
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	protected virtual PropertyExpression CreatePropertyExpression(PropertyIdentifier propIdent, object value)
	{
		PropertyExpression propertyExpression;
		if (value is MarkupExtension)
		{
			MarkupExtension markupExtension = value as MarkupExtension;
			string key = markupExtension.Properties.Keys.First();
			if (markupExtension.Name == "StaticResource")
			{
				propertyExpression = new StaticResourceExpression(key);
			}
			else if (markupExtension.Name == "Binding")
			{
				string text = (markupExtension.Properties.ContainsKey("ElementName") ? ((string)markupExtension.Properties["ElementName"]) : string.Empty);
				string path = (markupExtension.Properties.ContainsKey("Path") ? ((string)markupExtension.Properties["Path"]) : string.Empty);
				propertyExpression = new BindingExpression(text, path);
				if (XamlScope != null)
				{
					(propertyExpression as BindingExpression).BindingSource = XamlScope.FindName(text);
				}
			}
			else
			{
				propertyExpression = new MarkupExtensionExpression(markupExtension);
			}
		}
		else if (value is XamlElement)
		{
			XamlElement xamlElement = value as XamlElement;
			if (xamlElement.OwningXamlElement == null && xamlElement != this)
			{
				xamlElement.OwningXamlElement = this;
			}
			propertyExpression = new ModelExpression(xamlElement);
		}
		else
		{
			propertyExpression = new ValueExpression(value);
		}
		return propertyExpression;
	}

	protected internal virtual bool HasResource(string key)
	{
		return ((Parent as XamlElement) ?? _owningProxy)?.HasResource(key) ?? false;
	}

	protected internal virtual XamlElement AncestorWithResource(string key)
	{
		return ((Parent as XamlElement) ?? _owningProxy)?.AncestorWithResource(key);
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	public virtual void SetValueProperty(PropertyIdentifier property, object value, bool useTransactions)
	{
		object obj = null;
		bool flag = property.GetPropertyUsage(ReflectedType, favorDependencyProperty: true)?.IsModelOnly ?? false;
		if (useTransactions)
		{
			obj = CurrentPropertyValue(property);
			if (obj == value && _setProperties.ContainsKey(property))
			{
				return;
			}
		}
		if (flag)
		{
			SetModelProperty(property, value);
			return;
		}
		if (!_setProperties.TryGetValue(property, out var value2) || !value2.TryReplaceValue(value))
		{
			PropertyExpression expression = CreatePropertyExpression(property, value);
			SetPropertyFromPropertyExpression(property, expression, useTransactions);
			return;
		}
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			value2.UpdateProxiedEntry(this, proxiedEntry, property, isNew: false);
		}
		if (useTransactions)
		{
			ThrowIfLocked();
			TransactionRecruiter.EnlistPropertyExpressionReplaceValueItem(this, property, obj, value, TransactionHints.None);
		}
		OnPropertyChanged(property.ToString());
	}

	public void SetPropertyFromPropertyExpression(PropertyIdentifier property, PropertyExpression expression, bool useTransactions)
	{
		if (expression == null)
		{
			ClearValueProperty(property, useTransactions);
			return;
		}
		PropertyExpression value = null;
		_setProperties.TryGetValue(property, out value);
		_setProperties[property] = expression;
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			expression.UpdateProxiedEntry(this, proxiedEntry, property, isNew: false);
		}
		if (useTransactions)
		{
			ThrowIfLocked();
			TransactionRecruiter.EnlistPropertyExpressionSetItem(this, property, value, expression, TransactionHints.None);
		}
		OnPropertyChanged(property.ToString());
	}

	internal void SetPropertyAsProxy(PropertyIdentifier identifier, XamlElement xamlElement)
	{
		ModelExpression value = new ModelExpression(xamlElement);
		_setProperties[identifier] = value;
		xamlElement.OwningXamlElement = this;
	}

	public void SetPropertyAsMarkupExtension(PropertyIdentifier identifier, MarkupExtension ext, bool useTransactions)
	{
		SetValueProperty(identifier, ext, useTransactions);
	}

	public void SetPropertyAsStaticResource(PropertyIdentifier identifier, string key, bool useTransactions)
	{
		object propertyObject = identifier.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
		if (propertyObject == null || !(propertyObject is DependencyProperty))
		{
			throw new ArgumentException("Only dependency properties may be bound to StaticResources.", "identifier");
		}
		MarkupExtension markupExtension = new MarkupExtension();
		markupExtension.Name = "StaticResource";
		markupExtension.Properties[key] = string.Empty;
		SetValueProperty(identifier, markupExtension, useTransactions);
	}

	public void SetValueProperty(PropertyIdentifier identifier, object value)
	{
		SetValueProperty(identifier, value, useTransactions: true);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public void ClearValueProperty(PropertyIdentifier propIdent)
	{
		ClearValueProperty(propIdent, useTransactions: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public void ClearValueProperty(PropertyIdentifier propIdent, bool useTransactions)
	{
		bool flag = _setProperties.ContainsKey(propIdent);
		_setProperties.TryGetValue(propIdent, out var value);
		ProxiedObjectManager.ClearPropertyOnAll(propIdent);
		_setProperties.Remove(propIdent);
		if (useTransactions && flag)
		{
			ThrowIfLocked();
			TransactionRecruiter.EnlistPropertyExpressionSetItem(this, propIdent, value, null, TransactionHints.None);
		}
		OnPropertyChanged(propIdent.ToString());
	}

	public bool IsValuePropertySet(PropertyIdentifier identifier)
	{
		if (_setProperties.TryGetValue(identifier, out var value))
		{
			if (!(value.CurrentValue is XamlElement))
			{
				return !(value.CurrentValue is MarkupExtension);
			}
			return false;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public bool PropertyExists(PropertyIdentifier propIdent)
	{
		object propertyObject = propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: false);
		if (propertyObject != null)
		{
			if (!(propertyObject is PropertyInfo))
			{
				return propertyObject is DependencyProperty;
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	public virtual IDataType GetPropertyIDataType(PropertyIdentifier property)
	{
		IDataType dataType = BuiltinDataType.FromType(GetPropertyType(property));
		if (dataType == null)
		{
			PropertyEntry propertyEntry = GetPropertyEntry(property.ToString());
			if (propertyEntry != null)
			{
				dataType = BuiltinDataType.FromType(propertyEntry.PropertyType);
			}
		}
		return dataType;
	}

	public IDataType GetPropertyIDataType(string property)
	{
		IDataType dataType = null;
		PropertyEntry propertyEntry = GetPropertyEntry(property.ToString());
		if (propertyEntry != null)
		{
			dataType = BuiltinDataType.FromType(propertyEntry.PropertyType);
		}
		if (dataType == null && !property.Contains("."))
		{
			dataType = BuiltinDataType.FromType(GetPropertyType(new PropertyIdentifier(property)));
		}
		return dataType;
	}

	public PropertyIdentifier PropertyIdentifierFromString(string propertyName)
	{
		PropertyEntry propertyEntry = GetPropertyEntry(propertyName);
		if (propertyEntry != null)
		{
			return PropertyIdentifierFromPropertyEntry(propertyEntry);
		}
		return XamlHelpers.MakePropertyIdentifier(propertyName, "http://schemas.microsoft.com/winfx/2006/xaml/presentation", ReflectedType);
	}

	public PropertyIdentifier PropertyIdentifierFromPropertyEntry(PropertyEntry entry)
	{
		CLRPropertyEntry cLRPropertyEntry = entry as CLRPropertyEntry;
		DependencyPropertyEntry dependencyPropertyEntry = entry as DependencyPropertyEntry;
		if (cLRPropertyEntry != null)
		{
			return new PropertyIdentifier(cLRPropertyEntry.PropertyName, null);
		}
		if (dependencyPropertyEntry != null)
		{
			return new PropertyIdentifier(dependencyPropertyEntry.BasicPropertyName, dependencyPropertyEntry.AttachedType);
		}
		return XamlHelpers.MakePropertyIdentifier(entry.PropertyName, "http://schemas.microsoft.com/winfx/2006/xaml/presentation", ReflectedType);
	}

	[Todo("Ben Leedom", "Should be able to take a PropertyIdentifier here")]
	public bool IsDependencyProperty(string propertyName)
	{
		PropertyIdentifier propertyIdentifier = PropertyIdentifierFromString(propertyName);
		if (propertyIdentifier != null)
		{
			return propertyIdentifier.GetPropertyObject(ReflectedType, favorDependencyProperty: true) is DependencyProperty;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "non-FrameworkElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "XamlElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DynamicResource", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "StaticResource", Justification = "TODO")]
	public virtual object GetValueProperty(PropertyIdentifier propIdent)
	{
		if (_setProperties.TryGetValue(propIdent, out var value))
		{
			ValueExpression valueExpression = value as ValueExpression;
			ModelExpression modelExpression = value as ModelExpression;
			MarkupExtensionExpression markupExtensionExpression = value as MarkupExtensionExpression;
			BindingExpression bindingExpression = value as BindingExpression;
			if (valueExpression != null && !valueExpression.IsValueUnset)
			{
				return valueExpression.Value;
			}
			if (modelExpression == null)
			{
				if (bindingExpression != null)
				{
					object propertyObject = propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
					if (IsPureModel)
					{
						throw new PureModelException("Cannot get a binding expression for a pure XamlElement.");
					}
					return ExistingValue(propertyObject, ProxiedObjects.First());
				}
				if (markupExtensionExpression != null)
				{
					MarkupExtension expression = markupExtensionExpression.Expression;
					if (expression.Name == "StaticResource" || expression.Name == "DynamicResource")
					{
						if (ProxiedObjects.First() is FrameworkElement)
						{
							string key = expression.Properties.Single().Key;
							object obj = ProxiedObjects.First();
							return ((FrameworkElement)((obj is FrameworkElement) ? obj : null)).Resources[(object)key];
						}
						throw new InvalidOperationException("Cannot bind a property of a non-FrameworkElement to a StaticResource/DynamicResource.");
					}
					throw new NotImplementedException(string.Format(CultureInfo.CurrentCulture, "Markup extension type not supported: {0}", new object[1] { expression.Name }));
				}
				return value.CurrentValue;
			}
			ProxiedElementEntry proxiedElementEntry = modelExpression.Model.ProxiedEntries.FirstOrDefault();
			if (proxiedElementEntry != null)
			{
				return proxiedElementEntry.ProxiedElement;
			}
		}
		if (!IsPureModel)
		{
			object propertyObject2 = propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: false);
			if (propertyObject2 is PropertyInfo)
			{
				return (propertyObject2 as PropertyInfo).GetValue(ProxiedObjects.First(), null);
			}
			if (propertyObject2 is DependencyProperty)
			{
				object obj2 = ProxiedObjects.First();
				return ((DependencyObject)((obj2 is DependencyObject) ? obj2 : null)).GetValue((DependencyProperty)((propertyObject2 is DependencyProperty) ? propertyObject2 : null));
			}
			return null;
		}
		object propertyObject3 = propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: true);
		if (propertyObject3 is DependencyProperty)
		{
			return ((DependencyProperty)((propertyObject3 is DependencyProperty) ? propertyObject3 : null)).GetMetadata(ReflectedType).DefaultValue;
		}
		throw new PureModelException("Cannot get an unset property value for a pure XamlElement.");
	}

	public bool TryGetValueProperty<T>(PropertyIdentifier identifier, out T value)
	{
		try
		{
			value = (T)GetValueProperty(identifier);
			return true;
		}
		catch (PureModelException)
		{
			value = default;
			return false;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public XamlElement GetReferenceProperty(PropertyIdentifier propIdent)
	{
		return GetReferenceProperty(propIdent, createIfNotExists: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ident", Justification = "TODO")]
	public virtual XamlElement GetReferenceProperty(PropertyIdentifier propIdent, bool createIfNotExists)
	{
		XamlElement xamlElement = null;
		if (_setProperties.TryGetValue(propIdent, out var value))
		{
			ValueExpression valueExpression = value as ValueExpression;
			ModelExpression modelExpression = value as ModelExpression;
			StaticResourceExpression staticResourceExpression = value as StaticResourceExpression;
			if (valueExpression != null && !valueExpression.IsValueUnset && valueExpression.Value != null)
			{
				if (ProxiedObjectManager.ProxiedEntries.Count() > 1)
				{
					throw new InvalidOperationException("Cannot share this property value among multiple views.");
				}
				if (valueExpression.Value.GetType().IsValueType)
				{
					throw new InvalidOperationException("Cannot create models for value types.");
				}
				xamlElement = Factory.FromType(valueExpression.Value.GetType(), createProxiedObject: false, new object[0]);
				foreach (ProxiedElementEntry proxiedEntry in ProxiedObjectManager.ProxiedEntries)
				{
					xamlElement.AddProxiedObject(valueExpression.Value, fromTemplate: false, proxiedEntry.Id);
				}
				modelExpression = new ModelExpression(xamlElement);
				_setProperties[propIdent] = modelExpression;
			}
			else
			{
				if (modelExpression != null)
				{
					return modelExpression.Model;
				}
				if (staticResourceExpression != null)
				{
					if (staticResourceExpression.CachedModel == null)
					{
						XamlElement xamlElement2 = AncestorWithResource(staticResourceExpression.Key);
						if (xamlElement2 != null)
						{
							ResourceDictionaryModelElement resourceDictionaryModelElement = xamlElement2.GetReferenceProperty(new PropertyIdentifier("Resources")) as ResourceDictionaryModelElement;
							staticResourceExpression.CachedModel = resourceDictionaryModelElement[staticResourceExpression.Key];
						}
						else if (!IsPureModel)
						{
							object o = ExistingValue(propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: true), ProxiedObjects.First());
							staticResourceExpression.CachedModel = Factory.CreateModelElement(o);
						}
					}
					xamlElement = staticResourceExpression.CachedModel;
				}
			}
		}
		else if (createIfNotExists)
		{
			object propertyObject = propIdent.GetPropertyObject(ReflectedType, favorDependencyProperty: false);
			xamlElement = Factory.FromType(GetPropertyType(propIdent), createProxiedObject: false, new object[0]);
			foreach (ProxiedElementEntry item in ProxiedEntries.ToList())
			{
				object proxiedElement = item.ProxiedElement;
				object obj = ExistingValue(propertyObject, proxiedElement);
				if (obj != null)
				{
					xamlElement.AddProxiedObject(obj, fromTemplate: false, item.Id);
				}
			}
			_setProperties[propIdent] = new ModelExpression(xamlElement);
		}
		if (xamlElement != null)
		{
			xamlElement.OwningXamlElement = this;
		}
		return xamlElement;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static object ExistingValue(object propertyDefinition, object owner)
	{
		object result = null;
		if (propertyDefinition is PropertyInfo)
		{
			result = (propertyDefinition as PropertyInfo).GetValue(owner, null);
		}
		else if (propertyDefinition is DependencyProperty && owner != null)
		{
			result = ((DependencyObject)((owner is DependencyObject) ? owner : null)).GetValue((DependencyProperty)((propertyDefinition is DependencyProperty) ? propertyDefinition : null));
		}
		return result;
	}

	public PropertyExpression GetPropertyExpression(PropertyIdentifier identifier)
	{
		PropertyExpression value = null;
		_setProperties.TryGetValue(identifier, out value);
		return value;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitXamlElement(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
	}

	protected override void OnAncestorDeleting(Element ancestor)
	{
		base.OnAncestorDeleting(ancestor);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public virtual void OnChildrenChanged(object sender, NotifyCollectionChangedEventArgs args)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void ResolveProperty(PropertyIdentifier identifier, object value)
	{
		if (value is string)
		{
			if (identifier.Name == "Name")
			{
				Name = new QualifiedName(value as string);
				return;
			}
			Type propertyType = GetPropertyType(identifier);
			TypelessToPureModelVisitor exportedValue = Host.GetExportedValue<TypelessToPureModelVisitor>();
			value = exportedValue.ConvertValue(value, propertyType);
			SetValueProperty(identifier, value);
		}
	}

	public virtual XamlElementTypeInfo GetTypeInfo(XamlGeneratingHints hints)
	{
		Type type;
		string elementName;
		if (hints.OptionFromHints() == XamlGeneratorOption.DesignTime)
		{
			type = ReflectedType;
			elementName = ElementName;
		}
		else
		{
			type = CompileTimeType;
			elementName = CompileTimeType.Name;
		}
		string elementNamespace = ReflectionHelpers.GetXmlnsFromType(type) ?? string.Empty;
		return new XamlElementTypeInfo(type, elementName, elementNamespace);
	}

	public virtual IEnumerable<string> AdditionalXamlNamespaces(XamlGeneratingHints hints)
	{
		return Enumerable.Empty<string>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool IsValidXamlName(string stringName)
	{
		return _xamlNameRegex.IsMatch(stringName);
	}

	internal void SetQualifiedName(QualifiedName name)
	{
		_nameHelper.Name = name;
	}

	internal void SetXamlName(string name)
	{
		string xamlName = _xamlName;
		_xamlName = name;
		if (XamlScope != null)
		{
			if (string.IsNullOrEmpty(xamlName))
			{
				XamlScope.RegisterName(this, _xamlName);
			}
			else
			{
				XamlScope.UpdateName(xamlName, _xamlName);
			}
		}
		TransactionRecruiter.EnlistPropertyItem(this, "XamlName", xamlName, _xamlName, (string o, TransactionItemCallbackReason _) =>
		{
			_xamlName = o;
		}, TransactionHints.None);
		bool useTransactions = _setProperties.ContainsKey(PropertyIdentifier.NameIdentifier);
		if (name != null)
		{
			SetValueProperty(PropertyIdentifier.NameIdentifier, name, useTransactions);
		}
	}

	protected internal virtual IEnumerable<XamlElementPropertyInfo> PropertyEnumerator(XamlGeneratingHints hints)
	{
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> pair in _setProperties)
		{
			KeyValuePair<PropertyIdentifier, PropertyExpression> keyValuePair = pair;
			if (!(keyValuePair.Key.Name == "DataContext"))
			{
				XamlElementPropertyInfo info = new XamlElementPropertyInfo();
				KeyValuePair<PropertyIdentifier, PropertyExpression> keyValuePair2 = pair;
				info.PropertyIdentifier = keyValuePair2.Key;
				info.PropertyIdentifier.ToString();
				KeyValuePair<PropertyIdentifier, PropertyExpression> keyValuePair3 = pair;
				info.Value = keyValuePair3.Value.GetXamlWritableValue(hints);
				yield return info;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public virtual IEnumerable<XamlElement> GetXamlElementDescendants()
	{
		List<XamlElement> list = new List<XamlElement>();
		list.AddRange(Children.OfType<XamlElement>());
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> setProperty in _setProperties)
		{
			ModelExpression modelExpression = setProperty.Value as ModelExpression;
			StaticResourceExpression staticResourceExpression = setProperty.Value as StaticResourceExpression;
			if (modelExpression != null && modelExpression.Model != null)
			{
				list.Add(modelExpression.Model);
			}
			else if (staticResourceExpression != null && staticResourceExpression.CachedModel != null)
			{
				list.Add(staticResourceExpression.CachedModel);
			}
		}
		return list;
	}

	public PropertyEntry GetPropertyEntry(string propertyName)
	{
		return Properties.Where((PropertyEntry p) => p.PropertyName.Equals(propertyName)).FirstOrDefault();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public double PropertyWeight(PropertyIdentifier propertyInfo)
	{
		if (propertyInfo.Name == "ItemsSource")
		{
			return 0.1;
		}
		return 0.5;
	}

	public static string MakeValidIdentifier(string identifier)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (char c in identifier)
		{
			if (char.IsLetterOrDigit(c) || c == '_')
			{
				if (flag && char.IsDigit(c))
				{
					stringBuilder.Append('_');
				}
				stringBuilder.Append(c);
				flag = false;
			}
			flag = false;
		}
		return stringBuilder.ToString();
	}

	internal void UpdateEditingElement(FrameworkElement proxiedElement, DependencyObject editingElement)
	{
		ProxiedObjectManager.UpdateEditingElement(proxiedElement, editingElement);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.SourceModel.Modeling.Proxy.XamlElement+DeferredEditingElement", Justification = "TODO")]
	protected internal virtual ProxiedElementEntry CreateProxyEntry(object proxied, bool fromTemplate, int id)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		ProxiedElementEntry proxiedElementEntry = new ProxiedElementEntry();
		proxiedElementEntry.ProxiedElement = proxied;
		proxiedElementEntry.GeneratedFromTemplate = fromTemplate;
		if (RequiresEditTimePresenter(proxied.GetType()))
		{
			FrameworkElement val = (FrameworkElement)proxied;
			if (fromTemplate)
			{
				new DeferredEditingElement(this, val);
				proxiedElementEntry.EditingElement = val;
			}
			else
			{
				object editingElement = CreateEditingPresenter(val);
				proxiedElementEntry.EditingElement = editingElement;
			}
		}
		else
		{
			proxiedElementEntry.EditingElement = proxied;
		}
		proxiedElementEntry.Id = id;
		return proxiedElementEntry;
	}

	internal void ClearTemplateProxiedEntries()
	{
		ProxiedObjectManager.ClearTemplateProxiedEntries();
	}

	public void InvalidateArrange()
	{
		if (TransactionManager.InAtomicAction)
		{
			if (!_pendingInvalidateArrange)
			{
				_pendingInvalidateArrange = true;
				TransactionManager.AtomicActionComplete += AtomicActionCompleteInvalidateArrange;
			}
		}
		else
		{
			ProxiedObjects.OfType<Panel>().ForEach((Panel panel) =>
			{
				((UIElement)panel).InvalidateArrange();
			});
		}
	}

	private void AtomicActionCompleteInvalidateArrange(object sender, AtomicActionCompleteEventArgs e)
	{
		if (e.Pass < 1)
		{
			e.NeedsAnotherPass = true;
		}
		else if (e.Pass == 1 && _pendingInvalidateArrange)
		{
			_pendingInvalidateArrange = false;
			ProxiedObjects.OfType<Panel>().ForEach((Panel panel) =>
			{
				((UIElement)panel).InvalidateArrange();
			});
		}
	}

	protected internal virtual bool RequiresEditTimePresenter(Type type)
	{
		if (type.IsSubclassOf(typeof(Control)) && (object)type != typeof(Window))
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	protected internal virtual FrameworkElement CreateEditingPresenter(FrameworkElement proxiedElement)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Grid val = new Grid();
		((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
		((Panel)val).Background = (Brush)(object)Brushes.Transparent;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)proxiedElement);
		return (FrameworkElement)(object)val;
	}

	public void SetName(string name)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Name edited", TransactionPurpose.User);
		Name = new QualifiedName(name);
		activeTransaction.Commit();
	}

	public string GetName()
	{
		if (!(Name == null))
		{
			return Name.ToString();
		}
		return string.Empty;
	}

	public virtual void InsertElement(PropertyEntry entry, int index, object newItem)
	{
		throw new NotSupportedException();
	}

	public virtual void RemoveElement(PropertyEntry entry, int index)
	{
		throw new NotSupportedException();
	}

	public virtual void ReplaceElement(PropertyEntry entry, int index, object newItem)
	{
		throw new NotSupportedException();
	}

	public virtual void SetPropertyValue(PropertyEntry prop, object val)
	{
		SetValueProperty(PropertyIdentifierFromPropertyEntry(prop), val);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<PropertyEntry> GetAvailableAttachedProperties()
	{
		IPropertyMetadataProvider propertyMetadata = Host.CompositionContainer.GetExportedValueOrDefault<IPropertyMetadataProvider>();
		List<PropertyEntry> list = new List<PropertyEntry>();
		if (!ReflectedType.IsSubclassOf(typeof(DependencyObject)))
		{
			return list;
		}
		AttachedPropertyProviderRegistry exportedValue = Host.CompositionContainer.GetExportedValue<AttachedPropertyProviderRegistry>();
		list.AddRange(exportedValue.GetAttachedProperties(this).Select((Func<FieldInfo, PropertyEntry>)((FieldInfo fi) => new DependencyPropertyEntry(fi, propertyMetadata))));
		foreach (PropertyIdentifier key in _setProperties.Keys)
		{
			if ((object)key.AttachedType == null)
			{
				continue;
			}
			FieldInfo field = key.AttachedType.GetField(key.Name + "Property");
			if ((object)field != null && NationalInstruments.SourceModel.PropertyEditing.DependencyPropertyHelper.IsAttachedPropertyMemo[field])
			{
				DependencyPropertyEntry item = new DependencyPropertyEntry(field, propertyMetadata);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public virtual PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		object valueProperty = GetValueProperty(PropertyIdentifierFromPropertyEntry(prop));
		return new BasePropertyValue(prop, valueProperty, PropertyValueSource.LocalValue);
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Rule doesn't like returning as non-IDisposable interface")]
	public IPropertyEditContext GetPropertyEditContext()
	{
		return new TransactionPropertyEditContext(TransactionManager);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "el", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void RegisterWithFrameworkElement(FrameworkElement el)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void ReregisterName(string oldName, string newName)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "parent", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void UnregisterName(FrameworkElement parent)
	{
	}

	public Type GetPropertyType(PropertyIdentifier identifier)
	{
		return XamlHelpers.GetPropertyType(ReflectedType, identifier);
	}

	internal static DependencyProperty GetAttachedPropertyObject(Type attachedType, string propertyName)
	{
		IEnumerable<object> source = from field in attachedType.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)
			where (object)field.FieldType == typeof(DependencyProperty) && (field.Name == propertyName + "Property" || field.Name.StartsWith(propertyName, StringComparison.Ordinal))
			select field.GetValue(null);
		if (!source.Any())
		{
			return null;
		}
		object obj = source.First();
		return (DependencyProperty)((obj is DependencyProperty) ? obj : null);
	}
}
