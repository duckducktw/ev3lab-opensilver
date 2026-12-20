using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.DataLogExperiment.Views.Design;

[FileExtension(".ev3e")]
[DefaultDocumentName("Experiment.ev3e")]
[RelativeImportance(0.3)]
[Export(typeof(IDocumentType))]
[Name(typeof(DataLogExperimentDocument))]
[ModelDefinitionType("NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment")]
public class DataLogExperimentDocumentType : DocumentType<DataLogExperimentDocument>
{
}
