using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public struct SyntheticElementTrigger : IEquatable<SyntheticElementTrigger>
{
	public Element SyntheticElement { get; set; }

	public string SyntheticProperty { get; set; }

	public override int GetHashCode()
	{
		return SyntheticElement.GetHashCode() ^ SyntheticProperty.GetHashCode();
	}

	public bool Equals(SyntheticElementTrigger other)
	{
		if (SyntheticElement == other.SyntheticElement)
		{
			return SyntheticProperty == other.SyntheticProperty;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is SyntheticElementTrigger)
		{
			return Equals((SyntheticElementTrigger)obj);
		}
		return base.Equals(obj);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(SyntheticElementTrigger lhs, SyntheticElementTrigger rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(SyntheticElementTrigger lhs, SyntheticElementTrigger rhs)
	{
		return !lhs.Equals(rhs);
	}
}
