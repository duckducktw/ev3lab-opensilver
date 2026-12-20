using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[DebuggerNonUserCode]
public class OverlayHelp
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.OverlayHelp", typeof(OverlayHelp).Assembly);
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

	public static string EditorBlocks => ResourceManager.GetString("EditorBlocks", resourceCulture);

	public static string EditorConfigureParameters => ResourceManager.GetString("EditorConfigureParameters", resourceCulture);

	public static string EditorConfigurePorts => ResourceManager.GetString("EditorConfigurePorts", resourceCulture);

	public static string EditorContentEditor => ResourceManager.GetString("EditorContentEditor", resourceCulture);

	public static string EditorDownload => ResourceManager.GetString("EditorDownload", resourceCulture);

	public static string EditorDownloadAndRun => ResourceManager.GetString("EditorDownloadAndRun", resourceCulture);

	public static string EditorMode => ResourceManager.GetString("EditorMode", resourceCulture);

	public static string EditorMoveBlocks => ResourceManager.GetString("EditorMoveBlocks", resourceCulture);

	public static string EditorMoveCanvas => ResourceManager.GetString("EditorMoveCanvas", resourceCulture);

	public static string EditorOpenLobby => ResourceManager.GetString("EditorOpenLobby", resourceCulture);

	public static string EditorPalette => ResourceManager.GetString("EditorPalette", resourceCulture);

	public static string LearnMore => ResourceManager.GetString("LearnMore", resourceCulture);

	public static string LobbyContentPacks => ResourceManager.GetString("LobbyContentPacks", resourceCulture);

	public static string LobbyOpenProject => ResourceManager.GetString("LobbyOpenProject", resourceCulture);

	public static string LobbySearch => ResourceManager.GetString("LobbySearch", resourceCulture);

	public static string MoreHelp => ResourceManager.GetString("MoreHelp", resourceCulture);

	public static string NewProject => ResourceManager.GetString("NewProject", resourceCulture);

	internal OverlayHelp()
	{
	}
}
