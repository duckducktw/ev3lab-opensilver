using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[ExportDefinition("VIVMTarget")]
public class VIVirtualMachineTargetDefinition : Definition, IModel
{
	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "VIVMTarget";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IModelGenerator CreateGenerator()
	{
		return new VIVirtualMachineTargetGenerator();
	}
}
