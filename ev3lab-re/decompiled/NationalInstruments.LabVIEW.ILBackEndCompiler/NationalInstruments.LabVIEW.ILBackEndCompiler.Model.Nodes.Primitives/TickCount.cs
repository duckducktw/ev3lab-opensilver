using System;
using System.Linq;
using System.Reflection;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class TickCount : Primitive
{
	public TickCount(Element parent, int id)
		: base(parent, id, "TickCount")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 0);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		if (OutputTerminals.First().IsOutputWired)
		{
			MethodInfo getMethod = typeof(Environment).GetProperty("TickCount").GetGetMethod();
			generator.EmitCall(getMethod);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
