using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

[Library("X3\\.Lib")]
public static class BrickPrimitives
{
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "regMode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[VirtualInstrument("NXTMotorProp")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "mode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "power", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tacho", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "runState", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tachoLimit", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "turnRatio", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSetOut")]
	public static void NXTMotorProp(ref byte port, [RxePropertyId(RxeOutPropertyId.TachLimit)] uint tachoLimit, [RxePropertyId(RxeOutPropertyId.Speed)] sbyte power, [RxePropertyId(RxeOutPropertyId.Mode)] byte mode, [RxePropertyId(RxeOutPropertyId.RegMode)] byte regMode, [RxePropertyId(RxeOutPropertyId.RunState)] byte runState, [RxePropertyId(RxeOutPropertyId.TurnRatio)] sbyte turnRatio, [RxePropertyId(RxeOutPropertyId.Flags)] byte flags)
	{
	}

	[CustomTargetMnemonic("RxeSetOut")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tacho", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "mode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "power", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "regMode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "runState", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "tachoLimit", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "turnRatio", Justification = "TODO")]
	public static void NXTMotorPropPortList(ref byte[] port, [RxePropertyId(RxeOutPropertyId.TachLimit)] uint tachoLimit, [RxePropertyId(RxeOutPropertyId.Speed)] sbyte power, [RxePropertyId(RxeOutPropertyId.Mode)] byte mode, [RxePropertyId(RxeOutPropertyId.RegMode)] byte regMode, [RxePropertyId(RxeOutPropertyId.RunState)] byte runState, [RxePropertyId(RxeOutPropertyId.TurnRatio)] sbyte turnRatio, [RxePropertyId(RxeOutPropertyId.Flags)] byte flags)
	{
	}

	[CustomTargetMnemonic("RxeGetIn")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[VirtualInstrument("NXTGetInValue")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "normailzed", Justification = "TODO")]
	public static void NXTGetInValue(ref byte port, [RxePropertyId(RxeInPropertyId.RawValue)] out ushort raw, [RxePropertyId(RxeInPropertyId.NormalizedValue)] out ushort normailzed)
	{
		raw = 0;
		normailzed = 0;
	}

	[CustomTargetMnemonic("RxeGetIn")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	public static void NXTGetInValueScaled(ref byte port, [RxePropertyId(RxeInPropertyId.RawValue)] out ushort raw, [RxePropertyId(RxeInPropertyId.ScaledValue)] out ushort scaled)
	{
		raw = 0;
		scaled = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeGetIn")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTGetInInvalidData(ref byte port, [RxePropertyId(RxeInPropertyId.InvalidData)] out bool invalidData)
	{
		invalidData = false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[CustomTargetMnemonic("RxeGetIn")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	public static void NXTGetInType(ref byte port, [RxePropertyId(RxeInPropertyId.Type)] out byte sensorType, [RxePropertyId(RxeInPropertyId.Mode)] out byte sensorMode)
	{
		sensorType = 0;
		sensorMode = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "invalidData", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sensorMode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sensorType", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSetIn")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "scaled", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTSetInType(ref byte port, [RxePropertyId(RxeInPropertyId.Type)] ushort sensorType, [RxePropertyId(RxeInPropertyId.Mode)] ushort sensorMode, [RxePropertyId(RxeInPropertyId.InvalidData)] bool invalidData, [RxePropertyId(RxeInPropertyId.ScaledValue)] ushort scaled)
	{
	}

	[CustomTargetMnemonic("RxeGetOut")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	public static void NXTGetOutRotation(ref byte port, [RxePropertyId(RxeOutPropertyId.RotationCount)] out int rotationCount)
	{
		rotationCount = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeGetOut")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "OutRun", Justification = "TODO")]
	public static void NXTGetOutRunState(ref byte port, [RxePropertyId(RxeOutPropertyId.RunState)] out int runState)
	{
		runState = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeGetOut")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTGetOutPower(ref byte port, [RxePropertyId(RxeOutPropertyId.Speed)] out sbyte power)
	{
		power = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileOpenRead)]
	public static void NXTFileOpenRead(out ushort statusCode, out byte handle, string filename, out uint length)
	{
		statusCode = 0;
		handle = 0;
		length = 0u;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.FileOpenWrite)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTFileOpenWrite(out ushort statusCode, out byte handle, string filename, ref uint length)
	{
		statusCode = 0;
		handle = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileOpenAppend)]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	public static void NXTFileOpenAppend(out ushort statusCode, out byte handle, string filename, out uint length)
	{
		statusCode = 0;
		handle = 0;
		length = 0u;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileRead)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "buffer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTFileRead(out ushort statusCode, ref byte handle, out string buffer, ref uint length)
	{
		statusCode = 0;
		buffer = string.Empty;
	}

	[RxeSysCallId(RxeSysCall.FileWrite)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "buffer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTFileWrite(out ushort statusCode, ref byte handle, ref string buffer, ref uint length)
	{
		statusCode = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileClose)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTFileClose(out ushort statusCode, byte handle)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.FileResolveHandle)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isWrite", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	public static void NXTFileResolveHandle(out ushort statusCode, out byte handle, out bool isWrite, string filename)
	{
		statusCode = 0;
		handle = 0;
		isWrite = false;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newFileName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileRename)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldFileName", Justification = "TODO")]
	public static void NXTFileRename(out ushort statusCode, string oldFileName, string newFileName)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.FileDelete)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "fileName", Justification = "TODO")]
	public static void NXTFileDelete(out ushort statusCode, string fileName)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.SoundPlayFile)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Loop", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Loop", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Volume", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "soundName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Volume", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[VirtualInstrument("NXTPlaySound")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTSoundPlayFile(out sbyte statusCode, string soundName, bool Loop, byte Volume)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.SoundPlayTone)]
	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "duration", Justification = "TODO")]
	[VirtualInstrument("NXTPlayNote")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "frequency", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "loop", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "volume", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTSoundPlayTone(out sbyte statusCode, [In] ushort frequency, [In] ushort duration, [In] byte loop, [In] byte volume)
	{
		statusCode = 0;
	}

	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "flags", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.SoundGetState)]
	public static void NXTSoundGetState(out sbyte statusCode, out byte flags)
	{
		statusCode = 0;
		flags = 0;
	}

	[RxeSysCallId(RxeSysCall.SoundSetState)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "flags", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "state", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "flags", Justification = "TODO")]
	public static void NXTSoundSetState(out sbyte statusCode, byte state, byte flags)
	{
		statusCode = 0;
	}

	[VirtualInstrument("NXTDrawText")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.DrawText)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "text", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Y", Justification = "TODO")]
	public static void NXTDrawText(out sbyte statusCode, short x, short Y, string text, uint options)
	{
		statusCode = 0;
	}

	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.DrawPoint)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Y", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTDrawPoint(out sbyte statusCode, short x, short Y, uint options)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.DrawLine)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xEnd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yEnd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTDrawLine(out sbyte statusCode, short xStart, short yStart, short xEnd, short yEnd, uint options)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "radius", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xCenter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yCenter", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.DrawCircle)]
	public static void NXTDrawCircle(out sbyte statusCode, short xCenter, short yCenter, byte radius, uint options)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.DrawRect)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "height", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "width", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTDrawRect(out sbyte statusCode, short x, short y, short width, short height, uint options)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "options", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "variables", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.DrawPicture)]
	public static void NXTDrawPicture(out byte statusCode, short x, short y, string filename, [In] int[] variables, uint options)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "screenmode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "screenmode", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.SetScreenMode)]
	public static void NXTSetScreenMode(out sbyte statusCode, uint screenmode)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.ReadButton)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "reset", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTReadButton(out sbyte statusCode, byte index, out bool pressed, out byte count, [In] bool reset)
	{
		statusCode = 0;
		pressed = true;
		count = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "buffer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "returnLength", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.CommLSWrite)]
	public static void NXTCommLSWrite(out sbyte statusCode, [In] byte port, [In] byte[] buffer, byte returnLength)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.CommLSRead)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "returnLength", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTCommLSRead(out sbyte statusCode, [In] byte port, out byte[] buffer, byte returnLength)
	{
		statusCode = 0;
		buffer = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.CommLSCheckStatus)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTCommLSCheckStatus(out sbyte statusCode, [In] byte port, out byte bytesReady)
	{
		statusCode = 0;
		bytesReady = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.RandomNumber)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[VirtualInstrument("NXTRandomNumber")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTRandomNumber(out short number)
	{
		number = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.GetStartTick)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTGetStartTick(out uint progStartTick)
	{
		progStartTick = 0u;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "queueID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "message", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.MessageWrite)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTMessageWrite(out sbyte statusCode, byte queueID, string message)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.MessageRead)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "queueID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "remove", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTMessageRead(out sbyte statusCode, byte queueID, bool remove, out string message)
	{
		statusCode = 0;
		message = null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "connection", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.CommBTCheckStatus)]
	public static void NXTCommBTCheckStatus(out sbyte statusCode, byte connection)
	{
		statusCode = 0;
	}

	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "buffer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "connection", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.CommBTWrite)]
	public static void NXTCommBTWrite(out sbyte statusCode, byte connection, [In] byte[] buffer)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "curr", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.KeepAlive)]
	public static void NXTKeepAlive(out uint currSleepTime)
	{
		currSleepTime = 0u;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "modulename", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.IOMapRead)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXTIO", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "count", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "modulename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "offset", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTIOMapRead(out sbyte statusCode, string modulename, ushort offset, uint count, out byte[] buffer)
	{
		statusCode = 0;
		buffer = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "buffer", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.IOMapWrite)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "modulename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXTIO", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "modulename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "offset", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTIOMapWrite(out sbyte statusCode, string modulename, ushort offset, byte[] buffer)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.ColorSensorRead)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTColorSensorRead(out sbyte statusCode, byte port, out byte sensorValue, out ushort[] raw, out ushort[] normalized, out short[] scaled, out bool invalid)
	{
		statusCode = 0;
		sensorValue = 0;
		raw = null;
		normalized = null;
		scaled = null;
		invalid = true;
	}

	[RxeSysCallId(RxeSysCall.CommBTOnOff)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "state", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTCommBTOnOff(out sbyte statusCode, bool state)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Comm", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.CommBTConnection)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "action", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "connection", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "partnerName", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	public static void NXTCommBTConnection(out sbyte statusCode, byte action, string partnerName, byte connection)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.ReadSemData)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "which", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTReadSemData(out byte statusCode, byte which)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sem", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.WriteSemData)]
	[CustomTargetMnemonic("RxeSysCall")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "action", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newValue", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "which", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTWriteSemData(out byte statusCode, byte which, byte newValue, byte action)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Calib", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.ComputeCalibValue)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "raw", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTComputeCalibValue(out sbyte statusCode, string name, ref ushort raw)
	{
		statusCode = 0;
	}

	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.UpdateCalibCacheInfo)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "max", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "min", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Calib", Justification = "TODO")]
	public static void NXTUpdateCalibCacheInfo(out sbyte statusCode, string name, ushort min, ushort max)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.DatalogWrite)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "message", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTDatalogWrite(out sbyte statusCode, string message)
	{
		statusCode = 0;
	}

	[RxeSysCallId(RxeSysCall.DatalogGetTimes)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "syncTick", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "syncTime", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalog", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTDatalogGetTimes(out sbyte statusCode, uint syncTime, uint syncTick)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "timeout", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.SetSleepTimeout)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTSetSleepTimeout(out sbyte statusCode, uint timeout)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "list", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	[RxeSysCallId(RxeSysCall.ListFiles)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "pattern", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void NXTListFiles(out sbyte statusCode, string pattern, ref string[] list)
	{
		statusCode = 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sensor", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Calib", Justification = "TODO")]
	[RxeSysCallId(RxeSysCall.ComputeCalibValue)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SensorName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NXT", Justification = "TODO")]
	[CustomTargetMnemonic("RxeSysCall")]
	public static void NXTComputeCalibValue(out sbyte statusCode, string SensorName, ref int value)
	{
		statusCode = 0;
	}

	[CustomTargetMnemonic("Wait")]
	[SuppressMessage("Microsoft.Naming", "CA1720:AvoidTypeNamesInParameters", MessageId = "1#", Justification = "Not used as type name")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "milliseconds", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void Wait([In] int milliseconds, out int tickCountWhenDone)
	{
		tickCountWhenDone = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("RxeGetTick")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public static void RxeGetTick(out int destination)
	{
		destination = 0;
	}

	[CustomTargetMnemonic("RxeStopProgram")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "stop", Justification = "TODO")]
	public static void RxeStopProgram([In] bool stop)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SET", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "COMPILER", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "INTERNAL", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "VARIABLE", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	public static void RxeCompilerInternalSetVariable(string name, int value)
	{
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GET", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "COMPILER", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "VARIABLE", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "INTERNAL", Justification = "TODO")]
	public static void RxeCompilerInternalGetVariable(string name, out int value)
	{
		value = 1337;
	}
}
