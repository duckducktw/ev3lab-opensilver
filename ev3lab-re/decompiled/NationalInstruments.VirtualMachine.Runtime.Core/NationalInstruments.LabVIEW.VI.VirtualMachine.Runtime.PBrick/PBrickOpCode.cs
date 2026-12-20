using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "Invalid error")]
public enum PBrickOpCode
{
	[PBrickArgumentListDescription]
	opERROR = 0,
	[PBrickArgumentListDescription]
	opNOP = 1,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opPROGRAMSTOP = 2,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opPROGRAMSTART = 3,
	[PBrickArgumentListDescription(ArgType.ObjectId)]
	opOBJECTSTOP = 4,
	[PBrickArgumentListDescription(ArgType.ObjectId)]
	opOBJECTSTART = 5,
	[PBrickArgumentListDescription(ArgType.ObjectId)]
	opOBJECTTRIG = 6,
	[PBrickArgumentListDescription(ArgType.ObjectId)]
	opOBJECTWAIT = 7,
	[PBrickArgumentListDescription]
	opRETURN = 8,
	[PBrickArgumentListDescription(ArgType.ObjectId, ArgType.Integer)]
	opCALL = 9,
	[PBrickArgumentListDescription]
	opOBJECTEND = 10,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opSLEEP = 11,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opPROGRAMINFO = 12,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opLABEL = 13,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opPROBE = 14,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opDO = 15,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opADD8 = 16,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opADD16 = 17,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opADD32 = 18,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opADDF = 19,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSUB8 = 20,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSUB16 = 21,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSUB32 = 22,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSUBF = 23,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opMUL8 = 24,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opMUL16 = 25,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opMUL32 = 26,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opMULF = 27,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opDIV8 = 28,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opDIV16 = 29,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opDIV32 = 30,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opDIVF = 31,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opOR8 = 32,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opOR16 = 33,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opOR32 = 34,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opAND8 = 36,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opAND16 = 37,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opAND32 = 38,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opXOR8 = 40,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opXOR16 = 41,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opXOR32 = 42,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINITBYTES = 47,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE88 = 48,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE816 = 49,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE832 = 50,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE8F = 51,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE168 = 52,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE1616 = 53,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE1632 = 54,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE16F = 55,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE328 = 56,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE3216 = 57,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE3232 = 58,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.VariableOut)]
	opMOVE32F = 59,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.VariableOut)]
	opMOVEF8 = 60,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.VariableOut)]
	opMOVEF16 = 61,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.VariableOut)]
	opMOVEF32 = 62,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.VariableOut)]
	opMOVEFF = 63,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opJR = 64,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opJRFALSE = 65,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opJRTRUE = 66,
	[PBrickArgumentListDescription]
	opSWITCH8 = 67,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLT8 = 68,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLT16 = 69,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLT32 = 70,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPLTF = 71,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGT8 = 72,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGT16 = 73,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGT32 = 74,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPGTF = 75,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPEQ8 = 76,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPEQ16 = 77,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPEQ32 = 78,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPEQF = 79,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPNEQ8 = 80,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPNEQ16 = 81,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPNEQ32 = 82,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPNEQF = 83,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLTEQ8 = 84,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLTEQ16 = 85,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPLTEQ32 = 86,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPLTEQF = 87,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGTEQ8 = 88,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGTEQ16 = 89,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opCPGTEQ32 = 90,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opCPGTEQF = 91,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSELECT8 = 92,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSELECT16 = 93,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opSELECT32 = 94,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.VariableOut)]
	opSELECTF = 95,
	opPortConverOutput = 97,
	opPortConverInput = 98,
	opNoteToFrequency = 99,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLT8 = 100,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLT16 = 101,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLT32 = 102,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLTF = 103,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGT8 = 104,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGT16 = 105,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGT32 = 106,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGTF = 107,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJREQ8 = 108,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJREQ16 = 109,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJREQ32 = 110,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.LabelOffset)]
	opJREQF = 111,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRNEQ8 = 112,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRNEQ16 = 113,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRNEQ32 = 114,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.LabelOffset)]
	opJRNEQF = 115,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLTEQ8 = 116,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLTEQ16 = 117,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRLTEQ32 = 118,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.LabelOffset)]
	opJRLTEQF = 119,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGTEQ8 = 120,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGTEQ16 = 121,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.LabelOffset)]
	opJRGTEQ32 = 122,
	[PBrickArgumentListDescription(ArgType.FloatingPoint, ArgType.FloatingPoint, ArgType.LabelOffset)]
	opJRGTEQF = 123,
	[PBrickArgumentListDescription(ArgType.InfoCommand)]
	opINFO = 124,
	opInfoGetMinutes = 31750,
	opInfoSetMinutes = 31751,
	[PBrickArgumentListDescription(ArgType.StringCommand)]
	opSTRING = 125,
	opStringGetSize = 32001,
	opStringConcat = 32002,
	opStringCompare = 32003,
	opStringDuplicate = 32005,
	opStringValueToString = 32006,
	opStringToValue = 32007,
	opStringStrip = 32008,
	opStringNumberToString = 32009,
	[PBrickArgumentListDescription(ArgType.ProgramSlot, ArgType.ObjectId, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opMemoryRead = 127,
	[PBrickArgumentListDescription(ArgType.ProgramSlot, ArgType.ObjectId, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opMemoryWrite = 126,
	[PBrickArgumentListDescription]
	opUIFLUSH = 128,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opUIREAD = 129,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opUIWRITE = 130,
	opUIWriteFlush = 33281,
	opUIWritePutString = 33288,
	opUIWriteValue8 = 33289,
	opUIWriteValue16 = 33290,
	opUIWriteValue32 = 33291,
	opUIWriteValueF = 33292,
	opUIWriteAddress = 33293,
	opUIWriteCode = 33294,
	opUIWriteDownloadEnd = 33295,
	opUIWriteSetTestPin = 33304,
	opUIWriteInitRun = 33305,
	opUIWriteUpdateRun = 33306,
	opUIWriteLed = 33307,
	opUIWritePower = 33308,
	opUIWriteGraphSample = 33309,
	opUIWriteTerminal = 33310,
	[PBrickArgumentListDescription]
	opUIBUTTON = 131,
	opUIButtonPressed = 33545,
	opUIButtonGetBumped = 33550,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opUIDRAW = 132,
	opUIDrawUpdate = 33792,
	opUIDrawClean = 33793,
	opUIDrawPixel = 33794,
	opUIDrawLine = 33795,
	opUIDrawCircle = 33796,
	opUIDrawText = 33797,
	opUIDrawIcon = 33798,
	opUIDrawPicture = 33799,
	opUIDrawValue = 33800,
	opUIDrawFillRect = 33801,
	opUIDrawRect = 33802,
	opUIDrawNotification = 33803,
	opUIDrawQuestion = 33804,
	opUIDrawKeyboard = 33805,
	opUIDrawProjectSelect = 33806,
	opUIDrawAppSelect = 33807,
	opUIDrawInverseRect = 33808,
	opUIDrawSelectFont = 33809,
	opUIDrawTopLine = 33810,
	opUIDrawEraseWindow = 33811,
	opUIDrawCacheSelect = 33812,
	opUIDrawDotLine = 33813,
	opUIDrawViewValue = 33814,
	opUIDrawViewUnit = 33815,
	opUIDrawFillCircle = 33816,
	opUIDrawStore = 33817,
	opUIDrawRestore = 33818,
	opUIDrawIconQuestion = 33819,
	opUIDrawBmpFile = 33820,
	opUIDrawFileSelect = 33821,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opTIMERWAIT = 133,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opTIMERREADY = 134,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opTIMERREAD = 135,
	opTimerReadMicroseconds = 143,
	[PBrickArgumentListDescription]
	opBP0 = 136,
	[PBrickArgumentListDescription]
	opBP1 = 137,
	[PBrickArgumentListDescription]
	opBP2 = 138,
	[PBrickArgumentListDescription]
	opBP3 = 139,
	[PBrickArgumentListDescription(ArgType.ProgramSlot, ArgType.Integer, ArgType.Integer)]
	opBPSET = 140,
	[PBrickArgumentListDescription]
	opMATH = 141,
	opMathEToTheX = 36097,
	opMathModulo = 36098,
	opMathFloor = 36099,
	opMathCeiling = 36100,
	opMathRound = 36101,
	opMathAbsoluteValue = 36102,
	opMathNegate = 36103,
	opMathSquareRoot = 36104,
	opMathLog = 36105,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ln", Justification = "TODO")]
	opMathLn = 36106,
	opMathSin = 36107,
	opMathCos = 36108,
	opMathTan = 36109,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ASin", Justification = "TODO")]
	opMathASin = 36110,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ACos", Justification = "TODO")]
	opMathACos = 36111,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ATan", Justification = "TODO")]
	opMathATan = 36112,
	opMathMod8 = 36113,
	opMathMod16 = 36114,
	opMathMod32 = 36115,
	opMathPower = 36116,
	opMathTrunc = 36117,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opRANDOM = 142,
	opKeepAlive = 144,
	opComReady = 208,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opCOMREAD = 145,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComGet = 211,
	OpComGetOnOff = 54017,
	OpComGetVisible = 54018,
	OpComGetResult = 54020,
	OpComGetPin = 54021,
	OpComSearchItems = 54024,
	OpComSearchItem = 54025,
	OpComFavorItems = 54026,
	OpComFavorItem = 54027,
	OpComGetId = 54028,
	OpComGetBrickName = 54029,
	OpComGetNetwork = 54030,
	OpComGetPresent = 54031,
	OpComGetEncrypt = 54032,
	OpComConnectItems = 54033,
	OpComConnectItem = 54034,
	OpComGetIncoming = 54035,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSet = 212,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetOnOff = 54273,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetVisible = 54274,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetSearch = 54275,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetPin = 54277,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetConnection = 54279,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetBrickName = 54280,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetMoveUp = 54281,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetMoveDown = 54282,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	opComSetEncrypt = 54283,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "Style cop requires non null justification")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SSID", Justification = "Style cop requires non null justification")]
	opComSetSSID = 54284,
	opComTest = 213,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opCOMWRITE = 146,
	[PBrickArgumentListDescription(ArgType.Integer)]
	opSOUND = 148,
	opSoundBreak = 37888,
	opSoundTone = 37889,
	opSoundPlayFile = 37890,
	opSoundRepeat = 37891,
	opSoundService = 37892,
	[PBrickArgumentListDescription(ArgType.VariableOut)]
	opSOUNDTEST = 149,
	[PBrickArgumentListDescription]
	opSOUNDREADY = 150,
	opInputSample = 151,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opINPUTDEVICELIST = 152,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINPUTDEVICE = 153,
	opInputDeviceGetFormat = 39170,
	opInputDeviceCalMinMax = 39171,
	opInputDeviceCalDefault = 39172,
	opInputDeviceGetTypeMode = 39173,
	opInputDeviceGetSymbol = 39174,
	opInputDeviceCalMin = 39175,
	opInputDeviceCalMax = 39176,
	opInputDeviceSetup = 39177,
	opInputDeviceClrAll = 39178,
	opInputDeviceGetRaw = 39179,
	opInputDeviceGetName = 39189,
	opInputDeviceGetModeName = 39190,
	opInputDeviceSetRaw = 39191,
	opInputDeviceGetFigures = 39192,
	opInputDeviceGetChanges = 39193,
	opInputDeviceClrChanges = 39194,
	opInputDeviceReadyPct = 39195,
	opInputDeviceReadyRaw = 39196,
	opInputDeviceReadySI = 39197,
	opInputDeviceGetMinMax = 39198,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINPUTREAD = 154,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opINPUTTEST = 155,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opINPUTREADY = 156,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINPUTREADSI = 157,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINPUTREADEXT = 158,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opINPUTWRITE = 159,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opOUTPUTGETTYPE = 160,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opOUTPUTSETTYPE = 161,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opOUTPUTRESET = 162,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTSTOP = 163,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTPOWER = 164,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTSPEED = 165,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opOUTPUTSTART = 166,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTPOLARITY = 167,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut, ArgType.VariableOut)]
	opOUTPUTREAD = 168,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opOUTPUTTEST = 169,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opOUTPUTREADY = 170,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTPOSITION = 171,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTSTEPPOWER = 172,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTTIMEPOWER = 173,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTSTEPSPEED = 174,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTTIMESPEED = 175,
	[PBrickArgumentListDescription]
	opOUTPUTSTEPSYNC = 176,
	[PBrickArgumentListDescription]
	opOUTPUTTIMESYNC = 177,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer)]
	opOUTPUTCLRCOUNT = 178,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.Integer)]
	opOUTPUTGETCOUNT = 179,
	[PBrickArgumentListDescription(ArgType.FileCommand)]
	opFILE = 192,
	opFileOpenAppend = 49152,
	opFileOpenRead = 49153,
	opFileOpenWrite = 49154,
	opFileReadValue = 49155,
	opFileWriteValue = 49156,
	opFileReadText = 49157,
	opFileWriteText = 49158,
	opFileClose = 49159,
	opFileLoadImage = 49160,
	opFileGetHandle = 49161,
	opFileLoadPicture = 49162,
	opFileGetPool = 49163,
	opFileSetLogSyncTime = 49164,
	opFileGetFolders = 49165,
	opFileGetLogSyncTime = 49166,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubFolder", Justification = "TODO")]
	opFileGetSubFolderName = 49167,
	opFileWriteLog = 49168,
	opFileCloseLog = 49169,
	opFileGetImage = 49170,
	opFileGetItem = 49171,
	opFileGetCacheFiles = 49172,
	opFilePutCacheFile = 49173,
	opFileGetCacheFile = 49174,
	opFileDelCacheFile = 49175,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubFolder", Justification = "TODO")]
	opFileDelSubFolder = 49176,
	opFileLoadSound = 49177,
	opFileGetCacheName = 49178,
	opFileOpenLog = 49179,
	opFileReadBytes = 49180,
	opFileWriteBytes = 49181,
	opFileRemove = 49182,
	opFileMove = 49183,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "TODO")]
	[PBrickArgumentListDescription(ArgType.FileNameCommand)]
	opFileName = 198,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "TODO")]
	opFileNameExist = 50704,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "TODO")]
	opFileNameTotalSize = 50705,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "TODO")]
	opFileNameSplit = 50706,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "op", Justification = "TODO")]
	opFileNameMerge = 50707,
	[PBrickArgumentListDescription(ArgType.ArrayCommand)]
	opARRAY = 193,
	opArrayDelete = 49408,
	opArrayCreate8 = 49409,
	opArrayCreate16 = 49410,
	opArrayCreate32 = 49411,
	opArrayCreateF = 49412,
	opArrayResize = 49413,
	opArrayFill = 49414,
	opArrayCopy = 49415,
	opArrayInit8 = 49416,
	opArrayInit16 = 49417,
	opArrayInit32 = 49418,
	opArrayInitF = 49419,
	opArraySize = 49420,
	opArrayReadContent = 49421,
	opArrayWriteContent = 49422,
	opArrayReadSize = 49423,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opARRAYWRITE = 194,
	[PBrickArgumentListDescription(ArgType.Integer, ArgType.Integer, ArgType.VariableOut)]
	opARRAYREAD = 195,
	opArrayAppend = 196,
	opMemoryUsage = 197,
	opMailboxOpen = 216,
	opMailboxWrite = 217,
	opMailboxRead = 218,
	opMailboxTest = 219,
	opMailboxReady = 220,
	opMailboxClose = 221,
	[PBrickArgumentListDescription]
	opFAIL = 255
}
