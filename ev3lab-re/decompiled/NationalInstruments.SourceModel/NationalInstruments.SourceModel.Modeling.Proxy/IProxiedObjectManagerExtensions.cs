using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
public static class IProxiedObjectManagerExtensions
{
	public static void PushPropertyToAll(this IProxiedObjectManager manager, PropertyPushInfo info)
	{
		foreach (ProxiedElementEntry proxiedEntry in manager.ProxiedEntries)
		{
			manager.PushPropertyToEntry(proxiedEntry, info);
		}
	}

	public static void PushPropertyToAll(this IProxiedObjectManager manager, PropertyIdentifier property, bool favorDependencyProperty, Func<ProxiedElementEntry, object> valueFunction)
	{
		foreach (ProxiedElementEntry proxiedEntry in manager.ProxiedEntries)
		{
			manager.PushPropertyToEntry(proxiedEntry, new PropertyPushInfo
			{
				Property = property,
				FavorDependencyProperty = favorDependencyProperty,
				Value = valueFunction(proxiedEntry)
			});
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public static ProxiedElementEntry GetProxiedEntry(this IProxiedObjectManager manager, int id)
	{
		return manager.ProxiedEntries.FirstOrDefault((ProxiedElementEntry entry) => entry.Id == id);
	}
}
