using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NumberToHexadecimalString : Primitive
{
	public NumberToHexadecimalString(Element parent, int id)
		: base(parent, id, "NumberToHexadecimalString")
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
			terminal.LoadReferenceOnStack(generator);
			generator.LoadConstantOnTheStack("X");
			MethodInfo method = terminal.TerminalType.CompiledType.GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
			generator.EmitCall(method);
			terminal3.StoreFromStack(generator);
			if (terminal2.IsInputWired)
			{
				terminal2.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				Label arg = generator.DefineLabel();
				generator.EmitTypedOp(OpCodes.Ble_S, arg, terminal2.GetStackType());
				MethodInfo method2 = typeof(string).GetMethod("PadLeft", BindingFlags.Instance | BindingFlags.Public, null, new Type[2]
				{
					typeof(int),
					typeof(char)
				}, null);
				terminal3.LoadOnStack(generator);
				terminal2.LoadOnStack(generator);
				generator.LoadConstantOnTheStack('0');
				generator.EmitCall(method2);
				terminal3.StoreFromStack(generator);
				generator.MarkLabel(arg);
			}
		}
		Compiled = true;
	}
}
