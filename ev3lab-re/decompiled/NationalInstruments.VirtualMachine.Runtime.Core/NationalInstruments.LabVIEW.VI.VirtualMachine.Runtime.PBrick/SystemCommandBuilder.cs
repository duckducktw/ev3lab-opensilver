using System;
using System.IO;
using System.Text;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public static class SystemCommandBuilder
{
	public static byte[] FileDownloadHeader(string fileName, byte[] fileContents)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		byte[] bytes = Encoding.UTF8.GetBytes(fileName);
		binaryWriter.Write((byte)1);
		binaryWriter.Write((byte)146);
		binaryWriter.Write(fileContents.Length);
		binaryWriter.Write(bytes);
		binaryWriter.Write((byte)0);
		return memoryStream.ToArray();
	}

	public static byte[] FileDownloadSection(byte[] fileContents, int chunkSize, int position, byte handle)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (chunkSize > 65532)
		{
			throw new ArgumentOutOfRangeException("chunkSize", "ChunkSize exceeds capacity");
		}
		binaryWriter.Write((byte)1);
		binaryWriter.Write((byte)147);
		binaryWriter.Write(handle);
		binaryWriter.Write(fileContents, position, chunkSize);
		return memoryStream.ToArray();
	}

	public static byte[] FileDownloadCloseHandle(byte handle)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write((byte)1);
		binaryWriter.Write((byte)152);
		binaryWriter.Write(handle);
		binaryWriter.Write(0L);
		binaryWriter.Write(0L);
		return memoryStream.ToArray();
	}

	public static byte[] FileUploadHeader(string path, int maxBytesToRead, bool directoryList)
	{
		using PBrickGenericCommandObject pBrickGenericCommandObject = new PBrickGenericCommandObject();
		pBrickGenericCommandObject.Write((byte)1);
		pBrickGenericCommandObject.Write((byte)(directoryList ? 153 : 148));
		pBrickGenericCommandObject.Write((ushort)maxBytesToRead);
		pBrickGenericCommandObject.Write(Encoding.UTF8.GetBytes(path));
		pBrickGenericCommandObject.Write((byte)0);
		return pBrickGenericCommandObject.ToArray();
	}

	public static byte[] FileUploadSection(byte handle, int maximumPacketSize, bool directoryList)
	{
		using PBrickGenericCommandObject pBrickGenericCommandObject = new PBrickGenericCommandObject();
		pBrickGenericCommandObject.Write((byte)1);
		pBrickGenericCommandObject.Write((byte)(directoryList ? 154 : 149));
		pBrickGenericCommandObject.Write(handle);
		pBrickGenericCommandObject.Write((ushort)maximumPacketSize);
		return pBrickGenericCommandObject.ToArray();
	}

	public static byte[] BeginGetFile(string path, int maxBytesToRead)
	{
		using PBrickGenericCommandObject pBrickGenericCommandObject = new PBrickGenericCommandObject();
		pBrickGenericCommandObject.Write((byte)1);
		pBrickGenericCommandObject.Write((byte)150);
		pBrickGenericCommandObject.Write((ushort)maxBytesToRead);
		pBrickGenericCommandObject.Write(Encoding.UTF8.GetBytes(path));
		pBrickGenericCommandObject.Write((byte)0);
		return pBrickGenericCommandObject.ToArray();
	}

	public static byte[] ContinueGetFile(byte handle, int maximumPacketSize)
	{
		using PBrickGenericCommandObject pBrickGenericCommandObject = new PBrickGenericCommandObject();
		pBrickGenericCommandObject.Write((byte)1);
		pBrickGenericCommandObject.Write((byte)151);
		pBrickGenericCommandObject.Write(handle);
		pBrickGenericCommandObject.Write((ushort)maximumPacketSize);
		return pBrickGenericCommandObject.ToArray();
	}

	public static byte[] EnterFirmwareUpdate()
	{
		using PBrickGenericCommandObject pBrickGenericCommandObject = new PBrickGenericCommandObject();
		pBrickGenericCommandObject.Write((byte)129);
		pBrickGenericCommandObject.Write((byte)160);
		return pBrickGenericCommandObject.ToArray();
	}
}
