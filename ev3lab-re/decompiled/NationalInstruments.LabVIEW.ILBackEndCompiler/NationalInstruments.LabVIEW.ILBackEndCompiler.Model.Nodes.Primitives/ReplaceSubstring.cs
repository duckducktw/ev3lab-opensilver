using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ReplaceSubstring : Primitive
{
	private IStackObject _emptyStringConstant;

	public ReplaceSubstring(Element parent, int id)
		: base(parent, id, "ReplaceSubstring")
	{
		_emptyStringConstant = new ConstantStackObject(string.Empty);
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 4);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = OutputTerminals.ElementAt(0);
		Terminal terminal2 = OutputTerminals.ElementAt(1);
		if (AnyOutputWired())
		{
			MethodInfo getMethod = typeof(string).GetProperty("Length").GetGetMethod();
			IStackObject stackObject = new LocalStackObject(BuiltinDataType.String);
			Terminal currentString = InputTerminals.ElementAt(0);
			CoerceNullStringToEmpty(generator, currentString, stackObject);
			IStackObject stackObject2 = new LocalStackObject(BuiltinDataType.String);
			Terminal terminal3 = InputTerminals.ElementAt(1);
			if (terminal3.IsInputWired)
			{
				CoerceNullStringToEmpty(generator, terminal3, stackObject2);
			}
			else
			{
				stackObject2 = _emptyStringConstant;
			}
			Terminal terminal4 = InputTerminals.ElementAt(2);
			IStackObject stackObject3 = ((!terminal4.IsInputWired) ? ((IStackObject)new ConstantStackObject(0)) : ((IStackObject)terminal4));
			IStackObject stackObject4 = new LocalStackObject(BuiltinDataType.Int32);
			Terminal terminal5 = InputTerminals.ElementAt(3);
			if (terminal5.IsInputWired)
			{
				Label arg = generator.DefineLabel();
				Label arg2 = generator.DefineLabel();
				generator.LoadConstantOnTheStack(0);
				terminal5.LoadOnStack(generator);
				generator.EmitTypedOp(OpCodes.Blt_S, arg, terminal5.TerminalType);
				generator.LoadConstantOnTheStack(0);
				generator.Emit(OpCodes.Br_S, arg2);
				generator.MarkLabel(arg);
				terminal5.LoadOnStack(generator);
				generator.MarkLabel(arg2);
				stackObject4.StoreFromStack(generator);
			}
			else
			{
				stackObject2.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				stackObject4.StoreFromStack(generator);
			}
			Label arg3 = generator.DefineLabel();
			stackObject3.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt, arg3, BuiltinDataType.Int32);
			IStackObject stackObject5 = new LocalStackObject(BuiltinDataType.Int32);
			stackObject.LoadOnStack(generator);
			generator.EmitCall(getMethod);
			stackObject5.StoreFromStack(generator);
			stackObject3.LoadOnStack(generator);
			stackObject5.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Bgt, arg3, BuiltinDataType.Int32);
			IStackObject stackObject6 = new LocalStackObject(BuiltinDataType.Int32);
			stackObject5.LoadOnStack(generator);
			stackObject3.LoadOnStack(generator);
			generator.Emit(OpCodes.Sub);
			stackObject6.StoreFromStack(generator);
			Label arg4 = generator.DefineLabel();
			stackObject4.LoadOnStack(generator);
			stackObject6.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Ble_S, arg4, BuiltinDataType.Int32);
			stackObject6.LoadOnStack(generator);
			stackObject4.StoreFromStack(generator);
			generator.MarkLabel(arg4);
			if (terminal2.IsOutputWired)
			{
				MethodInfo method = typeof(string).GetMethod("Substring", new Type[2]
				{
					typeof(int),
					typeof(int)
				});
				stackObject.LoadOnStack(generator);
				stackObject3.LoadOnStack(generator);
				stackObject4.LoadOnStack(generator);
				generator.EmitCall(method);
				terminal2.StoreFromStack(generator);
			}
			if (terminal.IsOutputWired)
			{
				MethodInfo method2 = typeof(string).GetMethod("Remove", new Type[2]
				{
					typeof(int),
					typeof(int)
				});
				MethodInfo method3 = typeof(string).GetMethod("Insert");
				stackObject.LoadOnStack(generator);
				stackObject3.LoadOnStack(generator);
				stackObject4.LoadOnStack(generator);
				generator.EmitCall(method2);
				stackObject3.LoadOnStack(generator);
				stackObject2.LoadOnStack(generator);
				generator.EmitCall(method3);
				terminal.StoreFromStack(generator);
			}
			Label arg5 = generator.DefineLabel();
			generator.Emit(OpCodes.Br_S, arg5);
			generator.MarkLabel(arg3);
			if (terminal.IsOutputWired)
			{
				stackObject.LoadOnStack(generator);
				terminal.StoreFromStack(generator);
			}
			if (terminal2.IsOutputWired)
			{
				_emptyStringConstant.LoadOnStack(generator);
				terminal2.StoreFromStack(generator);
			}
			generator.MarkLabel(arg5);
		}
		Compiled = true;
	}

	private void CoerceNullStringToEmpty(ILGeneratorWrapper generator, IStackObject currentString, IStackObject resultString)
	{
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		currentString.LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse_S, arg);
		currentString.LoadOnStack(generator);
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		_emptyStringConstant.LoadOnStack(generator);
		generator.MarkLabel(arg2);
		resultString.StoreFromStack(generator);
	}
}
