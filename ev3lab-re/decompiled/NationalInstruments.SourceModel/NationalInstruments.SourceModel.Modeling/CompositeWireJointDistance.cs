using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class CompositeWireJointDistance
{
	public ICompositeWireJoint Start { get; set; }

	public ICompositeWireJoint End { get; set; }

	public int Distance { get; set; }

	public CompositeWireJointDistance(ICompositeWireJoint start, ICompositeWireJoint end, int distance)
	{
		Start = start;
		End = end;
		Distance = distance;
	}
}
