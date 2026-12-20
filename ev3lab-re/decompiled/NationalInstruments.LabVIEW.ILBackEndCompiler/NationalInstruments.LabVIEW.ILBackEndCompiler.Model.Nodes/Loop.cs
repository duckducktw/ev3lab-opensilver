using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Loop", Justification = "This is a good name in this case")]
public class Loop : Structure
{
	public LoopCondition Condition { get; private set; }

	public LoopIteration Iteration { get; private set; }

	public LoopCount Count { get; private set; }

	public Loop(Element parent, int id, string name)
		: base(parent, id, name)
	{
		name.VerifyArgumentIsNotNullOrEmpty("name");
	}

	public void CreateCondition(int id, bool isStopIfTrue)
	{
		Condition = new LoopCondition(Diagrams[0], id, isStopIfTrue);
	}

	public void CreateCount(int id, bool isWired)
	{
		Count = new LoopCount(this, id, isWired);
	}

	public void CreateIteration(int id)
	{
		Iteration = new LoopIteration(Diagrams[0], id);
	}

	public override Element FindElementByName(string name)
	{
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (Enumerable.Count(Children) != 0)
		{
			IEnumerable<Element> source = Children.Where((Element c) => c.Name == name);
			if (source.Count() != 0)
			{
				return source.First();
			}
		}
		switch (name)
		{
		case "LoopIteration":
			return Iteration;
		case "LoopCount":
			return Count;
		case "LoopCondition":
			return Condition;
		default:
			if (Parent == null)
			{
				return null;
			}
			return Parent.FindElementByName(name);
		}
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		CompileLoop();
		if (Diagrams[0].ShouldGenerateMethod)
		{
			Diagrams[0].ILGenerator.Emit(OpCodes.Ret);
			GenerateCallToSubdiagramMethod(generator, Diagrams[0].MethodBuilder);
		}
		Compiled = true;
	}

	internal override void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		Diagram diagram = Diagrams[0];
		diagram.DefineMethod(typeBuilderInfo, isSubDiagram: true, MethodAttributes.Private);
		base.CompileTypes(typeBuilderInfo);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void CompileLoop()
	{
		Diagram diagram = Diagrams[0];
		ILGeneratorWrapper iLGenerator = diagram.ILGenerator;
		Label arg = iLGenerator.DefineLabel();
		Label arg2 = iLGenerator.DefineLabel();
		Label arg3 = iLGenerator.DefineLabel();
		Terminal terminal = null;
		if (Condition != null && Enumerable.Count(Condition.Terminals) == 1)
		{
			terminal = Condition.InputTerminals.ElementAt(0);
		}
		Terminal terminal2 = null;
		bool flag = BorderNodes.Any((BorderNode borderNode) => borderNode is Tunnel tunnel && tunnel.Indexing);
		if (Iteration != null && (Iteration.ReturnTerminal.IsOutputWired || flag || Count != null))
		{
			terminal2 = Iteration.ReturnTerminal;
		}
		if (flag)
		{
			LogicException.Assert(terminal2 != null);
		}
		foreach (BorderNode item in BorderNodes.Where((BorderNode node) => node.Direction == BorderNodeDirection.Input))
		{
			item.Initialize(diagram);
		}
		if (Count != null && Count.IsWired)
		{
			Label arg4 = diagram.ILGenerator.DefineLabel();
			Count.LoadOnStack(iLGenerator);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_0);
			diagram.ILGenerator.EmitTypedOp(OpCodes.Bge_S, arg4, BuiltinDataType.Int32);
			diagram.ILGenerator.Emit(OpCodes.Ldc_I4_0);
			Count.StoreFromStack(iLGenerator);
			diagram.ILGenerator.MarkLabel(arg4);
		}
		foreach (BorderNode item2 in BorderNodes.Where((BorderNode node) => node.Direction == BorderNodeDirection.Output))
		{
			item2.Initialize(diagram);
		}
		if (terminal2 != null)
		{
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			terminal2.OutputWire.StoreFromStack(diagram.ILGenerator);
		}
		LocalStackObject runContext = iLGenerator.EmitGetCurrentRunContext();
		if (Count != null)
		{
			iLGenerator.Emit(OpCodes.Br, arg2);
		}
		iLGenerator.MarkLabel(arg);
		iLGenerator.EmitAbortCheck(runContext);
		foreach (BorderNode borderNode in BorderNodes)
		{
			borderNode.CompileAtBeginningOfDiagram(diagram);
		}
		diagram.Compile();
		foreach (BorderNode borderNode2 in BorderNodes)
		{
			borderNode2.CompileAtEndOfDiagram(diagram);
		}
		if (terminal2 != null)
		{
			terminal2.OutputWire.LoadOnStack(iLGenerator);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			terminal2.OutputWire.StoreFromStack(diagram.ILGenerator);
			if (Count == null)
			{
				Label arg5 = iLGenerator.DefineLabel();
				terminal2.OutputWire.LoadOnStack(iLGenerator);
				iLGenerator.Emit(OpCodes.Ldc_I4_0);
				iLGenerator.EmitTypedOp(OpCodes.Bgt, arg5, BuiltinDataType.Int32);
				terminal2.OutputWire.LoadOnStack(iLGenerator);
				iLGenerator.Emit(OpCodes.Ldc_I4_1);
				iLGenerator.Emit(OpCodes.Sub);
				terminal2.OutputWire.StoreFromStack(iLGenerator);
				iLGenerator.MarkLabel(arg5);
			}
		}
		iLGenerator.MarkLabel(arg2);
		if (terminal != null)
		{
			terminal.LoadOnStack(iLGenerator);
			if (Count == null)
			{
				if (Condition.IsStopIfTrue)
				{
					iLGenerator.Emit(OpCodes.Brfalse, arg);
				}
				else
				{
					iLGenerator.Emit(OpCodes.Brtrue, arg);
				}
			}
			else if (Condition.IsStopIfTrue)
			{
				iLGenerator.Emit(OpCodes.Brtrue_S, arg3);
			}
			else
			{
				iLGenerator.Emit(OpCodes.Brfalse_S, arg3);
			}
		}
		if (Count != null)
		{
			LogicException.Assert(terminal2 != null);
			terminal2.OutputWire.LoadOnStack(iLGenerator);
			Count.LoadOnStack(iLGenerator);
			iLGenerator.EmitTypedOp(OpCodes.Blt, arg, Count.GetStackType());
		}
		iLGenerator.MarkLabel(arg3);
		foreach (BorderNode borderNode3 in BorderNodes)
		{
			borderNode3.Finish(diagram);
		}
	}
}
