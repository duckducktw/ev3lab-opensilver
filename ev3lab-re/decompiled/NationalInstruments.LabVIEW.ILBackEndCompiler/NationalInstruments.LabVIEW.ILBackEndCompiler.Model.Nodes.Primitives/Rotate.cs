using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Rotate : Primitive
{
	public Rotate(Element parent, int id)
		: base(parent, id, "Rotate")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.First();
		if (terminal3.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			Label arg4 = generator.DefineLabel();
			IDataType stackType = terminal2.GetStackType();
			terminal2.LoadOnStack(generator);
			LocalStackObject localStackObject = new LocalStackObject(stackType);
			localStackObject.StoreFromStack(generator);
			terminal.LoadOnStack(generator);
			int num = stackType.SizeOfNumericType() * 8;
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Int32);
			LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
			localStackObject2.StoreFromStack(generator);
			LocalStackObject localStackObject3 = new LocalStackObject(stackType);
			if (num == 64)
			{
				generator.LoadConstantOnTheStack(-1, BuiltinDataType.Int64);
				if (stackType != BuiltinDataType.Int64)
				{
					generator.ConvertStackValue(BuiltinDataType.Int64, stackType);
				}
			}
			else
			{
				generator.Emit(OpCodes.Ldc_I4_M1);
			}
			localStackObject3.StoreFromStack(generator);
			LocalStackObject localStackObject4 = new LocalStackObject(BuiltinDataType.Int32);
			localStackObject.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(num);
			generator.EmitTypedOp(OpCodes.Rem, BuiltinDataType.Int32);
			localStackObject2.StoreFromStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt_S, arg, BuiltinDataType.Int32);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Beq_S, arg2, BuiltinDataType.Int32);
			generator.LoadConstantOnTheStack(num);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Sub);
			localStackObject4.StoreFromStack(generator);
			generator.Emit(OpCodes.Shl);
			localStackObject3.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Shl);
			generator.Emit(OpCodes.And);
			localStackObject.LoadOnStack(generator);
			localStackObject4.LoadOnStack(generator);
			generator.Emit(OpCodes.Shr_Un);
			localStackObject3.LoadOnStack(generator);
			localStackObject4.LoadOnStack(generator);
			generator.Emit(OpCodes.Shr_Un);
			generator.Emit(OpCodes.Br_S, arg3);
			generator.MarkLabel(arg2);
			generator.Emit(OpCodes.Pop);
			generator.Emit(OpCodes.Br_S, arg4);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Neg);
			localStackObject2.StoreFromStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(num);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Sub);
			localStackObject4.StoreFromStack(generator);
			generator.Emit(OpCodes.Shr_Un);
			localStackObject3.LoadOnStack(generator);
			localStackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Shr_Un);
			generator.Emit(OpCodes.And);
			localStackObject.LoadOnStack(generator);
			localStackObject4.LoadOnStack(generator);
			generator.Emit(OpCodes.Shl);
			localStackObject3.LoadOnStack(generator);
			localStackObject4.LoadOnStack(generator);
			generator.Emit(OpCodes.Shl);
			generator.MarkLabel(arg3);
			generator.Emit(OpCodes.And);
			generator.Emit(OpCodes.Or);
			generator.MarkLabel(arg4);
			terminal3.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
