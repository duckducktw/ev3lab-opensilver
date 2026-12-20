using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Threshold1DArray : Primitive
{
	public Threshold1DArray(Element parent, int id)
		: base(parent, id, "Threshold1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = Terminals[0];
		Terminal terminal2 = Terminals[1];
		Terminal terminal3 = Terminals[2];
		Terminal terminal4 = Terminals[3];
		if (terminal4.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			Label arg4 = generator.DefineLabel();
			IDataType terminalType = terminal.TerminalType;
			IDataType elementType = terminalType.GetElementType();
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
			Label arg5 = generator.DefineLabel();
			Label arg6 = generator.DefineLabel();
			Label arg7 = generator.DefineLabel();
			generator.EmitGetLength(terminal, 0, checkForNull: true);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg5);
			if (terminal3.IsInputWired)
			{
				Label arg8 = generator.DefineLabel();
				Label arg9 = generator.DefineLabel();
				terminal3.LoadOnStack(generator);
				localStackObject2.StoreFromStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Ble_S, arg8, BuiltinDataType.Int32);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Bge, arg6, BuiltinDataType.Int32);
				generator.Emit(OpCodes.Br_S, arg9);
				generator.MarkLabel(arg8);
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject2.StoreFromStack(generator);
				generator.MarkLabel(arg9);
			}
			else
			{
				generator.Emit(OpCodes.Ldc_I4_0);
				localStackObject2.StoreFromStack(generator);
			}
			if (elementType.IsPrimitive)
			{
				LogicException.Assert(elementType.IsFloatingPoint());
				LocalStackObject localStackObject3 = new LocalStackObject(elementType);
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.EmitArrayIndex(terminalType);
				generator.EmitTypedOp(OpCodes.Ble_S, arg3, elementType);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject2.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg);
				generator.MarkLabel(arg3);
				localStackObject2.LoadOnStack(generator);
				generator.ConvertStackValue(BuiltinDataType.Int32, elementType);
				terminal4.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg7);
				generator.MarkLabel(arg2);
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.EmitArrayIndex(terminalType);
				generator.EmitTypedOp(OpCodes.Ble_S, arg4, BuiltinDataType.Int32);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject2.StoreFromStack(generator);
				generator.MarkLabel(arg);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt_S, arg2, BuiltinDataType.Int32);
				generator.Emit(OpCodes.Br, arg6);
				generator.MarkLabel(arg4);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				LocalStackObject localStackObject4 = new LocalStackObject(BuiltinDataType.Int32);
				localStackObject4.StoreFromStack(generator);
				localStackObject4.LoadOnStack(generator);
				generator.ConvertStackValue(BuiltinDataType.Int32, elementType);
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject4.LoadOnStack(generator);
				generator.EmitArrayIndex(terminalType);
				localStackObject3.StoreFromStack(generator);
				localStackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.EmitArrayIndex(terminalType);
				localStackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				generator.EmitTypedOp(OpCodes.Div, elementType);
				generator.Emit(OpCodes.Add);
			}
			else
			{
				MethodInfo getMethod = typeof(Point).GetProperty("X").GetGetMethod();
				MethodInfo getMethod2 = typeof(Point).GetProperty("Y").GetGetMethod();
				LocalStackObject localStackObject5 = new LocalStackObject(elementType.MakeByRefDataType());
				LocalStackObject localStackObject6 = new LocalStackObject(elementType.MakeByRefDataType());
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				localStackObject6.StoreFromStack(generator);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				generator.EmitTypedOp(OpCodes.Ble_S, arg3, BuiltinDataType.Double);
				generator.Emit(OpCodes.Br, arg);
				generator.MarkLabel(arg3);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				terminal4.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg7);
				generator.MarkLabel(arg2);
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod2);
				generator.EmitTypedOp(OpCodes.Ble, arg4, BuiltinDataType.Double);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject2.StoreFromStack(generator);
				generator.MarkLabel(arg);
				localStackObject2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt, arg2, BuiltinDataType.Int32);
				generator.Emit(OpCodes.Br, arg6);
				generator.MarkLabel(arg4);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				localStackObject5.StoreFromStack(generator);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				localStackObject6.StoreFromStack(generator);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				generator.Emit(OpCodes.Sub);
				terminal2.LoadOnStack(generator);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				generator.Emit(OpCodes.Sub);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				generator.Emit(OpCodes.Sub);
				generator.EmitTypedOp(OpCodes.Div, BuiltinDataType.Double);
				generator.Emit(OpCodes.Mul);
				generator.Emit(OpCodes.Add);
			}
			terminal4.StoreFromStack(generator);
			generator.Emit(OpCodes.Br_S, arg7);
			generator.MarkLabel(arg5);
			generator.LoadConstantOnTheStack(double.NaN, terminal4.TerminalType);
			terminal4.StoreFromStack(generator);
			generator.Emit(OpCodes.Br_S, arg7);
			generator.MarkLabel(arg6);
			if (elementType.IsPrimitive)
			{
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				generator.ConvertStackValue(BuiltinDataType.Int32, elementType);
			}
			else
			{
				MethodInfo getMethod3 = typeof(Point).GetProperty("X").GetGetMethod();
				terminal.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod3);
			}
			terminal4.StoreFromStack(generator);
			generator.MarkLabel(arg7);
			Compiled = true;
		}
	}
}
