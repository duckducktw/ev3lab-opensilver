using System.ComponentModel.Composition;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.ImageEditor;

[PluginType(PluginType.Control)]
[Export(typeof(IInstancedPluginType))]
[UniqueID("ImageEditor")]
public class ImageEditorControlType : InstancedPluginType<ImageEditorView>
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

	public override string UserVisibleName => X3Editor.GetLocalizedString("ImageEditor", "ImageEditorHeader");
}
