using System.ComponentModel.Composition;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

[CreateNewLargeImage("")]
[CreateNewSmallImage("")]
[ModelDefinitionType("X3VIDocument")]
[SmallImage("")]
[LargeImage("")]
[FileExtension(".ev3p")]
[RelativeImportance(0.3)]
[DefaultDocumentName("")]
[Name(typeof(X3VIDocument))]
[Export(typeof(IDocumentType))]
public sealed class X3VIDocumentType : DocumentType<X3VIDocument>
{
	public override string OverrideDefaultDocumentName => "Program.ev3p";
}
