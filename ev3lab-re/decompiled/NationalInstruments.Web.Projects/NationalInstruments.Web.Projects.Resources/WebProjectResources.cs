using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Resources;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.Web.Projects.Resources;

[ExportMetadata("ProvidedResourcesPrefix", "ProjSvc_")]
[Export(typeof(IAssemblyResources))]
[ExportMetadata("AssemblyName", "NationalInstruments.Web.Projects")]
public class WebProjectResources : IAssemblyResources
{
	private static ResourceManager _webProjectResourceManager;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static WebProjectResources()
	{
		_webProjectResourceManager = new ResourceManager("NationalInstruments.Web.Projects.Resources.ProjectServiceResources", typeof(WebProjectResources).Assembly);
	}

	public ResourceManager GetResources()
	{
		return _webProjectResourceManager;
	}
}
