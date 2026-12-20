using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ConcatenateStrings : Primitive
{
	public ConcatenateStrings(Element parent, int id)
		: base(parent, id, "ConcatenateStrings")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = OutputTerminals.ElementAt(0);
		MethodInfo method = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
		{
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo method2 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo method3 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[4]
		{
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo method4 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string[]) }, null);
		MethodInfo[] array = new MethodInfo[5] { null, null, method, method2, method3 };
		int num = 0;
		foreach (Terminal inputTerminal in InputTerminals)
		{
			inputTerminal.LoadOnStack(generator);
			if (inputTerminal.TerminalType.IsArray)
			{
				int arrayRank = inputTerminal.TerminalType.GetArrayRank();
				Label arg = generator.DefineLabel();
				Label arg2 = generator.DefineLabel();
				generator.Emit(OpCodes.Brfalse_S, arg);
				if (arrayRank == 1)
				{
					inputTerminal.LoadOnStack(generator);
					generator.EmitCall(method4);
				}
				else
				{
					MethodInfo method5 = typeof(Array).GetMethod("GetEnumerator");
					MethodInfo getMethod = typeof(IEnumerator).GetProperty("Current").GetGetMethod();
					MethodInfo method6 = typeof(IEnumerator).GetMethod("MoveNext");
					ConstructorInfo constructor = typeof(StringBuilder).GetConstructor(new Type[0]);
					MethodInfo method7 = typeof(StringBuilder).GetMethod("Append", new Type[1] { typeof(string) });
					MethodInfo method8 = typeof(StringBuilder).GetMethod("ToString", new Type[0]);
					LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.FromType(typeof(IEnumerator)));
					Label arg3 = generator.DefineLabel();
					Label arg4 = generator.DefineLabel();
					generator.Emit(OpCodes.Newobj, constructor);
					inputTerminal.LoadOnStack(generator);
					generator.EmitCall(method5);
					localStackObject.StoreFromStack(generator);
					generator.Emit(OpCodes.Br_S, arg3);
					generator.MarkLabel(arg4);
					localStackObject.LoadOnStack(generator);
					generator.EmitCall(getMethod);
					generator.Emit(OpCodes.Castclass, typeof(string));
					generator.EmitCall(method7);
					generator.MarkLabel(arg3);
					localStackObject.LoadOnStack(generator);
					generator.EmitCall(method6);
					generator.Emit(OpCodes.Brtrue_S, arg4);
					generator.EmitCall(method8);
				}
				generator.Emit(OpCodes.Br_S, arg2);
				generator.MarkLabel(arg);
				generator.LoadConstantOnTheStack(string.Empty);
				generator.MarkLabel(arg2);
			}
			num++;
			if (num == 4)
			{
				generator.EmitCall(method3);
				num = 1;
			}
		}
		if (num > 1)
		{
			generator.EmitCall(array[num]);
		}
		terminal.OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
