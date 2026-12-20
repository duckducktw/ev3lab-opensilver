using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Interpolate1DArray : Primitive
{
	public Interpolate1DArray(Element parent, int id)
		: base(parent, id, "Interpolate1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() <= 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = InputTerminals.Last();
		Terminal terminal3 = OutputTerminals.First();
		if (terminal3.IsOutputWired)
		{
			IDataType elementType = terminal.TerminalType.GetElementType();
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			generator.EmitGetLength(terminal, 0, checkForNull: true);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			if (elementType.IsPrimitive)
			{
				Label arg3 = generator.DefineLabel();
				Label arg4 = generator.DefineLabel();
				LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
				LocalStackObject localStackObject3 = new LocalStackObject(terminal3.TerminalType);
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(0, terminal2.TerminalType);
				generator.EmitTypedOp(OpCodes.Ble, arg3, terminal2.TerminalType);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				localStackObject.StoreFromStack(generator);
				terminal2.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.ConvertStackValue(BuiltinDataType.Int32, terminal2.TerminalType);
				generator.EmitTypedOp(OpCodes.Bge, arg4, terminal2.TerminalType);
				terminal2.LoadOnStack(generator);
				generator.Emit(OpCodes.Conv_I4);
				localStackObject2.StoreFromStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
				generator.ConvertStackValue(elementType, terminal3.TerminalType);
				localStackObject3.StoreFromStack(generator);
				localStackObject3.LoadOnStack(generator);
				terminal2.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.ConvertStackValue(localStackObject2.GetStackType(), terminal2.TerminalType);
				generator.Emit(OpCodes.Sub);
				terminal.LoadOnStack(generator);
				localStackObject2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
				generator.ConvertStackValue(elementType, terminal3.TerminalType);
				localStackObject3.LoadOnStack(generator);
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Mul);
				generator.Emit(OpCodes.Add);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg2);
				generator.MarkLabel(arg3);
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
				generator.ConvertStackValue(elementType, terminal3.TerminalType);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg2);
				generator.MarkLabel(arg4);
				terminal.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelem, elementType.CompiledType);
				generator.ConvertStackValue(elementType, terminal3.TerminalType);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg2);
			}
			else
			{
				MethodInfo getMethod = typeof(Point).GetProperty("X").GetGetMethod();
				MethodInfo getMethod2 = typeof(Point).GetProperty("Y").GetGetMethod();
				Label arg5 = generator.DefineLabel();
				Label arg6 = generator.DefineLabel();
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod);
				generator.EmitTypedOp(OpCodes.Ble, arg5, terminal2.TerminalType);
				Label arg7 = generator.DefineLabel();
				Label arg8 = generator.DefineLabel();
				LocalStackObject localStackObject4 = new LocalStackObject(BuiltinDataType.Int32);
				generator.Emit(OpCodes.Ldc_I4_1);
				localStackObject4.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg7);
				generator.MarkLabel(arg8);
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				localStackObject4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod);
				generator.EmitTypedOp(OpCodes.Ble, arg6, terminal2.TerminalType);
				localStackObject4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Add);
				localStackObject4.StoreFromStack(generator);
				generator.MarkLabel(arg7);
				localStackObject4.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt_S, arg8, BuiltinDataType.Int32);
				terminal.LoadOnStack(generator);
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod2);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg2);
				generator.MarkLabel(arg5);
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				generator.EmitCall(getMethod2);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br, arg2);
				generator.MarkLabel(arg6);
				LocalStackObject localStackObject5 = new LocalStackObject(elementType.MakeByRefDataType());
				LocalStackObject localStackObject6 = new LocalStackObject(elementType.MakeByRefDataType());
				terminal.LoadOnStack(generator);
				localStackObject4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_1);
				generator.Emit(OpCodes.Sub);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				localStackObject5.StoreFromStack(generator);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				terminal.LoadOnStack(generator);
				localStackObject4.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldelema, elementType.CompiledType);
				localStackObject6.StoreFromStack(generator);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod2);
				generator.Emit(OpCodes.Sub);
				terminal2.LoadOnStack(generator);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				generator.Emit(OpCodes.Sub);
				localStackObject6.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				localStackObject5.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				generator.Emit(OpCodes.Sub);
				generator.EmitTypedOp(OpCodes.Div, BuiltinDataType.Double);
				generator.Emit(OpCodes.Mul);
				generator.Emit(OpCodes.Add);
				terminal3.StoreFromStack(generator);
				generator.Emit(OpCodes.Br_S, arg2);
			}
			generator.MarkLabel(arg);
			generator.LoadConstantOnTheStack(double.NaN, terminal3.TerminalType);
			terminal3.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
