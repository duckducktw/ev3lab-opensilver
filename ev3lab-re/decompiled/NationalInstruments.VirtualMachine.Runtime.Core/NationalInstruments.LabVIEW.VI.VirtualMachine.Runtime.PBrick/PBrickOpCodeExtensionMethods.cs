namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public static class PBrickOpCodeExtensionMethods
{
	public static PBrickOpCode MakeOpCode(this UIReadCommand subcommand)
	{
		return (PBrickOpCode)((UIReadCommand)0x8100 | subcommand);
	}
}
