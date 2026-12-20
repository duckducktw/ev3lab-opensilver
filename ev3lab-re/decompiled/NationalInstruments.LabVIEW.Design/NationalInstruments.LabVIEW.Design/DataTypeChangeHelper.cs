using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace NationalInstruments.LabVIEW.Design;

public static class DataTypeChangeHelper
{
	private static Dictionary<Type, List<string>> _allEntangledProperties = null;

	private static object _lockObject = new object();

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", Justification = "False positives being generated on build machines")]
	private static List<string> GenerateEntangledPropertiesList(IEnumerable<Type> adaptableTypes)
	{
		List<string> list = new List<string>();
		bool flag = true;
		PropertyInfo[] array = null;
		foreach (Type adaptableType in adaptableTypes)
		{
			PropertyInfo[] array2 = (from t in adaptableType.GetProperties()
				orderby t.Name
				select t).ToArray();
			if (flag)
			{
				array = array2;
				flag = false;
				continue;
			}
			int num = array2.Count();
			for (int num2 = 0; num2 < num; num2++)
			{
				if ((object)array[num2].PropertyType != array2[num2].PropertyType)
				{
					list.Add(array[num2].Name);
				}
			}
		}
		return list;
	}

	public static IEnumerable<string> GetEntangledProperties(IEnumerable<Type> adaptableTypes)
	{
		if (adaptableTypes == null || !adaptableTypes.Any())
		{
			throw new ArgumentException("adaptableTypes must have at least one element");
		}
		List<string> value;
		lock (_lockObject)
		{
			if (_allEntangledProperties == null)
			{
				_allEntangledProperties = new Dictionary<Type, List<string>>();
			}
			if (!_allEntangledProperties.TryGetValue(adaptableTypes.First(), out value))
			{
				value = GenerateEntangledPropertiesList(adaptableTypes);
				foreach (Type adaptableType in adaptableTypes)
				{
					_allEntangledProperties[adaptableType] = value;
				}
			}
		}
		return value;
	}
}
