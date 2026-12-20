using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public class ClumpRecord
{
	private int _fireCount;

	private int _instructionAddress;

	private List<byte> _downStreamClumps;

	private int _dependentCount;

	public int FireCount => _fireCount;

	public int InstructionAddress => _instructionAddress;

	public int DependentCount => _dependentCount;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "DownStream", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<byte> DownStreamClumps => _downStreamClumps;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public ClumpRecord(BinaryReader b)
	{
		_fireCount = b.ReadByte();
		_dependentCount = b.ReadByte();
		_instructionAddress = b.ReadUInt16();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public void ReadDependentList(BinaryReader b)
	{
		_downStreamClumps = new List<byte>(b.ReadBytes(_dependentCount));
	}
}
