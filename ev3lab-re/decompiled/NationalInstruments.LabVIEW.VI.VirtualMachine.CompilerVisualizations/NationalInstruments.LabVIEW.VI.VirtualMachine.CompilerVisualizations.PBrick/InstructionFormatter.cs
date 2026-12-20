using System.Globalization;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public static class InstructionFormatter
{
	public static string ToString(Instruction inst)
	{
		string text = null;
		switch (inst.OpCode)
		{
		case PBrickOpCode.opMOVEFF:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- [{2}]", new object[3]
			{
				inst.OpCode,
				inst.Parameters[0].ToString(),
				inst.Parameters[1].ToString()
			});
			break;
		case PBrickOpCode.opMOVE3232:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- [{2}]", new object[3]
			{
				inst.OpCode,
				inst.Parameters[0].ToString(),
				inst.Parameters[1].ToString()
			});
			break;
		case PBrickOpCode.opJRTRUE:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  if [{1}] jump [{2}]", new object[3]
			{
				inst.OpCode,
				inst.Parameters[0].ToString(),
				inst.Parameters[1].ToString()
			});
			break;
		case PBrickOpCode.opJR:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}]", new object[2]
			{
				inst.OpCode,
				inst.Parameters[0].ToString()
			});
			break;
		case PBrickOpCode.opJREQ8:
		case PBrickOpCode.opJREQ16:
		case PBrickOpCode.opJREQ32:
		case PBrickOpCode.opJREQF:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  {1} == {2} -> {3}", new object[4]
			{
				inst.OpCode,
				inst.Parameters[0].ToString(),
				inst.Parameters[1].ToString(),
				inst.Parameters[2].ToString()
			});
			break;
		case PBrickOpCode.opADD8:
		case PBrickOpCode.opADD16:
		case PBrickOpCode.opADD32:
		case PBrickOpCode.opADDF:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{3}] <- [{2}], [{1}]", new object[4]
			{
				inst.OpCode,
				inst.Parameters[0].ToString(),
				inst.Parameters[1].ToString(),
				inst.Parameters[2].ToString()
			});
			break;
		case PBrickOpCode.opOBJECTTRIG:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  {1}", new object[2]
			{
				inst.OpCode,
				inst.Parameters[0].ToString()
			});
			break;
		default:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} ", new object[1] { inst.OpCode });
			break;
		case PBrickOpCode.opSTRING:
			break;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:0000} : {1}", new object[2] { inst.Address, text });
	}
}
