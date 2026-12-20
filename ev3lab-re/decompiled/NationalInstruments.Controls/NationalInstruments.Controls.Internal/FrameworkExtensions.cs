using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class FrameworkExtensions
{
	public const int ScrollWheelDeltaForOneLine = 120;

	private const string PropertySuffix = "Property";

	private static readonly Dictionary<DependencyProperty, string> _dependencyPropertyNames = new Dictionary<DependencyProperty, string>();

	private static readonly Dictionary<DependencyProperty, Type> _dependencyPropertyTypes = new Dictionary<DependencyProperty, Type>();

	public static void RegisterNonPublicDependencyProperty(this DependencyProperty property, string name, Type propertyType)
	{
		_dependencyPropertyNames[property] = name;
		_dependencyPropertyTypes[property] = propertyType;
	}

	public static IEnumerable<DependencyObject> GetVisualChildren(this DependencyObject parent)
	{
		int childCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childCount; i++)
		{
			yield return VisualTreeHelper.GetChild(parent, i);
		}
	}

	public static IEnumerable<T> GetAncestorsInclusive<T>(this DependencyObject element) where T : DependencyObject
	{
		for (DependencyObject d = element; d != null; d = VisualTreeHelper.GetParent(d))
		{
			T item = (T)(object)((d is T) ? d : null);
			if (item != null)
			{
				yield return item;
			}
		}
	}

	public static T GetAncestor<T>(this DependencyObject element) where T : DependencyObject
	{
		using (IEnumerator<T> enumerator = element.GetAncestorsInclusive<T>().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return default;
	}

	public static T GetInheritedReferenceProperty<T>(this DependencyObject element, DependencyProperty property) where T : class
	{
		return (from d in element.GetAncestorsInclusive<DependencyObject>()
			select d.GetValue(property).AssertTypeOrNull<T>(new string[0]) into v
			where v != null
			select v).FirstOrDefault();
	}

	public static TValue GetInheritedValueProperty<TElement, TValue>(this TElement element, Func<TElement, TValue> getProperty) where TElement : DependencyObject
	{
		TElement arg = ((DependencyObject)(object)element).GetAncestorsInclusive<TElement>().Skip(1).FirstOrDefault() ?? element;
		return getProperty(arg);
	}

	public static string GetName(this DependencyProperty property, Type declaringType)
	{
		Type type = declaringType;
		while (!_dependencyPropertyNames.ContainsKey(property))
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if ((object)fieldInfo.FieldType == typeof(DependencyProperty) && fieldInfo.Name.OrdinalEndsWith("Property"))
				{
					string value = fieldInfo.Name.Substring(0, fieldInfo.Name.Length - "Property".Length);
					DependencyProperty key = fieldInfo.GetValue(null).AssertType<DependencyProperty>(new string[0]);
					_dependencyPropertyNames[key] = value;
				}
			}
			type = type.BaseType;
		}
		return _dependencyPropertyNames[property];
	}

	public static Type GetPropertyType(this DependencyProperty property, Type declaringType)
	{
		if (!_dependencyPropertyTypes.ContainsKey(property))
		{
			string name = property.GetName(declaringType);
			PropertyInfo property2 = declaringType.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			_dependencyPropertyTypes[property] = property2.PropertyType;
		}
		return _dependencyPropertyTypes[property];
	}

	public static Binding CreateBinding(this object bindingSource, DependencyProperty property)
	{
		string name = property.GetName(bindingSource.GetType());
		return bindingSource.CreateBinding(name);
	}

	public static Binding CreateBinding(this object bindingSource, string propertyName)
	{
		return bindingSource.CreateBinding(propertyName, null);
	}

	public static Binding CreateBinding(this object bindingSource, string propertyName, IValueConverter converter)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		Binding val = new Binding();
		val.Source = bindingSource;
		val.Path = new PropertyPath(propertyName, new object[0]);
		val.Converter = converter;
		return val;
	}

	public static void ClearBinding(this DependencyObject target, DependencyProperty property)
	{
		target.ClearValue(property);
	}

	public static void RegisterClassCommandBindings(this Type classType, params CommandBinding[] commandBindings)
	{
		commandBindings.ForEach((CommandBinding binding) =>
		{
			CommandManager.RegisterClassCommandBinding(classType, binding);
		});
	}

	[Conditional("SL3_0")]
	public static void EnableSilverlightClassCommandBindings(this Control element)
	{
		((UIElement)(object)element).GetCommandBindings();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Arguments intentionally unused.")]
	public static void AddLogicalChild(this FrameworkElement element, object child)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Arguments intentionally unused.")]
	public static void RemoveLogicalChild(this FrameworkElement element, object child)
	{
	}

	public static bool IsHorizontal(this Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return (int)orientation == 1;
	}

	public static bool IsVertical(this Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return (int)orientation == 0;
	}
}
