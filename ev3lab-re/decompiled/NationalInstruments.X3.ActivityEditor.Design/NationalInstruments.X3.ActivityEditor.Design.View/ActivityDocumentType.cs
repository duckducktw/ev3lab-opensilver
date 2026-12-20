using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(IDocumentType))]
[FileExtension(".x3a")]
[DefaultDocumentName("Untitled.x3a")]
[Name(typeof(ActivityDocument))]
[ModelDefinitionType("NationalInstruments.GuidedHelpFramework.Model.GuidedHelp")]
[RelativeImportance(0.3)]
public class ActivityDocumentType : DocumentType<ActivityDocument>
{
}
