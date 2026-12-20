using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ScoreData
{
	internal double Length { get; set; }

	internal int NumberOfCrossings { get; set; }

	internal int NumberOfBends { get; set; }

	internal bool PenalizeInitialSegment { get; set; }

	internal bool MostRecentSegWasHoriz { get; set; }

	internal bool HadANonEmptySegment { get; set; }

	internal bool Initialized { get; set; }

	internal double Weight { get; set; }

	internal void Copy(ScoreData scoreData)
	{
		Length = scoreData.Length;
		NumberOfBends = scoreData.NumberOfBends;
		NumberOfCrossings = scoreData.NumberOfCrossings;
		PenalizeInitialSegment = scoreData.PenalizeInitialSegment;
		MostRecentSegWasHoriz = scoreData.MostRecentSegWasHoriz;
		HadANonEmptySegment = scoreData.HadANonEmptySegment;
		Initialized = scoreData.Initialized;
		Weight = scoreData.Weight;
	}
}
