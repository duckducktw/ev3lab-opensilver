using System.ComponentModel.Composition;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.SoundEditor;

[Export(typeof(IInstancedPluginType))]
[PluginType(PluginType.Control)]
[UniqueID("SoundEditor")]
public class SoundEditorControlType : InstancedPluginType<SoundEditor>
{
	[Import]
	public IX3Editor X3Editor
	{
		get
		{
			return PluginHost.Environment;
		}
		set
		{
			PluginHost.Environment = value;
		}
	}

	public override string UserVisibleName => X3Editor.GetLocalizedString("SoundEditor", "SoundEditorHeader");
}
