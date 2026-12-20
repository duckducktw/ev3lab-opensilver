using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.DataLogExperiment.Views.Design;

[Export(typeof(DataLogExperimentDocument))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class DataLogExperimentDocument : SourceFileDocument, IRequirePreRunNotification
{
	public const string DefaultDocumentName = "Experiment.ev3e";

	public NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment DataLogExperiment { get; set; }

	public bool CanDownloadAndRun => true;

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	public override IDocumentEditControlInfo CreatePrimaryEditControl()
	{
		return new DocumentEditControlInfo<DataLogExperimentDocumentEditControl>(this, DataLogExperiment, "DataLogging Portal", string.Empty, string.Empty);
	}

	public override IEnumerable<IDocumentEditControlInfo> CreateDefaultEditControls()
	{
		List<IDocumentEditControlInfo> list = new List<IDocumentEditControlInfo>();
		list.Add(new DocumentEditControlInfo<DataLogExperimentDocumentEditControl>(this, DataLogExperiment, "DataLogging Portal", string.Empty, string.Empty));
		return list;
	}

	public DataLogExperimentDocument()
	{
		if (!ConfigTokens.DataloggingVersion)
		{
			MessageDialog.ShowWarning(MLS.FeatureNotIncluded, GeneralEditor.OkButton, null);
		}
	}

	public override void InitializeToEnvoy(Envoy item)
	{
		base.InitializeToEnvoy(item);
		DataLogExperiment = (NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment)SourceFile.MainDefinition;
		DataLogExperiment.DataLogExperimentDataService.EnsureScriptingCompanionExists();
	}

	public override void FinalizeClose()
	{
		if (DataLogExperiment.DataLogExperimentDataService.ScriptingCompanionEnvoy != null)
		{
			DataLogExperiment.DataLogExperimentDataService.ScriptingCompanionEnvoy.Delete(null, prompt: false, null);
		}
		base.FinalizeClose();
	}

	private bool DownloadAndRunScriptCompanion()
	{
		X3ApplicationFeatureSet x3ApplicationFeatureSet = (X3ApplicationFeatureSet)ApplicationFeatureSet;
		if (x3ApplicationFeatureSet.TargetType != "PBR")
		{
			return false;
		}
		string companionName = Path.ChangeExtension(DocumentName, ".ev3p");
		if ((from element in Envoy.Project.GetDescendantsBreadthFirst(null)
			where element is Envoy envoy && envoy.Name.ToString() == companionName && element is DefinitionReference
			select element).FirstOrDefault() is DefinitionReference definitionReference)
		{
			Action<SourceFile, Exception> loadComplete = (SourceFile s, Exception e) =>
			{
				if (e == null)
				{
					VIDocument viDocument2 = DocumentManager.BindDocument(s) as VIDocument;
					DownloadAndRunScriptCompanionCore(viDocument2);
				}
			};
			if (definitionReference.Definition == null)
			{
				definitionReference.BeginLoad(loadComplete, Host.Dispatcher);
			}
			else
			{
				VIDocument viDocument = DocumentManager.BindDocument(definitionReference) as VIDocument;
				DownloadAndRunScriptCompanionCore(viDocument);
			}
			return true;
		}
		return false;
	}

	private void DownloadAndRunScriptCompanionCore(VIDocument viDocument)
	{
		viDocument.DoExecute();
	}

	public void GoingToRun(Action action)
	{
		DataLogExperiment.DataLogExperimentDataService.StartDataLogSession(action);
	}

	public override DocumentCloseEditorState CanCloseEditors(IEnumerable<DocumentEditControl> editors, SaveComplete canCloseComplete)
	{
		return base.CanCloseEditors(editors, canCloseComplete);
	}
}
