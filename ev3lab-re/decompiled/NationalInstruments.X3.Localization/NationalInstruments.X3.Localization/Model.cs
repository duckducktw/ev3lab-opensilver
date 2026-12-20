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
public class Model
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.Model", typeof(Model).Assembly);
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

	public static string ActionGoToExperiment => ResourceManager.GetString("ActionGoToExperiment", resourceCulture);

	public static string ActionGoToExperimentArgument1 => ResourceManager.GetString("ActionGoToExperimentArgument1", resourceCulture);

	public static string ActionGoToExperimentDefaultButton => ResourceManager.GetString("ActionGoToExperimentDefaultButton", resourceCulture);

	public static string ActionGoToProgram => ResourceManager.GetString("ActionGoToProgram", resourceCulture);

	public static string ActionGoToProgramArgument1 => ResourceManager.GetString("ActionGoToProgramArgument1", resourceCulture);

	public static string ActionGoToProgramDefaultButton => ResourceManager.GetString("ActionGoToProgramDefaultButton", resourceCulture);

	public static string ActionOpenMultiplePrograms => ResourceManager.GetString("ActionOpenMultiplePrograms", resourceCulture);

	public static string ActionOpenMultipleProgramsArgument1 => ResourceManager.GetString("ActionOpenMultipleProgramsArgument1", resourceCulture);

	public static string ActionOpenMultipleProgramsDefaultButton => ResourceManager.GetString("ActionOpenMultipleProgramsDefaultButton", resourceCulture);

	public static string ActionOpenWebsite => ResourceManager.GetString("ActionOpenWebsite", resourceCulture);

	public static string ActionOpenWebsiteArgument1 => ResourceManager.GetString("ActionOpenWebsiteArgument1", resourceCulture);

	public static string ActionOpenWebsiteDefaultButton => ResourceManager.GetString("ActionOpenWebsiteDefaultButton", resourceCulture);

	public static string ActionShowPaletteItem => ResourceManager.GetString("ActionShowPaletteItem", resourceCulture);

	public static string ActionShowPaletteItemArgument1 => ResourceManager.GetString("ActionShowPaletteItemArgument1", resourceCulture);

	public static string ActionShowPaletteItemDefaultButton => ResourceManager.GetString("ActionShowPaletteItemDefaultButton", resourceCulture);

	internal Model()
	{
	}
}
