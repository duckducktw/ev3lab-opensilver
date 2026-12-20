using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.X3.Runtime.PBrick;

[Library("X3\\.Lib")]
public static class BrickPrimitives
{
	[PBrickOpCodeId(PBrickOpCode.opTIMERWAIT)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "timeToWait", Justification = "TODO")]
	public static void PBrickTimerWait(int timeToWait, out int timer)
	{
		timer = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opTIMERREADY)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "timer", Justification = "TODO")]
	public static void PBrickTimerReady(int timer)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opTIMERREAD)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickTimerRead(out int time)
	{
		time = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opTimerReadMicroseconds)]
	public static void PBrickTimerMicroseconds(out int time)
	{
		time = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "type", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opINPUTREAD)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Mode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Mode", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickInputRead(byte layer, byte port, byte type, byte Mode, out byte pct)
	{
		pct = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "type", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Mode", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opINPUTREADSI)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Mode", Justification = "TODO")]
	public static void PBrickInputReadSI(byte layer, byte port, byte type, byte Mode, out float value)
	{
		value = 0f;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "CMD", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opINPUTDEVICE)]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CMD", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	public static void PBrickInputDeviceReadyPct(sbyte layer, sbyte port, sbyte CMD, sbyte Type, sbyte Mode, sbyte ValuesCount, out int Value)
	{
		Value = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opINPUTWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "data", Justification = "TODO")]
	public static void PBrickInputWrite(byte layer, byte port, byte length, [In] byte[] data)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "length", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "data", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opINPUTWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickInputWriteOneByte(byte layer, byte port, byte length, byte data)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadyPct)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickInputReadyPct(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out int Value)
	{
		Value = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadyRaw)]
	public static void PBrickInputReadyRaw(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out int Value)
	{
		Value = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadySI)]
	public static void PBrickInputReadySI(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out float Value)
	{
		Value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadySI)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickInputReadySI2(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out float Value1, out float Value2)
	{
		Value1 = 0f;
		Value2 = 0f;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadySI)]
	public static void PBrickInputReadySI3(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out float Value1, out float Value2, out float Value3)
	{
		Value1 = 0f;
		Value2 = 0f;
		Value3 = 0f;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadySI)]
	public static void PBrickInputReadySI4(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out float Value1, out float Value2, out float Value3, out float Value4)
	{
		Value1 = 0f;
		Value2 = 0f;
		Value3 = 0f;
		Value4 = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceReadySI)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickInputReadySI8(sbyte layer, sbyte port, sbyte type, sbyte Mode, sbyte ValueCount, out float Value1, out float Value2, out float Value3, out float Value4, out float Value5, out float Value6, out float Value7, out float Value8)
	{
		Value1 = 0f;
		Value2 = 0f;
		Value3 = 0f;
		Value4 = 0f;
		Value5 = 0f;
		Value6 = 0f;
		Value7 = 0f;
		Value8 = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opINPUTREADY)]
	public static void PBrickInputReadyWait(sbyte layer, sbyte port)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceCalDefault)]
	public static void PBrickInputCalibrateDefault(byte type, byte mode)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceCalMinMax)]
	public static void PBrickInputCalibrateMinMax(byte type, byte mode, int min, int max)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceCalMin)]
	public static void PBrickInputCalibrateMin(byte type, byte mode, int min)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceCalMax)]
	public static void PBrickInputCalibrateMax(byte type, byte mode, int max)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceSetup)]
	public static void PBrickInputSetupI2C(byte layer, byte port, byte repeat, byte time, byte writeLength, [In] byte[] writeData, byte readLength, out byte[] readData)
	{
		readData = null;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceClrAll)]
	public static void PBrickInputClearAll()
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceGetChanges)]
	public static void PBrickInputGetChanges(byte layer, byte port, out float value)
	{
		value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceClrChanges)]
	public static void PBrickInputClearChanges(byte layer, byte port)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceGetName)]
	public static void PBrickInputGetSensorName(sbyte layer, sbyte port, sbyte length, out string name)
	{
		name = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceGetSymbol)]
	public static void PBrickInputGetSymbol(sbyte layer, sbyte port, sbyte length, out string symbol)
	{
		symbol = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceGetModeName)]
	public static void PBrickInputGetModeName(byte layer, byte port, sbyte mode, sbyte length, out string name)
	{
		name = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputDeviceGetFigures)]
	public static void PBrickInputGetDeviceFigures(byte layer, byte port, out sbyte totalDigits, out sbyte decimalDigits)
	{
		totalDigits = 0;
		decimalDigits = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opInputSample)]
	public static void PBrickInputSample(int time, short numberOfSamples, [In] short[] init, [In] sbyte[] devices, [In] sbyte[] types, [In] sbyte[] modes, [In] sbyte[] dataSets, out float[] values)
	{
		values = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIWRITE)]
	public static void PBrickUIWrite(byte code, string value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	public static void PBrickUIWriteF(byte code, float value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIFLUSH)]
	public static void PBrickUIFlush()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "UILF", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	public static void PBrickUIDrawClean(byte code)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	public static void PBrickUIDrawUpdate(byte code)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "No")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Color", Justification = "No")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "No")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "No")]
	public static void PBrickUIDrawPixel(byte code, byte color, ushort x, ushort y)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "text", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	public static void PBrickUIDrawText(byte code, byte color, ushort x, ushort y, string text)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "height", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "width", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	public static void PBrickUIDrawRect(byte code, byte color, ushort xStart, ushort yStart, ushort width, ushort height)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yEnd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xEnd", Justification = "TODO")]
	public static void PBrickUIDrawLine(byte code, byte color, ushort xStart, ushort yStart, ushort xEnd, ushort yEnd)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "radius", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	public static void PBrickUIDrawCircle(byte code, byte color, ushort xStart, ushort yStart, ushort radius)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd7", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static void PBrickUIDrawPicture(byte cmd7, byte color, ushort xStart, ushort yStart, uint handle)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "xStart", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDrawBmpFile)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "yStart", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	public static void PBrickUIDrawBitmap(byte color, ushort xStart, ushort yStart, string filename)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "text", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores", Justification = "TODO")]
	public static void PBrickUIDrawText_ArrayHandleTest(byte code, byte color, ushort x, ushort y, int text)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "color", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "decimals", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "figures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIDRAW)]
	public static void PBrickUIDrawValue(byte code, byte color, ushort x, ushort y, float value, byte figures, byte decimals)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "code", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opUIREAD)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickUIReadButton(byte code, out byte pressed)
	{
		pressed = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opUIButtonPressed)]
	public static void PBrickUIButton(byte button, out byte state)
	{
		state = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opUIButtonGetBumped)]
	public static void PBrickUIButtonBumped(byte button, out byte state)
	{
		state = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opUIWriteLed)]
	public static void PBrickUILed(byte pattern)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIDrawTopLine)]
	public static void PBrickUITopLine(bool enabled)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIDrawSelectFont)]
	public static void PBrickUISelectFont(sbyte type)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIDrawRestore)]
	public static void PBrickUIRestore(sbyte levelNumber)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opUIWriteInitRun)]
	public static void PBrickUIInitRun()
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opKeepAlive)]
	public static void PBrickKeepAlive([Out] sbyte time)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInfoGetMinutes)]
	public static void PBrickGetSleepMinutes([Out] sbyte minutes)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opInfoSetMinutes)]
	public static void PBrickSetSleepMinutes(sbyte minutes)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTPOWER)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "power", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickOutputPower(byte layer, byte nos, sbyte power)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSPEED)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "speed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputSpeed(byte layer, byte nos, sbyte speed)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSTART)]
	public static void PBrickOutputStart(byte layer, byte nos)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSTOP)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputStop(byte layer, byte nos, bool brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step1", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "power", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step2", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step3", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSTEPPOWER)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputStepPower(byte layer, byte nos, sbyte power, uint step1, uint step2, uint step3, byte brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step1", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSTEPSPEED)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "speed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step2", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "step3", Justification = "TODO")]
	public static void PBrickOutputStepSpeed(byte layer, byte nos, sbyte speed, uint step1, uint step2, uint step3, byte brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "speed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "steps", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "turn", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTSTEPSYNC)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickOutputStepSync(byte layer, byte nos, sbyte speed, short turn, int steps, byte brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "speed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "turn", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTTIMESYNC)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputTimeSync(byte layer, byte nos, sbyte speed, short turn, int time, byte brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "power", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time1", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time2", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time3", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTTIMEPOWER)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickOutputTimePower(byte layer, byte nos, sbyte power, uint time1, uint time2, uint time3, byte brake)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time3", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "brake", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "speed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time1", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "time2", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTTIMESPEED)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickOutputTimeSpeed(byte layer, byte nos, sbyte speed, uint time1, uint time2, uint time3, byte brake)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opOUTPUTREAD)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputRead(byte layer, byte nos, out sbyte speed, out uint pulses)
	{
		speed = 0;
		pulses = 0u;
	}

	[PBrickOpCodeId(PBrickOpCode.opOUTPUTREADY)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "later", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputReady(byte later, byte nos)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "nos", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTTEST)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nos", Justification = "TODO")]
	public static void PBrickOutputTest(byte layer, byte nos, out byte busy)
	{
		busy = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTGETCOUNT)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tacho", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickOutputGetCount(byte layer, byte port, out int tachoCount)
	{
		tachoCount = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTCLRCOUNT)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	public static void PBrickOutputClearCount(byte layer, byte port)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "port", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opOUTPUTPOLARITY)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "polarity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "layer", Justification = "TODO")]
	public static void PBrickOutputPolarity(sbyte layer, sbyte port, sbyte polarity)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opPortConverOutput)]
	public static void PBrickPortConvertMotor(int port, [Out] sbyte layer, [Out] sbyte bitfield, [Out] bool inverted)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opPortConverInput)]
	public static void PBrickPortConvertInput(int port, [Out] sbyte layer, [Out] sbyte portOut)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opNoteToFrequency)]
	public static void PBrickNoteToFrequency([In] string note, out short frequency)
	{
		frequency = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "frequency", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ms", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "duration_ms", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opSoundTone)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "volume", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores", Justification = "TODO")]
	public static void PBrickSoundTone(byte volume, ushort frequency, ushort duration_ms)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opSoundPlayFile)]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "volume", Justification = "TODO")]
	public static void PBrickSoundFile(byte volume, string filename)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opSOUND)]
	public static void PBrickSoundBreak(byte cmd)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opSOUNDREADY)]
	public static void PBrickSoundReady()
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opSOUNDTEST)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickSoundTest(out byte busy)
	{
		busy = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opSoundRepeat)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "volume", Justification = "TODO")]
	public static void PBrickSoundRepeat(byte volume, string fileName)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opFileLoadSound)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickLoadSound(string name, out short handle)
	{
		handle = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileLoadPicture)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd10", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickLoadPicture(string name, out short handle)
	{
		handle = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileClose)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	public static void PBrickCloseFile(short handle)
	{
		handle = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opFileOpenRead)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "size", Justification = "TODO")]
	public static void PBrickOpenForRead(string name, out short handle, out int size)
	{
		handle = 0;
		size = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opFileOpenWrite)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickOpenForWrite(string name, out short handle)
	{
		handle = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileWriteText)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "text", Justification = "TODO")]
	public static void PBrickWriteText(short handle, byte delimiterCode, string text)
	{
		handle = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "number", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opFileWriteValue)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "decimals", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "figures", Justification = "TODO")]
	public static void PBrickWriteNumber(short handle, byte delimiterCode, float number, byte figures, byte decimals)
	{
		handle = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opFileReadText)]
	public static void PBrickReadText(short handle, byte delimiterCode, byte length, out string text)
	{
		text = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileReadValue)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickReadNumber(short handle, byte delimiterCode, out float value)
	{
		value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileRemove)]
	public static void PBrickRemoveFile(string name)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opFileNameExist)]
	public static void PBrickFileNameExist(string name, out byte flag)
	{
		flag = 0;
	}

	[CustomTargetMnemonic("PBrickDatalog")]
	public static void PBrickWriteLog(short handle, int time, byte itemCount, [In] float[] values)
	{
	}

	[CustomTargetMnemonic("PBrickDatalog")]
	public static void PBrickWriteLog(short handle, int time, byte itemCount, [In] float[] values, float iic1)
	{
	}

	[CustomTargetMnemonic("PBrickDatalog")]
	public static void PBrickWriteLog(short handle, int time, byte itemCount, [In] float[] values, float iic1, float iic2)
	{
	}

	[CustomTargetMnemonic("PBrickDatalog")]
	public static void PBrickWriteLog(short handle, int time, byte itemCount, [In] float[] values, float iic1, float iic2, float iic3)
	{
	}

	[CustomTargetMnemonic("PBrickDatalog")]
	public static void PBrickWriteLog(short handle, int time, byte itemCount, [In] float[] values, float iic1, float iic2, float iic3, float iic4)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opFileOpenLog)]
	public static void PBrickOpenLog(string filename, int synchedTime, int syncedTick, int nowTick, int sampleIntervalMS, int durationMS, string sensorData, out short handleOut)
	{
		handleOut = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileCloseLog)]
	public static void PBrickCloseLog(short handle, string name)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opFileGetLogSyncTime)]
	public static void PBrickGetLogSyncTime(out int syncTime, out int syncTick)
	{
		syncTime = 0;
		syncTick = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileSetLogSyncTime)]
	public static void PBrickSetLogSyncTime(int syncTime, int syncTick)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opFileOpenAppend)]
	public static void PBrickOpenAppend(string name, out short handle)
	{
		handle = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opFileGetHandle)]
	public static void PBrickGetHandle(string name, out short handle, out bool openForWrite)
	{
		handle = 0;
		openForWrite = false;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAY)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "elements", Justification = "TODO")]
	public static void PBrickArray(byte cmd, uint elements, out ushort handle)
	{
		handle = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public static void PBrickArrayWrite8(ushort handle, uint index, sbyte value)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public static void PBrickArrayWrite16(ushort handle, uint index, short value)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYWRITE)]
	public static void PBrickArrayWrite32(ushort handle, uint index, int value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opARRAYWRITE)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	public static void PBrickArrayWriteF(ushort handle, uint index, float value)
	{
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYREAD)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	public static void PBrickArrayRead8(ushort handle, uint index, out sbyte value)
	{
		value = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYREAD)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickArrayRead16(ushort handle, uint index, out short value)
	{
		value = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYREAD)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "No")]
	public static void PBrickArrayRead32(ushort handle, uint index, out int value)
	{
		value = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "No")]
	[PBrickOpCodeId(PBrickOpCode.opARRAYREAD)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	public static void PBrickArrayReadF(ushort handle, uint index, out float value)
	{
		value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opArrayCopy)]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "No")]
	public static void PBrickArrayCopy(ushort source, out ushort dest)
	{
		dest = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opArrayInitF)]
	public static void PBrickArrayInitF([In] float[] handle, int index, int numberOfElements, params float[] values)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "second", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opSTRING)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "first", Justification = "TODO")]
	public static void PBrickStringConcat(byte cmd, string first, string second, out string result)
	{
		result = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opARRAYREAD)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "handle", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "index", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickStringIndex(string handle, int index, out byte value)
	{
		value = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opSTRING)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd6", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "decimals", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "figures", Justification = "TODO")]
	public static void PBrickValueToString(byte cmd6, float value, byte figures, byte decimals, out string result)
	{
		result = string.Empty;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "cmd7", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "input", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opSTRING)]
	public static void PBrickStringToValue(byte cmd7, string input, out float value)
	{
		value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opStringGetSize)]
	public static void PBrickStringLength(string value, out short size)
	{
		size = 0;
	}

	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "COMPILER", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "INTERNAL", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SET", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "VARIABLE", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public static void PbrCompilerInternalSetVariable(string name, int value)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "VARIABLE", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pbr", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "COMPILER", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GET", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "INTERNAL", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	public static void PbrCompilerInternalGetVariable([In] string name, out int value)
	{
		value = 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "No")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	public static void GlobalConstSingle(out float valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] float valueIn)
	{
		SequenceOut = null;
		valueOut = 0f;
	}

	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	public static void GlobalConstString(out string valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string valueIn)
	{
		SequenceOut = null;
		valueOut = string.Empty;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "No")]
	public static void GlobalConstBoolean(out bool valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] bool valueIn)
	{
		SequenceOut = null;
		valueOut = false;
	}

	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	public static void GlobalConstNumericArray(out float[] valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] float[] valueIn)
	{
		SequenceOut = null;
		valueOut = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	public static void GlobalConstBooleanArray(out bool[] valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, bool[] valueIn)
	{
		SequenceOut = null;
		valueOut = null;
	}

	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	public static void GlobalSetSingle([In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name, float valueIn, int InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A)
	{
		SequenceOut = null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	public static void GlobalGetSingle(out float valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name)
	{
		SequenceOut = null;
		valueOut = 0f;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "valueIn", Justification = "TODO")]
	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	public static void GlobalSetBoolean([In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name, bool valueIn, int InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A)
	{
		SequenceOut = null;
	}

	[CustomTargetMnemonic("Global")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "SequenceIn", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "No")]
	public static void GlobalGetBoolean(out bool valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name)
	{
		SequenceOut = null;
		valueOut = false;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalSetString([In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name, string valueIn, int InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A)
	{
		SequenceOut = null;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalGetString(out string valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name)
	{
		SequenceOut = null;
		valueOut = string.Empty;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalSetNumericArray([In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name, [In] float[] valueIn, int InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A)
	{
		SequenceOut = null;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalGetNumericArray(out float[] valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name)
	{
		SequenceOut = null;
		valueOut = null;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalGetBooleanArray(out bool[] valueOut, [In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name)
	{
		SequenceOut = null;
		valueOut = null;
	}

	[CustomTargetMnemonic("Global")]
	public static void GlobalSetBooleanArray([In] X3SequenceWireDataType SequenceIn, out X3SequenceWireDataType SequenceOut, [In] string name, [In] bool[] valueIn, int InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A)
	{
		SequenceOut = null;
	}

	public static void SetInterruptGlobal([In] string name, int interruptsSet)
	{
	}

	public static void GetInterruptGlobal([In] string name, out int interruptsSet)
	{
		interruptsSet = 0;
	}

	[CustomTargetMnemonic("StartBlock")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Result", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Sequence", Justification = "TODO")]
	public static void StartBlockTest(out bool Result, out X3SequenceWireDataType SequenceOut)
	{
		Result = false;
		SequenceOut = null;
	}

	public static void ConfigurableMegaAccessor()
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opRANDOM)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "max", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "min", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	public static void PBrickRandom(ushort min, ushort max, out ushort value)
	{
		value = 0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opMATH)]
	public static void PBrickMathUnary(byte cmd, float input, out float output)
	{
		output = 0f;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[PBrickOpCodeId(PBrickOpCode.opMATH)]
	public static void PBrickMathUnary(byte cmd, float input1, float input2, out float output)
	{
		output = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opMathTrunc)]
	public static void PBrickMathTrunc(float value, byte precision, out float result)
	{
		result = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opPROGRAMSTOP)]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "prgid", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "prgid", Justification = "TODO")]
	public static void PBrickProgramStop(short prgid)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opSLEEP)]
	public static void PBrickSleep()
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opComTest)]
	public static void PBrickComTestSelf(byte hardware, byte nullName, out byte busy)
	{
		busy = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opComTest)]
	public static void PBrickComTestDevice(byte hardware, string name, out byte busy)
	{
		busy = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxOpen)]
	public static void PBrickMailboxOpen(sbyte id, string name, sbyte type, sbyte fifoSize, sbyte numValues)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxWrite32(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, int value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxRead32(sbyte id, short length, sbyte numValues, out int value)
	{
		value = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxWriteBool(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, bool value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxReadBool(sbyte id, short length, sbyte numValues, out bool value)
	{
		value = false;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxWriteF(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, float value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxReadF(sbyte id, short length, sbyte numValues, out float value)
	{
		value = 0f;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxWriteString(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, string value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxByteArray(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, byte[] value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxReadString(sbyte id, short length, sbyte numValues, out string value)
	{
		value = string.Empty;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxReadByteArray(sbyte id, short length, sbyte numValues, out byte[] value)
	{
		value = null;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxRead)]
	public static void PBrickMailboxReadFArray(sbyte id, short length, sbyte numValues, out float[] value)
	{
		value = null;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxWrite)]
	public static void PBrickMailboxWriteFArray(string brickName, sbyte hardwareEnum, string mailboxName, sbyte type, sbyte numValues, [In] float[] value)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxTest)]
	public static void PBrickMailboxTest(sbyte id, out bool newMessage)
	{
		newMessage = false;
	}

	[PBrickOpCodeId(PBrickOpCode.opMailboxReady)]
	public static void PBrickMailboxReady(sbyte id)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opComSetOnOff)]
	public static void PBrickComSetOnOff(byte hardwareType, bool active)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.opComSetConnection)]
	public static void PBrickSetConnection(byte hardwareType, string name, bool connect)
	{
	}

	[PBrickOpCodeId(PBrickOpCode.OpComGetOnOff)]
	public static void PBrickGetConnection(byte hardwareType, out bool active)
	{
		active = false;
	}

	[PBrickOpCodeId(PBrickOpCode.OpComFavorItems)]
	public static void PBrickComGetFavorItems(byte hardwareType, out byte itemCount)
	{
		itemCount = 0;
	}

	[PBrickOpCodeId(PBrickOpCode.OpComFavorItem)]
	public static void PBrickComGetFavorItem(byte hardwareType, byte item, byte length, out string name, out byte paired, out byte connected, out byte deviceType)
	{
		name = string.Empty;
		paired = 0;
		connected = 0;
		deviceType = 0;
	}
}
