using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Aggregation;

[ExportDefinition("DefaultTarget")]
[StaticBindingKeywords("DefaultTarget")]
public class DefaultTarget : Definition, IModel
{
	public string ModelName => "DefaultTarget";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public IModelGenerator CreateGenerator()
	{
		return new DefaultTargetGenerator();
	}
}
