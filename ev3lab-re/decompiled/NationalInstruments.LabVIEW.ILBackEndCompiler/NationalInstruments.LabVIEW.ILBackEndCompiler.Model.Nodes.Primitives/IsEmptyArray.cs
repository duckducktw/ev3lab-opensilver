using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsEmptyArray : Primitive
{
	public IsEmptyArray(Element parent, int id)
		: base(parent, id, "IsEmptyArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		if (terminal2.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			terminal.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			for (int i = 0; i < terminal.TerminalType.GetArrayRank(); i++)
			{
				generator.EmitGetLength(terminal, i, checkForNull: false);
				generator.Emit(OpCodes.Brfalse, arg);
			}
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_1);
			generator.MarkLabel(arg2);
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
