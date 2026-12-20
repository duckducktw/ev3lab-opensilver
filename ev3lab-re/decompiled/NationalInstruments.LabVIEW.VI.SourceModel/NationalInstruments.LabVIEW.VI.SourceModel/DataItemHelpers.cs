using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class DataItemHelpers
{
	public static DataItem GetDataItem(this Element element, string name)
	{
		return VirtualInstrument.GetVirtualInstrument(element)?.GetDataItem(name);
	}

	public static DataItem GetDefaultPropertyDataItem(this XamlElement proxy)
	{
		proxy.TryGetDefaultDependencyProperty(out var info);
		PropertyIdentifier propertyName = info.PropertyName;
		return proxy.GetDataItemForBoundProperty(propertyName);
	}

	public static DataItem GetDataItemForBoundProperty(this XamlElement proxy, PropertyIdentifier propertyName)
	{
		return VirtualInstrument.GetVirtualInstrument(proxy)?.BindingManager.GetBoundProperties(proxy).FirstOrDefault((DataItemBinding binding) => binding.Property == propertyName)?.DataItem;
	}

	public static DataItem TryMakeDefaultDataItem(XamlElement proxy)
	{
		_ = proxy.ReflectedType;
		DataItem dataItem = new DataItem();
		dataItem.Name = proxy.Name;
		string text = dataItem.UpdateDataItemProperties(proxy, null);
		if (text == null || proxy.Parent is DataTemplateProxy)
		{
			return null;
		}
		VirtualInstrument.GetVirtualInstrument(proxy).DataItems.Add(dataItem);
		proxy.SetBinding(new PropertyIdentifier(text), dataItem);
		_ = string.Empty;
		PropertyIdentifier propertyIdentifier = new PropertyIdentifier("ParameterDirection", typeof(DesignerNodeProperties));
		if (proxy.IsValuePropertySet(propertyIdentifier))
		{
			try
			{
				dataItem.DefaultTerminalDirection = (Direction)Enum.Parse(typeof(Direction), proxy.GetValueProperty(propertyIdentifier) as string, ignoreCase: true);
			}
			catch (FormatException)
			{
			}
		}
		return dataItem;
	}

	public static bool IsTypeSupportedByBinding(IDataType type)
	{
		if (type.IsEnum)
		{
			return false;
		}
		if (type.IsPrimitive)
		{
			return true;
		}
		if (type.IsClass)
		{
			if (type.IsAssignableFrom(BuiltinDataType.String))
			{
				return true;
			}
			if (type.IsAssignableFrom(BuiltinDataType.FromType(typeof(Brush))))
			{
				return true;
			}
		}
		List<Type> list = new List<Type>();
		list.AddRange(type.CompiledType.GetInterfaces());
		if (type.IsInterface)
		{
			list.Add(type.CompiledType);
		}
		if (list.Contains(typeof(IEnumerable)))
		{
			if (type == BuiltinDataType.FromType(typeof(DoubleCollection)))
			{
				return false;
			}
			return true;
		}
		if (type.IsArray)
		{
			return IsTypeSupportedByBinding(type.GetElementType());
		}
		return false;
	}

	public static bool TryGetDefaultDependencyProperty(this XamlElement proxy, out DependencyPropertyInfo info)
	{
		info = default;
		Type reflectedType = proxy.ReflectedType;
		if (proxy is IProvidePropertyBindingBehavior providePropertyBindingBehavior)
		{
			IPropertyTypeModerator propertyTypeModerator = providePropertyBindingBehavior.CreateModerator();
			if (propertyTypeModerator != null)
			{
				string defaultProperty = propertyTypeModerator.GetDefaultProperty();
				if (defaultProperty != null)
				{
					if (string.IsNullOrEmpty(defaultProperty))
					{
						return false;
					}
					info.PropertyName = new PropertyIdentifier(defaultProperty);
				}
			}
		}
		if (info.PropertyName == null)
		{
			IEnumerable<PropertyInfo> properties = reflectedType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			IEnumerable<PropertyInfo> source = properties.Where((PropertyInfo p) => IsTypeSupportedByBinding(BuiltinDataType.FromType(p.PropertyType)) && p.CanWrite);
			object[] customAttributes = reflectedType.GetCustomAttributes(typeof(DefaultPropertyAttribute), inherit: true);
			if (customAttributes.Length > 0)
			{
				DefaultPropertyAttribute defaultValue = (DefaultPropertyAttribute)customAttributes[0];
				if (source.Any((PropertyInfo p) => p.Name.Equals(defaultValue.Name)))
				{
					info.PropertyName = new PropertyIdentifier(defaultValue.Name);
				}
			}
		}
		if (info.PropertyName != null)
		{
			object propertyObject = info.PropertyName.GetPropertyObject(reflectedType, favorDependencyProperty: true);
			DependencyProperty val = (DependencyProperty)((propertyObject is DependencyProperty) ? propertyObject : null);
			if (val != null)
			{
				info.PropertyType = proxy.GetPropertyType(info.PropertyName);
				return true;
			}
		}
		return false;
	}
}
