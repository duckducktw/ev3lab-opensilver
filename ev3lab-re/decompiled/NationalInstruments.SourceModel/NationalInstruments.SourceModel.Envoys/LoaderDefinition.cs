using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

[ModelDefinitionType("NationalInstruments.SourceModel.Envoys.LoaderDefinition")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(LoaderDefinition))]
[Export(typeof(Definition))]
public class LoaderDefinition : Definition, IModel
{
	public const string ModelDefinitionTypeString = "NationalInstruments.SourceModel.Envoys.LoaderDefinition";

	public string Location { get; set; }

	public string ModelName => "LoaderDefinition File";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public bool Matches(string referenceName, string location)
	{
		if (!string.IsNullOrEmpty(Location) && Location != location)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(Name.ToString()) && Name.ToString() != referenceName)
		{
			return false;
		}
		return true;
	}

	public IModelGenerator CreateGenerator()
	{
		return File.Host.CreateInstance<LoaderDefinitionGenerator>();
	}
}
