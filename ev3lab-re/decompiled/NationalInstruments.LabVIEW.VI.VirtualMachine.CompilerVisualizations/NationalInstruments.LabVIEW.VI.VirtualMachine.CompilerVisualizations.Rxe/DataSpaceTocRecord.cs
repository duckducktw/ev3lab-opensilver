using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public class DataSpaceTocRecord
{
	private int _index;

	private NxtDataTypes _nxtDataType;

	private byte _flags;

	private ushort _descriptor;

	public int Index => _index;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nxt", Justification = "TODO")]
	public NxtDataTypes NxtType => _nxtDataType;

	public ushort DescriptorOffset => _descriptor;

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flags", Justification = "TODO")]
	public byte Flags => _flags;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public object Value => 3.14159;

	public DataSpaceTocRecord()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public DataSpaceTocRecord(BinaryReader b, int index)
	{
		_nxtDataType = (NxtDataTypes)b.ReadByte();
		_flags = b.ReadByte();
		_descriptor = b.ReadUInt16();
		_index = index;
	}

	public void ToStringLong()
	{
		Console.WriteLine("  dstoc:{0},{1},{2}", _nxtDataType, _flags, _descriptor);
	}
}
