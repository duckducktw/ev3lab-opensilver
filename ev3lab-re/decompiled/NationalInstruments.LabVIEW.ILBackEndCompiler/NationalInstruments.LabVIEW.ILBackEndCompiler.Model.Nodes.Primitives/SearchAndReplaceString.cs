using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.StringUtilities;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class SearchAndReplaceString : Primitive, IHasErrorTerminals
{
	public override bool UsesReturnTerminal => false;

	public Terminal ErrorInputTerminal => InputTerminals.ElementAt(0);

	public Terminal ErrorOutputTerminal => OutputTerminals.ElementAt(0);

	public SearchAndReplaceString(Element parent, int id)
		: base(parent, id, "SearchAndReplaceString")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 8);
		LogicException.Assert(OutputTerminals.Count() == 4);
		Terminal item = InputTerminals.ElementAt(7);
		Terminal item2 = InputTerminals.ElementAt(6);
		Terminal item3 = InputTerminals.ElementAt(5);
		Terminal item4 = InputTerminals.ElementAt(4);
		Terminal item5 = OutputTerminals.ElementAt(3);
		Terminal item6 = InputTerminals.ElementAt(3);
		Terminal item7 = InputTerminals.ElementAt(2);
		Terminal item8 = OutputTerminals.ElementAt(2);
		Terminal item9 = InputTerminals.ElementAt(1);
		Terminal item10 = OutputTerminals.ElementAt(1);
		Terminal item11 = InputTerminals.ElementAt(0);
		OutputTerminals.ElementAt(0);
		ErrorHandlingCodeGenerator errorHandlingCodeGenerator = new ErrorHandlingCodeGenerator(generator, this);
		errorHandlingCodeGenerator.GenerateErrorHandlingPreamble(alwaysExecuteNode: true);
		List<IStackObject> list = new List<IStackObject>();
		list.Add(item);
		list.Add(item2);
		list.Add(item3);
		list.Add(item4);
		list.Add(item5);
		list.Add(item6);
		list.Add(item7);
		list.Add(item8);
		list.Add(item9);
		list.Add(item10);
		list.Add(item11);
		List<IStackObject> terminals = list;
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(SearchAndReplace).GetMethod("Invoke"));
		generator.EmitMethodCall(methodInfo, null, terminals, loadDataContext: false);
		LocalStackObject localStackObject = new LocalStackObject(typeof(RuntimeErrorCode), generator);
		generator.LoadConstantOnTheStack(RuntimeErrorCode.NoError);
		localStackObject.StoreFromStack(generator);
		errorHandlingCodeGenerator.GenerateErrorHandlingPostamble(localStackObject);
		Compiled = true;
	}
}
