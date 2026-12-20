using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class WireSegmentInfo
{
	internal JointInfo FirstJoint { get; private set; }

	internal JointInfo SecondJoint { get; private set; }

	internal WireSegment OriginalSegment { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal WireInfo Wire { get; private set; }

	internal WireSegmentInfo(WireSegment segment, WireInfo wire)
	{
		FirstJoint = wire.GetJoint(segment.FirstJoint);
		SecondJoint = wire.GetJoint(segment.SecondJoint);
		FirstJoint.AdjacentJoints.Add(SecondJoint);
		SecondJoint.AdjacentJoints.Add(FirstJoint);
		Wire = wire;
		OriginalSegment = segment;
	}
}
