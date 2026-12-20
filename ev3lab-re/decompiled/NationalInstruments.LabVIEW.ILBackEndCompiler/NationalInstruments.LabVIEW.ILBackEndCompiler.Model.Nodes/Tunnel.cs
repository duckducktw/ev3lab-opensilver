using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class Tunnel : BorderNode
{
	public bool Indexing { get; set; }

	internal LocalStackObject LocalArray { get; private set; }

	public Tunnel(Structure parent, int id, BorderNodeDirection direction, bool isIndexing)
		: base(parent, id, "Tunnel", direction)
	{
		Indexing = isIndexing;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "sturctures", Justification = "TODO")]
	internal override Terminal CreateInnerTerminal(IDataType type, Diagram diagram)
	{
		if (Indexing)
		{
			IDataType type2 = ((!type.IsArray) ? type.MakeArrayDataType() : type.GetElementType().MakeArrayDataType(type.GetArrayRank() + 1));
			base.CreateInnerTerminal(type2, diagram);
			if (Direction == BorderNodeDirection.Output)
			{
				LogicException.Assert(LocalArray == null, "Can indexing tunnels be on multi-diagram sturctures?");
				IDataType type3 = type.MakeArrayDataType();
				LocalArray = new LocalStackObject(type3);
				return new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Input);
			}
			Terminal terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Output);
			terminal.OutputWire = new Wire(diagram, terminal);
			return terminal;
		}
		return base.CreateInnerTerminal(type, diagram);
	}

	internal override void Initialize(Diagram diagram)
	{
		if (Indexing)
		{
			Loop loop = Parent as Loop;
			loop.VerifyArgumentIsNotNull("parentLoop");
			if (Direction == BorderNodeDirection.Output)
			{
				IDataType stackType = LocalArray.GetStackType();
				LocalArray.VerifyArgumentIsNotNull("localArray");
				if (loop.Count != null)
				{
					loop.Count.LoadOnStack(diagram.ILGenerator);
				}
				else
				{
					diagram.ILGenerator.LoadConstantOnTheStack(16);
				}
				LogicException.Assert(stackType.GetArrayRank() == 1);
				diagram.ILGenerator.Emit(OpCodes.Newarr, stackType.CompiledType.GetElementType());
				LocalArray.StoreFromStack(diagram.ILGenerator);
			}
			else if (loop.Count != null)
			{
				IStackObject storageForDiagram = GetStorageForDiagram(diagram);
				loop.Count.UpdateLoopCountWithArrayLength(diagram.ILGenerator, storageForDiagram);
			}
		}
		else if (Direction == BorderNodeDirection.Input)
		{
			Terminal innerTerminal = GetInnerTerminal(diagram);
			IStackObject storageForDiagram2 = GetStorageForDiagram(diagram);
			storageForDiagram2.LoadOnStack(diagram.ILGenerator);
			innerTerminal.StoreFromStack(diagram.ILGenerator);
		}
	}

	internal override void CompileAtBeginningOfDiagram(Diagram diagram)
	{
		if (Indexing && Direction == BorderNodeDirection.Input)
		{
			Terminal innerTerminal = GetInnerTerminal(diagram);
			IStackObject storageForDiagram = GetStorageForDiagram(diagram);
			Loop loop = Parent as Loop;
			Terminal terminal = loop.Iteration.OutputTerminals.First();
			int arrayRank = storageForDiagram.GetStackType().GetArrayRank();
			List<Terminal> list = new List<Terminal>(arrayRank);
			Terminal terminal2 = new Terminal(this, "terminal" + Enumerable.Count(Terminals), null, terminal.TerminalType, TerminalDirection.Input);
			terminal2.ConnectTerminal(terminal);
			list.Add(terminal2);
			for (int i = 1; i < arrayRank; i++)
			{
				list.Add(new Terminal(this, "terminal" + Enumerable.Count(Terminals), null, terminal.TerminalType, TerminalDirection.Input));
			}
			List<Terminal> list2 = new List<Terminal>(1);
			list2.Add(innerTerminal);
			ArrayIndex.CompileIndexArray(diagram.ILGenerator, storageForDiagram, list, list2, 1);
		}
	}

	internal override void CompileAtEndOfDiagram(Diagram diagram)
	{
		if (Direction == BorderNodeDirection.Output)
		{
			if (Indexing)
			{
				DoOutputIndexing(diagram);
				return;
			}
			Terminal innerTerminal = GetInnerTerminal(diagram);
			IStackObject storageForDiagram = GetStorageForDiagram(diagram);
			innerTerminal.LoadOnStack(diagram.ILGenerator);
			storageForDiagram.StoreFromStack(diagram.ILGenerator);
		}
	}

	internal override void Finish(Diagram diagram)
	{
		if (!Indexing || Direction != BorderNodeDirection.Output)
		{
			return;
		}
		IDataType terminalType = GetOuterTerminal().TerminalType;
		Loop loop = Parent as Loop;
		loop.VerifyArgumentIsNotNull("parentLoop");
		LocalArray.VerifyArgumentIsNotNull("localArray");
		Terminal terminal = loop.Iteration.OutputTerminals.First();
		IStackObject storageForDiagram = GetStorageForDiagram(diagram);
		if (storageForDiagram.GetStackType() == LocalArray.GetStackType())
		{
			LocalArray.LoadOnStack(diagram.ILGenerator);
			storageForDiagram.StoreFromStack(diagram.ILGenerator);
		}
		if (loop.Condition != null && terminalType.GetArrayRank() == 1)
		{
			MethodInfo method = typeof(Array).GetMethod("Resize");
			MethodInfo arg = method.MakeGenericMethod(terminalType.CompiledType.GetElementType());
			storageForDiagram.LoadReferenceOnStack(diagram.ILGenerator);
			terminal.OutputWire.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.EmitCall(arg);
		}
		if (terminalType.GetArrayRank() > 1)
		{
			IDataType stackType = LocalArray.GetStackType();
			LocalBuilder localBuilder = diagram.ILGenerator.DeclareLocal(typeof(int[]));
			LocalBuilder localBuilder2 = diagram.ILGenerator.DeclareLocal(typeof(int));
			LocalStackObject localStackObject = new LocalStackObject(terminalType);
			int inputsWithLessRank = 0;
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_0);
			diagram.ILGenerator.StoreLocal(localBuilder2);
			diagram.ILGenerator.LoadConstantOnTheStack(terminalType.GetArrayRank());
			diagram.ILGenerator.Emit(OpCodes.Newarr, typeof(int));
			diagram.ILGenerator.StoreLocal(localBuilder);
			Label arg2 = diagram.ILGenerator.DefineLabel();
			Label arg3 = diagram.ILGenerator.DefineLabel();
			LocalStackObject localStackObject2 = new LocalStackObject(typeof(int), diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_0);
			localStackObject2.StoreFromStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Br, arg2);
			diagram.ILGenerator.MarkLabel(arg3);
			LocalStackObject localStackObject3 = new LocalStackObject(stackType.GetElementType());
			LocalArray.LoadOnStack(diagram.ILGenerator);
			localStackObject2.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldelem, stackType.GetElementType().CompiledType);
			localStackObject3.StoreFromStack(diagram.ILGenerator);
			BuildArray.GetMaxArrayDimSize(diagram.ILGenerator, localStackObject3, localBuilder, localBuilder2, ref inputsWithLessRank, terminalType);
			localStackObject2.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_1);
			diagram.ILGenerator.Emit(OpCodes.Add);
			localStackObject2.StoreFromStack(diagram.ILGenerator);
			diagram.ILGenerator.MarkLabel(arg2);
			localStackObject2.LoadOnStack(diagram.ILGenerator);
			loop.Iteration.OutputTerminals.First().LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.EmitTypedOp(OpCodes.Blt, arg3, localStackObject2.GetStackType());
			ConstructorInfo arrayConstructor = diagram.ILGenerator.GetArrayConstructor(terminalType.CompiledType);
			loop.Iteration.OutputTerminals.First().LoadOnStack(diagram.ILGenerator);
			for (int i = 1; i < terminalType.GetArrayRank(); i++)
			{
				diagram.ILGenerator.LoadLocal(localBuilder, isByReference: false);
				diagram.ILGenerator.LoadConstantOnTheStack(i);
				diagram.ILGenerator.Emit(OpCodes.Ldelem_I4);
			}
			diagram.ILGenerator.Emit(OpCodes.Newobj, arrayConstructor);
			localStackObject.StoreFromStack(diagram.ILGenerator);
			Label arg4 = diagram.ILGenerator.DefineLabel();
			Label arg5 = diagram.ILGenerator.DefineLabel();
			LocalStackObject localStackObject4 = new LocalStackObject(typeof(int), diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_0);
			localStackObject4.StoreFromStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Br, arg4);
			diagram.ILGenerator.MarkLabel(arg5);
			LocalStackObject localStackObject5 = new LocalStackObject(stackType.GetElementType());
			LocalArray.LoadOnStack(diagram.ILGenerator);
			localStackObject4.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldelem, stackType.GetElementType().CompiledType);
			localStackObject5.StoreFromStack(diagram.ILGenerator);
			Label arg6 = diagram.ILGenerator.DefineLabel();
			localStackObject5.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Brfalse, arg6);
			BuildArray.EmitArrayCopy(diagram.ILGenerator, localStackObject5, new ConstantStackObject(0), localStackObject, localStackObject4);
			diagram.ILGenerator.MarkLabel(arg6);
			localStackObject4.LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_1);
			diagram.ILGenerator.Emit(OpCodes.Add);
			localStackObject4.StoreFromStack(diagram.ILGenerator);
			diagram.ILGenerator.MarkLabel(arg4);
			localStackObject4.LoadOnStack(diagram.ILGenerator);
			loop.Iteration.OutputTerminals.First().LoadOnStack(diagram.ILGenerator);
			diagram.ILGenerator.EmitTypedOp(OpCodes.Blt, arg5, localStackObject4.GetStackType());
			localStackObject.LoadOnStack(diagram.ILGenerator);
			storageForDiagram.StoreFromStack(diagram.ILGenerator);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "Multi", Justification = "TODO")]
	private void DoOutputIndexing(Diagram diagram)
	{
		ILGeneratorWrapper iLGenerator = diagram.ILGenerator;
		Loop loop = (Loop)Parent;
		LocalStackObject localArray = LocalArray;
		Terminal returnTerminal = loop.Iteration.ReturnTerminal;
		Terminal innerTerminal = GetInnerTerminal(diagram);
		IDataType stackType = localArray.GetStackType();
		if (loop.Count == null)
		{
			LocalBuilder local = iLGenerator.DeclareLocal(typeof(int));
			Label arg = iLGenerator.DefineLabel();
			iLGenerator.EmitGetLength(localArray, 0, checkForNull: false);
			iLGenerator.StoreLocal(local);
			iLGenerator.LoadLocal(local, isByReference: false);
			returnTerminal.LoadOnStack(iLGenerator);
			iLGenerator.EmitTypedOp(OpCodes.Bgt_S, arg, returnTerminal.GetStackType());
			iLGenerator.LoadLocal(local, isByReference: false);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Shl);
			iLGenerator.StoreLocal(local);
			if (stackType.GetArrayRank() != 1)
			{
				throw new NotImplementedException("Multi dimensional arrays not supported");
			}
			MethodInfo method = typeof(Array).GetMethod("Resize");
			MethodInfo arg2 = method.MakeGenericMethod(stackType.CompiledType.GetElementType());
			localArray.LoadReferenceOnStack(iLGenerator);
			iLGenerator.LoadLocal(local, isByReference: false);
			iLGenerator.EmitCall(arg2);
			iLGenerator.MarkLabel(arg);
		}
		if (stackType.GetArrayRank() == 1)
		{
			localArray.LoadOnStack(iLGenerator);
			returnTerminal.LoadOnStack(iLGenerator);
			innerTerminal.LoadOnStack(iLGenerator);
			iLGenerator.Emit(OpCodes.Stelem, innerTerminal.TerminalType.CompiledType);
			return;
		}
		throw new NotImplementedException("Multi-dimensional arrays not yet supported");
	}
}
