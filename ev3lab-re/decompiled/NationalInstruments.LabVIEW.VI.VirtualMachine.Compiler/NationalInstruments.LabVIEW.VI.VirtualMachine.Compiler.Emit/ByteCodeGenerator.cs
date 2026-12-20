using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ByteCodeGenerator
{
	private List<Label> _labels;

	private List<Instruction> _instructions;

	private ClumpBuilder _parentClumpBuilder;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Label> Labels => _labels;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Instruction> Instructions
	{
		get
		{
			return _instructions;
		}
		set
		{
			_instructions = value;
		}
	}

	public ClumpBuilder ParentClumpBuilder => _parentClumpBuilder;

	internal ByteCodeGenerator(ClumpBuilder parentClumpBuilder)
	{
		_instructions = new List<Instruction>();
		_labels = new List<Label>();
		_parentClumpBuilder = parentClumpBuilder;
	}

	public Label DefineLabel()
	{
		Label label = new Label(this);
		_labels.Add(label);
		return label;
	}

	public void MarkLabel(Label label)
	{
		LogicException.Assert(label.Generator == this, "Attempting to mark label across clump boundary");
		label.TargetInstructionIndex = _instructions.Count;
	}

	public void Emit(string opName)
	{
		Instruction item = new Instruction(opName);
		Instructions.Add(item);
	}

	public void Emit(string opName, Label label)
	{
		Instruction item = new BranchInstruction(opName, label);
		Instructions.Add(item);
	}

	public void Emit(string opName, Label label, ConditionCode conditionCode, DataBuilder arg1)
	{
		Instruction item = new ConditionalBranchInstruction(opName, conditionCode, label, arg1, null);
		Instructions.Add(item);
	}

	public void Emit(string opName, Label label, ConditionCode conditionCode, DataBuilder arg1, DataBuilder arg2)
	{
		ConditionalBranchInstruction item = new ConditionalBranchInstruction(opName, conditionCode, label, arg1, arg2);
		Instructions.Add(item);
	}

	public void Emit(string opName, ConditionCode conditionCode, DataBuilder operand1, DataBuilder operand2, DataBuilder compareResult)
	{
		CompareInstruction item = new CompareInstruction(opName, conditionCode, operand1, operand2, compareResult);
		Instructions.Add(item);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public void Emit(string opName, List<object> arguments, bool isVarArg)
	{
		GeneralInstruction item = new GeneralInstruction(opName, arguments, isVarArg);
		Instructions.Add(item);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public void Emit(PBrickOpCode opCode, List<object> arguments)
	{
		PBRDirectCodeInstruction item = new PBRDirectCodeInstruction(opCode, arguments);
		Instructions.Add(item);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public void EmitMethodCall(ViBuilder vi, List<Parameter> arguments)
	{
		CallInstruction item = new CallInstruction(vi, arguments);
		Instructions.Add(item);
	}

	public void EmitCodeEnd(string opName)
	{
		EmitCodeEnd(opName, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rxe", Justification = "TODO")]
	public void EmitCodeEnd(string opName, DataBuilder rxeCallingClumpStore)
	{
		CodeEndInstruction item = new CodeEndInstruction(opName, ParentClumpBuilder, rxeCallingClumpStore);
		foreach (Instruction instruction in Instructions)
		{
			LogicException.Assert(instruction.OpName != "CodeEnd");
		}
		Instructions.Add(item);
	}

	internal void Emit(string opName, ClumpBuilder loopDiagramClump)
	{
		ClumpInstruction item = new ClumpInstruction(opName, loopDiagramClump);
		Instructions.Add(item);
	}

	internal void Emit(string opName, ushort value, DataBuilder paramBlock)
	{
		ImmediateValueInstruction item = new ImmediateValueInstruction(opName, value, paramBlock);
		Instructions.Add(item);
	}
}
