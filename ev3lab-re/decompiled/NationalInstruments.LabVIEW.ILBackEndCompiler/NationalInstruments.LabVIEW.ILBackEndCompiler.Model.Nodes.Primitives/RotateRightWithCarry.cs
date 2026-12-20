using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class RotateRightWithCarry : Primitive
{
	public RotateRightWithCarry(Element parent, int id)
		: base(parent, id, "RotateRightWithCarry")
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
				generator.LoadConstantOnTheStack(1, terminal2.GetStackType());
				generator.Emit(OpCodes.And);
				generator.ConvertStackValue(terminal2.TerminalType, terminal3.TerminalType);
				terminal3.StoreFromStack(generator);
			}
			if (terminal4.IsOutputWired)
			{
				Label arg = generator.DefineLabel();
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(1);
				generator.Emit(OpCodes.Shr_Un);
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Brfalse, arg);
				int num = terminal2.TerminalType.SizeOfNumericType();
				object value;
				switch (num)
				{
				case 8:
					value = 9223372036854775808uL;
					break;
				case 4:
					value = 2147483648u;
					break;
				case 2:
					value = (ushort)32768;
					break;
				default:
					LogicException.Assert(num == 1);
					value = (byte)128;
					break;
				}
				generator.LoadConstantOnTheStack(value);
				generator.Emit(OpCodes.Or);
				generator.MarkLabel(arg);
				terminal4.StoreFromStack(generator);
			}
		}
		Compiled = true;
	}
}
