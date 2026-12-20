using System;
using System.Collections.Generic;
using System.IO;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public static class InstructionExtensions
{
	public static Instruction ReadPBrickInstruction(this BinaryReader stream)
	{
		int position = (int)stream.BaseStream.Position;
		PBrickOpCode pBrickOpCode = (PBrickOpCode)stream.ReadByte();
		Instruction instruction = new Instruction(pBrickOpCode, position);
		ArgType[] argTypes = pBrickOpCode.GetArgTypes();
		instruction.Parameters = new List<PolyArgument>();
		ArgType[] array = argTypes;
		foreach (ArgType expectedType in array)
		{
			instruction.Parameters.Add(stream.ReadArg(expectedType));
		}
		switch (instruction.OpCode)
		{
		case PBrickOpCode.opCALL:
		{
			int intValue = instruction.Parameters[1].IntValue;
			for (int j = 0; j < intValue; j++)
			{
				instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			}
			break;
		}
		case PBrickOpCode.opUIWRITE:
			stream.AddUIWriteArguments(instruction);
			break;
		case PBrickOpCode.opUIDRAW:
			stream.AddUIDrawArguments(instruction);
			break;
		case PBrickOpCode.opSTRING:
			stream.AddStringArguments(instruction);
			break;
		case PBrickOpCode.opARRAY:
			stream.AddArrayArguments(instruction);
			break;
		case PBrickOpCode.opINFO:
		case PBrickOpCode.opUIREAD:
		case PBrickOpCode.opCOMREAD:
		case PBrickOpCode.opCOMWRITE:
		case PBrickOpCode.opSOUND:
		case PBrickOpCode.opFILE:
			throw new NotImplementedException("opcode not decoded" + instruction.OpCode);
		}
		return instruction;
	}

	private static void AddArrayArguments(this BinaryReader stream, Instruction instruction)
	{
		switch ((ArrayCommand)instruction.Parameters[0].IntValue)
		{
		case ArrayCommand.Create8:
		case ArrayCommand.Create16:
		case ArrayCommand.Create32:
		case ArrayCommand.CreateF:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.VariableOut));
			break;
		case ArrayCommand.Resize:
		case ArrayCommand.Copy:
		case ArrayCommand.Size:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		case ArrayCommand.Delete:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		case ArrayCommand.Fill:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		case ArrayCommand.Init8:
		case ArrayCommand.Init16:
		case ArrayCommand.Init32:
		case ArrayCommand.InitF:
		{
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			PolyArgument polyArgument = stream.ReadArg(ArgType.Integer);
			instruction.Parameters.Add(polyArgument);
			for (int i = 0; i < polyArgument.IntValue; i++)
			{
				instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			}
			break;
		}
		default:
			throw new NotImplementedException("ArrayCommand not uspported" + (ArrayCommand)instruction.Parameters[0].IntValue);
		}
	}

	private static void AddStringArguments(this BinaryReader stream, Instruction instruction)
	{
		switch ((StringCommand)instruction.Parameters[0].IntValue)
		{
		case StringCommand.Add:
		case StringCommand.Compare:
			instruction.Parameters.Add(stream.ReadArg(ArgType.String));
			instruction.Parameters.Add(stream.ReadArg(ArgType.String));
			instruction.Parameters.Add(stream.ReadArg(ArgType.VariableOut));
			break;
		case StringCommand.GetSize:
		case StringCommand.Duplicate:
			instruction.Parameters.Add(stream.ReadArg(ArgType.String));
			instruction.Parameters.Add(stream.ReadArg(ArgType.VariableOut));
			break;
		default:
			throw new NotImplementedException("StringCommand not uspported" + (StringCommand)instruction.Parameters[0].IntValue);
		}
	}

	private static void AddUIDrawArguments(this BinaryReader stream, Instruction instruction)
	{
		switch ((UiDrawCommand)instruction.Parameters[0].IntValue)
		{
		case UiDrawCommand.Text:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.String));
			break;
		case UiDrawCommand.Line:
		case UiDrawCommand.Rect:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		case UiDrawCommand.Circle:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		case UiDrawCommand.Value:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		default:
			throw new NotImplementedException("UiDrawCommand not supported" + (UiWriteCommand)instruction.Parameters[0].IntValue);
		case UiDrawCommand.Update:
		case UiDrawCommand.Clean:
			break;
		}
	}

	private static void AddUIWriteArguments(this BinaryReader stream, Instruction instruction)
	{
		switch ((UiWriteCommand)instruction.Parameters[0].IntValue)
		{
		case UiWriteCommand.PutString:
			instruction.Parameters.Add(stream.ReadArg(ArgType.String));
			break;
		case UiWriteCommand.Value8:
		case UiWriteCommand.Value16:
		case UiWriteCommand.Value32:
			instruction.Parameters.Add(stream.ReadArg(ArgType.Integer));
			break;
		default:
			throw new NotImplementedException("UiWriteCommand not supported" + (UiWriteCommand)instruction.Parameters[0].IntValue);
		}
	}
}
