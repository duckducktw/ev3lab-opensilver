using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public sealed class PropertyIdentifier
{
	private struct TypeWrapper
	{
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		public Type WrappedType { get; private set; }

		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		public TypeWrapper(Type type)
		{
			this = default;
			WrappedType = type;
		}

		public override bool Equals(object obj)
		{
			TypeWrapper? typeWrapper = obj as TypeWrapper?;
			if (!typeWrapper.HasValue)
			{
				return false;
			}
			return (object)WrappedType == typeWrapper.Value.WrappedType;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	private class PropertyObjectEntry
	{
		public Type ObjectType { get; set; }

		public object PropertyObject { get; set; }
	}

	private class PropertyUsageEntry
	{
		public Type ObjectType { get; set; }

		public PropertyUsageAttribute Usage { get; set; }
	}

	private string _name;

	private Type _attachedType;

	private string _fullName;

	private List<PropertyObjectEntry> _propertyObjects = new List<PropertyObjectEntry>();

	private List<PropertyObjectEntry> _favorDependencyPropertyObjects = new List<PropertyObjectEntry>();

	private List<PropertyUsageEntry> _propertyUsages = new List<PropertyUsageEntry>();

	private List<PropertyUsageEntry> _favorDependenctPropertyUsages = new List<PropertyUsageEntry>();

	public static readonly PropertyIdentifier Empty = new PropertyIdentifier(string.Empty);

	public static readonly PropertyIdentifier CanvasLeft = new PropertyIdentifier("Left", typeof(Canvas));

	public static readonly PropertyIdentifier CanvasTop = new PropertyIdentifier("Top", typeof(Canvas));

	public static readonly PropertyIdentifier Width = new PropertyIdentifier("Width");

	public static readonly PropertyIdentifier Height = new PropertyIdentifier("Height");

	public static readonly PropertyIdentifier ActualWidth = new PropertyIdentifier("ActualWidth");

	public static readonly PropertyIdentifier ActualHeight = new PropertyIdentifier("ActualHeight");

	public static readonly PropertyIdentifier LayoutTransform = new PropertyIdentifier("LayoutTransform");

	public static readonly PropertyIdentifier RenderTransform = new PropertyIdentifier("RenderTransform");

	public static readonly PropertyIdentifier CenterX = new PropertyIdentifier("CenterX");

	public static readonly PropertyIdentifier CenterY = new PropertyIdentifier("CenterY");

	public static readonly PropertyIdentifier MinWidth = new PropertyIdentifier("MinWidth");

	public static readonly PropertyIdentifier MinHeight = new PropertyIdentifier("MinHeight");

	public static readonly PropertyIdentifier MaxWidth = new PropertyIdentifier("MaxWidth");

	public static readonly PropertyIdentifier MaxHeight = new PropertyIdentifier("MaxHeight");

	public static readonly PropertyIdentifier Children = new PropertyIdentifier("Children");

	public static readonly PropertyIdentifier Angle = new PropertyIdentifier("Angle");

	public static readonly PropertyIdentifier Background = new PropertyIdentifier("Background");

	public static readonly PropertyIdentifier DataContext = new PropertyIdentifier("DataContext");

	public static readonly PropertyIdentifier NameIdentifier = new PropertyIdentifier("Name");

	public static readonly PropertyIdentifier Content = new PropertyIdentifier("Content");

	public static readonly PropertyIdentifier SelectedItem = new PropertyIdentifier("SelectedItem");

	public static readonly PropertyIdentifier Margin = new PropertyIdentifier("Margin");

	public static readonly PropertyIdentifier HorizontalAlignment = new PropertyIdentifier("HorizontalAlignment");

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Veritcal", Justification = "TODO")]
	public static readonly PropertyIdentifier VeritcalAlignment = new PropertyIdentifier("VerticalAlignment");

	public string Name => _name;

	public string FullName => _fullName;

	public Type AttachedType => _attachedType;

	public PropertyIdentifier(string name, Type attachedType)
	{
		_name = name;
		_attachedType = attachedType;
		_fullName = (((object)_attachedType != null) ? (_attachedType.Name + ".") : string.Empty) + _name;
	}

	public PropertyIdentifier(string name)
	{
		_name = name;
		_attachedType = null;
		_fullName = _name;
	}

	public object GetPropertyObject(Type objectType, bool favorDependencyProperty)
	{
		List<PropertyObjectEntry> list = _propertyObjects;
		if (favorDependencyProperty)
		{
			list = _favorDependencyPropertyObjects;
		}
		object obj = null;
		PropertyObjectEntry propertyObjectEntry = list.Where((PropertyObjectEntry e) => (object)e.ObjectType == objectType).FirstOrDefault();
		if (propertyObjectEntry != null)
		{
			return propertyObjectEntry.PropertyObject;
		}
		if ((object)objectType != null)
		{
			PropertyInfo propertyForType = ReflectionHelpers.GetPropertyForType(objectType, Name);
			if (!favorDependencyProperty)
			{
				if ((object)propertyForType != null)
				{
					obj = propertyForType;
				}
				else if (typeof(DependencyObject).IsAssignableFrom(objectType))
				{
					obj = GetAttachedPropertyObject(AttachedType ?? objectType);
				}
			}
			else if (typeof(DependencyObject).IsAssignableFrom(objectType))
			{
				obj = ((object)GetAttachedPropertyObject(AttachedType ?? objectType)) ?? ((object)propertyForType);
			}
			else if ((object)propertyForType != null)
			{
				obj = propertyForType;
			}
		}
		propertyObjectEntry = new PropertyObjectEntry();
		propertyObjectEntry.PropertyObject = obj;
		propertyObjectEntry.ObjectType = objectType;
		list.Add(propertyObjectEntry);
		return obj;
	}

	public Type GetTypeConverterType(Type objectType)
	{
		PropertyInfo propertyForType = ReflectionHelpers.GetPropertyForType(objectType, Name);
		if ((object)propertyForType != null)
		{
			TypeConverterAttribute typeConverterAttributeForProperty = ReflectionHelpers.GetTypeConverterAttributeForProperty(propertyForType);
			if (typeConverterAttributeForProperty == null)
			{
				return null;
			}
			return Type.GetType(typeConverterAttributeForProperty.ConverterTypeName);
		}
		return null;
	}

	public PropertyUsageAttribute GetPropertyUsage(Type objectType, bool favorDependencyProperty)
	{
		List<PropertyUsageEntry> list = _propertyUsages;
		if (favorDependencyProperty)
		{
			list = _favorDependenctPropertyUsages;
		}
		PropertyUsageAttribute propertyUsageAttribute = null;
		PropertyUsageEntry propertyUsageEntry = list.Where((PropertyUsageEntry e) => (object)e.ObjectType == objectType).FirstOrDefault();
		if (propertyUsageEntry != null)
		{
			return propertyUsageEntry.Usage;
		}
		if ((object)objectType != null)
		{
			MemberInfo memberInfo = ReflectionHelpers.GetPropertyForType(objectType, Name);
			if (!favorDependencyProperty)
			{
				if ((object)memberInfo == null)
				{
					memberInfo = GetAttachedPropertyField(AttachedType ?? objectType);
				}
			}
			else if (typeof(DependencyObject).IsAssignableFrom(objectType))
			{
				memberInfo = GetAttachedPropertyField(AttachedType ?? objectType);
			}
			propertyUsageAttribute = (((object)memberInfo != null) ? (memberInfo.GetCustomAttributes(typeof(PropertyUsageAttribute), inherit: false).FirstOrDefault() as PropertyUsageAttribute) : null);
		}
		propertyUsageEntry = new PropertyUsageEntry();
		propertyUsageEntry.Usage = propertyUsageAttribute;
		propertyUsageEntry.ObjectType = objectType;
		list.Add(propertyUsageEntry);
		return propertyUsageAttribute;
	}

	private FieldInfo GetAttachedPropertyField(Type objectType)
	{
		return ReflectionHelpers.StaticDependencyPropertyFields(objectType).FirstOrDefault((FieldInfo fieldInfo) => fieldInfo.Name == Name + "Property");
	}

	private DependencyProperty GetAttachedPropertyObject(Type objectType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		FieldInfo attachedPropertyField = GetAttachedPropertyField(objectType);
		if ((object)attachedPropertyField == null)
		{
			return null;
		}
		return (DependencyProperty)attachedPropertyField.GetValue(null);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj is PropertyIdentifier)
		{
			if (Name == ((PropertyIdentifier)obj).Name)
			{
				return (object)AttachedType == ((PropertyIdentifier)obj).AttachedType;
			}
			return false;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(PropertyIdentifier lhs, PropertyIdentifier rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return lhs.Equals(rhs);
		}
		return object.ReferenceEquals(rhs, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(PropertyIdentifier lhs, PropertyIdentifier rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return !lhs.Equals(rhs);
		}
		return !object.ReferenceEquals(rhs, null);
	}

	public override int GetHashCode()
	{
		return ((Name != null) ? Name.GetHashCode() : 0) ^ (((object)AttachedType != null) ? AttachedType.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return _fullName;
	}
}
