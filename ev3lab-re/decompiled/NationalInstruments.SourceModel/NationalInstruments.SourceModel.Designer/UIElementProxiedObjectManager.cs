using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

[ExportMetadata("ModelType", typeof(UIElementModel))]
[Export(typeof(IProxiedObjectManager))]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class UIElementProxiedObjectManager : ProxiedObjectManager
{
	public override void AddProxiedObject(ProxiedElementEntry entry)
	{
		base.AddProxiedObject(entry);
	}
}
