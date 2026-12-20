using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IProxiedObjectManager))]
[ExportMetadata("ModelType", typeof(XamlElement))]
public class ProxiedObjectManager : IProxiedObjectManager
{
	private List<ProxiedElementEntry> _proxiedObjects;

	private XamlElement _owner;

	protected XamlElement Owner => _owner;

	public IEnumerable<ProxiedElementEntry> ProxiedEntries => _proxiedObjects ?? Enumerable.Empty<ProxiedElementEntry>();

	public ProxiedObjectManager()
	{
		_proxiedObjects = new List<ProxiedElementEntry>();
	}

	public void Initialize(XamlElement owner)
	{
		_owner = owner;
	}

	public virtual void AddProxiedObject(ProxiedElementEntry entry)
	{
		if (_proxiedObjects == null)
		{
			_proxiedObjects = new List<ProxiedElementEntry>();
		}
		_proxiedObjects.Add(entry);
		_owner.DoAddProxiedObject(entry);
		_owner.OnViewAdded(entry);
	}

	public void RemoveProxiedObject(int id)
	{
		ProxiedElementEntry proxiedEntry = this.GetProxiedEntry(id);
		if (proxiedEntry != null)
		{
			RemoveProxiedEntry(proxiedEntry);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	protected virtual void RemoveProxiedEntry(ProxiedElementEntry entry)
	{
		_proxiedObjects.Remove(entry);
		_owner.OnViewRemoved(entry);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void PushPropertyToEntry(ProxiedElementEntry entry, PropertyPushInfo pushInfo)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		object propertyObject = pushInfo.Property.GetPropertyObject(_owner.ReflectedType, pushInfo.FavorDependencyProperty);
		IEditingElementPropertyDiscriminator owner = _owner;
		if (propertyObject is PropertyInfo)
		{
			PropertyInfo propertyInfo = propertyObject as PropertyInfo;
			if (propertyInfo.Name == "Resources")
			{
				return;
			}
			object obj = pushInfo.Value;
			if (pushInfo.Value != null && !pushInfo.Value.GetType().IsAssignableFrom(propertyInfo.PropertyType))
			{
				TypeConverterAttribute typeConverterAttribute = ReflectionHelpers.GetTypeConverterAttributeForProperty(propertyInfo) ?? ReflectionHelpers.GetTypeConverterAttributeForType(propertyInfo.PropertyType);
				if (typeConverterAttribute != null && Activator.CreateInstance(Type.GetType(typeConverterAttribute.ConverterTypeName)) is TypeConverter typeConverter && typeConverter.CanConvertFrom(pushInfo.Value.GetType()))
				{
					obj = typeConverter.ConvertFrom(pushInfo.Value);
				}
			}
			if (propertyInfo.Name.Equals("Name") && obj is QualifiedName)
			{
				propertyInfo.SetValue(entry.ProxiedElement, ((QualifiedName)obj).Leaf, null);
			}
			else
			{
				if (owner.ShouldPushPropertyToProxyElement(pushInfo.Property, entry))
				{
					propertyInfo.SetValue(entry.ProxiedElement, obj, null);
				}
				if (owner.ShouldPushPropertyToEditingElement(pushInfo.Property, entry))
				{
					propertyInfo.SetValue(entry.EditingElement, obj, null);
				}
			}
		}
		else
		{
			if (!(propertyObject is DependencyProperty))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "The property {0} does not exist for type {1}.", new object[2]
				{
					pushInfo.Property.FullName,
					_owner.ReflectedType.Name
				}));
			}
			DependencyProperty val = (DependencyProperty)propertyObject;
			if (val == FrameworkElement.NameProperty && pushInfo.Value is QualifiedName)
			{
				pushInfo.Value = ((QualifiedName)pushInfo.Value).Leaf;
			}
			if (owner.ShouldPushPropertyToProxyElement(pushInfo.Property, entry))
			{
				object proxiedElement = entry.ProxiedElement;
				((DependencyObject)((proxiedElement is DependencyObject) ? proxiedElement : null)).SetValue((DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null), pushInfo.Value);
			}
			if (owner.ShouldPushPropertyToEditingElement(pushInfo.Property, entry))
			{
				object editingElement = entry.EditingElement;
				((DependencyObject)((editingElement is DependencyObject) ? editingElement : null)).SetValue((DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null), pushInfo.Value);
			}
		}
		_owner.OnPropertyPushed(entry, pushInfo.Property, pushInfo.Value);
	}

	public void ClearPropertyOnAll(PropertyIdentifier property)
	{
		foreach (ProxiedElementEntry proxiedObject in _proxiedObjects)
		{
			ClearProperty(proxiedObject, property);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void ClearProperty(ProxiedElementEntry entry, PropertyIdentifier property)
	{
		object propertyObject = property.GetPropertyObject(_owner.ReflectedType, favorDependencyProperty: true);
		if (propertyObject is DependencyProperty)
		{
			object proxiedElement = entry.ProxiedElement;
			((DependencyObject)((proxiedElement is DependencyObject) ? proxiedElement : null)).ClearValue((DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null));
			return;
		}
		object value = (propertyObject as PropertyInfo).PropertyType.DefaultValue();
		PushPropertyToEntry(entry, new PropertyPushInfo
		{
			Property = property,
			FavorDependencyProperty = false,
			Value = value
		});
	}

	public void UpdateEditingElement(FrameworkElement proxiedElement, DependencyObject editingElement)
	{
		ProxiedElementEntry proxiedElementEntry = _proxiedObjects.FirstOrDefault((ProxiedElementEntry entry) => entry.ProxiedElement == proxiedElement);
		if (proxiedElementEntry != null)
		{
			int index = _proxiedObjects.IndexOf(proxiedElementEntry);
			_proxiedObjects.Remove(proxiedElementEntry);
			((Panel)((editingElement is Grid) ? editingElement : null)).Background = (Brush)(object)Brushes.Transparent;
			DesignerNodeProperties.SetModelElement(editingElement, Owner);
			DesignerNodeProperties.SetLocalModelElement(editingElement, Owner);
			ProxiedElementEntry proxiedElementEntry2 = new ProxiedElementEntry();
			proxiedElementEntry2.ProxiedElement = proxiedElement;
			proxiedElementEntry2.EditingElement = editingElement;
			proxiedElementEntry2.GeneratedFromTemplate = proxiedElementEntry.GeneratedFromTemplate;
			_proxiedObjects.Insert(index, proxiedElementEntry2);
		}
	}

	public void ClearProxiedObjects()
	{
		while (_proxiedObjects.Count != 0)
		{
			RemoveProxiedEntry(_proxiedObjects[0]);
		}
	}

	public virtual void ClearTemplateProxiedEntries()
	{
		List<ProxiedElementEntry> list = _proxiedObjects.Where((ProxiedElementEntry entry) => entry.GeneratedFromTemplate).ToList();
		foreach (ProxiedElementEntry item in list)
		{
			RemoveProxiedEntry(item);
		}
	}

	public virtual void OnAddedToVisualTree()
	{
	}

	public virtual void OnRemovedFromVisualTree()
	{
	}
}
