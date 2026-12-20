using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.PBrick;

public static class DataBuilderExtensions
{
	private class PBRDataBuilderComparerHelper : IComparer<DataBuilder>
	{
		int IComparer<DataBuilder>.Compare(DataBuilder a, DataBuilder b)
		{
			int num = (int)(a.IsArray ? TypeCode.Int16 : a.BuilderType.TypeCode);
			int num2 = (int)(b.IsArray ? TypeCode.Int16 : b.BuilderType.TypeCode);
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
			if (num < num2)
			{
				return 1;
			}
			if (num > num2)
			{
				return -1;
			}
			return 0;
		}
	}

	private static Dictionary<TypeCode, ushort> _typeToPBRSizeMap = new Dictionary<TypeCode, ushort>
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

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PBR", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "globalSize", Justification = "TODO")]
	public static int GetPBRStaticSizeInRam(this DataBuilder dataBuilder, int globalSize)
	{
		if (dataBuilder.IsArray)
		{
			return 2;
		}
		return _typeToPBRSizeMap[dataBuilder.BuilderType.TypeCode];
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PBR", Justification = "TODO")]
	public static IComparer<DataBuilder> PBRDataBuilderComparer()
	{
		return new PBRDataBuilderComparerHelper();
	}
}
