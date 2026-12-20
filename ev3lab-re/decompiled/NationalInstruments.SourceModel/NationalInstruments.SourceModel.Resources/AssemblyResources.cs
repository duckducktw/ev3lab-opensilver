using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Resources;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.SourceModel.Resources;

[ExportMetadata("ProvidedResourcesPrefix", "")]
[Export(typeof(IAssemblyResources))]
[ExportMetadata("AssemblyName", "NationalInstruments.SourceModel")]
public class AssemblyResources : IAssemblyResources
{
	private static System.Resources.ResourceManager _contextHelpResourceManager;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static AssemblyResources()
	{
		_contextHelpResourceManager = new System.Resources.ResourceManager("NationalInstruments.SourceModel.Resources.MessageResources", typeof(AssemblyResources).Assembly);
	}

	public System.Resources.ResourceManager GetResources()
	{
		return _contextHelpResourceManager;
	}
}
