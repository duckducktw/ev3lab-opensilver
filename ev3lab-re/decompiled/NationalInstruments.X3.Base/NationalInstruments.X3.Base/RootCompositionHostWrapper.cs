using System.ComponentModel.Composition;
using NationalInstruments.Composition;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class RootCompositionHostWrapper
{
	public CompositionHost Host { get; private set; }

	public void Initialize(CompositionHost host)
	{
		Host = host;
	}
}
