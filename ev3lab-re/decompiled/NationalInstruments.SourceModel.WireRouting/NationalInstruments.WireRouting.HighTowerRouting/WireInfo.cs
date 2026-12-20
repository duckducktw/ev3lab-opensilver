using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class WireInfo
{
	private Dictionary<string, JointInfo> _jointMap;

	internal List<WireSegmentInfo> Segments { get; private set; }

	internal List<JointInfo> Joints { get; private set; }

	internal Diagram Diagram { get; private set; }

	internal string Identifier { get; private set; }

	public Wire OriginalWire { get; private set; }

	private static string GetJointString(WireJoint joint)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(joint.X);
		stringBuilder.Append(",");
		stringBuilder.Append(joint.Y);
		stringBuilder.Append(",");
		stringBuilder.Append(joint.Terminal != null);
		stringBuilder.Append(",");
		stringBuilder.Append(joint.AdjacentJoints.Count);
		return stringBuilder.ToString();
	}

	internal JointInfo GetJoint(WireJoint joint)
	{
		JointInfo value = null;
		if (_jointMap.TryGetValue(GetJointString(joint), out value))
		{
			return value;
		}
		value = new JointInfo(joint, this);
		_jointMap[GetJointString(joint)] = value;
		Joints.Add(value);
		return value;
	}

	internal WireInfo(Wire wire)
	{
		OriginalWire = wire;
		Identifier = wire.Identifier;
		Diagram = wire.Diagram;
		Segments = new List<WireSegmentInfo>();
		_jointMap = new Dictionary<string, JointInfo>();
		Joints = new List<JointInfo>();
		foreach (WireJoint joint in wire.Joints)
		{
			JointInfo jointInfo = new JointInfo(joint, this);
			_jointMap[GetJointString(joint)] = jointInfo;
			Joints.Add(jointInfo);
		}
		foreach (WireSegment segment in wire.Segments)
		{
			WireSegmentInfo item = new WireSegmentInfo(segment, this);
			Segments.Add(item);
		}
	}
}
