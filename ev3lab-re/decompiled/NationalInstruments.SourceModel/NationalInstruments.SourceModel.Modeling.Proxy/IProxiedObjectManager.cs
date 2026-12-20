using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
public interface IProxiedObjectManager
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	IEnumerable<ProxiedElementEntry> ProxiedEntries { get; }

	void Initialize(XamlElement owner);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	void AddProxiedObject(ProxiedElementEntry entry);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	void RemoveProxiedObject(int id);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	void ClearProxiedObjects();

	void PushPropertyToEntry(ProxiedElementEntry entry, PropertyPushInfo info);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	void ClearPropertyOnAll(PropertyIdentifier property);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "proxied", Justification = "TODO")]
	void UpdateEditingElement(FrameworkElement proxiedElement, DependencyObject editingElement);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	void ClearTemplateProxiedEntries();

	void OnAddedToVisualTree();

	void OnRemovedFromVisualTree();
}
