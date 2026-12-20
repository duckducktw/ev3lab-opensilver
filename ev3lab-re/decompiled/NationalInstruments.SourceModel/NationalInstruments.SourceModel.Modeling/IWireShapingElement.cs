using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWireShapingElement
{
	WireShapingWirePart EffectedWirePart { get; }

	IEnumerable<WireJoint> EffectedJoints { get; }

	Point GetJointOffset(WireJoint wireJoint);
}
