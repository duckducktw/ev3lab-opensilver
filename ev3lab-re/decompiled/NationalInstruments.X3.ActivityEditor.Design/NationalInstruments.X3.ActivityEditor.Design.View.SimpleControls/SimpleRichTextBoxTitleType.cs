using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[ExportMetadata("UniqueID", "RichTextTitle")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlType))]
public sealed class SimpleRichTextBoxTitleType : SimpleControlType<SimpleRichTextControl>, IProvideInitObject
{
	public object InitObject => 1;
}
