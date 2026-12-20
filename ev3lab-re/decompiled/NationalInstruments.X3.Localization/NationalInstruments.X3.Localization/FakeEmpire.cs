using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[DebuggerNonUserCode]
[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
public class FakeEmpire
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.FakeEmpire", typeof(FakeEmpire).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string ActivityMoveImageLeft => ResourceManager.GetString("ActivityMoveImageLeft", resourceCulture);

	public static string ActivityMoveImageRight => ResourceManager.GetString("ActivityMoveImageRight", resourceCulture);

	public static string ActivityRemoveImage => ResourceManager.GetString("ActivityRemoveImage", resourceCulture);

	public static string ConnectionTips => ResourceManager.GetString("ConnectionTips", resourceCulture);

	public static string ProjectFromFutureUpdateRequiredWarning => ResourceManager.GetString("ProjectFromFutureUpdateRequiredWarning", resourceCulture);

	public static string SoundEditorBitsPerSampleError => ResourceManager.GetString("SoundEditorBitsPerSampleError", resourceCulture);

	public static string SoundEditorChannelError => ResourceManager.GetString("SoundEditorChannelError", resourceCulture);

	public static string SoundEditorCouldNotReadMP3 => ResourceManager.GetString("SoundEditorCouldNotReadMP3", resourceCulture);

	public static string SoundEditorCouldNotReadWAV => ResourceManager.GetString("SoundEditorCouldNotReadWAV", resourceCulture);

	public static string SoundEditorFileTooBig => ResourceManager.GetString("SoundEditorFileTooBig", resourceCulture);

	public static string SoundEditorMicrophoneAccessDenied => ResourceManager.GetString("SoundEditorMicrophoneAccessDenied", resourceCulture);

	public static string SoundEditorNoDefaultAudioCaptureDevice => ResourceManager.GetString("SoundEditorNoDefaultAudioCaptureDevice", resourceCulture);

	public static string SoundEditorNoRecordingDeviceAvailable => ResourceManager.GetString("SoundEditorNoRecordingDeviceAvailable", resourceCulture);

	public static string WirelessToolUSBOnlyError => ResourceManager.GetString("WirelessToolUSBOnlyError", resourceCulture);

	internal FakeEmpire()
	{
	}
}
