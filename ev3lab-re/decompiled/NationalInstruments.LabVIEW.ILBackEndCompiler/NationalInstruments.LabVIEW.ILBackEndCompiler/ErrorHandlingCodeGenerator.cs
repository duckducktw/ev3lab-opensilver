using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ErrorHandlingCodeGenerator
{
	private bool DoAutomaticErrorHandling { get; set; }

	private bool PreambleGeneratorCalled { get; set; }

	private bool PostambleGeneratorCalled { get; set; }

	private ILGeneratorWrapper ILGenerator { get; set; }

	private IHasErrorTerminals Node { get; set; }

	private Label DoneWithEntireNodeLabel { get; set; }

	private Label CopyErrorInToErrorOutLabel { get; set; }

	private Label ClearRequestedWiredOutputsLabel { get; set; }

	private Label AutomaticErrorHandlingLabel { get; set; }

	private bool GenerateErrorInCheckInPostamble { get; set; }

	public ErrorHandlingCodeGenerator(ILGeneratorWrapper generator, IHasErrorTerminals node, bool doAutomaticErrorHandling)
	{
		ILGenerator = generator;
		Node = node;
		GenerateErrorInCheckInPostamble = false;
		PreambleGeneratorCalled = false;
		PostambleGeneratorCalled = false;
		DoneWithEntireNodeLabel = generator.DefineLabel();
		CopyErrorInToErrorOutLabel = generator.DefineLabel();
		ClearRequestedWiredOutputsLabel = generator.DefineLabel();
		AutomaticErrorHandlingLabel = generator.DefineLabel();
		DoAutomaticErrorHandling = doAutomaticErrorHandling;
	}

	public ErrorHandlingCodeGenerator(ILGeneratorWrapper generator, IHasErrorTerminals node)
		: this(generator, node, doAutomaticErrorHandling: true)
	{
	}

	public void GenerateErrorHandlingPreamble()
	{
		GenerateErrorHandlingPreamble(alwaysExecuteNode: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "GenerateErrorHandlingPreamble", Justification = "TODO")]
	public void GenerateErrorHandlingPreamble(bool alwaysExecuteNode)
	{
		LogicException.Assert(!PreambleGeneratorCalled, "You cannot call GenerateErrorHandlingPreamble twice!");
		PreambleGeneratorCalled = true;
		Terminal errorInputTerminal = Node.ErrorInputTerminal;
		if (errorInputTerminal != null && errorInputTerminal.IsInputWired)
		{
			GenerateErrorInCheckInPostamble = alwaysExecuteNode;
			if (!alwaysExecuteNode)
			{
				GenerateErrorTest(errorInputTerminal, jumpOnError: true, CopyErrorInToErrorOutLabel);
			}
		}
	}

	public void GenerateErrorHandlingPostamble(IStackObject errorObject)
	{
		GenerateErrorHandlingPostamble(errorObject, afterErrorSetDefaultOutputs: false, onErrorClearInplaceOutputs: false, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "GenerateErrorHandlingPostamble", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "GenerateErrorHandlingPreamble", Justification = "TODO")]
	public void GenerateErrorHandlingPostamble(IStackObject errorCode, bool afterErrorSetDefaultOutputs, bool onErrorClearInplaceOutputs, Terminal outputTerminalToNotClear)
	{
		errorCode.Verify((object)errorCode.GetStackType().CompiledType == typeof(RuntimeErrorCode), ExceptionGenerator.Argument, "errorCode");
		LogicException.Assert(PreambleGeneratorCalled, "You cannot call GenerateErrorHandlingPostamble without first calling GenerateErrorHandlingPreamble!");
		LogicException.Assert(!PostambleGeneratorCalled, "You cannot call GenerateErrorHandlingPostamble without first calling GenerateErrorHandlingPreamble!");
		PostambleGeneratorCalled = true;
		Terminal errorInputTerminal = Node.ErrorInputTerminal;
		bool flag = errorInputTerminal?.IsInputWired ?? false;
		Terminal errorOutputTerminal = Node.ErrorOutputTerminal;
		bool flag2 = errorOutputTerminal?.IsOutputWired ?? false;
		if (flag && GenerateErrorInCheckInPostamble)
		{
			GenerateErrorTest(errorInputTerminal, jumpOnError: true, CopyErrorInToErrorOutLabel);
		}
		object obj;
		if (!flag2)
		{
			IStackObject stackObject = new LocalStackObject(typeof(Error), ILGenerator);
			obj = stackObject;
		}
		else
		{
			obj = errorOutputTerminal;
		}
		IStackObject stackObject2 = (IStackObject)obj;
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(Error).GetMethod("CreateErrorFromCode"));
		IStackObject stackObject3 = new ConstantStackObject(((Element)Node).Name);
		IStackObject stackObject4 = new ConstantStackObject(((Node)Node).FindParentOfType<VirtualInstrument>().Name);
		ILGenerator.EmitMethodCall(methodInfo, stackObject2, new IStackObject[3] { errorCode, stackObject3, stackObject4 }, loadDataContext: false);
		GenerateErrorTest(stackObject2, jumpOnError: false, DoneWithEntireNodeLabel);
		if (flag)
		{
			ILGenerator.Emit(OpCodes.Br, afterErrorSetDefaultOutputs ? ClearRequestedWiredOutputsLabel : AutomaticErrorHandlingLabel);
		}
		ILGenerator.MarkLabel(CopyErrorInToErrorOutLabel);
		if (flag)
		{
			GenerateCopyError(errorInputTerminal, stackObject2);
		}
		ILGenerator.MarkLabel(ClearRequestedWiredOutputsLabel);
		if ((flag && !GenerateErrorInCheckInPostamble) || afterErrorSetDefaultOutputs)
		{
			GenerateClearOutputs(onErrorClearInplaceOutputs, outputTerminalToNotClear);
		}
		ILGenerator.MarkLabel(AutomaticErrorHandlingLabel);
		if (!flag2 && DoAutomaticErrorHandling)
		{
			GenerateDefaultErrorHandling(stackObject2);
		}
		ILGenerator.MarkLabel(DoneWithEntireNodeLabel);
	}

	internal void GenerateErrorTest(IStackObject localToTest, bool jumpOnError, Label labelToJumpTo)
	{
		localToTest.Verify((object)localToTest.GetStackType().CompiledType == typeof(Error), ExceptionGenerator.Argument, "localToTest");
		localToTest.LoadOnStack(ILGenerator);
		Label arg = ILGenerator.DefineLabel();
		if (!jumpOnError)
		{
			ILGenerator.Emit(OpCodes.Brfalse, labelToJumpTo);
		}
		else
		{
			ILGenerator.Emit(OpCodes.Brfalse, arg);
		}
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(localToTest.GetStackType().CompiledType.GetProperty("Status").GetGetMethod());
		ILGenerator.EmitMethodCall(methodInfo, null, new IStackObject[1] { localToTest }, loadDataContext: false);
		OpCode opcode = (jumpOnError ? OpCodes.Brtrue : OpCodes.Brfalse);
		ILGenerator.Emit(opcode, labelToJumpTo);
		ILGenerator.MarkLabel(arg);
	}

	internal void GenerateCopyError(IStackObject errorSource, IStackObject errorDestination)
	{
		Type compiledType = errorSource.GetStackType().CompiledType;
		errorSource.Verify((object)compiledType == typeof(Error), ExceptionGenerator.Argument, "errorSource");
		errorDestination.Verify((object)compiledType == errorDestination.GetStackType().CompiledType, ExceptionGenerator.Argument, "errorDestination");
		Label arg = ILGenerator.DefineLabel();
		Label arg2 = ILGenerator.DefineLabel();
		errorSource.LoadOnStack(ILGenerator);
		ILGenerator.Emit(OpCodes.Brtrue, arg2);
		ILGenerator.Emit(OpCodes.Ldnull);
		ILGenerator.Emit(OpCodes.Br, arg);
		ILGenerator.MarkLabel(arg2);
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(Error).GetMethod("Clone"));
		ILGenerator.EmitMethodCall(methodInfo, null, new IStackObject[1] { errorSource }, loadDataContext: false);
		ILGenerator.MarkLabel(arg);
		errorDestination.StoreFromStack(ILGenerator);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "clearInplaceOutputs", Justification = "TODO")]
	internal void GenerateClearOutputs(bool clearInplaceOutputs, Terminal outputTerminalToNotClear)
	{
		foreach (Terminal item in ((Node)Node).OutputTerminals.Where((Terminal t) => t.IsOutputWired))
		{
			if (item != outputTerminalToNotClear && item != Node.ErrorOutputTerminal)
			{
				ILGenerator.EmitLoadDefaultValue(item.GetStackType());
				item.StoreFromStack(ILGenerator);
			}
		}
	}

	private void GenerateDefaultErrorHandling(IStackObject error)
	{
		IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(Error).GetProperty("Source").GetGetMethod());
		ILGenerator.EmitMethodCall(methodInfo, null, new IStackObject[1] { error }, loadDataContext: false);
		MethodInfo method = typeof(Diagnostics).GetMethod("LogMessage");
		ILGenerator.EmitCall(method);
	}
}
