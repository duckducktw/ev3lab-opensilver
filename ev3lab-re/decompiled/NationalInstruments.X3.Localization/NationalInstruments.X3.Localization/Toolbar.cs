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
public class Toolbar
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.Toolbar", typeof(Toolbar).Assembly);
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

	public static string EditPredictionText => ResourceManager.GetString("EditPredictionText", resourceCulture);

	public static string NewExperimentText => ResourceManager.GetString("NewExperimentText", resourceCulture);

	public static string NewPredictionText => ResourceManager.GetString("NewPredictionText", resourceCulture);

	public static string NewProgramText => ResourceManager.GetString("NewProgramText", resourceCulture);

	public static string PointAnalysisText => ResourceManager.GetString("PointAnalysisText", resourceCulture);

	public static string SectionAnalysisText => ResourceManager.GetString("SectionAnalysisText", resourceCulture);

	public static string TooltipAnalysis => ResourceManager.GetString("TooltipAnalysis", resourceCulture);

	public static string TooltipComment => ResourceManager.GetString("TooltipComment", resourceCulture);

	public static string TooltipPan => ResourceManager.GetString("TooltipPan", resourceCulture);

	public static string TooltipPrediction => ResourceManager.GetString("TooltipPrediction", resourceCulture);

	public static string TooltipProgramExperimentList => ResourceManager.GetString("TooltipProgramExperimentList", resourceCulture);

	public static string TooltipProgramList => ResourceManager.GetString("TooltipProgramList", resourceCulture);

	public static string TooltipProgramListEdu => ResourceManager.GetString("TooltipProgramListEdu", resourceCulture);

	public static string TooltipRedo => ResourceManager.GetString("TooltipRedo", resourceCulture);

	public static string TooltipResetZoom => ResourceManager.GetString("TooltipResetZoom", resourceCulture);

	public static string TooltipSave => ResourceManager.GetString("TooltipSave", resourceCulture);

	public static string TooltipScreenshot => ResourceManager.GetString("TooltipScreenshot", resourceCulture);

	public static string TooltipSelect => ResourceManager.GetString("TooltipSelect", resourceCulture);

	public static string TooltipStartOscilloscopeMode => ResourceManager.GetString("TooltipStartOscilloscopeMode", resourceCulture);

	public static string TooltipStopOscilloscopeMode => ResourceManager.GetString("TooltipStopOscilloscopeMode", resourceCulture);

	public static string TooltipUndo => ResourceManager.GetString("TooltipUndo", resourceCulture);

	public static string TooltipZoomIn => ResourceManager.GetString("TooltipZoomIn", resourceCulture);

	public static string TooltipZoomOut => ResourceManager.GetString("TooltipZoomOut", resourceCulture);

	internal Toolbar()
	{
	}
}
