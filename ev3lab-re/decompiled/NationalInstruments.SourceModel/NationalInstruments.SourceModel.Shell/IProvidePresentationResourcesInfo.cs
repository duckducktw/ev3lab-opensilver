using System.ComponentModel;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvidePresentationResourcesInfo
{
	[DefaultValue("")]
	string ModelDefinitionType { get; }

	[DefaultValue("")]
	string RootDiagramType { get; }

	[DefaultValue("")]
	string PresentationTypes { get; }
}
