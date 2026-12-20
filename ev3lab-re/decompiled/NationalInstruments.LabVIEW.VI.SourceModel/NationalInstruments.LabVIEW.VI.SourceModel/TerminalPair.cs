using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public struct TerminalPair
{
	public BorderNodeTerminal Outer { get; set; }

	public BorderNodeTerminal Inner { get; set; }

	public bool Equals(TerminalPair other)
	{
		if (other.Outer == Outer)
		{
			return other.Inner == Inner;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is TerminalPair)
		{
			return Equals((TerminalPair)obj);
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static bool operator ==(TerminalPair x, TerminalPair y)
	{
		return x.Equals(y);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	public static bool operator !=(TerminalPair x, TerminalPair y)
	{
		return !x.Equals(y);
	}
}
