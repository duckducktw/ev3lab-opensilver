using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class GeneralInstruction : Instruction
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<object> Arguments { get; private set; }

	public bool IsVarArg { get; private set; }

	internal GeneralInstruction(string opName, List<object> arguments, bool isVarArg)
		: base(opName)
	{
		Arguments = arguments;
		IsVarArg = isVarArg;
	}

	public override object[] GetArgs()
	{
		return Arguments.ToArray();
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		List<object> list = new List<object>();
		foreach (object argument in Arguments)
		{
			list.Add(copyMap.ContainsKey(argument) ? copyMap[argument] : argument);
		}
		return new GeneralInstruction(OpName, list, IsVarArg);
	}
}
