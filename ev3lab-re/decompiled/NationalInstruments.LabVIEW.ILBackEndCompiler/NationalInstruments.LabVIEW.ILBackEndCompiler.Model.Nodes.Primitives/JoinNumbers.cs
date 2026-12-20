using System;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class JoinNumbers : Primitive
{
	public JoinNumbers(Element parent, int id)
		: base(parent, id, "JoinNumbers")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.ElementAt(1);
		Terminal terminal2 = InputTerminals.ElementAt(0);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		IDataType dataType = ((terminal2.TerminalType.TypeCode > terminal.TerminalType.TypeCode) ? terminal2.TerminalType : terminal.TerminalType);
		bool flag = terminal.TerminalType.IsSignedInteger() || dataType.TypeCode != terminal.TerminalType.TypeCode;
		bool flag2 = terminal2.TerminalType.IsSignedInteger() || dataType.TypeCode != terminal2.TerminalType.TypeCode;
		OpCode opcode;
		OpCode opcode2;
		byte arg;
		switch (dataType.TypeCode)
		{
		case TypeCode.SByte:
		case TypeCode.Byte:
			opcode = OpCodes.Conv_U1;
			opcode2 = OpCodes.Conv_U2;
			arg = 8;
			break;
		case TypeCode.Int16:
		case TypeCode.UInt16:
			opcode = OpCodes.Conv_U2;
			opcode2 = OpCodes.Conv_U4;
			arg = 16;
			break;
		case TypeCode.Int32:
		case TypeCode.UInt32:
			opcode = OpCodes.Conv_U4;
			opcode2 = OpCodes.Conv_U8;
			arg = 32;
			break;
		default:
			throw new NotSupportedException("Cannot join number with data type: " + dataType);
		}
		terminal.LoadOnStack(generator);
		if (flag)
		{
			generator.Emit(opcode);
		}
		generator.Emit(opcode2);
		terminal2.LoadOnStack(generator);
		if (flag2)
		{
			generator.Emit(opcode);
		}
		generator.Emit(opcode2);
		generator.Emit(OpCodes.Ldc_I4_S, arg);
		generator.Emit(OpCodes.Shl);
		generator.Emit(OpCodes.Or);
		terminal3.StoreFromStack(generator);
		Compiled = true;
	}
}
