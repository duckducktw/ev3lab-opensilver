using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public class OrderConnection
{
	public Node UpstreamNode { get; private set; }

	public Node DownstreamNode { get; private set; }

	public OrderConnection(Node upstreamNode, Node downstreamNode)
	{
		upstreamNode.VerifyArgumentIsNotNull("source");
		downstreamNode.VerifyArgumentIsNotNull("sink");
		UpstreamNode = upstreamNode;
		DownstreamNode = downstreamNode;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(OrderConnection lhs, OrderConnection rhs)
	{
		if ((object)lhs == null)
		{
			if ((object)rhs == null)
			{
				return true;
			}
			return false;
		}
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(OrderConnection lhs, OrderConnection rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is OrderConnection other))
		{
			return false;
		}
		return Equals(other);
	}

	public bool Equals(OrderConnection other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if (UpstreamNode == other.UpstreamNode)
		{
			return DownstreamNode == other.DownstreamNode;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return UpstreamNode.GetHashCode() ^ DownstreamNode.GetHashCode();
	}
}
