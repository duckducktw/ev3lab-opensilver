using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class MatchPattern : Primitive
{
	public MatchPattern(Element parent, int id)
		: base(parent, id, "MatchPattern")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 4);
		Terminal terminal = OutputTerminals.ElementAt(3);
		Terminal terminal2 = OutputTerminals.ElementAt(2);
		Terminal terminal3 = OutputTerminals.ElementAt(1);
		Terminal terminal4 = OutputTerminals.ElementAt(0);
		if (AnyOutputWired())
		{
			Terminal terminal5 = InputTerminals.ElementAt(2);
			IStackObject stackObject = new ConstantStackObject(string.Empty);
			Label arg = generator.DefineLabel();
			terminal5.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg);
			IStackObject stackObject2 = new LocalStackObject(BuiltinDataType.String);
			Terminal terminal6 = InputTerminals.ElementAt(1);
			Label arg2 = generator.DefineLabel();
			Label arg3 = generator.DefineLabel();
			terminal6.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg2);
			terminal6.LoadOnStack(generator);
			generator.Emit(OpCodes.Br, arg3);
			generator.MarkLabel(arg2);
			stackObject.LoadOnStack(generator);
			generator.MarkLabel(arg3);
			stackObject2.StoreFromStack(generator);
			Terminal terminal7 = InputTerminals.ElementAt(0);
			IStackObject stackObject3 = new LocalStackObject(BuiltinDataType.Int32);
			if (!terminal7.IsInputWired)
			{
				generator.Emit(OpCodes.Ldc_I4_0);
				stackObject3.StoreFromStack(generator);
			}
			else
			{
				Label arg4 = generator.DefineLabel();
				Label arg5 = generator.DefineLabel();
				terminal7.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.EmitTypedOp(OpCodes.Blt, arg4, BuiltinDataType.Int32);
				terminal7.LoadOnStack(generator);
				MethodInfo getMethod = typeof(string).GetProperty("Length").GetGetMethod();
				terminal5.LoadOnStack(generator);
				generator.EmitCall(getMethod);
				generator.EmitTypedOp(OpCodes.Bge, arg, BuiltinDataType.Int32);
				terminal7.LoadOnStack(generator);
				generator.Emit(OpCodes.Br, arg5);
				generator.MarkLabel(arg4);
				generator.Emit(OpCodes.Ldc_I4_0);
				generator.MarkLabel(arg5);
				stackObject3.StoreFromStack(generator);
			}
			generator.BeginExceptionBlock();
			IStackObject stackObject4 = new LocalStackObject(typeof(Match), generator);
			MethodInfo method = typeof(Regex).GetMethod("Match", new Type[2]
			{
				typeof(string),
				typeof(int)
			});
			ConstructorInfo constructor = typeof(Regex).GetConstructor(new Type[1] { typeof(string) });
			stackObject2.LoadOnStack(generator);
			generator.Emit(OpCodes.Newobj, constructor);
			terminal5.LoadOnStack(generator);
			stackObject3.LoadOnStack(generator);
			generator.EmitCall(method);
			stackObject4.StoreFromStack(generator);
			Label arg6 = generator.DefineLabel();
			MethodInfo getMethod2 = typeof(Match).GetProperty("Success").GetGetMethod();
			stackObject4.LoadOnStack(generator);
			generator.EmitCall(getMethod2);
			generator.Emit(OpCodes.Brtrue, arg6);
			generator.Emit(OpCodes.Leave, arg);
			generator.MarkLabel(arg6);
			MethodInfo getMethod3 = typeof(Match).GetProperty("Index").GetGetMethod();
			IStackObject stackObject5 = new LocalStackObject(BuiltinDataType.Int32);
			stackObject4.LoadOnStack(generator);
			generator.EmitCall(getMethod3);
			stackObject5.StoreFromStack(generator);
			if (terminal.IsOutputWired)
			{
				MethodInfo method2 = typeof(string).GetMethod("Substring", new Type[2]
				{
					typeof(int),
					typeof(int)
				});
				terminal5.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				stackObject5.LoadOnStack(generator);
				generator.EmitCall(method2);
				terminal.StoreFromStack(generator);
			}
			if (terminal2.IsOutputWired)
			{
				MethodInfo getMethod4 = typeof(Match).GetProperty("Value").GetGetMethod();
				stackObject4.LoadOnStack(generator);
				generator.EmitCall(getMethod4);
				terminal2.StoreFromStack(generator);
			}
			if (terminal3.IsOutputWired || terminal4.IsOutputWired)
			{
				MethodInfo getMethod5 = typeof(Match).GetProperty("Length").GetGetMethod();
				IStackObject stackObject6 = new LocalStackObject(BuiltinDataType.Int32);
				stackObject5.LoadOnStack(generator);
				stackObject4.LoadOnStack(generator);
				generator.EmitCall(getMethod5);
				generator.Emit(OpCodes.Add);
				stackObject6.StoreFromStack(generator);
				if (terminal3.IsOutputWired)
				{
					MethodInfo method3 = typeof(string).GetMethod("Substring", new Type[1] { typeof(int) });
					terminal5.LoadOnStack(generator);
					stackObject6.LoadOnStack(generator);
					generator.EmitCall(method3);
					terminal3.StoreFromStack(generator);
				}
				if (terminal4.IsOutputWired)
				{
					stackObject6.LoadOnStack(generator);
					terminal4.StoreFromStack(generator);
				}
			}
			generator.BeginCatchBlock(typeof(ArgumentException));
			generator.Emit(OpCodes.Pop);
			EmitMatchNotFoundInstructions(generator, terminal5, terminal, terminal2, terminal3, terminal4);
			generator.EndExceptionBlock();
			Label arg7 = generator.DefineLabel();
			generator.Emit(OpCodes.Br, arg7);
			generator.MarkLabel(arg);
			EmitMatchNotFoundInstructions(generator, terminal5, terminal, terminal2, terminal3, terminal4);
			generator.MarkLabel(arg7);
		}
		Compiled = true;
	}

	private static void EmitMatchNotFoundInstructions(ILGeneratorWrapper generator, IStackObject inputString, Terminal beforeResultTerminal, Terminal matchResultTerminal, Terminal afterResultTerminal, Terminal offsetAfterResultTerminal)
	{
		IStackObject stackObject = new ConstantStackObject(string.Empty);
		if (beforeResultTerminal.IsOutputWired)
		{
			inputString.LoadOnStack(generator);
			beforeResultTerminal.StoreFromStack(generator);
		}
		if (matchResultTerminal.IsOutputWired)
		{
			stackObject.LoadOnStack(generator);
			matchResultTerminal.StoreFromStack(generator);
		}
		if (afterResultTerminal.IsOutputWired)
		{
			stackObject.LoadOnStack(generator);
			afterResultTerminal.StoreFromStack(generator);
		}
		if (offsetAfterResultTerminal.IsOutputWired)
		{
			generator.Emit(OpCodes.Ldc_I4_M1);
			offsetAfterResultTerminal.StoreFromStack(generator);
		}
	}
}
