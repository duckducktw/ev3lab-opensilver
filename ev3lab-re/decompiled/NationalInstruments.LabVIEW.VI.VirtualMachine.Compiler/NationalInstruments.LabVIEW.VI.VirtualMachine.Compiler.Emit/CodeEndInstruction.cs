using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class CodeEndInstruction : Instruction
{
	private ClumpBuilder _owningClump;

	private DataBuilder _rxeCallingClumpStore;

	public ClumpBuilder OwningClump => _owningClump;

	internal CodeEndInstruction(string opName, ClumpBuilder thisClump)
		: this(opName, thisClump, null)
	{
	}

	internal CodeEndInstruction(string opName, ClumpBuilder thisClump, DataBuilder rxeCallingClumpStore)
		: base(opName)
	{
		_owningClump = thisClump;
		_rxeCallingClumpStore = rxeCallingClumpStore;
	}

	public override object[] GetArgs()
	{
		if (_rxeCallingClumpStore != null)
		{
			return new object[1] { _rxeCallingClumpStore };
		}
		return new object[0];
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		ClumpBuilder thisClump = (copyMap.ContainsKey(_owningClump) ? ((ClumpBuilder)copyMap[_owningClump]) : _owningClump);
		DataBuilder rxeCallingClumpStore = ((_rxeCallingClumpStore != null && copyMap.ContainsKey(_rxeCallingClumpStore)) ? ((DataBuilder)copyMap[_rxeCallingClumpStore]) : _rxeCallingClumpStore);
		return new CodeEndInstruction(OpName, thisClump, rxeCallingClumpStore);
	}
}
