namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public enum UiWriteCommand
{
	Invalid = 0,
	PutString = 8,
	Value8 = 9,
	Value16 = 10,
	Value32 = 11,
	ValueF = 12,
	Address = 13,
	Code = 14,
	DownloadEnd = 15,
	SetTestPin = 24,
	InitRun = 25,
	Version = 26,
	Led = 27,
	Power = 29,
	GraphSample = 30,
	Terminal = 31
}
