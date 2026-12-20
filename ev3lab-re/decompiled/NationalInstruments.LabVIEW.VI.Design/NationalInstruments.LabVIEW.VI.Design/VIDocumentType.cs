using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[Name(typeof(VIDocument))]
[SmallImage("Presentation/Resources/bp_vi_16x16.png")]
[DefaultDocumentName("Untitled.vix")]
[Export(typeof(IDocumentType))]
[ModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[LargeImage("Presentation/Resources/bp_vi_32x32.png")]
[CreateNewSmallImage("Presentation/Resources/NewVi_16x16.png")]
[CreateNewLargeImage("Presentation/Resources/NewVi_32x32.png")]
[RelativeImportance(0.3)]
[FileExtension(".vix")]
public sealed class VIDocumentType : DocumentType<VIDocument>
{
}
