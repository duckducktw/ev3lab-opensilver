using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class RotateLeftWithCarry : Primitive
{
	public RotateLeftWithCarry(Element parent, int id)
		: base(parent, id, "RotateLeftWithCarry")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		Terminal terminal4 = OutputTerminals.ElementAt(1);
		if (AnyOutputWired())
		{
			if (terminal3.IsOutputWired)
			{
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(terminal2.TerminalType.SizeOfNumericType() * 8 - 1);
				generator.Emit(OpCodes.Shr_Un);
				generator.ConvertStackValue(terminal2.TerminalType, terminal3.TerminalType);
				terminal3.StoreFromStack(generator);
			}
			if (terminal4.IsOutputWired)
			{
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(1);
				generator.Emit(OpCodes.Shl);
				terminal.LoadOnStack(generator);
				generator.ConvertStackValue(terminal.TerminalType, terminal4.TerminalType);
				generator.Emit(OpCodes.Or);
				terminal4.StoreFromStack(generator);
			}
		}
		Compiled = true;
	}
}
