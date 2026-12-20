using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
public sealed class NullProxiedObjectManager : IProxiedObjectManager
{
	public IEnumerable<ProxiedElementEntry> ProxiedEntries => Enumerable.Empty<ProxiedElementEntry>();

	void IProxiedObjectManager.Initialize(XamlElement owner)
	{
	}

	public void AddProxiedObject(ProxiedElementEntry entry)
	{
	}

	public void RemoveProxiedObject(int id)
	{
	}

	public void ClearProxiedObjects()
	{
	}

	public void PushPropertyToEntry(ProxiedElementEntry entry, PropertyPushInfo info)
	{
	}

	public void ClearPropertyOnAll(PropertyIdentifier property)
	{
	}

	public void UpdateEditingElement(FrameworkElement proxiedElement, DependencyObject editingElement)
	{
	}

	public void ClearTemplateProxiedEntries()
	{
	}

	public void OnAddedToVisualTree()
	{
	}

	public void OnRemovedFromVisualTree()
	{
	}
}
