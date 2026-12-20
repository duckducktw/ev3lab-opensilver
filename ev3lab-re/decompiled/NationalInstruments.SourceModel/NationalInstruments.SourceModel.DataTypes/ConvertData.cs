using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class ConvertData : DataAndDataTypeVisitor
{
	public object Result { get; private set; }

	public ConvertData(IDataType destinationType, object source)
	{
		DispatchToType(destinationType, source);
	}

	protected override void VisitMismatch(IDataType destinationType, object source)
	{
		if (!ConvertWithOperator(destinationType, source))
		{
			throw new ArgumentException("Incompatible types", "source");
		}
	}

	protected override void VisitNumeric(IDataType destinationType, object source)
	{
		IDataType typeFromData = GetTypeFromData(source);
		if (typeFromData.IsInteger() && destinationType.IsInteger())
		{
			long num = 0L;
			switch (typeFromData.TypeCode)
			{
			case TypeCode.Byte:
				num = (byte)source;
				break;
			case TypeCode.UInt16:
				num = (ushort)source;
				break;
			case TypeCode.UInt32:
				num = (uint)source;
				break;
			case TypeCode.UInt64:
				num = (long)(ulong)source;
				break;
			case TypeCode.SByte:
				num = (sbyte)source;
				break;
			case TypeCode.Int16:
				num = (short)source;
				break;
			case TypeCode.Int32:
				num = (int)source;
				break;
			case TypeCode.Int64:
				num = (long)source;
				break;
			}
			switch (destinationType.TypeCode)
			{
			case TypeCode.Byte:
				Result = (byte)num;
				break;
			case TypeCode.UInt16:
				Result = (ushort)num;
				break;
			case TypeCode.UInt32:
				Result = (uint)num;
				break;
			case TypeCode.UInt64:
				Result = (ulong)num;
				break;
			case TypeCode.SByte:
				Result = (sbyte)num;
				break;
			case TypeCode.Int16:
				Result = (short)num;
				break;
			case TypeCode.Int32:
				Result = (int)num;
				break;
			case TypeCode.Int64:
				Result = num;
				break;
			}
		}
		else
		{
			ComplexDouble complexDouble;
			if (typeFromData == BuiltinDataType.ComplexSingle)
			{
				complexDouble = default;
			}
			else
			{
				complexDouble = ((typeFromData != BuiltinDataType.ComplexDouble) ? ComplexDouble.FromDouble(NumericToDouble(source, typeFromData)) : ((ComplexDouble)source));
			}
			if (destinationType == BuiltinDataType.ComplexSingle)
			{
				Result = default(ComplexSingle);
			}
			else if (destinationType == BuiltinDataType.ComplexDouble)
			{
				Result = complexDouble;
			}
			else
			{
				Result = DoubleToNumeric(complexDouble.Real, destinationType);
			}
		}
	}

	protected override void VisitBool(IDataType destinationType, object source)
	{
		Result = (bool)source;
	}

	protected override void VisitString(IDataType destinationType, object source)
	{
		Result = source as string;
	}

	protected override void VisitArray(IDataType destinationType, object source)
	{
		if (destinationType.GetElementType() != BuiltinDataType.Void)
		{
			Array array = source as Array;
			bool flag = array == null;
			int num = ((!flag) ? array.Rank : 0);
			int arrayRank = destinationType.GetArrayRank();
			int[] array2 = new int[arrayRank];
			int num2 = arrayRank - num;
			for (int i = 0; i < arrayRank; i++)
			{
				if (i >= num2)
				{
					array2[i] = array.GetLength(i - num2);
					flag |= array2[i] == 0;
				}
				else
				{
					array2[i] = ((!flag) ? 1 : 0);
				}
			}
			Array array3 = AllocateArray(destinationType.GetElementType(), array2);
			if (!flag)
			{
				int[] array4 = new int[num];
				int[] array5 = new int[arrayRank];
				int num3;
				do
				{
					DispatchToType(destinationType.GetElementType(), array.GetValue(array4));
					array3.SetValue(Result, array5);
					num3 = arrayRank - 1;
					array5[num3]++;
					array4[num3 - num2]++;
					while (array5[num3] == array2[num3])
					{
						array5[num3] = 0;
						array4[num3 - num2] = 0;
						num3--;
						if (num3 < 0 || num3 < num2)
						{
							num3 = -1;
							break;
						}
						array5[num3]++;
						array4[num3 - num2]++;
					}
				}
				while (num3 >= 0);
			}
			Result = array3;
		}
		else
		{
			Result = null;
		}
	}

	protected override void VisitCluster(IDataType destinationType, object source)
	{
		throw new NotImplementedException();
	}

	protected override void VisitValue(IDataType destinationType, object source)
	{
		if (destinationType.IsAssignableFrom(GetTypeFromData(source)))
		{
			Result = source;
		}
		else
		{
			VisitMismatch(destinationType, source);
		}
	}

	protected override void VisitValueClass(IDataType destinationType, object source)
	{
		throw new NotImplementedException();
	}

	protected override void VisitClass(IDataType destinationType, object source)
	{
		if (source == null || destinationType.IsAssignableFrom(GetTypeFromData(source)))
		{
			Result = DataServices.CopyData(source);
		}
		else
		{
			VisitMismatch(destinationType, source);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static object DoubleToNumeric(double source, IDataType destinationType)
	{
		switch (destinationType.TypeCode)
		{
		case TypeCode.Byte:
			source = Math.Round(source);
			if (source > 255.0)
			{
				source = 255.0;
			}
			else if (source < 0.0)
			{
				source = 0.0;
			}
			return (byte)source;
		case TypeCode.UInt16:
			source = Math.Round(source);
			if (source > 65535.0)
			{
				source = 65535.0;
			}
			else if (source < 0.0)
			{
				source = 0.0;
			}
			return (ushort)source;
		case TypeCode.UInt32:
			source = Math.Round(source);
			if (source > 4294967295.0)
			{
				source = 4294967295.0;
			}
			else if (source < 0.0)
			{
				source = 0.0;
			}
			return (uint)source;
		case TypeCode.UInt64:
			source = Math.Round(source);
			if (source > 1.8446744073709552E+19)
			{
				return ulong.MaxValue;
			}
			if (source < 0.0)
			{
				source = 0.0;
			}
			return (ulong)source;
		case TypeCode.SByte:
			source = Math.Round(source);
			if (source > 127.0)
			{
				source = 127.0;
			}
			else if (source < -128.0)
			{
				source = -128.0;
			}
			return (sbyte)source;
		case TypeCode.Int16:
			source = Math.Round(source);
			if (source > 32767.0)
			{
				source = 32767.0;
			}
			else if (source < -32768.0)
			{
				source = -32768.0;
			}
			return (short)source;
		case TypeCode.Int32:
			source = Math.Round(source);
			if (source > 2147483647.0)
			{
				source = 2147483647.0;
			}
			else if (source < -2147483648.0)
			{
				source = -2147483648.0;
			}
			return (int)source;
		case TypeCode.Int64:
			source = Math.Round(source);
			if (source > 9.223372036854776E+18)
			{
				return long.MaxValue;
			}
			if (source < -9.223372036854776E+18)
			{
				source = -9.223372036854776E+18;
			}
			return (long)source;
		case TypeCode.Single:
			return (float)source;
		case TypeCode.Double:
			return source;
		default:
			throw new ArgumentException("destination type is invalid: " + destinationType.ToString(), "destinationType");
		}
	}

	private static double NumericToDouble(object source, IDataType sourceType)
	{
		return sourceType.TypeCode switch
		{
			TypeCode.Byte => (int)(byte)source, 
			TypeCode.UInt16 => (int)(ushort)source, 
			TypeCode.UInt32 => (uint)source, 
			TypeCode.UInt64 => (ulong)source, 
			TypeCode.SByte => (sbyte)source, 
			TypeCode.Int16 => (short)source, 
			TypeCode.Int32 => (int)source, 
			TypeCode.Int64 => (long)source, 
			TypeCode.Single => (float)source, 
			TypeCode.Double => (double)source, 
			_ => throw new ArgumentException("source type is invalid: " + sourceType.ToString(), "sourceType"), 
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Array AllocateArray(IDataType destinationType, int[] sizes)
	{
		if ((object)destinationType.CompiledType != null)
		{
			Type compiledType = destinationType.CompiledType;
			return Array.CreateInstance(compiledType, sizes);
		}
		throw new NotImplementedException();
	}

	private bool ConvertWithOperator(IDataType destinationType, object source)
	{
		MethodInfo methodInfo = DataServices.FindConversionBetweenTypes(GetTypeFromData(source), destinationType);
		if ((object)methodInfo != null)
		{
			if (methodInfo.IsStatic)
			{
				Result = methodInfo.Invoke(null, new object[1] { source });
			}
			else
			{
				Result = methodInfo.Invoke(source, null);
			}
			return true;
		}
		return false;
	}
}
