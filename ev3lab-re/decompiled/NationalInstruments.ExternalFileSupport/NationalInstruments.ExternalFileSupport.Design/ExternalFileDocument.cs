using System;
using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ExternalFileSupport.Design;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ExternalFileDocument))]
public class ExternalFileDocument : SourceFileDocument
{
	public const string DefaultDocumentName = "Untitled.eft";

	public override IDocumentEditControlInfo CreatePrimaryEditControl()
	{
		throw new InvalidOperationException("This should never be called. It's an intermediate document");
	}
}
