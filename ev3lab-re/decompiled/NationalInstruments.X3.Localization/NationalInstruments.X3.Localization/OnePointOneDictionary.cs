using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
public class OnePointOneDictionary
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.OnePointOneDictionary", typeof(OnePointOneDictionary).Assembly);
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

	public static string HelpPrivacyAndCookiePolicy => ResourceManager.GetString("HelpPrivacyAndCookiePolicy", resourceCulture);

	public static string LaunchProblemExplanation => ResourceManager.GetString("LaunchProblemExplanation", resourceCulture);

	public static string PrintingAllPages => ResourceManager.GetString("PrintingAllPages", resourceCulture);

	public static string PrintingBuildingInstructionsOff => ResourceManager.GetString("PrintingBuildingInstructionsOff", resourceCulture);

	public static string PrintingBuildingInstructionsOn => ResourceManager.GetString("PrintingBuildingInstructionsOn", resourceCulture);

	public static string PrintingContent => ResourceManager.GetString("PrintingContent", resourceCulture);

	public static string PrintingCurrentPage => ResourceManager.GetString("PrintingCurrentPage", resourceCulture);

	public static string PrintingDatalogger => ResourceManager.GetString("PrintingDatalogger", resourceCulture);

	public static string PrintingDiagram => ResourceManager.GetString("PrintingDiagram", resourceCulture);

	public static string PrintingErrorGeneric => ResourceManager.GetString("PrintingErrorGeneric", resourceCulture);

	public static string PrintingNoPagesError => ResourceManager.GetString("PrintingNoPagesError", resourceCulture);

	public static string PrintingPagesLabel => ResourceManager.GetString("PrintingPagesLabel", resourceCulture);

	public static string PrintingPagesWatermark => ResourceManager.GetString("PrintingPagesWatermark", resourceCulture);

	public static string PrintingSpecificPage => ResourceManager.GetString("PrintingSpecificPage", resourceCulture);

	public static string PrintingSpecificPagesInputError => ResourceManager.GetString("PrintingSpecificPagesInputError", resourceCulture);

	public static string PrintingStudentAndTeacherSlides => ResourceManager.GetString("PrintingStudentAndTeacherSlides", resourceCulture);

	public static string PrintingStudentSlides => ResourceManager.GetString("PrintingStudentSlides", resourceCulture);

	public static string StringValidationASCII => ResourceManager.GetString("StringValidationASCII", resourceCulture);

	public static string StringValidationFileName => ResourceManager.GetString("StringValidationFileName", resourceCulture);

	public static string StringValidationMaxLength => ResourceManager.GetString("StringValidationMaxLength", resourceCulture);

	public static string StringValidationNumber => ResourceManager.GetString("StringValidationNumber", resourceCulture);

	public static string TooltipCommentBlock => ResourceManager.GetString("TooltipCommentBlock", resourceCulture);

	public static string TooltipMoveSlideDown => ResourceManager.GetString("TooltipMoveSlideDown", resourceCulture);

	public static string TooltipMoveSlideUp => ResourceManager.GetString("TooltipMoveSlideUp", resourceCulture);

	internal OnePointOneDictionary()
	{
	}
}
