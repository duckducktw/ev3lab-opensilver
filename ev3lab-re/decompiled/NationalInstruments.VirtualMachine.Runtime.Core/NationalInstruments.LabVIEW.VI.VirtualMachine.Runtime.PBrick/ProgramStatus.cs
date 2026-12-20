namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public enum ProgramStatus
{
	None = 0,
	Running = 0x10,
	Waiting = 0x20,
	Stopped = 0x40,
	Halted = 0x80
}
