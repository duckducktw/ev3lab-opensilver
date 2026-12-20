using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.StringUtilities;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ScanFromString : Primitive, IHasErrorTerminals
{
	public override bool UsesReturnTerminal => false;

	public Terminal ErrorInputTerminal => InputTerminals.ElementAt(3);

	public Terminal ErrorOutputTerminal => OutputTerminals.ElementAt(2);

	public ScanFromString(Element parent, int id)
		: base(parent, id, "ScanFromString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() >= 5);
		LogicException.Assert(OutputTerminals.Count() >= 4);
		int num = InputTerminals.Count() - 4;
		ErrorHandlingCodeGenerator errorHandlingCodeGenerator = new ErrorHandlingCodeGenerator(generator, this);
		errorHandlingCodeGenerator.GenerateErrorHandlingPreamble(alwaysExecuteNode: true);
		LocalStackObject localStackObject = new LocalStackObject(typeof(RuntimeErrorCode), generator);
		IEnumerator<Terminal> enumerator = InputTerminals.GetEnumerator();
		enumerator.MoveNext();
		Terminal current = enumerator.Current;
		enumerator.MoveNext();
		Terminal current2 = enumerator.Current;
		enumerator.MoveNext();
		Terminal current3 = enumerator.Current;
		enumerator.MoveNext();
		Terminal current4 = enumerator.Current;
		IEnumerator<Terminal> enumerator2 = OutputTerminals.GetEnumerator();
		enumerator2.MoveNext();
		Terminal current5 = enumerator2.Current;
		enumerator2.MoveNext();
		Terminal current6 = enumerator2.Current;
		enumerator2.MoveNext();
		_ = enumerator2.Current;
		IDataType dataType = BuiltinDataType.FromType(typeof(object[]));
		ConstantStackObject constantStackObject = new ConstantStackObject(num);
		LocalStackObject localStackObject2 = new LocalStackObject(dataType);
		LocalStackObject localStackObject3 = new LocalStackObject(dataType);
		generator.EmitAllocateArray(localStackObject2, constantStackObject);
		int num2 = 0;
		while (enumerator.MoveNext())
		{
			localStackObject2.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(num2);
			if (enumerator.Current.IsInputWired)
			{
				enumerator.Current.LoadOnStack(generator);
			}
			else
			{
				generator.EmitLoadDefaultValue(enumerator.Current.GetStackType());
			}
			generator.ConvertStackValue(enumerator.Current.GetStackType(), BuiltinDataType.Object);
			generator.EmitArrayStore(dataType);
			num2++;
		}
		List<IStackObject> list = new List<IStackObject>();
		list.Add(current2);
		list.Add(current);
		list.Add(current3);
		list.Add(localStackObject2);
		list.Add(current5);
		list.Add(current6);
		list.Add(localStackObject3);
		list.Add(current4);
		list.Add(localStackObject);
		List<IStackObject> terminals = list;
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(NationalInstruments.LabVIEW.StringUtilities.ScanFromString).GetMethod("Invoke"));
		generator.EmitMethodCall(methodInfo, null, terminals, loadDataContext: false);
		int num3 = 0;
		while (enumerator2.MoveNext())
		{
			Terminal current7 = enumerator2.Current;
			if (current7.IsOutputWired)
			{
				generator.EmitArrayLoadAndIndex(localStackObject3, new ConstantStackObject[1]
				{
					new ConstantStackObject(num3)
				});
				generator.ConvertStackValue(BuiltinDataType.Object, current7.TerminalType);
				current7.StoreFromStack(generator);
			}
			num3++;
		}
		errorHandlingCodeGenerator.GenerateErrorHandlingPostamble(localStackObject);
		Compiled = true;
	}
}
