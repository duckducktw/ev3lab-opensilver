using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class StringLength : Primitive
{
	public StringLength(Element parent, int id)
		: base(parent, id, "StringLength")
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
			terminal.LoadOnStack(generator);
			Label arg = generator.DefineLabel();
			generator.Emit(OpCodes.Brfalse_S, arg);
			MethodInfo getMethod = typeof(string).GetProperty("Length").GetGetMethod();
			terminal.LoadOnStack(generator);
			generator.EmitCall(getMethod);
			terminal2.StoreFromStack(generator);
			Label arg2 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_0);
			terminal2.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
