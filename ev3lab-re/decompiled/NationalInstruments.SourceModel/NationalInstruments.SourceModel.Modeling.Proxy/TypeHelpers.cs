using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class TypeHelpers
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static bool IsListType(this Type t)
	{
		if ((object)t == null)
		{
			return false;
		}
		Type[] interfaces = t.GetInterfaces();
		if (!interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.Generic.IList`1", StringComparison.Ordinal)))
		{
			return interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.IList", StringComparison.Ordinal));
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static bool IsDictionaryType(this Type t)
	{
		if ((object)t == null)
		{
			return false;
		}
		Type[] interfaces = t.GetInterfaces();
		if (!interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.Generic.IDictionary`1", StringComparison.Ordinal)))
		{
			return interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.IDictionary", StringComparison.Ordinal));
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static bool IsCollectionType(this Type t)
	{
		if ((object)t == null)
		{
			return false;
		}
		Type[] interfaces = t.GetInterfaces();
		if (!interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.Generic.ICollection`1", StringComparison.Ordinal)))
		{
			return interfaces.Any((Type i) => i.FullName.StartsWith("System.Collections.ICollection", StringComparison.Ordinal));
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public static object DefaultValue(this Type t)
	{
		if (typeof(ValueType).IsAssignableFrom(t))
		{
			return Activator.CreateInstance(t);
		}
		return null;
	}
}
