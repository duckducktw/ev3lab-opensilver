using System;
using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ToMoreSpecificClass : Primitive, IHasErrorTerminals
{
	public Terminal ErrorInputTerminal => InputTerminals.ElementAt(0);

	public Terminal ErrorOutputTerminal => OutputTerminals.ElementAt(0);

	public ToMoreSpecificClass(Element parent, int id)
		: base(parent, id, "ToMoreSpecificClass")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 2);
		InputTerminals.ElementAt(0);
		Terminal terminal = InputTerminals.ElementAt(1);
		Terminal terminal2 = InputTerminals.ElementAt(2);
		OutputTerminals.ElementAt(0);
		Terminal terminal3 = OutputTerminals.ElementAt(1);
		IDataType terminalType = terminal2.TerminalType;
		ErrorHandlingCodeGenerator errorHandlingCodeGenerator = new ErrorHandlingCodeGenerator(generator, this);
		errorHandlingCodeGenerator.GenerateErrorHandlingPreamble();
		LocalStackObject localStackObject = new LocalStackObject(typeof(RuntimeErrorCode), generator);
		Label arg = generator.DefineLabel();
		terminal.LoadOnStack(generator);
		generator.Emit(OpCodes.Brfalse, arg);
		generator.BeginExceptionBlock();
		terminal.LoadOnStack(generator);
		if ((object)terminal.TerminalType.CompiledType == typeof(object) && terminalType.IsValueType)
		{
			generator.Emit(OpCodes.Unbox_Any, terminalType.CompiledType);
		}
		else
		{
			generator.Emit(OpCodes.Castclass, terminalType.CompiledType);
		}
		terminal3.OutputWire.StoreFromStack(generator);
		generator.LoadConstantOnTheStack(RuntimeErrorCode.NoError);
		localStackObject.StoreFromStack(generator);
		generator.BeginCatchBlock(typeof(InvalidCastException));
		generator.Emit(OpCodes.Pop);
		generator.LoadConstantOnTheStack(RuntimeErrorCode.BadClassCast);
		localStackObject.StoreFromStack(generator);
		generator.EndExceptionBlock();
		Label arg2 = generator.DefineLabel();
		generator.Emit(OpCodes.Br_S, arg2);
		generator.MarkLabel(arg);
		generator.LoadConstantOnTheStack(RuntimeErrorCode.BadClassCast);
		localStackObject.StoreFromStack(generator);
		generator.MarkLabel(arg2);
		errorHandlingCodeGenerator.GenerateErrorHandlingPostamble(localStackObject, afterErrorSetDefaultOutputs: true, onErrorClearInplaceOutputs: true, null);
		Compiled = true;
	}
}
