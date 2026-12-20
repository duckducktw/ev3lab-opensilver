using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface ICompositeWireJoint
{
	IEnumerable<ICompositeWireJoint> AdjacentCompositeJoints { get; }

	Wire ElementalWire { get; }

	bool IsCompositeBranch { get; }

	bool IsCompositeDangling { get; }

	bool CanTrimCompositeWireJoint { get; }

	IWiringStart GetWiringStart(Diagram diagram);

	void TrimCompositeWireJoint();
}
