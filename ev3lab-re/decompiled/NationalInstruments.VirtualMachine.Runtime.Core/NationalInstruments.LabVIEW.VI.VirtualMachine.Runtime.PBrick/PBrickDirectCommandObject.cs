using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public class PBrickDirectCommandObject : PBrickGenericCommandObject
{
	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "nick.neumann.now")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "globals", Justification = "TODO")]
	public PBrickDirectCommandObject(CommandType commandType, int globals, int locals)
	{
		Write((byte)commandType);
		Write((byte)(globals & 0xFF));
		Write((byte)(((locals & 0x3F) << 2) | ((globals >> 8) & 3)));
	}
}
