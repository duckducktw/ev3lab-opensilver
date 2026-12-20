using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.StringUtilities;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ScanValue : Primitive
{
	public override bool UsesReturnTerminal => false;

	public ScanValue(Element parent, int id)
		: base(parent, id, "ScanValue")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = InputTerminals.ElementAt(2);
		Terminal terminal4 = OutputTerminals.ElementAt(0);
		Terminal terminal5 = OutputTerminals.ElementAt(1);
		if (AnyOutputWired())
		{
			IStackObject stackObject = ((!terminal5.IsOutputWired) ? ((IStackObject)new LocalStackObject(terminal5.TerminalType)) : ((IStackObject)terminal5));
			MethodInfo method = terminal3.GetStackType().CompiledType.GetMethod("TryParse", new Type[2]
			{
				typeof(string),
				terminal5.TerminalType.CompiledType.MakeByRefType()
			});
			if (terminal2.IsInputWired)
			{
				IDataType dataType = BuiltinDataType.FromType(typeof(object[]));
				LocalStackObject localStackObject = new LocalStackObject(dataType);
				LocalStackObject localStackObject2 = new LocalStackObject(dataType);
				ConstantStackObject item = new ConstantStackObject(0);
				LocalStackObject item2 = new LocalStackObject(BuiltinDataType.Int32);
				ConstantStackObject item3 = new ConstantStackObject(new Error());
				LocalStackObject item4 = new LocalStackObject(BuiltinDataType.FromType(typeof(RuntimeErrorCode)));
				generator.EmitAllocateArray(localStackObject, new ConstantStackObject(1));
				localStackObject.LoadOnStack(generator);
				generator.Emit(OpCodes.Ldc_I4_0);
				if (terminal3.IsInputWired)
				{
					terminal3.LoadOnStack(generator);
				}
				else
				{
					generator.EmitLoadDefaultValue(terminal3.TerminalType);
				}
				generator.ConvertStackValue(terminal3.TerminalType, BuiltinDataType.Object);
				generator.EmitArrayStore(dataType);
				List<IStackObject> list = new List<IStackObject>();
				list.Add(terminal);
				list.Add(terminal2);
				list.Add(item);
				list.Add(localStackObject);
				list.Add(terminal4);
				list.Add(item2);
				list.Add(localStackObject2);
				list.Add(item3);
				list.Add(item4);
				List<IStackObject> terminals = list;
				IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(NationalInstruments.LabVIEW.StringUtilities.ScanFromString).GetMethod("Invoke"));
				generator.EmitMethodCall(methodInfo, null, terminals, loadDataContext: false);
				if (terminal5.IsOutputWired)
				{
					generator.EmitArrayLoadAndIndex(localStackObject2, new ConstantStackObject[1]
					{
						new ConstantStackObject(0)
					});
					generator.ConvertStackValue(BuiltinDataType.Object, terminal5.TerminalType);
					terminal5.StoreFromStack(generator);
				}
			}
			else
			{
				Label arg = generator.DefineLabel();
				Label arg2 = generator.DefineLabel();
				terminal.LoadOnStack(generator);
				stackObject.LoadReferenceOnStack(generator);
				generator.EmitCall(method);
				generator.Emit(OpCodes.Brfalse, arg);
				if (terminal4.IsOutputWired)
				{
					generator.Emit(OpCodes.Ldnull);
					terminal4.StoreFromStack(generator);
				}
				generator.Emit(OpCodes.Br, arg2);
				generator.MarkLabel(arg);
				if (terminal5.IsOutputWired)
				{
					if (terminal3.IsInputWired)
					{
						terminal3.LoadOnStack(generator);
					}
					else
					{
						generator.EmitLoadDefaultValue(terminal5.GetStackType());
					}
					terminal5.StoreFromStack(generator);
				}
				if (terminal4.IsOutputWired)
				{
					terminal.LoadOnStack(generator);
					terminal4.StoreFromStack(generator);
				}
				generator.MarkLabel(arg2);
			}
		}
		Compiled = true;
	}
}
