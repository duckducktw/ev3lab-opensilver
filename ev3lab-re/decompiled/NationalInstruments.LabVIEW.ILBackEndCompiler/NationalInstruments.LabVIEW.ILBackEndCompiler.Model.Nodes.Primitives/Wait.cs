using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class Wait : Primitive
{
	public Wait(Element parent, int id)
		: base(parent, id, "Wait")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		MethodInfo getMethod = typeof(RunContext).GetProperty("AbortEvent").GetGetMethod();
		MethodInfo method = typeof(ManualResetEvent).GetMethod("WaitOne", new Type[1] { typeof(int) });
		LocalStackObject localStackObject = generator.EmitGetCurrentRunContext();
		localStackObject.LoadOnStack(generator);
		generator.EmitCall(getMethod);
		terminal.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(int.MaxValue, terminal.TerminalType);
		generator.EmitTypedOp(OpCodes.Ble_Un_S, arg2, terminal.GetStackType());
		generator.LoadConstantOnTheStack(int.MaxValue, terminal.TerminalType);
		generator.EmitCall(method);
		generator.Emit(OpCodes.Pop);
		generator.EmitAbortCheck(localStackObject);
		localStackObject.LoadOnStack(generator);
		generator.EmitCall(getMethod);
		terminal.LoadOnStack(generator);
		generator.LoadConstantOnTheStack(2147483648u, terminal.TerminalType);
		generator.Emit(OpCodes.Sub);
		generator.Emit(OpCodes.Br_S, arg);
		generator.MarkLabel(arg2);
		terminal.LoadOnStack(generator);
		generator.MarkLabel(arg);
		generator.EmitCall(method);
		generator.Emit(OpCodes.Pop);
		generator.EmitAbortCheck(localStackObject);
		if (ReturnTerminal.IsOutputWired)
		{
			MethodInfo getMethod2 = typeof(Environment).GetProperty("TickCount").GetGetMethod();
			generator.EmitCall(getMethod2);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
