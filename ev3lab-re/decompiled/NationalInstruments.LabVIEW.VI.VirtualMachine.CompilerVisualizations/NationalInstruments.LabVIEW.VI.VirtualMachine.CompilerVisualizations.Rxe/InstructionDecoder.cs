using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public class InstructionDecoder
{
	private Instruction _currentInstruction;

	public InstructionDecoder(byte[] buffer, int codeBase, int firstInstructionAddress)
	{
		_currentInstruction = new Instruction(buffer, codeBase, firstInstructionAddress);
	}

	public void JumpTo(int address)
	{
		_currentInstruction.JumpTo(address);
	}

	public IEnumerable<Instruction> Instructions()
	{
		do
		{
			_currentInstruction.Advance();
			yield return _currentInstruction;
		}
		while (!_currentInstruction.IsHalt());
	}
}
