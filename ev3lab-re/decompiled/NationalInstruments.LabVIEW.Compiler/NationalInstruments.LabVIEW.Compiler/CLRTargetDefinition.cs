using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.Compiler;

[ExportDefinition("InProcessCLRTarget")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
public class CLRTargetDefinition : Definition, IModel
{
	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "InProcessCLRTarget";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IModelGenerator CreateGenerator()
	{
		return new CLRTargetGenerator();
	}
}
