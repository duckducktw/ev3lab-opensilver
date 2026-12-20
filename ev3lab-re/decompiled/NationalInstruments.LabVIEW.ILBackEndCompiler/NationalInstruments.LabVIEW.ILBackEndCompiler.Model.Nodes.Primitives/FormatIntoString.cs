using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.StringUtilities;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class FormatIntoString : Primitive, IHasErrorTerminals
{
	public Terminal ErrorInputTerminal => InputTerminals.ElementAt(2);

	public Terminal ErrorOutputTerminal => OutputTerminals.ElementAt(1);

	public FormatIntoString(Element parent, int id)
		: base(parent, id, "FormatIntoString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 4);
		LogicException.Assert(OutputTerminals.Count() == 2);
		ErrorHandlingCodeGenerator errorHandlingCodeGenerator = new ErrorHandlingCodeGenerator(generator, this);
		errorHandlingCodeGenerator.GenerateErrorHandlingPreamble();
		LocalStackObject localStackObject = new LocalStackObject(typeof(RuntimeErrorCode), generator);
		MethodInfo method = typeof(object).GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
		MethodInfo method2 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
		{
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo method3 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo method4 = typeof(string).GetMethod("Concat", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[4]
		{
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string)
		}, null);
		MethodInfo[] array = new MethodInfo[5] { null, null, method2, method3, method4 };
		IEnumerator<Terminal> enumerator = InputTerminals.GetEnumerator();
		enumerator.MoveNext();
		Terminal current = enumerator.Current;
		enumerator.MoveNext();
		Terminal current2 = enumerator.Current;
		enumerator.MoveNext();
		_ = enumerator.Current;
		Terminal terminal = OutputTerminals.ElementAt(0);
		OutputTerminals.ElementAt(1);
		Label arg = generator.DefineLabel();
		if (current.IsInputWired)
		{
			int num = InputTerminals.Count() - 3;
			MethodInfo method5 = typeof(NationalInstruments.LabVIEW.StringUtilities.FormatIntoString).GetMethod("VerifyFormatStringCardinality");
			current.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(num);
			generator.EmitCall(method5);
			localStackObject.StoreFromStack(generator);
			localStackObject.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(0);
			generator.Emit(OpCodes.Bne_Un, arg);
			bool flag = false;
			LocalStackObject localStackObject2 = null;
			MethodInfo method6;
			switch (num)
			{
			case 3:
				method6 = typeof(string).GetMethod("Format", new Type[4]
				{
					typeof(string),
					typeof(object),
					typeof(object),
					typeof(object)
				});
				break;
			case 2:
				method6 = typeof(string).GetMethod("Format", new Type[3]
				{
					typeof(string),
					typeof(object),
					typeof(object)
				});
				break;
			case 1:
				method6 = typeof(string).GetMethod("Format", new Type[2]
				{
					typeof(string),
					typeof(object)
				});
				break;
			default:
				method6 = typeof(string).GetMethod("Format", new Type[2]
				{
					typeof(string),
					typeof(object[])
				});
				flag = true;
				break;
			}
			generator.BeginExceptionBlock();
			current.LoadOnStack(generator);
			if (flag)
			{
				localStackObject2 = new LocalStackObject(BuiltinDataType.FromType(typeof(object[])));
				generator.EmitAllocateArray(localStackObject2, new ConstantStackObject(num));
			}
			int num2 = 0;
			while (enumerator.MoveNext())
			{
				Terminal current3 = enumerator.Current;
				if (flag)
				{
					localStackObject2.LoadOnStack(generator);
					generator.LoadConstantOnTheStack(num2);
					num2++;
				}
				current3.LoadOnStack(generator);
				generator.ConvertStackValue(current3.GetStackType(), BuiltinDataType.Object);
				if (flag)
				{
					generator.EmitArrayStore(localStackObject2.GetStackType());
				}
			}
			if (flag)
			{
				localStackObject2.LoadOnStack(generator);
			}
			generator.EmitCall(method6);
			terminal.OutputWire.StoreFromStack(generator);
			if (current2.IsInputWired)
			{
				current2.LoadOnStack(generator);
				terminal.OutputWire.LoadOnStack(generator);
				generator.EmitCall(method2);
				terminal.OutputWire.StoreFromStack(generator);
			}
			generator.BeginCatchBlock(typeof(FormatException));
			generator.Emit(OpCodes.Pop);
			generator.LoadConstantOnTheStack(RuntimeErrorCode.FormatTypeMismatch);
			localStackObject.StoreFromStack(generator);
			generator.EndExceptionBlock();
		}
		else
		{
			int num3 = 0;
			bool flag2 = true;
			if (current2.IsInputWired)
			{
				current2.LoadOnStack(generator);
				num3++;
			}
			while (enumerator.MoveNext())
			{
				if (!flag2)
				{
					generator.LoadConstantOnTheStack(" ");
					num3++;
				}
				else
				{
					flag2 = false;
				}
				Terminal current4 = enumerator.Current;
				current4.InputWire.LoadValueOrReference(generator, current4.TerminalType.IsValueType);
				if (current4.TerminalType != BuiltinDataType.String)
				{
					MethodInfo method7 = current4.TerminalType.CompiledType.GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
					if ((object)method7 != null)
					{
						generator.EmitCall(method7);
					}
					else
					{
						generator.EmitCall(method);
					}
				}
				num3++;
				if (num3 >= 4)
				{
					generator.EmitCall(method4);
					num3 -= 3;
				}
			}
			if (num3 > 1)
			{
				generator.EmitCall(array[num3]);
			}
			terminal.OutputWire.StoreFromStack(generator);
			generator.LoadConstantOnTheStack(RuntimeErrorCode.NoError);
			localStackObject.StoreFromStack(generator);
		}
		generator.MarkLabel(arg);
		errorHandlingCodeGenerator.GenerateErrorHandlingPostamble(localStackObject, afterErrorSetDefaultOutputs: true, onErrorClearInplaceOutputs: true, null);
		Compiled = true;
	}
}
