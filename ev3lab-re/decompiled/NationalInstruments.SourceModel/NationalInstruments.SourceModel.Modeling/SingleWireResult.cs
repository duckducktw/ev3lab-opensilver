using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class SingleWireResult
{
	private IEnumerable<WireJoint> _joints;

	private SingleWireResultAction _action;

	public SingleWireResultAction Action => _action;

	public Wire Wire => _joints.First().Wire;

	public IEnumerable<WireJoint> Joints => _joints;

	public SingleWireResult(IEnumerable<WireJoint> joints, SingleWireResultAction action)
	{
		_joints = joints;
		_action = action;
	}
}
