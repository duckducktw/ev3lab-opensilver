using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface IModel
{
	string ModelName { get; }

	IWiringBehavior DefaultWiringBehavior { get; }

	IList<ModelBatchRule> ModelBatchRules { get; }

	IModelGenerator CreateGenerator();
}
