using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(ActivityDocument))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ActivityDocument : SourceFileDocument
{
	public const string DefaultDocumentName = "Untitled.x3a";

	public GuidedHelp Activity { get; set; }

	public override DocumentEditControl ActiveEditControl => Editors.FirstOrDefault();

	public override IDocumentEditControlInfo CreatePrimaryEditControl()
	{
		return new DocumentEditControlInfo<ActivityDocumentEditControl>(this, Activity, "Activity Editor", string.Empty, string.Empty);
	}

	public override IEnumerable<IDocumentEditControlInfo> CreateDefaultEditControls()
	{
		List<IDocumentEditControlInfo> list = new List<IDocumentEditControlInfo>();
		list.Add(new DocumentEditControlInfo<ActivityDocumentEditControl>(this, Activity, "Activity Editor", string.Empty, string.Empty));
		return list;
	}

	public override void InitializeToEnvoy(Envoy item)
	{
		base.InitializeToEnvoy(item);
		Activity = (GuidedHelp)SourceFile.MainDefinition;
	}
}
