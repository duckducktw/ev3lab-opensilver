using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class SwapBytes : Primitive
{
	public SwapBytes(Element parent, int id)
		: base(parent, id, "SwapBytes")
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "type", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SwapTheBytes(ILGeneratorWrapper generator, Terminal inputTerminal, object himask, object lomask, IDataType type)
	{
		generator.LoadConstantOnTheStack(8);
		generator.Emit(OpCodes.Shl);
		generator.LoadConstantOnTheStack(himask);
		generator.Emit(OpCodes.And);
		inputTerminal.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(8);
		generator.Emit(OpCodes.Shr_Un);
		generator.LoadConstantOnTheStack(lomask);
		generator.Emit(OpCodes.And);
		generator.Emit(OpCodes.Or);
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
			terminal.LoadOnStack(generator);
			int num = terminal.TerminalType.SizeOfNumericType();
			switch (num)
			{
			case 8:
				SwapTheBytes(generator, terminal, 18374966859414961920uL, 71777214294589695uL, BuiltinDataType.UInt64);
				break;
			case 4:
				SwapTheBytes(generator, terminal, 4278255360u, 16711935u, BuiltinDataType.UInt32);
				break;
			case 2:
				SwapTheBytes(generator, terminal, (ushort)65280, (ushort)255, BuiltinDataType.UInt16);
				break;
			default:
				LogicException.Assert(num == 1);
				break;
			}
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
