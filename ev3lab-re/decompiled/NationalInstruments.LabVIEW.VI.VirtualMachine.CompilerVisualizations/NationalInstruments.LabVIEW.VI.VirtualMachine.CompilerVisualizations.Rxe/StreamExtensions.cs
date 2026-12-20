using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public static class StreamExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "TODO")]
	public static void SkipToMod2(this Stream s)
	{
		long position = s.Position;
		if ((position & 1) != 0)
		{
			s.ReadByte();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public static void SkipToMod2(this BinaryReader b)
	{
		b.BaseStream.SkipToMod2();
	}
}
