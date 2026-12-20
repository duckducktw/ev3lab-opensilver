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
public class Datalogging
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
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.Datalogging", typeof(Datalogging).Assembly);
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

	public static string AbsoluteValueFunctionText => ResourceManager.GetString("AbsoluteValueFunctionText", resourceCulture);

	public static string AddFunctionText => ResourceManager.GetString("AddFunctionText", resourceCulture);

	public static string AverageFunctionText => ResourceManager.GetString("AverageFunctionText", resourceCulture);

	public static string CalculateButtonText => ResourceManager.GetString("CalculateButtonText", resourceCulture);

	public static string CalculatedDatasetBaseName => ResourceManager.GetString("CalculatedDatasetBaseName", resourceCulture);

	public static string CalculatedDatasetUnitsDefaultText => ResourceManager.GetString("CalculatedDatasetUnitsDefaultText", resourceCulture);

	public static string CeilingFunctionText => ResourceManager.GetString("CeilingFunctionText", resourceCulture);

	public static string CommentTitleText => ResourceManager.GetString("CommentTitleText", resourceCulture);

	public static string CommonLogFunctionText => ResourceManager.GetString("CommonLogFunctionText", resourceCulture);

	public static string CosineFunctionText => ResourceManager.GetString("CosineFunctionText", resourceCulture);

	public static string CurveFit1stOrderText => ResourceManager.GetString("CurveFit1stOrderText", resourceCulture);

	public static string CurveFit2ndOrderText => ResourceManager.GetString("CurveFit2ndOrderText", resourceCulture);

	public static string CurveFit3rdOrderText => ResourceManager.GetString("CurveFit3rdOrderText", resourceCulture);

	public static string CurveFitNoneText => ResourceManager.GetString("CurveFitNoneText", resourceCulture);

	public static string DatasetCalculationDatasetsHeader => ResourceManager.GetString("DatasetCalculationDatasetsHeader", resourceCulture);

	public static string DerivativeFunctionText => ResourceManager.GetString("DerivativeFunctionText", resourceCulture);

	public static string DivideFunctionText => ResourceManager.GetString("DivideFunctionText", resourceCulture);

	public static string DurationLabel => ResourceManager.GetString("DurationLabel", resourceCulture);

	public static string ExperimentUnitsSetupHeader => ResourceManager.GetString("ExperimentUnitsSetupHeader", resourceCulture);

	public static string FloorFunctionText => ResourceManager.GetString("FloorFunctionText", resourceCulture);

	public static string GraphProgramSelectSensorHeader => ResourceManager.GetString("GraphProgramSelectSensorHeader", resourceCulture);

	public static string InverseTangent2FunctionText => ResourceManager.GetString("InverseTangent2FunctionText", resourceCulture);

	public static string MaximumFunctionText => ResourceManager.GetString("MaximumFunctionText", resourceCulture);

	public static string MinimumFunctionText => ResourceManager.GetString("MinimumFunctionText", resourceCulture);

	public static string MinutesText => ResourceManager.GetString("MinutesText", resourceCulture);

	public static string MultiplyFunctionText => ResourceManager.GetString("MultiplyFunctionText", resourceCulture);

	public static string NaturalLogFunctionText => ResourceManager.GetString("NaturalLogFunctionText", resourceCulture);

	public static string PointAnalysisNameColumnHeader => ResourceManager.GetString("PointAnalysisNameColumnHeader", resourceCulture);

	public static string PointAnalysisTitleText => ResourceManager.GetString("PointAnalysisTitleText", resourceCulture);

	public static string PointAnalysisValueColumnHeader => ResourceManager.GetString("PointAnalysisValueColumnHeader", resourceCulture);

	public static string PointAnalysisXAxisPositionLabel => ResourceManager.GetString("PointAnalysisXAxisPositionLabel", resourceCulture);

	public static string PredictionApplyButtonText => ResourceManager.GetString("PredictionApplyButtonText", resourceCulture);

	public static string PredictionCancelButtonText => ResourceManager.GetString("PredictionCancelButtonText", resourceCulture);

	public static string PredictionCommonLogFormulaText => ResourceManager.GetString("PredictionCommonLogFormulaText", resourceCulture);

	public static string PredictionCosineFormulaText => ResourceManager.GetString("PredictionCosineFormulaText", resourceCulture);

	public static string PredictionExponentialFormulaText => ResourceManager.GetString("PredictionExponentialFormulaText", resourceCulture);

	public static string PredictionFirstOrderFormulaText => ResourceManager.GetString("PredictionFirstOrderFormulaText", resourceCulture);

	public static string PredictionInverseProportionalityFormulaText => ResourceManager.GetString("PredictionInverseProportionalityFormulaText", resourceCulture);

	public static string PredictionInverseTangentFormulaText => ResourceManager.GetString("PredictionInverseTangentFormulaText", resourceCulture);

	public static string PredictionNameLabel => ResourceManager.GetString("PredictionNameLabel", resourceCulture);

	public static string PredictionNaturalLogFormulaText => ResourceManager.GetString("PredictionNaturalLogFormulaText", resourceCulture);

	public static string PredictionOKButtonText => ResourceManager.GetString("PredictionOKButtonText", resourceCulture);

	public static string PredictionPencilLabel => ResourceManager.GetString("PredictionPencilLabel", resourceCulture);

	public static string PredictionPowerFormulaText => ResourceManager.GetString("PredictionPowerFormulaText", resourceCulture);

	public static string PredictionSecondOrderFormulaText => ResourceManager.GetString("PredictionSecondOrderFormulaText", resourceCulture);

	public static string PredictionSensorLabel => ResourceManager.GetString("PredictionSensorLabel", resourceCulture);

	public static string PredictionSineFormulaText => ResourceManager.GetString("PredictionSineFormulaText", resourceCulture);

	public static string PredictionTangentFormulaText => ResourceManager.GetString("PredictionTangentFormulaText", resourceCulture);

	public static string PredictionThirdOrderFormulaText => ResourceManager.GetString("PredictionThirdOrderFormulaText", resourceCulture);

	public static string PredictionTypeLabel => ResourceManager.GetString("PredictionTypeLabel", resourceCulture);

	public static string RateLabel => ResourceManager.GetString("RateLabel", resourceCulture);

	public static string RoundFunctionText => ResourceManager.GetString("RoundFunctionText", resourceCulture);

	public static string SamplesPerSecondText => ResourceManager.GetString("SamplesPerSecondText", resourceCulture);

	public static string SecondsPerSampleText => ResourceManager.GetString("SecondsPerSampleText", resourceCulture);

	public static string SecondsText => ResourceManager.GetString("SecondsText", resourceCulture);

	public static string SectionAnalysisCurveFitColumnHeader => ResourceManager.GetString("SectionAnalysisCurveFitColumnHeader", resourceCulture);

	public static string SectionAnalysisEndLabel => ResourceManager.GetString("SectionAnalysisEndLabel", resourceCulture);

	public static string SectionAnalysisIntegralColumnHeader => ResourceManager.GetString("SectionAnalysisIntegralColumnHeader", resourceCulture);

	public static string SectionAnalysisMaxColumnHeader => ResourceManager.GetString("SectionAnalysisMaxColumnHeader", resourceCulture);

	public static string SectionAnalysisMeanColumnHeader => ResourceManager.GetString("SectionAnalysisMeanColumnHeader", resourceCulture);

	public static string SectionAnalysisMedianColumnHeader => ResourceManager.GetString("SectionAnalysisMedianColumnHeader", resourceCulture);

	public static string SectionAnalysisMinColumnHeader => ResourceManager.GetString("SectionAnalysisMinColumnHeader", resourceCulture);

	public static string SectionAnalysisNameColumnHeader => ResourceManager.GetString("SectionAnalysisNameColumnHeader", resourceCulture);

	public static string SectionAnalysisStartLabel => ResourceManager.GetString("SectionAnalysisStartLabel", resourceCulture);

	public static string SectionAnalysisStdDeviationColumnHeader => ResourceManager.GetString("SectionAnalysisStdDeviationColumnHeader", resourceCulture);

	public static string SectionAnalysisTitleText => ResourceManager.GetString("SectionAnalysisTitleText", resourceCulture);

	public static string SectionAnalysisXAxisPositionLabel => ResourceManager.GetString("SectionAnalysisXAxisPositionLabel", resourceCulture);

	public static string SensorSetupHeader => ResourceManager.GetString("SensorSetupHeader", resourceCulture);

	public static string SineFunctionText => ResourceManager.GetString("SineFunctionText", resourceCulture);

	public static string SquareRootFunctionText => ResourceManager.GetString("SquareRootFunctionText", resourceCulture);

	public static string SubtractFunctionText => ResourceManager.GetString("SubtractFunctionText", resourceCulture);

	public static string TangentFunctionText => ResourceManager.GetString("TangentFunctionText", resourceCulture);

	public static string TooltipAutoScale => ResourceManager.GetString("TooltipAutoScale", resourceCulture);

	public static string TooltipCalculatedDatasetName => ResourceManager.GetString("TooltipCalculatedDatasetName", resourceCulture);

	public static string TooltipCalculatedDatasetUnit => ResourceManager.GetString("TooltipCalculatedDatasetUnit", resourceCulture);

	public static string TooltipCircleZone => ResourceManager.GetString("TooltipCircleZone", resourceCulture);

	public static string TooltipColor => ResourceManager.GetString("TooltipColor", resourceCulture);

	public static string TooltipColorAndPlotStyle => ResourceManager.GetString("TooltipColorAndPlotStyle", resourceCulture);

	public static string TooltipDatasetCalculation => ResourceManager.GetString("TooltipDatasetCalculation", resourceCulture);

	public static string TooltipDatasetName => ResourceManager.GetString("TooltipDatasetName", resourceCulture);

	public static string TooltipDatasetTable => ResourceManager.GetString("TooltipDatasetTable", resourceCulture);

	public static string TooltipExperimentConfiguration => ResourceManager.GetString("TooltipExperimentConfiguration", resourceCulture);

	public static string TooltipFullScale => ResourceManager.GetString("TooltipFullScale", resourceCulture);

	public static string TooltipFunction => ResourceManager.GetString("TooltipFunction", resourceCulture);

	public static string TooltipGraphProgramming => ResourceManager.GetString("TooltipGraphProgramming", resourceCulture);

	public static string TooltipHideDataset => ResourceManager.GetString("TooltipHideDataset", resourceCulture);

	public static string TooltipHideZones => ResourceManager.GetString("TooltipHideZones", resourceCulture);

	public static string TooltipMaximumValue => ResourceManager.GetString("TooltipMaximumValue", resourceCulture);

	public static string TooltipMinimumValue => ResourceManager.GetString("TooltipMinimumValue", resourceCulture);

	public static string TooltipMode => ResourceManager.GetString("TooltipMode", resourceCulture);

	public static string TooltipMoveDatasetToAxis => ResourceManager.GetString("TooltipMoveDatasetToAxis", resourceCulture);

	public static string TooltipOpenGraphProgrammingPalette => ResourceManager.GetString("TooltipOpenGraphProgrammingPalette", resourceCulture);

	public static string TooltipPencil => ResourceManager.GetString("TooltipPencil", resourceCulture);

	public static string TooltipPort => ResourceManager.GetString("TooltipPort", resourceCulture);

	public static string TooltipRemoveDataset => ResourceManager.GetString("TooltipRemoveDataset", resourceCulture);

	public static string TooltipRemoveSensor => ResourceManager.GetString("TooltipRemoveSensor", resourceCulture);

	public static string TooltipSensor => ResourceManager.GetString("TooltipSensor", resourceCulture);

	public static string TooltipSensorUnit => ResourceManager.GetString("TooltipSensorUnit", resourceCulture);

	public static string TooltipShowDataset => ResourceManager.GetString("TooltipShowDataset", resourceCulture);

	public static string TooltipShowZones => ResourceManager.GetString("TooltipShowZones", resourceCulture);

	public static string TooltipSquareZone => ResourceManager.GetString("TooltipSquareZone", resourceCulture);

	public static string TooltipStarZone => ResourceManager.GetString("TooltipStarZone", resourceCulture);

	public static string TooltipThresholdLine => ResourceManager.GetString("TooltipThresholdLine", resourceCulture);

	public static string TooltipThresholdValue => ResourceManager.GetString("TooltipThresholdValue", resourceCulture);

	public static string TooltipXUnit => ResourceManager.GetString("TooltipXUnit", resourceCulture);

	public static string TooltipYUnit => ResourceManager.GetString("TooltipYUnit", resourceCulture);

	internal Datalogging()
	{
	}
}
