using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Instrucion", Justification = "TODO")]
public static class InstrucionFormatter
{
	public static string ToString(Instruction inst)
	{
		string text = null;
		switch (inst.OpCode)
		{
		case RxeOpCode.Move:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- [{2}]", new object[3] { inst.OpCode, inst.Arg0, inst.Arg1 });
			break;
		case RxeOpCode.BranchTest:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{2}] {3} #0?  Goto {1}", new object[4]
			{
				inst.OpCode,
				inst.WordAddress + inst.Arg0,
				inst.Arg1,
				inst.CCode
			});
			break;
		case RxeOpCode.BranchCompare:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{2}] {4} [{3}]? Goto {1}", new object[5]
			{
				inst.OpCode,
				inst.WordAddress + inst.Arg0,
				inst.Arg1,
				inst.Arg2,
				inst.CCode
			});
			break;
		case RxeOpCode.Compare:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] {2} [{3}] => [{4}]", new object[5] { inst.OpCode, inst.Arg1, inst.CCode, inst.Arg2, inst.Arg0 });
			break;
		case RxeOpCode.Jump:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  {1}", new object[2]
			{
				inst.OpCode,
				inst.WordAddress + inst.Arg0
			});
			break;
		case RxeOpCode.Add:
		case RxeOpCode.Subtract:
		case RxeOpCode.Multiply:
		case RxeOpCode.Divide:
		case RxeOpCode.And:
		case RxeOpCode.Or:
		case RxeOpCode.Xor:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- [{2}], [{3}]", new object[4] { inst.OpCode, inst.Arg0, inst.Arg1, inst.Arg2 });
			break;
		case RxeOpCode.ArraySize:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- [{2}]", new object[3] { inst.OpCode, inst.Arg0, inst.Arg1 });
			break;
		case RxeOpCode.ArrayBuild:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}] <- {2}Args", new object[3] { inst.OpCode, inst.Arg0, inst.ArgCount });
			break;
		case RxeOpCode.SubroutineCall:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} Call SubroutineClump @{1} return[{2}]", new object[3] { inst.OpCode, inst.Arg0, inst.Arg1 });
			break;
		case RxeOpCode.SetIn:
		case RxeOpCode.GetIn:
		case RxeOpCode.GetOut:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} port[{2}] ( {3}:[{1}] )", new object[4] { inst.OpCode, inst.Arg0, inst.Arg1, inst.Arg2 });
			break;
		case RxeOpCode.SetOut:
			text = OpCodeSetOutToString(inst);
			break;
		case RxeOpCode.SystemCall:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} Sys_{1}([{2}])", new object[3]
			{
				inst.OpCode,
				(RxeSysCall)inst.Arg0,
				inst.Arg1
			});
			break;
		case RxeOpCode.Acquire:
		case RxeOpCode.Release:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} [{1}]", new object[2] { inst.OpCode, inst.Arg0 });
			break;
		case RxeOpCode.FinishClump:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} [{1}..{2}]", new object[3] { inst.OpCode, inst.Arg0, inst.Arg1 });
			break;
		case RxeOpCode.FinishClumpImmediate:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} enqueue({1})", new object[2] { inst.OpCode, inst.Arg0 });
			break;
		case RxeOpCode.Wait:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10}  [{1}], [{2}]", new object[3] { inst.OpCode, inst.Arg0, inst.Arg1 });
			break;
		case RxeOpCode.SubroutineReturn:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} return [{1}]", new object[2] { inst.OpCode, inst.Arg0 });
			break;
		default:
			text = string.Format(CultureInfo.InvariantCulture, "{0,-10} ", new object[1] { inst.OpCode });
			break;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:0000} : {1}", new object[2] { inst.WordAddress, text });
	}

	public static string OpCodeSetOutToString(Instruction inst)
	{
		int arg = inst.Arg1;
		int num = inst.ArgCount - 2;
		string text = string.Format(CultureInfo.InvariantCulture, "{0,-10} port[{1}] ( ", new object[2] { inst.OpCode, arg });
		int num2 = 2;
		while (num2 <= num)
		{
			int num3 = inst.ArgN(num2++);
			int num4 = inst.ArgN(num2++);
			text += string.Format(CultureInfo.InvariantCulture, "{0}:[{1}] ", new object[2] { num3, num4 });
		}
		return text + ")";
	}
}
