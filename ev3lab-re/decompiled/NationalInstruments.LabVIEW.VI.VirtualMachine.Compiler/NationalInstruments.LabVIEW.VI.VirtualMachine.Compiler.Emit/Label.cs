namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class Label
{
	private ByteCodeGenerator _generator;

	public ByteCodeGenerator Generator => _generator;

	public Instruction TargetInstruction => _generator.Instructions[TargetInstructionIndex];

	public int TargetInstructionIndex { get; set; }

	internal Label(ByteCodeGenerator generator)
	{
		_generator = generator;
	}
}
