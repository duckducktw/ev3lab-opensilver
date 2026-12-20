using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PreFix", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Param", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
public class VmbTypeBuilder
{
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "TODO")]
	public TypePrim Type { get; set; }

	public bool FlatData { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public int GetTopSize()
	{
		switch (Type)
		{
		default:
			return 0;
		case TypePrim.Int8:
			return 1;
		case TypePrim.Int16:
			return 2;
		case TypePrim.Int32:
		case TypePrim.UInt32:
		case TypePrim.Float32:
		case TypePrim.Object:
			return 4;
		case TypePrim.Int64:
		case TypePrim.Float64:
			return 8;
		}
	}

	public VmbTypeBuilder(TypePrim type)
	{
		Type = type;
	}
}
