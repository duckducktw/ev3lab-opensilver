using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NumberToOctalString : Primitive
{
	public NumberToOctalString(Element parent, int id)
		: base(parent, id, "NumberToOctalString")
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
			MethodInfo method = typeof(Convert).GetMethod("ToString", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, new Type[2]
			{
				terminal.TerminalType.CompiledType,
				typeof(int)
			}, null);
			ParameterInfo[] parameters = method.GetParameters();
			terminal.LoadOnStack(generator);
			if ((object)parameters[0].ParameterType != terminal.GetStackType().CompiledType)
			{
				generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.FromType(parameters[0].ParameterType));
			}
			generator.LoadConstantOnTheStack(8);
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
