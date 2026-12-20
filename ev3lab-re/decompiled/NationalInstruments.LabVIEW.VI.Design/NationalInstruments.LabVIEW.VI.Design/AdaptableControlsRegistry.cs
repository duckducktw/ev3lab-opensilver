using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.LabVIEW.VI.Design;

[Export(typeof(IAdaptableControlsRegistry))]
public class AdaptableControlsRegistry : IAdaptableControlsRegistry
{
	private Dictionary<Type, string> _registeredControlTypes;

	private Dictionary<Type, Collection<Type>> _allAdaptableTypes;

	private bool _pluginsNeedsUpdating = true;

	private IEnumerable<Lazy<IRegisterAdaptableControls>> _plugins;

	private readonly object _lockObject = new object();

	[ImportMany(AllowRecomposition = true)]
	public IEnumerable<Lazy<IRegisterAdaptableControls>> Plugins
	{
		get
		{
			lock (_lockObject)
			{
				return _plugins;
			}
		}
		set
		{
			lock (_lockObject)
			{
				_plugins = value;
				_pluginsNeedsUpdating = true;
			}
		}
	}

	private bool ControlsCanAdapt(Type alphaType, Type betaType)
	{
		Type baseType = alphaType.BaseType;
		Type baseType2 = betaType.BaseType;
		if (!baseType.IsGenericType || !baseType2.IsGenericType)
		{
			return false;
		}
		if ((object)alphaType == betaType)
		{
			return true;
		}
		baseType = baseType.GetGenericTypeDefinition();
		baseType2 = baseType2.GetGenericTypeDefinition();
		if ((object)baseType != baseType2)
		{
			return false;
		}
		if (_registeredControlTypes[alphaType] != _registeredControlTypes[betaType])
		{
			return false;
		}
		var first = from property in alphaType.GetProperties()
			orderby property.Name
			select new { property.Name, property.CanRead, property.CanWrite };
		var second = from property in betaType.GetProperties()
			orderby property.Name
			select new { property.Name, property.CanRead, property.CanWrite };
		if (!first.SequenceEqual(second))
		{
			return false;
		}
		return true;
	}

	private void RegisterControlsIfNeeded()
	{
		if (_registeredControlTypes == null)
		{
			_registeredControlTypes = new Dictionary<Type, string>();
		}
		else if (_pluginsNeedsUpdating)
		{
			_registeredControlTypes.Clear();
		}
		if (!_pluginsNeedsUpdating)
		{
			return;
		}
		_pluginsNeedsUpdating = false;
		if (Plugins == null)
		{
			return;
		}
		foreach (Lazy<IRegisterAdaptableControls> plugin in Plugins)
		{
			_registeredControlTypes.AddRange(plugin.Value.GetRegistry());
		}
	}

	private Collection<Type> GenerateAdaptableTypeList(Type t)
	{
		RegisterControlsIfNeeded();
		IEnumerable<Type> keys = _registeredControlTypes.Keys;
		if (keys.Count() == 0)
		{
			return null;
		}
		Collection<Type> collection = new Collection<Type>();
		foreach (Type item in keys)
		{
			if (!ControlsCanAdapt(t, item))
			{
				continue;
			}
			Type[] genericArgsUsedToConstructType = GetGenericArgsUsedToConstructType(item);
			if (genericArgsUsedToConstructType == null)
			{
				continue;
			}
			Type type = null;
			Type type2 = item;
			foreach (Type item2 in collection)
			{
				Type[] genericArgsUsedToConstructType2 = GetGenericArgsUsedToConstructType(item2);
				if (!Enumerable.SequenceEqual(genericArgsUsedToConstructType2, genericArgsUsedToConstructType))
				{
					continue;
				}
				type2 = null;
				bool flag = item.Assembly.FullName.StartsWith("NationalInstruments.", StringComparison.CurrentCulture);
				bool flag2 = item2.Assembly.FullName.StartsWith("NationalInstruments.", StringComparison.CurrentCulture);
				if (flag2 != flag)
				{
					if (flag)
					{
						type = item2;
						type2 = item;
					}
					break;
				}
				bool flag3 = item2.Name.StartsWith("NationalInstruments.", StringComparison.CurrentCulture);
				bool flag4 = item.Name.StartsWith("NationalInstruments.", StringComparison.CurrentCulture);
				if (flag3 != flag4)
				{
					if (flag4)
					{
						type = item2;
						type2 = item;
					}
				}
				else if (string.Compare(item.Name, item2.Name, StringComparison.CurrentCulture) < 0)
				{
					type = item2;
					type2 = item;
				}
				break;
			}
			if ((object)type != null)
			{
				collection.Remove(type);
			}
			if ((object)type2 != null)
			{
				collection.Add(item);
			}
		}
		return collection;
	}

	public Collection<Type> GetAdaptableTypes(Type t)
	{
		lock (_lockObject)
		{
			if (_allAdaptableTypes == null)
			{
				_allAdaptableTypes = new Dictionary<Type, Collection<Type>>();
			}
			else if (_allAdaptableTypes.ContainsKey(t))
			{
				return _allAdaptableTypes[t];
			}
			Collection<Type> collection = GenerateAdaptableTypeList(t);
			if (collection == null || collection.Count == 0 || (collection.Count == 1 && (object)collection[0] == t))
			{
				_allAdaptableTypes[t] = null;
				return null;
			}
			foreach (Type item in collection)
			{
				_allAdaptableTypes[item] = collection;
			}
			return collection;
		}
	}

	public Type[] GetGenericArgsUsedToConstructType(Type type)
	{
		return GenericTypeHelper.GetGenericArgsUsedToConstructType(type);
	}
}
