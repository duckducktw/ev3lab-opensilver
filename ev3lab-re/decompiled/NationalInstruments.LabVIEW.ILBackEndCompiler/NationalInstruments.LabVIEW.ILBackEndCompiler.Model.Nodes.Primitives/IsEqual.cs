using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsEqual : ComparisonPrimitive
{
	public IsEqual(Element parent, int id)
		: base(parent, id, "IsEqual", compareAggregates: true)
	{
	}

	internal static void EmitIsEqual(ILGeneratorWrapper generator, IStackObject first, IStackObject second)
	{
		IDataType inputType = first.GetStackType();
		if (inputType.IsPrimitive)
		{
			first.LoadOnStack(generator);
			generator.EnforceRangeIfFloatingPoint(inputType);
			second.LoadOnStack(generator);
			generator.EnforceRangeIfFloatingPoint(inputType);
			generator.Emit(OpCodes.Ceq);
			return;
		}
		MethodInfo method = inputType.CompiledType.GetMethod("op_Equality", new Type[2] { inputType.CompiledType, inputType.CompiledType });
		if ((object)method != null)
		{
			first.LoadOnStack(generator);
			second.LoadOnStack(generator);
			generator.EmitCall(method);
			return;
		}
		Type type = inputType.CompiledType.GetInterfaces().FirstOrDefault((Type type2) => type2.IsGenericType && (object)type2.GetGenericTypeDefinition() == typeof(IEquatable<>) && (object)type2.GetGenericArguments()[0] == inputType.CompiledType);
		if ((object)type != null)
		{
			MethodInfo interfaceMethod = generator.GetInterfaceMethod(inputType.CompiledType, type, "Equals");
			if (inputType.IsValueType)
			{
				if (interfaceMethod.DeclaringType.IsInterface)
				{
					first.LoadOnStack(generator);
					generator.Emit(OpCodes.Box, inputType.CompiledType);
				}
				else
				{
					first.LoadReferenceOnStack(generator);
				}
				second.LoadOnStack(generator);
				generator.EmitCall(interfaceMethod);
				return;
			}
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			first.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			first.LoadOnStack(generator);
			second.LoadOnStack(generator);
			generator.EmitCall(interfaceMethod);
			generator.Emit(OpCodes.Br, arg2);
			generator.MarkLabel(arg);
			second.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldnull);
			generator.Emit(OpCodes.Ceq);
			generator.MarkLabel(arg2);
		}
		else
		{
			MethodInfo method2 = typeof(object).GetMethod("Equals", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(object),
				typeof(object)
			}, null);
			first.LoadOnStack(generator);
			generator.ConvertStackValue(inputType, BuiltinDataType.Object);
			second.LoadOnStack(generator);
			generator.ConvertStackValue(inputType, BuiltinDataType.Object);
			generator.EmitCall(method2);
		}
	}

	internal override IStackObject EmitCompareScalar(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, IStackObject output, bool needNotEqual)
	{
		LocalStackObject localStackObject = null;
		EmitIsEqual(generator, firstInput, secondInput);
		output.StoreFromStack(generator);
		if (needNotEqual)
		{
			localStackObject = new LocalStackObject(BuiltinDataType.Int32);
			output.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.Emit(OpCodes.Ceq);
			localStackObject.StoreFromStack(generator);
		}
		return localStackObject;
	}
}
