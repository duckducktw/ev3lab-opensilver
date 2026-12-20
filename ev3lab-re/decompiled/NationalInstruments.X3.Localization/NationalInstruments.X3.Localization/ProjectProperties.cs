using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
public class ProjectProperties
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.ProjectProperties", typeof(ProjectProperties).Assembly);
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

	public static string ButtonTextAdd => ResourceManager.GetString("ButtonTextAdd", resourceCulture);

	public static string ButtonTextCopy => ResourceManager.GetString("ButtonTextCopy", resourceCulture);

	public static string ButtonTextDelete => ResourceManager.GetString("ButtonTextDelete", resourceCulture);

	public static string ButtonTextExport => ResourceManager.GetString("ButtonTextExport", resourceCulture);

	public static string ButtonTextImport => ResourceManager.GetString("ButtonTextImport", resourceCulture);

	public static string ButtonTextPaste => ResourceManager.GetString("ButtonTextPaste", resourceCulture);

	public static string CommunityLabel => ResourceManager.GetString("CommunityLabel", resourceCulture);

	public static string DaisyChainingLabel => ResourceManager.GetString("DaisyChainingLabel", resourceCulture);

	public static string EV3VIFilter => ResourceManager.GetString("EV3VIFilter", resourceCulture);

	public static string GridHeaderName => ResourceManager.GetString("GridHeaderName", resourceCulture);

	public static string GridHeaderShow => ResourceManager.GetString("GridHeaderShow", resourceCulture);

	public static string GridHeaderTeacherOnly => ResourceManager.GetString("GridHeaderTeacherOnly", resourceCulture);

	public static string GridHeaderType => ResourceManager.GetString("GridHeaderType", resourceCulture);

	public static string ProjectDescriptionLabel => ResourceManager.GetString("ProjectDescriptionLabel", resourceCulture);

	public static string ProjectPictureLabel => ResourceManager.GetString("ProjectPictureLabel", resourceCulture);

	public static string ProjectTitleLabel => ResourceManager.GetString("ProjectTitleLabel", resourceCulture);

	public static string RobotGraphicFileFilter => ResourceManager.GetString("RobotGraphicFileFilter", resourceCulture);

	public static string RobotSoundFileFilter => ResourceManager.GetString("RobotSoundFileFilter", resourceCulture);

	public static string SaveBeforeSharingPrompt => ResourceManager.GetString("SaveBeforeSharingPrompt", resourceCulture);

	public static string ShareButtonText => ResourceManager.GetString("ShareButtonText", resourceCulture);

	public static string ShareProjectLabel => ResourceManager.GetString("ShareProjectLabel", resourceCulture);

	public static string TabHeaderExportable => ResourceManager.GetString("TabHeaderExportable", resourceCulture);

	public static string TabHeaderImages => ResourceManager.GetString("TabHeaderImages", resourceCulture);

	public static string TabHeaderMyBlocks => ResourceManager.GetString("TabHeaderMyBlocks", resourceCulture);

	public static string TabHeaderPrograms => ResourceManager.GetString("TabHeaderPrograms", resourceCulture);

	public static string TabHeaderSounds => ResourceManager.GetString("TabHeaderSounds", resourceCulture);

	public static string TabHeaderVariables => ResourceManager.GetString("TabHeaderVariables", resourceCulture);

	public static string TooltipAddImage => ResourceManager.GetString("TooltipAddImage", resourceCulture);

	public static string TooltipAddVideo => ResourceManager.GetString("TooltipAddVideo", resourceCulture);

	internal ProjectProperties()
	{
	}
}
