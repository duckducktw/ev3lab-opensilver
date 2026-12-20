using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class SwapWords : Primitive
{
	public SwapWords(Element parent, int id)
		: base(parent, id, "SwapWords")
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "type", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SwapTheWords(ILGeneratorWrapper generator, Terminal inputTerminal, object himask, object lomask, IDataType type)
	{
		generator.LoadConstantOnTheStack(16);
		generator.Emit(OpCodes.Shl);
		generator.LoadConstantOnTheStack(himask);
		generator.Emit(OpCodes.And);
		inputTerminal.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(16);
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
			if (num == 8)
			{
				SwapTheWords(generator, terminal, 18446462603027742720uL, 281470681808895uL, BuiltinDataType.UInt64);
			}
			else if (num == 4)
			{
				SwapTheWords(generator, terminal, 4294901760u, 65535u, BuiltinDataType.UInt32);
			}
			else
			{
				LogicException.Assert(num == 2 || num == 1);
			}
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
