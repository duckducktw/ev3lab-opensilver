using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NumberToFractionalString : Primitive
{
	public NumberToFractionalString(Element parent, int id)
		: base(parent, id, "NumberToFractionalString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 4);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = InputTerminals.ElementAt(2);
		Terminal terminal4 = InputTerminals.ElementAt(3);
		Terminal terminal5 = OutputTerminals.First();
		if (terminal5.IsOutputWired)
		{
			MethodInfo method = terminal.TerminalType.CompiledType.GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
			MethodInfo method2 = terminal.TerminalType.CompiledType.GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
			{
				typeof(string),
				typeof(IFormatProvider)
			}, null);
			MethodInfo getMethod = typeof(CultureInfo).GetProperty("InvariantCulture").GetGetMethod();
			MethodInfo getMethod2 = typeof(CultureInfo).GetProperty("NumberFormat").GetGetMethod();
			terminal.LoadReferenceOnStack(generator);
			if (terminal3.IsInputWired)
			{
				MethodInfo method3 = terminal3.TerminalType.CompiledType.GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
				MethodInfo method4 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
				{
					typeof(string),
					typeof(string)
				}, null);
				generator.LoadConstantOnTheStack("F");
				terminal3.LoadReferenceOnStack(generator);
				generator.EmitCall(method3);
				generator.EmitCall(method4);
			}
			else
			{
				generator.LoadConstantOnTheStack("F6");
			}
			Label arg = generator.DefineLabel();
			if (terminal4.IsInputWired)
			{
				terminal4.LoadOnStack(generator);
				generator.Emit(OpCodes.Brtrue_S, arg);
			}
			generator.EmitCall(getMethod);
			generator.EmitCall(getMethod2);
			generator.EmitCall(method2);
			if (terminal4.IsInputWired)
			{
				Label arg2 = generator.DefineLabel();
				generator.Emit(OpCodes.Br_S, arg2);
				generator.MarkLabel(arg);
				generator.EmitCall(method);
				generator.MarkLabel(arg2);
			}
			terminal5.StoreFromStack(generator);
			if (terminal2.IsInputWired)
			{
				terminal2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				Label arg3 = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Ble_S, arg3, terminal2.GetStackType());
				MethodInfo method5 = typeof(string).GetMethod("PadLeft", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
				{
					typeof(int),
					typeof(char)
				}, null);
				terminal5.LoadOnStack(generator);
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack(' ');
				generator.EmitCall(method5);
				terminal5.StoreFromStack(generator);
				generator.MarkLabel(arg3);
			}
		}
		Compiled = true;
	}
}
