using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

[Export(typeof(Definition))]
[ModelDefinitionType("NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(DataLogExperiment))]
public class DataLogExperiment : Definition, IModel, IPartImportsSatisfiedNotification, IProvideScriptingCompanion
{
	[Import]
	public ICompositionHost Host { get; set; }

	public DataLogExperimentDataService DataLogExperimentDataService => Children[0] as DataLogExperimentDataService;

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "DataLogExperiment";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public VirtualInstrument ScriptingCompanion => DataLogExperimentDataService.ScriptingCompanion;

	public void OnImportsSatisfied()
	{
		DataLogExperimentDataService item = Host.CreateInstance<DataLogExperimentDataService>();
		Children.Add(item);
	}

	public IModelGenerator CreateGenerator()
	{
		return new DataLogExperimentGenerator();
	}

	public void EnsureScriptingCompanionExists()
	{
		DataLogExperimentDataService.EnsureScriptingCompanionExists();
	}

	public void ScriptCompanionVI()
	{
		DataLogExperimentDataService.ScriptCompanionVI();
	}
}
