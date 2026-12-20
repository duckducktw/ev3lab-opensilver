using System;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public interface ITargetCommunication
{
	bool IsDeviceSelected { get; }

	string RuntimeType { get; }

	string Name { get; }

	event EventHandler<TargetStatusChangedEventArgs> OnTargetStatusChanged;

	void DownloadFile(string fileName, byte[] data);

	void StartProgram(string fileName, string topVIName);

	void StopProgram(string fileName);

	void ReadTargetMemory(int segment, int targetOffset, int count, bool isHandle, ReadCompletedEventHandler handler);

	void WriteTargetMemory(int segment, int targetOffset, byte[] buffer);
}
