using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class DecimateArray : Primitive
{
	public DecimateArray(Element parent, int id)
		: base(parent, id, "DecimateArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() >= 1);
		Terminal terminal = InputTerminals.First();
		IDataType elementType = terminal.TerminalType.GetElementType();
		int num = OutputTerminals.Count();
		LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
		generator.EmitGetLength(terminal, 0, checkForNull: true);
		generator.LoadConstantOnTheStack(num);
		generator.EmitTypedOp(OpCodes.Div, BuiltinDataType.Int32);
		localStackObject.StoreFromStack(generator);
		int num2 = 0;
		LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		localStackObject.LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse, arg);
		foreach (Terminal outputTerminal in OutputTerminals)
		{
			if (outputTerminal.IsOutputWired)
			{
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Newarr, elementType.CompiledType);
				outputTerminal.StoreFromStack(generator);
				Label arg3 = generator.DefineLabel();
				Label arg4 = generator.DefineLabel();
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject2.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg3);
				generator.MarkLabel(arg4);
				outputTerminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(num);
				generator.Emit(OpCodes.Mul);
				if (num2 != 0)
				{
					generator.LoadConstantOnTheStack(num2);
					generator.Emit(OpCodes.Add);
				}
				generator.EmitArrayIndex(terminal.TerminalType);
				generator.EmitArrayStore(outputTerminal.TerminalType);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject2.StoreFromStack(generator);
				generator.MarkLabel(arg3);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt_S, arg4, BuiltinDataType.Int32);
			}
			num2++;
		}
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		foreach (Terminal outputTerminal2 in OutputTerminals)
		{
			if (outputTerminal2.IsOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				outputTerminal2.StoreFromStack(generator);
			}
		}
		generator.MarkLabel(arg2);
		Compiled = true;
	}
}
