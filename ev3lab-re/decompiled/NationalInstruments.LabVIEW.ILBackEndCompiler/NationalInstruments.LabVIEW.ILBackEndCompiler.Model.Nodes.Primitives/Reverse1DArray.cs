using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Reverse1DArray : Primitive
{
	public Reverse1DArray(Element parent, int id)
		: base(parent, id, "Reverse1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		if (terminal2.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse_S, arg);
			generator.EmitArrayClone(terminal);
			terminal2.StoreFromStack(generator);
			Type[] types = new Type[1] { typeof(Array) };
			MethodInfo method = typeof(Array).GetMethod("Reverse", types);
			terminal2.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal2.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
