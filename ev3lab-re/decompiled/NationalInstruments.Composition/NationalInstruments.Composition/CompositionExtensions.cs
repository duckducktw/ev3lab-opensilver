using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;

namespace NationalInstruments.Composition;

public static class CompositionExtensions
{
	public static T CreateInstance<T>(this CompositionContainer container) where T : class, new()
	{
		T exportedValueOrDefault = GetExportedValueOrDefault<T>(container);
		if (exportedValueOrDefault != null)
		{
			return exportedValueOrDefault;
		}
		T val = new T();
		container.SatisfyImportsOnce(val);
		return val;
	}

	public static T GetExportedValueOrDefault<T>(CompositionContainer container) where T : class
	{
		try
		{
			return container.GetExportedValueOrDefault<T>();
		}
		catch (CompositionException)
		{
			return null;
		}
	}

	[Conditional("DEBUG")]
	private static void ValidateNonShared<T>()
	{
		Attribute.GetCustomAttribute(typeof(T), typeof(PartCreationPolicyAttribute), inherit: true);
	}
}
