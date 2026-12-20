using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public struct DisconnectedJoint(WireJoint joint, WireableTerminal terminal)
{
	private WireJoint _joint = joint;

	private WireableTerminal _terminal = terminal;

	public WireJoint Joint => _joint;

	public WireableTerminal Terminal => _terminal;

	public override bool Equals(object obj)
	{
		if (obj is DisconnectedJoint disconnectedJoint)
		{
			if (_joint == disconnectedJoint._joint)
			{
				return _terminal == disconnectedJoint._terminal;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return ((0xFFFF & _joint.GetHashCode()) << 16) | (0xFFFF & _terminal.GetHashCode());
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(DisconnectedJoint lhs, DisconnectedJoint rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(DisconnectedJoint lhs, DisconnectedJoint rhs)
	{
		return !lhs.Equals(rhs);
	}
}
