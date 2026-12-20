using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class InterleaveArray : Primitive
{
	public InterleaveArray(Element parent, int id)
		: base(parent, id, "InterleaveArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		IDataType elementType = terminal.TerminalType.GetElementType();
		int num = InputTerminals.Count();
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
		LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
		int num2 = 0;
		foreach (Terminal inputTerminal in InputTerminals)
		{
			generator.EmitGetLength(inputTerminal, 0, checkForNull: true);
			if (num2 == 0)
			{
				localStackObject.StoreFromStack(generator);
			}
			else
			{
				localStackObject2.StoreFromStack(generator);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				Label arg3 = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Bge_S, arg3, BuiltinDataType.Int32);
				localStackObject2.LoadOnStack(generator);
				localStackObject.StoreFromStack(generator);
				generator.MarkLabel(arg3);
			}
			num2++;
		}
		localStackObject.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(num);
		generator.Emit(OpCodes.Mul);
		localStackObject2.StoreFromStack(generator);
		localStackObject2.LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse, arg);
		localStackObject2.LoadOnStack(generator);
		generator.Emit(OpCodes.Newarr, elementType.CompiledType);
		terminal.StoreFromStack(generator);
		Label arg4 = generator.DefineLabel();
		Label arg5 = generator.DefineLabel();
		LocalStackObject localStackObject3 = new LocalStackObject(BuiltinDataType.Int32);
		generator.Emit(OpCodes.Ldc_I4_0);
		localStackObject3.StoreFromStack(generator);
		generator.Emit(OpCodes.Br, arg4);
		generator.MarkLabel(arg5);
		num2 = 0;
		localStackObject3.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(num);
		generator.Emit(OpCodes.Mul);
		localStackObject2.StoreFromStack(generator);
		foreach (Terminal inputTerminal2 in InputTerminals)
		{
			terminal.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			if (num2 != 0)
			{
				generator.LoadConstantOnTheStack(num2);
				generator.Emit(OpCodes.Add);
			}
			inputTerminal2.LoadOnStack(generator);
			localStackObject3.LoadOnStack(generator);
			generator.EmitArrayIndex(inputTerminal2.TerminalType);
			generator.EmitArrayStore(terminal.TerminalType);
			num2++;
		}
		localStackObject3.LoadOnStack(generator);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.Add);
		localStackObject3.StoreFromStack(generator);
		generator.MarkLabel(arg4);
		localStackObject3.LoadOnStack(generator);
		localStackObject.LoadOnStack(generator);
		generator.EmitTypedOp(OpCodes.Blt, arg5, BuiltinDataType.Int32);
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		generator.Emit(OpCodes.Ldnull);
		terminal.StoreFromStack(generator);
		generator.MarkLabel(arg2);
		Compiled = true;
	}
}
