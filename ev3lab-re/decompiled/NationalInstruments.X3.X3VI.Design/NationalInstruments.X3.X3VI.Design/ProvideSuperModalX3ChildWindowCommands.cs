using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(IProvideSuperModalX3ChildWindowCommands))]
public class ProvideSuperModalX3ChildWindowCommands : IProvideSuperModalX3ChildWindowCommands
{
	[Import]
	public RootMenuRibbonProvider RootMenuRibbonProvider { get; set; }

	public void ProvideCommands(UIElement forWho)
	{
		RootMenuRibbonProvider.AddSuperModalCommandBindings(forWho.GetCommandBindings(), allowElsewhere: false);
	}
}
