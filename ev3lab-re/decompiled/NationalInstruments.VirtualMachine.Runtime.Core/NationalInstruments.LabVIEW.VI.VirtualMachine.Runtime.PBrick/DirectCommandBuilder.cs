using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public static class DirectCommandBuilder
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "globals", Justification = "TODO")]
	public static byte[] BuildCommand(CommandType commandType, int globals, int locals, params byte[][] args)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write((byte)commandType);
		binaryWriter.Write((byte)(globals & 0xFF));
		binaryWriter.Write((byte)(((locals & 0x3F) << 2) | ((globals >> 8) & 3)));
		foreach (byte[] buffer in args)
		{
			binaryWriter.Write(buffer);
		}
		binaryWriter.Write((byte)10);
		return memoryStream.ToArray();
	}

	public static byte[] OutputPower(byte layer, PortId port, byte power)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opOUTPUTPOWER);
		binaryWriter.Write(layer);
		binaryWriter.Write((byte)port);
		binaryWriter.WriteIntArgument(power, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] OutputSpeed(byte layer, PortId port, byte speed)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opOUTPUTSPEED);
		binaryWriter.Write(layer);
		binaryWriter.Write((byte)port);
		binaryWriter.WriteIntArgument(speed, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] MemoryRead(ProgramSlot slot, int objId, int offset, int size, int globalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opMemoryRead);
		binaryWriter.Write((byte)slot);
		binaryWriter.Write((byte)objId);
		binaryWriter.WriteIntArgument(offset, ArgType.Integer);
		binaryWriter.WriteIntArgument(size, ArgType.Integer);
		binaryWriter.WriteIntArgument(globalIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] MemoryWrite(ProgramSlot slot, int objId, int offset, int size, int arrayHandle)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opMemoryWrite);
		binaryWriter.Write((byte)slot);
		binaryWriter.Write((byte)objId);
		binaryWriter.WriteIntArgument(offset, ArgType.Integer);
		binaryWriter.WriteIntArgument(size, ArgType.Integer);
		binaryWriter.WriteIntArgument(arrayHandle, ArgType.LocalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] ReadArrayContent(ProgramSlot slot, int arrayHandle, int index, int bytes, int dataOut)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayReadContent);
		binaryWriter.Write((byte)slot);
		binaryWriter.WriteIntArgument(arrayHandle, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(index, ArgType.Integer);
		binaryWriter.WriteIntArgument(bytes, ArgType.Integer);
		binaryWriter.WriteIntArgument(dataOut, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] ReadArraySize(ProgramSlot slot, int arrayHandle, int dataOut)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayReadSize);
		binaryWriter.Write((byte)slot);
		binaryWriter.WriteIntArgument(arrayHandle, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(dataOut, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] OutputClearCount(byte layer, byte portBitField)
	{
		return new byte[3] { 178, layer, portBitField };
	}

	public static byte[] OutputStop(byte layer, PortId port, bool forceStop)
	{
		return new byte[4]
		{
			163,
			layer,
			(byte)port,
			(byte)(forceStop ? 1u : 0u)
		};
	}

	public static byte[] OutputStart(byte layer, PortId port)
	{
		return new byte[3]
		{
			166,
			layer,
			(byte)port
		};
	}

	public static byte[] SensorRead(byte layer, byte port, byte sensorType, sbyte mode, bool readSI, int globalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (readSI)
		{
			binaryWriter.WriteOpCode(PBrickOpCode.opINPUTREADSI);
		}
		else
		{
			binaryWriter.WriteOpCode(PBrickOpCode.opINPUTREAD);
		}
		binaryWriter.Write(layer);
		binaryWriter.Write(port);
		binaryWriter.WriteIntArgument(sensorType, ArgType.Integer);
		binaryWriter.WriteIntArgument(mode, ArgType.Integer);
		binaryWriter.WriteIntArgument(globalIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "globalIndex+4", Justification = "hahahaha")]
	public static byte[] SensorReadyRead(byte layer, byte port, byte sensor, sbyte mode, byte numberOfReturnValues, bool readSI, int globalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		if (readSI)
		{
			binaryWriter.WriteOpCode(PBrickOpCode.opInputDeviceReadySI);
		}
		else
		{
			binaryWriter.WriteOpCode(PBrickOpCode.opInputDeviceReadyPct);
		}
		binaryWriter.Write(layer);
		binaryWriter.Write(port);
		binaryWriter.WriteIntArgument(sensor, ArgType.Integer);
		binaryWriter.WriteIntArgument(mode, ArgType.Integer);
		binaryWriter.Write(numberOfReturnValues);
		for (int i = 0; i < numberOfReturnValues; i++)
		{
			binaryWriter.WriteIntArgument(globalIndex, ArgType.GlobalOffset);
			globalIndex += 4;
		}
		return memoryStream.ToArray();
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "false positive")]
	public static byte[] CleanDirectory(string path)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opMOVE88);
		binaryWriter.WriteIntArgument(0, ArgType.Integer);
		binaryWriter.WriteIntArgument(0, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(100, ArgType.Integer);
		binaryWriter.WriteIntArgument(4, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(32, ArgType.Integer);
		binaryWriter.WriteIntArgument(6, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(132, ArgType.Integer);
		binaryWriter.WriteIntArgument(8, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringDuplicate);
		binaryWriter.WriteStringArgument(path);
		binaryWriter.WriteIntArgument(4, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileGetFolders);
		binaryWriter.WriteIntArgument(4, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(1, ArgType.GlobalOffset);
		long position = memoryStream.Position;
		binaryWriter.WriteOpCode(PBrickOpCode.opFileGetSubFolderName);
		binaryWriter.WriteIntArgument(4, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(1, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(32, ArgType.Integer);
		binaryWriter.WriteIntArgument(6, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(4, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(6, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(8, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(8, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteStringArgument(".rbf");
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileNameExist);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJRFALSE);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(3, ArgType.Integer);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileRemove);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(8, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteStringArgument(".rsf");
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileNameExist);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJRFALSE);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(3, ArgType.Integer);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileRemove);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(8, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteStringArgument(".rgf");
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileNameExist);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJRFALSE);
		binaryWriter.WriteIntArgument(2, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(3, ArgType.Integer);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileRemove);
		binaryWriter.WriteIntArgument(10, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opSUB8);
		binaryWriter.WriteIntArgument(1, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(1, ArgType.Integer);
		binaryWriter.WriteIntArgument(1, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJRNEQ8);
		binaryWriter.WriteIntArgument(0, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(1, ArgType.GlobalOffset);
		int argument = (int)(position - (memoryStream.Position + 2));
		binaryWriter.WriteIntArgument(argument, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] ResolveLogFileName(string path)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int argument = 0;
		int argument2 = 2;
		int argument3 = 4;
		int argument4 = 6;
		int argument5 = 8;
		int argument6 = 12;
		int argument7 = 13;
		binaryWriter.WriteOpCode(PBrickOpCode.opMOVE1616);
		binaryWriter.WriteIntArgument(1, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument4, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(100, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringDuplicate);
		binaryWriter.WriteStringArgument(path);
		binaryWriter.WriteIntArgument(argument, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(10, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringDuplicate);
		binaryWriter.WriteStringArgument(".rdf");
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opArrayCreate8);
		binaryWriter.WriteIntArgument(32, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument3, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(argument, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(argument7, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileNameExist);
		binaryWriter.WriteIntArgument(argument7, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(argument6, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJRFALSE);
		binaryWriter.WriteIntArgument(argument6, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(38, ArgType.Integer);
		binaryWriter.WriteOpCode(PBrickOpCode.opMOVE16F);
		binaryWriter.WriteIntArgument(argument4, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(argument5, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringValueToString);
		binaryWriter.WriteIntArgument(argument5, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(-6, ArgType.Integer);
		binaryWriter.WriteIntArgument(0, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteStringArgument("_");
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteIntArgument(argument3, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opStringConcat);
		binaryWriter.WriteIntArgument(argument3, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteStringArgument(".rdf");
		binaryWriter.WriteIntArgument(argument2, ArgType.GlobalOffset, isHandle: true);
		binaryWriter.WriteOpCode(PBrickOpCode.opADD16);
		binaryWriter.WriteIntArgument(argument4, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(1, ArgType.Integer);
		binaryWriter.WriteIntArgument(argument4, ArgType.GlobalOffset);
		binaryWriter.WriteOpCode(PBrickOpCode.opJR);
		binaryWriter.WriteIntArgument(-53, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] SensorGetType(byte layer, byte port, byte globalIndexType, byte globalIndexMode)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opInputDeviceGetTypeMode);
		binaryWriter.Write(layer);
		binaryWriter.Write(port);
		binaryWriter.WriteIntArgument(globalIndexType, ArgType.GlobalOffset);
		binaryWriter.WriteIntArgument(globalIndexMode, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] InputClear(byte layer, byte port)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opInputDeviceClrChanges);
		binaryWriter.Write(layer);
		binaryWriter.Write(port);
		return memoryStream.ToArray();
	}

	public static byte[] InputClearAll(sbyte layer)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opInputDeviceClrAll);
		binaryWriter.Write(layer);
		return memoryStream.ToArray();
	}

	public static byte[] InputWrite(byte layer, byte port, byte[] data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opINPUTWRITE);
		stream.WriteIntArgument(layer, ArgType.Integer);
		stream.WriteIntArgument(port, ArgType.Integer);
		stream.WriteIntArgument(data.Length, ArgType.Integer);
		foreach (byte argument in data)
		{
			stream.WriteIntArgument(argument, ArgType.Integer);
		}
		return memoryStream.ToArray();
	}

	public static byte[] PutInMruList(string fileName)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opFILE);
		binaryWriter.Write((byte)21);
		binaryWriter.WriteStringArgument(fileName);
		return memoryStream.ToArray();
	}

	public static byte[] LoadImage(string imageName, int slot, int size, int address)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opFILE);
		binaryWriter.Write((byte)8);
		binaryWriter.WriteIntArgument((byte)slot, ArgType.Integer);
		binaryWriter.WriteStringArgument(imageName);
		binaryWriter.WriteIntArgument(size, ArgType.LocalOffset);
		binaryWriter.WriteIntArgument(address, ArgType.LocalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] ProgramStart(ProgramSlot slot, int size, int address, ProgramStartMode mode)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opPROGRAMSTART);
		binaryWriter.WriteIntArgument((byte)slot, ArgType.Integer);
		binaryWriter.WriteIntArgument(size, ArgType.LocalOffset);
		binaryWriter.WriteIntArgument(address, ArgType.LocalOffset);
		binaryWriter.Write((byte)mode);
		return memoryStream.ToArray();
	}

	public static byte[] RenameBrick(string name)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opComSetBrickName);
		binaryWriter.WriteStringArgument(name);
		return memoryStream.ToArray();
	}

	public static byte[] GetBrickName(int maxLength, int globalOffset)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.OpComGetBrickName);
		stream.WriteIntArgument(maxLength, ArgType.Integer);
		stream.WriteIntArgument(globalOffset, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] SetDatalogSyncTimeAndTick(int globalScratch)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opTimerReadMicroseconds);
		stream.WriteIntArgument(globalScratch, ArgType.GlobalOffset);
		stream.WriteOpCode(PBrickOpCode.opFileSetLogSyncTime);
		int argument = (int)(DateTime.Now - new DateTime(1970, 1, 1)).TotalSeconds;
		stream.WriteIntArgument(argument, ArgType.Integer);
		stream.WriteIntArgument(globalScratch, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] ProgramStop(ProgramSlot slot)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opPROGRAMSTOP);
		stream.WriteIntArgument((byte)slot, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] GetFavorItemsCount()
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.OpComFavorItems);
		stream.WriteIntArgument(2, ArgType.Integer);
		stream.WriteIntArgument(0, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetFavorItem(byte index)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.OpComFavorItem);
		stream.WriteIntArgument(2, ArgType.Integer);
		stream.WriteIntArgument(index, ArgType.Integer);
		stream.WriteIntArgument(30, ArgType.Integer);
		stream.WriteIntArgument(0, ArgType.GlobalOffset);
		stream.WriteIntArgument(30, ArgType.GlobalOffset);
		stream.WriteIntArgument(31, ArgType.GlobalOffset);
		stream.WriteIntArgument(32, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetProgramStatus(ProgramSlot slot, byte statusGlobalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opPROGRAMINFO);
		binaryWriter.Write((byte)22);
		binaryWriter.WriteIntArgument((byte)slot, ArgType.Integer);
		binaryWriter.WriteIntArgument(statusGlobalIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetBrickPowerStatus(byte blockIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(UIReadCommand.GetVBattery.MakeOpCode());
		stream.WriteIntArgument(blockIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetBrickSDCardStatus(byte presentIndex, byte totalKBIndex, byte freeKBIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(UIReadCommand.GetSDCardPresent.MakeOpCode());
		stream.WriteIntArgument(presentIndex, ArgType.GlobalOffset);
		stream.WriteIntArgument(totalKBIndex, ArgType.GlobalOffset);
		stream.WriteIntArgument(freeKBIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetOnBrickStorageStatus(byte totalKBIndex, byte freeKBIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opMemoryUsage);
		stream.WriteIntArgument(totalKBIndex, ArgType.GlobalOffset);
		stream.WriteIntArgument(freeKBIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] GetBrickFirmwareVersion(byte stringLength, byte stringIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(UIReadCommand.GetFWVersion.MakeOpCode());
		stream.WriteIntArgument(stringLength, ArgType.Integer);
		stream.WriteIntArgument(stringIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static byte[] ProgramObjectStart(ProgramSlot slot, int objectID)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opPROGRAMINFO);
		binaryWriter.Write((byte)4);
		binaryWriter.WriteIntArgument((byte)slot, ArgType.Integer);
		binaryWriter.WriteIntArgument(objectID, ArgType.Integer);
		return memoryStream.ToArray();
	}

	public static byte[] MoveValueToGlobal(int value, int globalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opMOVE3232);
		stream.WriteIntArgument(value, ArgType.Integer);
		stream.WriteIntArgument(globalIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] InitBytes(int destinationIndex, byte[] values)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opINITBYTES);
		stream.WriteIntArgument(destinationIndex, ArgType.LocalOffset);
		stream.WriteIntArgument(values.Length, ArgType.Integer);
		foreach (byte argument in values)
		{
			stream.WriteIntArgument(argument, ArgType.Integer);
		}
		return memoryStream.ToArray();
	}

	public static byte[] DoesFileExist(string fileName, byte statusGlobalIndex)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opFileName);
		binaryWriter.Write((byte)16);
		binaryWriter.WriteStringArgument(fileName);
		binaryWriter.WriteIntArgument(statusGlobalIndex, ArgType.GlobalOffset);
		return memoryStream.ToArray();
	}

	public static byte[] DeleteFile(string path)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opFILE);
		binaryWriter.Write((byte)30);
		binaryWriter.WriteStringArgument(path);
		return memoryStream.ToArray();
	}

	public static byte[] CopyFile(string sourcePath, string destinationPath)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.WriteOpCode(PBrickOpCode.opFILE);
		binaryWriter.Write((byte)31);
		binaryWriter.WriteStringArgument(sourcePath);
		binaryWriter.WriteStringArgument(destinationPath);
		return memoryStream.ToArray();
	}

	public static byte[] DownloadCompleteSound()
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter stream = new BinaryWriter(memoryStream);
		stream.WriteOpCode(PBrickOpCode.opUIWriteDownloadEnd);
		return memoryStream.ToArray();
	}
}
