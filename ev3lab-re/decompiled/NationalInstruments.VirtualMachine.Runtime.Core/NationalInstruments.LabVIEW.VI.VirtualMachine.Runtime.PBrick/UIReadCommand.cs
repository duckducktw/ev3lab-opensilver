using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "No.")]
public enum UIReadCommand
{
	StyleCopZero = 0,
	GetVBattery = 1,
	GetIBattery = 2,
	GetOSVersion = 3,
	GetEvent = 4,
	GetTBattery = 6,
	GetIMotor = 7,
	GetString = 8,
	GetHWVersion = 9,
	GetFWVersion = 10,
	GetFWBuild = 11,
	GetOSBuild = 12,
	GetAddress = 13,
	GetCode = 14,
	Key = 15,
	Button0 = 16,
	Button1 = 17,
	Button2 = 18,
	Button3 = 19,
	Button4 = 20,
	TextBoxRead = 21,
	GetVersion = 26,
	GetPower = 29,
	GetSDCardPresent = 30,
	GetUsbStickPresent = 31
}
