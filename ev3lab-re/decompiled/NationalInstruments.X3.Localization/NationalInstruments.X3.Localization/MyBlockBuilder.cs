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
public class MyBlockBuilder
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.MyBlockBuilder", typeof(MyBlockBuilder).Assembly);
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

	public static string AddButtonExplination => ResourceManager.GetString("AddButtonExplination", resourceCulture);

	public static string DataTypeBoolean => ResourceManager.GetString("DataTypeBoolean", resourceCulture);

	public static string DataTypeBooleanArray => ResourceManager.GetString("DataTypeBooleanArray", resourceCulture);

	public static string DataTypeLabel => ResourceManager.GetString("DataTypeLabel", resourceCulture);

	public static string DataTypeNumber => ResourceManager.GetString("DataTypeNumber", resourceCulture);

	public static string DataTypeNumericArray => ResourceManager.GetString("DataTypeNumericArray", resourceCulture);

	public static string DataTypeText => ResourceManager.GetString("DataTypeText", resourceCulture);

	public static string DefaultValueLabel => ResourceManager.GetString("DefaultValueLabel", resourceCulture);

	public static string DescriptionLabel => ResourceManager.GetString("DescriptionLabel", resourceCulture);

	public static string FalseLabel => ResourceManager.GetString("FalseLabel", resourceCulture);

	public static string InputRadioButtonLabel => ResourceManager.GetString("InputRadioButtonLabel", resourceCulture);

	public static string MaxLabel => ResourceManager.GetString("MaxLabel", resourceCulture);

	public static string MinLabel => ResourceManager.GetString("MinLabel", resourceCulture);

	public static string MyBlockIconsLabel => ResourceManager.GetString("MyBlockIconsLabel", resourceCulture);

	public static string NameLabel => ResourceManager.GetString("NameLabel", resourceCulture);

	public static string NameWatermark => ResourceManager.GetString("NameWatermark", resourceCulture);

	public static string OutputRadioButtonLabel => ResourceManager.GetString("OutputRadioButtonLabel", resourceCulture);

	public static string ParameterIconsHeader => ResourceManager.GetString("ParameterIconsHeader", resourceCulture);

	public static string ParameterNameWatermark => ResourceManager.GetString("ParameterNameWatermark", resourceCulture);

	public static string ParameterSetupHeader => ResourceManager.GetString("ParameterSetupHeader", resourceCulture);

	public static string ParameterStyleLabel => ResourceManager.GetString("ParameterStyleLabel", resourceCulture);

	public static string ParameterTypeLabel => ResourceManager.GetString("ParameterTypeLabel", resourceCulture);

	public static string PopupAdornerHorizontalSlider => ResourceManager.GetString("PopupAdornerHorizontalSlider", resourceCulture);

	public static string PopupAdornerTextInput => ResourceManager.GetString("PopupAdornerTextInput", resourceCulture);

	public static string PopupAdornerVerticalSlider => ResourceManager.GetString("PopupAdornerVerticalSlider", resourceCulture);

	public static string TerminalNameLabel => ResourceManager.GetString("TerminalNameLabel", resourceCulture);

	public static string TooltipAddParameter => ResourceManager.GetString("TooltipAddParameter", resourceCulture);

	public static string TooltipMoveParameterLeft => ResourceManager.GetString("TooltipMoveParameterLeft", resourceCulture);

	public static string TooltipMoveParameterRight => ResourceManager.GetString("TooltipMoveParameterRight", resourceCulture);

	public static string TooltipMyBlockIcon => ResourceManager.GetString("TooltipMyBlockIcon", resourceCulture);

	public static string TooltipRemoveParameter => ResourceManager.GetString("TooltipRemoveParameter", resourceCulture);

	public static string TrueLabel => ResourceManager.GetString("TrueLabel", resourceCulture);

	internal MyBlockBuilder()
	{
	}
}
