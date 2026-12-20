using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;

public static class DataBuilderExtensions
{
	private class RXEDataBuilderComparerHelper : IComparer<DataBuilder>
	{
		int IComparer<DataBuilder>.Compare(DataBuilder a, DataBuilder b)
		{
			if (a == null && b == null)
			{
				return 0;
			}
			if (a == null)
			{
				return 1;
			}
			if (b == null)
			{
				return -1;
			}
			if (a.IsArray && !b.IsArray)
			{
				return 1;
			}
			if (!a.IsArray && b.IsArray)
			{
				return -1;
			}
			if (a.IsArray && b.IsArray)
			{
				if (a.Value != null && b.Value == null)
				{
					return -1;
				}
				if (a.Value == null && b.Value != null)
				{
					return 1;
				}
			}
			if ((object)a.BuilderType.CompiledType == typeof(RXEMutex) && (object)b.BuilderType.CompiledType != typeof(RXEMutex))
			{
				return -1;
			}
			if ((object)b.BuilderType.CompiledType == typeof(RXEMutex))
			{
				return 1;
			}
			if (a.BuilderType.TypeCode < b.BuilderType.TypeCode)
			{
				return 1;
			}
			if (a.BuilderType.TypeCode > b.BuilderType.TypeCode)
			{
				return -1;
			}
			if (a.IsPerformanceCounter && !b.IsPerformanceCounter)
			{
				return 1;
			}
			if (!a.IsPerformanceCounter && b.IsPerformanceCounter)
			{
				return -1;
			}
			return 0;
		}
	}

	private static Dictionary<TypeCode, ushort> _typeToRXESizeMap = new Dictionary<TypeCode, ushort>
	{
		{
			TypeCode.Double,
			4
		},
		{
			TypeCode.Single,
			4
		},
		{
			TypeCode.Int16,
			2
		},
		{
			TypeCode.UInt16,
			2
		},
		{
			TypeCode.Int32,
			4
		},
		{
			TypeCode.UInt32,
			4
		},
		{
			TypeCode.SByte,
			1
		},
		{
			TypeCode.Byte,
			1
		},
		{
			TypeCode.Boolean,
			1
		}
	};

	private static Dictionary<TypeCode, DstocType> _dfirToRXETypeMap = new Dictionary<TypeCode, DstocType>
	{
		{
			TypeCode.Double,
			DstocType.TcFloat32
		},
		{
			TypeCode.Single,
			DstocType.TcFloat32
		},
		{
			TypeCode.Int16,
			DstocType.TcInt16
		},
		{
			TypeCode.UInt16,
			DstocType.TcUInt16
		},
		{
			TypeCode.Int32,
			DstocType.TcInt32
		},
		{
			TypeCode.UInt32,
			DstocType.TcUInt32
		},
		{
			TypeCode.SByte,
			DstocType.TcSByte
		},
		{
			TypeCode.Byte,
			DstocType.TcByte
		},
		{
			TypeCode.Boolean,
			DstocType.TcByte
		},
		{
			TypeCode.Empty,
			DstocType.TcVoid
		}
	};

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
	public static int GetRXEStaticSizeInRam(this DataBuilder dataBuilder, int globalSize)
	{
		if (dataBuilder.IsCluster)
		{
			int num = ((globalSize % 4 != 0) ? (4 - globalSize % 4) : 0);
			globalSize += num;
			{
				foreach (DataBuilder field in dataBuilder.Fields)
				{
					int rXEStaticSizeInRam = field.GetRXEStaticSizeInRam(globalSize);
					if (globalSize % rXEStaticSizeInRam != 0 && rXEStaticSizeInRam > 1 && !field.IsCluster)
					{
						int num2 = rXEStaticSizeInRam - globalSize % rXEStaticSizeInRam;
						num += num2;
						globalSize += num2;
					}
					num += rXEStaticSizeInRam;
					globalSize += rXEStaticSizeInRam;
				}
				return num;
			}
		}
		if (dataBuilder.IsArray)
		{
			return 2;
		}
		if ((object)dataBuilder.BuilderType.CompiledType == typeof(RXEMutex))
		{
			return 4;
		}
		return _typeToRXESizeMap[dataBuilder.BuilderType.TypeCode];
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
	public static DstocType GetRXEType(this DataBuilder dataBuilder)
	{
		if (dataBuilder.IsCluster)
		{
			return DstocType.TcCluster;
		}
		if (dataBuilder.IsArray)
		{
			return DstocType.TcArray;
		}
		if ((object)dataBuilder.BuilderType.CompiledType == typeof(RXEMutex))
		{
			return DstocType.TcMutex;
		}
		return _dfirToRXETypeMap[dataBuilder.BuilderType.TypeCode];
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
	public static IComparer<DataBuilder> RXEDataBuilderComparer()
	{
		return new RXEDataBuilderComparerHelper();
	}
}
