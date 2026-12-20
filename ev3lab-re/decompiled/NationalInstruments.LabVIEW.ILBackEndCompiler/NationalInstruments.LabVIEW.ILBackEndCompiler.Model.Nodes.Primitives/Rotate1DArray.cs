using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ArrayUtilities;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Rotate1DArray : Primitive
{
	public Rotate1DArray(Element parent, int id)
		: base(parent, id, "Rotate1DArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.First();
		Terminal terminal2 = InputTerminals.Last();
		Terminal terminal3 = InputTerminals.First();
		_ = terminal2.TerminalType.CompiledType;
		Type compiledType = terminal2.TerminalType.GetElementType().CompiledType;
		if (terminal.IsOutputWired)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			generator.EmitGetLength(terminal2, 0, checkForNull: true);
			LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse_S, arg);
			if (true)
			{
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Newarr, compiledType);
				terminal.StoreFromStack(generator);
				MethodInfo methodInfo;
				if (compiledType.IsPrimitive || compiledType.Equals(typeof(string)))
				{
					methodInfo = typeof(NationalInstruments.LabVIEW.ArrayUtilities.Rotate1DArray).GetMethod("RotateArrayPrimitiveTypes");
				}
				else
				{
					methodInfo = typeof(NationalInstruments.LabVIEW.ArrayUtilities.Rotate1DArray).GetMethod("RotateArray");
					if (methodInfo.IsGenericMethod)
					{
						methodInfo = methodInfo.MakeGenericMethod(compiledType);
					}
				}
				terminal2.LoadOnStack(generator);
				terminal.LoadOnStack(generator);
				terminal3.LoadOnStack(generator);
				generator.EmitCall(methodInfo);
			}
			else
			{
				generator.EmitArrayClone(terminal2);
				terminal.StoreFromStack(generator);
				MethodInfo methodInfo2 = typeof(NationalInstruments.LabVIEW.ArrayUtilities.Rotate1DArray).GetMethod("RotateArrayInplace");
				if (methodInfo2.IsGenericMethod)
				{
					methodInfo2 = methodInfo2.MakeGenericMethod(terminal2.TerminalType.GetElementType().CompiledType);
				}
				terminal3.LoadOnStack(generator);
				generator.ConvertStackValue(terminal3.TerminalType, BuiltinDataType.Int32);
				generator.EmitGetLength(terminal, 0, checkForNull: true);
				generator.ConvertStackValue(terminal3.TerminalType, BuiltinDataType.Int32);
				terminal.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitCall(methodInfo2);
			}
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldnull);
			terminal.StoreFromStack(generator);
			generator.MarkLabel(arg2);
		}
		Compiled = true;
	}
}
