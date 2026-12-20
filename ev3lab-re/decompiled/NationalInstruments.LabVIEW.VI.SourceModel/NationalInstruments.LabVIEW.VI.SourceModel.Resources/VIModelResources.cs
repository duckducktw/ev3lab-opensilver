using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Resources;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Resources;

[Export(typeof(IAssemblyResources))]
[ExportMetadata("ProvidedResourcesPrefix", "")]
[ExportMetadata("AssemblyName", "NationalInstruments.LabVIEW.VI.SourceModel")]
public class VIModelResources : IAssemblyResources
{
	private static ResourceManager _contextHelpResourceManager;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static VIModelResources()
	{
		_contextHelpResourceManager = new ResourceManager("NationalInstruments.LabVIEW.VI.SourceModel.Resources.ContextHelp.resources", typeof(VIModelResources).Assembly);
	}

	public ResourceManager GetResources()
	{
		return _contextHelpResourceManager;
	}
}
