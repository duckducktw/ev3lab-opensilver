using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class ReadCompletedEventArgs : EventArgs
{
	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "Its Fine")]
	public byte[] Buffer { get; private set; }

	public int StartAddress { get; private set; }

	public ReadCompletedEventArgs(int startAddress, byte[] buffer)
	{
		Buffer = buffer;
		StartAddress = startAddress;
	}
}
