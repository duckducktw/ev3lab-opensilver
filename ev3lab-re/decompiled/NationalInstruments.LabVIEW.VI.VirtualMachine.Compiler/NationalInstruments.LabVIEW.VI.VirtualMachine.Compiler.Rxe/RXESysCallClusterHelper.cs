using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
public static class RXESysCallClusterHelper
{
	[Flags]
	[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", MessageId = "2#", Justification = "Only second byte is flags, but forced to mark enum as flags attribute")]
	private enum ClusterFieldType
	{
		SByte = 0,
		UByte = 1,
		UByteArray = 2,
		Boolean = UByte | UByteArray,
		SWord = 4,
		SWordArray = UByte | SWord,
		UWord = UByteArray | SWord,
		UWordArray = Boolean | SWord,
		SLong = 8,
		SLongArray = UByte | SLong,
		ULong = UByteArray | SLong,
		Single = Boolean | SLong,
		Double = SWord | SLong,
		String = SWordArray | SLong,
		StringArray = UWord | SLong,
		ClusterStart = UWordArray | SLong,
		ClusterEnd = 0x10,
		ByRefMask = 0x100
	}

	private static readonly Dictionary<RxeSysCall, List<ClusterFieldType>> _clusterDefinitions;

	private static readonly Dictionary<ClusterFieldType, IDataType> _clusterTypeToRealType;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static RXESysCallClusterHelper()
	{
		_clusterDefinitions = new Dictionary<RxeSysCall, List<ClusterFieldType>>();
		_clusterTypeToRealType = new Dictionary<ClusterFieldType, IDataType>();
		_clusterDefinitions.Add(RxeSysCall.FileOpenRead, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte,
			ClusterFieldType.String,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.FileOpenWrite, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte,
			ClusterFieldType.String,
			ClusterFieldType.ULong | ClusterFieldType.ByRefMask
		}));
		_clusterDefinitions.Add(RxeSysCall.FileOpenAppend, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte,
			ClusterFieldType.String,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.FileRead, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte | ClusterFieldType.ByRefMask,
			ClusterFieldType.String,
			ClusterFieldType.ULong | ClusterFieldType.ByRefMask
		}));
		_clusterDefinitions.Add(RxeSysCall.FileWrite, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte | ClusterFieldType.ByRefMask,
			ClusterFieldType.String | ClusterFieldType.ByRefMask,
			ClusterFieldType.ULong | ClusterFieldType.ByRefMask
		}));
		_clusterDefinitions.Add(RxeSysCall.FileClose, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.FileResolveHandle, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.UByte,
			ClusterFieldType.Boolean,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.FileRename, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.String,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.FileDelete, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.UWord,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.SoundPlayFile, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.Boolean,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.SoundPlayTone, new List<ClusterFieldType>(new ClusterFieldType[5]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UWord,
			ClusterFieldType.UWord,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.SoundGetState, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.SoundSetState, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawText, new List<ClusterFieldType>(new ClusterFieldType[7]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.String,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawPoint, new List<ClusterFieldType>(new ClusterFieldType[6]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawLine, new List<ClusterFieldType>(new ClusterFieldType[10]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawCircle, new List<ClusterFieldType>(new ClusterFieldType[7]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.UByte,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawRect, new List<ClusterFieldType>(new ClusterFieldType[10]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.DrawPicture, new List<ClusterFieldType>(new ClusterFieldType[8]
		{
			ClusterFieldType.UByte,
			ClusterFieldType.ClusterStart,
			ClusterFieldType.SWord,
			ClusterFieldType.SWord,
			ClusterFieldType.ClusterEnd,
			ClusterFieldType.String,
			ClusterFieldType.SLongArray,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.SetScreenMode, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.CommLSWrite, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByteArray,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.CommLSRead, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByteArray,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.CommLSCheckStatus, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.MessageWrite, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.MessageRead, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.Boolean,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.CommBTCheckStatus, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.CommBTWrite, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByteArray
		}));
		_clusterDefinitions.Add(RxeSysCall.CommBTOnOff, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.Boolean
		}));
		_clusterDefinitions.Add(RxeSysCall.CommBTConnection, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.String,
			ClusterFieldType.SByte
		}));
		_clusterDefinitions.Add(RxeSysCall.GetStartTick, new List<ClusterFieldType>(new ClusterFieldType[1] { ClusterFieldType.ULong }));
		_clusterDefinitions.Add(RxeSysCall.RandomNumber, new List<ClusterFieldType>(new ClusterFieldType[1] { ClusterFieldType.SWord }));
		_clusterDefinitions.Add(RxeSysCall.ReadButton, new List<ClusterFieldType>(new ClusterFieldType[5]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.Boolean,
			ClusterFieldType.UByte,
			ClusterFieldType.Boolean
		}));
		_clusterDefinitions.Add(RxeSysCall.KeepAlive, new List<ClusterFieldType>(new ClusterFieldType[1] { ClusterFieldType.ULong }));
		_clusterDefinitions.Add(RxeSysCall.IOMapRead, new List<ClusterFieldType>(new ClusterFieldType[5]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.UWord,
			ClusterFieldType.ULong,
			ClusterFieldType.UByteArray
		}));
		_clusterDefinitions.Add(RxeSysCall.IOMapWrite, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.UWord,
			ClusterFieldType.UByteArray
		}));
		_clusterDefinitions.Add(RxeSysCall.ColorSensorRead, new List<ClusterFieldType>(new ClusterFieldType[7]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UWordArray,
			ClusterFieldType.UWordArray,
			ClusterFieldType.SWordArray,
			ClusterFieldType.Boolean
		}));
		_clusterDefinitions.Add(RxeSysCall.ReadSemData, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.UByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.WriteSemData, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.UByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte,
			ClusterFieldType.UByte
		}));
		_clusterDefinitions.Add(RxeSysCall.ComputeCalibValue, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.UWord | ClusterFieldType.ByRefMask
		}));
		_clusterDefinitions.Add(RxeSysCall.UpdateCalibCacheInfo, new List<ClusterFieldType>(new ClusterFieldType[4]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.UWord,
			ClusterFieldType.UWord
		}));
		_clusterDefinitions.Add(RxeSysCall.DatalogWrite, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String
		}));
		_clusterDefinitions.Add(RxeSysCall.DatalogGetTimes, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ULong,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.SetSleepTimeout, new List<ClusterFieldType>(new ClusterFieldType[2]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.ULong
		}));
		_clusterDefinitions.Add(RxeSysCall.ListFiles, new List<ClusterFieldType>(new ClusterFieldType[3]
		{
			ClusterFieldType.SByte,
			ClusterFieldType.String,
			ClusterFieldType.StringArray | ClusterFieldType.ByRefMask
		}));
		_clusterTypeToRealType.Add(ClusterFieldType.String, BuiltinDataType.String);
		_clusterTypeToRealType.Add(ClusterFieldType.StringArray, BuiltinDataType.StringArray1D);
		_clusterTypeToRealType.Add(ClusterFieldType.Double, BuiltinDataType.Double);
		_clusterTypeToRealType.Add(ClusterFieldType.Single, BuiltinDataType.Single);
		_clusterTypeToRealType.Add(ClusterFieldType.ULong, BuiltinDataType.UInt32);
		_clusterTypeToRealType.Add(ClusterFieldType.SLong, BuiltinDataType.Int32);
		_clusterTypeToRealType.Add(ClusterFieldType.SLongArray, BuiltinDataType.Int32Array1D);
		_clusterTypeToRealType.Add(ClusterFieldType.UWord, BuiltinDataType.UInt16);
		_clusterTypeToRealType.Add(ClusterFieldType.UWordArray, BuiltinDataType.UInt16Array1D);
		_clusterTypeToRealType.Add(ClusterFieldType.SWord, BuiltinDataType.Int16);
		_clusterTypeToRealType.Add(ClusterFieldType.SWordArray, BuiltinDataType.Int16Array1D);
		_clusterTypeToRealType.Add(ClusterFieldType.Boolean, BuiltinDataType.Boolean);
		_clusterTypeToRealType.Add(ClusterFieldType.UByte, BuiltinDataType.Byte);
		_clusterTypeToRealType.Add(ClusterFieldType.SByte, BuiltinDataType.SByte);
		_clusterTypeToRealType.Add(ClusterFieldType.UByteArray, BuiltinDataType.ByteArray1D);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Param", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "syscall", Justification = "TODO")]
	public static DataBuilder CreateParamBlock(ModuleBuilder modBuilder, RxeSysCall syscall, out List<DataBuilder> terminalMatchingDBList)
	{
		terminalMatchingDBList = new List<DataBuilder>();
		IDataType type = BuiltinDataType.FromType(typeof(RXESysCallCluster));
		List<ClusterFieldType> list = _clusterDefinitions[syscall];
		DataBuilder dataBuilder = modBuilder.DefineGlobal(type, null);
		DataBuilder dataBuilder2 = dataBuilder;
		Stack<DataBuilder> stack = new Stack<DataBuilder>();
		stack.Push(dataBuilder);
		foreach (ClusterFieldType item2 in list)
		{
			switch (item2)
			{
			case ClusterFieldType.ClusterStart:
				dataBuilder2 = modBuilder.DefineGlobal(type, null);
				stack.Push(dataBuilder2);
				continue;
			case ClusterFieldType.ClusterEnd:
			{
				DataBuilder global = dataBuilder2;
				stack.Pop();
				dataBuilder2 = stack.Peek();
				modBuilder.MoveGlobalToCluster(global, dataBuilder2);
				continue;
			}
			}
			bool flag = false;
			ClusterFieldType key;
			if ((item2 & ClusterFieldType.ByRefMask) == ClusterFieldType.ByRefMask)
			{
				flag = true;
				key = item2 - 256;
			}
			else
			{
				key = item2;
			}
			IDataType type2 = _clusterTypeToRealType[key];
			DataBuilder item = dataBuilder2.AddField(type2);
			terminalMatchingDBList.Add(item);
			if (flag)
			{
				terminalMatchingDBList.Add(item);
			}
		}
		return dataBuilder;
	}
}
