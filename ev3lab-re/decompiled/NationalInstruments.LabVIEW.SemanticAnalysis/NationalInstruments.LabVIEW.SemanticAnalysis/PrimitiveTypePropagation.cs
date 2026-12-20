using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Windows;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class PrimitiveTypePropagation
{
	internal delegate IDataType TypeConverter(IDataType scalarType);

	internal delegate UnaryInvalidTypeFlags UnaryTypeVerifier(IAnalyzerTarget target, ref IDataType type);

	[Flags]
	internal enum UnaryInvalidTypeFlags
	{
		NoError = 0,
		InvalidType = 1
	}

	internal class UnaryTypesStrategy
	{
		public UnaryTypeVerifier Verifier { get; private set; }

		public UnaryTypesStrategy(UnaryTypeVerifier verifier)
		{
			Verifier = verifier;
		}
	}

	internal delegate BinaryInvalidTypeFlags BinaryTypeVerifier(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY);

	[Flags]
	internal enum BinaryInvalidTypeFlags
	{
		NoError = 0,
		InvalidX = 1,
		InvalidY = 2,
		Incompatible = 4
	}

	internal delegate IDataType NumericTypeMerger(ref IDataType typeX, ref IDataType typeY, out BinaryInvalidTypeFlags invalidFlags);

	internal class BinaryTypesStrategy
	{
		private BinaryTypeVerifier TypeVerifier { get; set; }

		private NumericTypeMerger NumericMerger { get; set; }

		public bool ReplaceBadTypeWithOtherTerminal { get; private set; }

		public BinaryTypesStrategy(BinaryTypeVerifier typeVerifier, NumericTypeMerger numericMerger)
			: this(typeVerifier, numericMerger, replaceBadTypeWithOtherTerminal: true)
		{
		}

		public BinaryTypesStrategy(BinaryTypeVerifier typeVerifier, NumericTypeMerger numericMerger, bool replaceBadTypeWithOtherTerminal)
		{
			TypeVerifier = typeVerifier;
			NumericMerger = numericMerger;
			ReplaceBadTypeWithOtherTerminal = replaceBadTypeWithOtherTerminal;
		}

		public BinaryInvalidTypeFlags VerifyTypes(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
		{
			return TypeVerifier(target, ref typeX, ref typeY);
		}

		public IDataType MergeNumericTypes(ref IDataType typeX, ref IDataType typeY, out BinaryInvalidTypeFlags invalidFlags)
		{
			return NumericMerger(ref typeX, ref typeY, out invalidFlags);
		}
	}

	public static IDataType _ErrorClusterType = BuiltinDataType.FromType(typeof(Error));

	internal static TypeConverter _FloatPromoter = (IDataType scalarType) => scalarType.IsInteger() ? BuiltinDataType.Double : scalarType;

	internal static TypeConverter _FloatDemoterUnsigned = (IDataType scalarType) => (scalarType.IsNumeric() && !scalarType.IsInteger()) ? BuiltinDataType.UInt32 : scalarType;

	internal static TypeConverter _FloatDemoter = (IDataType scalarType) => (scalarType.IsNumeric() && !scalarType.IsInteger()) ? BuiltinDataType.Int32 : scalarType;

	internal static TypeConverter _FloatDemoter64 = (IDataType scalarType) => (scalarType.IsNumeric() && !scalarType.IsInteger()) ? BuiltinDataType.Int64 : scalarType;

	internal static TypeConverter _FloatUInt64Demoter64 = (IDataType scalarType) => ((scalarType.IsNumeric() && !scalarType.IsInteger()) || scalarType == BuiltinDataType.UInt64) ? BuiltinDataType.Int64 : scalarType;

	internal static TypeConverter _To32BitIntegerDemoter = (IDataType scalarType) =>
	{
		if (scalarType.IsNumeric() && !scalarType.IsInteger())
		{
			return BuiltinDataType.Int32;
		}
		return (scalarType == BuiltinDataType.Int64 || scalarType == BuiltinDataType.UInt64) ? BuiltinDataType.Int32 : scalarType;
	};

	internal static TypeConverter _ArrayDemoterTo1D = (IDataType arrayType) => (arrayType.IsArray && arrayType.GetArrayRank() != 1) ? arrayType.GetElementType().MakeArrayDataType() : arrayType;

	internal static UnaryTypeVerifier _UnaryNonVoidScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (type.Equals(BuiltinDataType.Void))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryNumericScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!InternalTypePropagationVisitor.ConvertToNumeric(target, ref type))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryStrictlyIntegerScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!type.IsInteger())
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryStringScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.String))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryStringNumericScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!type.Equals(BuiltinDataType.String) && !type.IsNumeric() && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.String) && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref type))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryFloatingPointScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (type.IsNumeric())
		{
			if (!type.IsFloatingPoint())
			{
				unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
			}
		}
		else if (!InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Double) && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Single))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryBooleanNumericScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!type.IsNumeric() && !type.Equals(BuiltinDataType.Boolean) && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref type) && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Boolean))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnarySignedScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (type.IsNumeric())
		{
			if (type.IsUnsignedInteger())
			{
				unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
			}
		}
		else if (!InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.SByte) && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Int16) && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Int32) && !InternalTypePropagationVisitor.ConvertTo(target, ref type, BuiltinDataType.Int64))
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static UnaryTypeVerifier _UnaryComparableArrayTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType type)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
		if (!type.IsArray && type.GetInterface("IComparable", ignoreCase: false) == null && type.GetInterface("IComparable`1", ignoreCase: false) == null)
		{
			unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
		}
		return unaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryNumericScalarTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (!InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeX))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (!InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeY))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryNumericArrayTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (!typeX.IsArray && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeX))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (!typeY.IsArray && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeY))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryStrictlyIntegerArrayTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (!typeX.IsArray && !typeX.IsInteger())
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (!typeY.IsArray && !typeY.IsInteger())
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryComparableArrayTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (_UnaryComparableArrayTypeVerifier(target, ref typeX) != UnaryInvalidTypeFlags.NoError)
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (_UnaryComparableArrayTypeVerifier(target, ref typeY) != UnaryInvalidTypeFlags.NoError)
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryAllSameStructureTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (typeX.Equals(BuiltinDataType.Void))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (typeY.Equals(BuiltinDataType.Void))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		if (binaryInvalidTypeFlags == BinaryInvalidTypeFlags.NoError && typeX.IsArray != typeY.IsArray)
		{
			InternalTypePropagationVisitor.Widen(typeX, typeY, out var widened);
			if (!widened)
			{
				binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.Incompatible;
			}
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryNonVoidTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (_UnaryNonVoidScalarTypeVerifier(target, ref typeX) != UnaryInvalidTypeFlags.NoError)
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (_UnaryNonVoidScalarTypeVerifier(target, ref typeY) != UnaryInvalidTypeFlags.NoError)
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags;
	};

	internal static BinaryTypeVerifier _BinaryBooleanNumericArrayTypeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = BinaryInvalidTypeFlags.NoError;
		if (!typeX.IsArray && !typeX.IsNumeric() && !typeX.Equals(BuiltinDataType.Boolean) && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeX) && !InternalTypePropagationVisitor.ConvertTo(target, ref typeX, BuiltinDataType.Boolean))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
		}
		if (!typeY.IsArray && !typeY.IsNumeric() && !typeY.Equals(BuiltinDataType.Boolean) && !InternalTypePropagationVisitor.ConvertToNumeric(target, ref typeY) && !InternalTypePropagationVisitor.ConvertTo(target, ref typeY, BuiltinDataType.Boolean))
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
		}
		bool flag = typeX.Equals(BuiltinDataType.Boolean);
		bool flag2 = typeY.Equals(BuiltinDataType.Boolean);
		if (binaryInvalidTypeFlags == BinaryInvalidTypeFlags.NoError && flag != flag2)
		{
			binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.Incompatible;
		}
		return binaryInvalidTypeFlags;
	};

	internal static NumericTypeMerger _BasicNumericTypeMerger = delegate(ref IDataType typeX, ref IDataType typeY, out BinaryInvalidTypeFlags invalidFlags)
	{
		IDataType dataType = InternalTypePropagationVisitor.Widen(typeX, typeY);
		invalidFlags = BinaryInvalidTypeFlags.NoError;
		typeX = dataType;
		typeY = dataType;
		return dataType;
	};

	internal static NumericTypeMerger _TakeTypeYNumericTypeMerger = delegate(ref IDataType typeX, ref IDataType typeY, out BinaryInvalidTypeFlags invalidFlags)
	{
		IDataType result = typeY;
		invalidFlags = BinaryInvalidTypeFlags.NoError;
		return result;
	};

	internal static UnaryTypeVerifier _UnaryNumericArrayTypeVerifier => GetArrayAcceptorFor(_UnaryNumericScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnaryStrictlyIntegerArrayTypeVerifier => GetArrayAcceptorFor(_UnaryStrictlyIntegerScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnaryStringArrayTypeVerifier => GetArrayAcceptorFor(_UnaryStringScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnaryStringNumericArrayTypeVerifier => GetArrayAcceptorFor(_UnaryStringNumericScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnaryFloatingPointArrayTypeVerifier => GetArrayAcceptorFor(_UnaryFloatingPointScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnaryBooleanNumericArrayTypeVerifier => GetArrayAcceptorFor(_UnaryBooleanNumericScalarTypeVerifier);

	internal static UnaryTypeVerifier _UnarySignedArrayTypeVerifier => GetArrayAcceptorFor(_UnarySignedScalarTypeVerifier);

	internal static void SetAllTerminalsToDefault(Primitive primitive)
	{
		foreach (Terminal terminal in primitive.Terminals)
		{
			SetTerminalDefaultType(terminal);
		}
	}

	internal static void SetTerminalDefaultType(Terminal terminal)
	{
		Primitive primitive = terminal.ParentNode as Primitive;
		IDataType dataType = primitive.GetTypeSpecificTerminalData(terminal.Index).DefaultDataType;
		if (terminal.DataType.IsEphemeral())
		{
			dataType = EphemeralDataType.MakeEphemeral(dataType);
		}
		terminal.DataType = dataType;
	}

	internal static IDataType GetUnsignedIntegerByWidth(int byteWidth)
	{
		return byteWidth switch
		{
			1 => BuiltinDataType.Byte, 
			2 => BuiltinDataType.UInt16, 
			4 => BuiltinDataType.UInt32, 
			8 => BuiltinDataType.UInt64, 
			_ => throw new NotSupportedException("Cannot generate an unsigned integer type of size:" + byteWidth), 
		};
	}

	internal static IDataType RecursiveConvert(IDataType typeToConvert, TypeConverter converter)
	{
		IDataType dataType = typeToConvert;
		if (dataType.IsArray)
		{
			IDataType elementType = dataType.GetElementType();
			IDataType dataType2 = RecursiveConvert(elementType, converter);
			if (!dataType2.Equals(elementType))
			{
				dataType = dataType2.MakeArrayOrScalar(dataType.GetArrayRank());
			}
		}
		else
		{
			dataType = converter(typeToConvert);
		}
		return dataType;
	}

	internal static bool RecursiveVerifier(IAnalyzerTarget target, IDataType typeToVerify, UnaryTypeVerifier verifier)
	{
		bool flag = false;
		if (typeToVerify.IsArray)
		{
			bool flag2 = true;
			bool flag3 = RecursiveVerifier(target, typeToVerify.GetElementType(), verifier);
			return flag2 && flag3;
		}
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = verifier(target, ref typeToVerify);
		return unaryInvalidTypeFlags == UnaryInvalidTypeFlags.NoError;
	}

	private static UnaryTypeVerifier GetArrayAcceptorFor(UnaryTypeVerifier scalarAcceptor)
	{
		return delegate(IAnalyzerTarget target, ref IDataType type)
		{
			UnaryInvalidTypeFlags unaryInvalidTypeFlags = UnaryInvalidTypeFlags.NoError;
			if (!type.IsArray)
			{
				unaryInvalidTypeFlags |= scalarAcceptor(target, ref type);
			}
			return unaryInvalidTypeFlags;
		};
	}

	private static UnaryInvalidTypeFlags UnaryRecursiveTypeCheck(IAnalyzerTarget target, ref IDataType inputType, UnaryTypesStrategy strategy)
	{
		UnaryInvalidTypeFlags unaryInvalidTypeFlags = strategy.Verifier(target, ref inputType);
		if ((unaryInvalidTypeFlags & UnaryInvalidTypeFlags.InvalidType) != 0)
		{
			return unaryInvalidTypeFlags;
		}
		if (inputType.IsArray)
		{
			IDataType inputType2 = inputType.GetElementType();
			UnaryInvalidTypeFlags unaryInvalidTypeFlags2 = UnaryRecursiveTypeCheck(target, ref inputType2, strategy);
			if ((unaryInvalidTypeFlags2 & UnaryInvalidTypeFlags.InvalidType) == 0 && !inputType2.Equals(inputType.GetElementType()))
			{
				inputType = inputType2.MakeArrayOrScalar(inputType.GetArrayRank());
			}
			return unaryInvalidTypeFlags2;
		}
		if (inputType.IsNumeric())
		{
			return UnaryInvalidTypeFlags.NoError;
		}
		return UnaryInvalidTypeFlags.NoError;
	}

	internal static IDataType UnaryCorrectInputCalculateOutput(InternalTypePropagationVisitor callingVisitor, Terminal inputTerminal, UnaryTypesStrategy strategy)
	{
		IDataType inputType = inputTerminal.DataType;
		if (UnaryRecursiveTypeCheck(callingVisitor.Target, ref inputType, strategy) != UnaryInvalidTypeFlags.NoError)
		{
			SetTerminalDefaultType(inputTerminal);
			inputTerminal.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.TypeConflict);
		}
		else
		{
			inputTerminal.DataType = inputType;
		}
		return inputTerminal.DataType;
	}

	private static void NumericConversionCheck(InternalTypePropagationVisitor callingVisitor, Terminal inputTerminal, Terminal outputTerminal, IDataType desiredType)
	{
		IDataType typeToConvert = UnaryCorrectInputCalculateOutput(callingVisitor, inputTerminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
		outputTerminal.DataType = RecursiveConvert(typeToConvert, (IDataType t) => desiredType);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void UnaryMathAndLogicTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		Terminal terminal = primitive.Terminals.Find(Terminal.IsInput);
		Terminal terminal2 = primitive.Terminals.Find(Terminal.IsOutput);
		if (!callingVisitor.IsWiredWithSourcedWire(terminal))
		{
			SetTerminalDefaultType(terminal);
		}
		switch (primitive.ResourceId)
		{
		case 1815:
			SetAllTerminalsToDefault(primitive);
			break;
		case 1814:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericScalarTypeVerifier));
			terminal.DataType = RecursiveConvert(dataType, _FloatDemoterUnsigned);
			terminal2.DataType = BuiltinDataType.BooleanArray1D;
			break;
		}
		case 1049:
		case 1055:
		case 1057:
		case 1058:
		case 1075:
		case 1076:
		case 23059:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			terminal2.DataType = dataType;
			break;
		}
		case 1059:
		case 1060:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			dataType = (terminal.DataType = RecursiveConvert(dataType, _FloatPromoter));
			terminal2.DataType = dataType;
			break;
		}
		case 1150:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			dataType = RecursiveConvert(dataType, _FloatPromoter);
			MantissaAndExponentPrimitive mantissaAndExponentPrimitive = (MantissaAndExponentPrimitive)primitive;
			terminal.DataType = dataType;
			mantissaAndExponentPrimitive.MantissaTerminal.DataType = dataType;
			mantissaAndExponentPrimitive.ExponentTerminal.DataType = dataType;
			break;
		}
		case 1054:
		case 1069:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnarySignedArrayTypeVerifier));
			terminal2.DataType = dataType;
			break;
		}
		case 1064:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryBooleanNumericArrayTypeVerifier));
			IDataType dataType6 = (terminal.DataType = RecursiveConvert(dataType, _FloatDemoterUnsigned));
			terminal2.DataType = dataType6;
			break;
		}
		case 1167:
			terminal.DataType = BuiltinDataType.Boolean;
			terminal2.DataType = BuiltinDataType.Int16;
			break;
		case 1140:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.SByte);
			break;
		case 1141:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Int16);
			break;
		case 1142:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Int32);
			break;
		case 1155:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Int64);
			break;
		case 1143:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Byte);
			break;
		case 1144:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.UInt16);
			break;
		case 1145:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.UInt32);
			break;
		case 1156:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.UInt64);
			break;
		case 1146:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Single);
			break;
		case 1147:
			NumericConversionCheck(callingVisitor, terminal, terminal2, BuiltinDataType.Double);
			break;
		case 1200:
		case 1201:
		case 1202:
		case 1203:
		case 1204:
		case 1205:
		case 1206:
		case 1207:
		case 1208:
		case 1209:
		case 1210:
		case 1211:
		case 1212:
		case 1214:
		case 1215:
		case 1216:
		case 1217:
		case 1218:
		case 1219:
		case 1220:
		case 1221:
		case 1222:
		case 1223:
		case 1225:
		case 1227:
		case 23050:
		case 23051:
		case 23052:
		case 23053:
		case 23054:
		case 23055:
		case 23056:
		case 23057:
		case 23058:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			dataType = (terminal2.DataType = (terminal.DataType = RecursiveConvert(dataType, _FloatPromoter)));
			if (primitive.ResourceId == 1220)
			{
				primitive.Terminals.Last(Terminal.IsOutput).DataType = dataType;
			}
			break;
		}
		case 1170:
		{
			SplitNumberPrimitive splitNumberPrimitive = (SplitNumberPrimitive)primitive;
			UnaryTypeVerifier scalarAcceptor = delegate(IAnalyzerTarget target, ref IDataType type)
			{
				UnaryInvalidTypeFlags unaryInvalidTypeFlags = _UnaryStrictlyIntegerScalarTypeVerifier(target, ref type);
				if (unaryInvalidTypeFlags == UnaryInvalidTypeFlags.NoError && type.SizeOfNumericType() < 2)
				{
					unaryInvalidTypeFlags |= UnaryInvalidTypeFlags.InvalidType;
				}
				return unaryInvalidTypeFlags;
			};
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(GetArrayAcceptorFor(scalarAcceptor)));
			IDataType dataType2 = RecursiveConvert(dataType, (IDataType elementType) =>
			{
				int byteWidth = elementType.SizeOfNumericType() / 2;
				return GetUnsignedIntegerByWidth(byteWidth);
			});
			splitNumberPrimitive.HiOfXTerminal.DataType = dataType2;
			splitNumberPrimitive.LoOfXTerminal.DataType = dataType2;
			break;
		}
		case 1162:
		case 1163:
		{
			IDataType dataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryStrictlyIntegerArrayTypeVerifier));
			terminal2.DataType = dataType;
			break;
		}
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("A not implemented yet unary primitive found in type prop : " + primitive);
		}
	}

	internal static void CorrectUnconnectedBinaryTerminals(InternalTypePropagationVisitor callingVisitor, Terminal inputXTerminal, Terminal inputYTerminal, bool replaceUnconnectedWithOtherTerminalType)
	{
		CorrectUnconnectedBinaryTerminals(callingVisitor, inputXTerminal, inputYTerminal, replaceUnconnectedWithOtherTerminalType, replaceUnconnectedWithOtherTerminalType);
	}

	internal static void CorrectUnconnectedBinaryTerminals(InternalTypePropagationVisitor callingVisitor, Terminal inputXTerminal, Terminal inputYTerminal, bool replaceBadXWithY, bool replaceBadYWithX)
	{
		bool flag = callingVisitor.IsWiredWithSourcedWire(inputXTerminal);
		bool flag2 = callingVisitor.IsWiredWithSourcedWire(inputYTerminal);
		if (!flag && !flag2)
		{
			SetTerminalDefaultType(inputXTerminal);
			SetTerminalDefaultType(inputYTerminal);
		}
		else if (!flag)
		{
			if (replaceBadXWithY)
			{
				inputXTerminal.DataType = inputYTerminal.DataType;
			}
			else
			{
				SetTerminalDefaultType(inputXTerminal);
			}
		}
		else if (!flag2)
		{
			if (replaceBadYWithX)
			{
				inputYTerminal.DataType = inputXTerminal.DataType;
			}
			else
			{
				SetTerminalDefaultType(inputYTerminal);
			}
		}
	}

	internal static BinaryInvalidTypeFlags InvertFlags(BinaryInvalidTypeFlags flags)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = flags;
		binaryInvalidTypeFlags = (((flags & BinaryInvalidTypeFlags.InvalidY) == 0) ? (binaryInvalidTypeFlags & ~BinaryInvalidTypeFlags.InvalidX) : (binaryInvalidTypeFlags | BinaryInvalidTypeFlags.InvalidX));
		if ((flags & BinaryInvalidTypeFlags.InvalidX) != 0)
		{
			return binaryInvalidTypeFlags | BinaryInvalidTypeFlags.InvalidY;
		}
		return binaryInvalidTypeFlags & ~BinaryInvalidTypeFlags.InvalidY;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal static IDataType BinaryRecursiveWidenType(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY, BinaryTypesStrategy strategy, ref BinaryInvalidTypeFlags invalidFlags)
	{
		BinaryInvalidTypeFlags binaryInvalidTypeFlags = strategy.VerifyTypes(target, ref typeX, ref typeY);
		invalidFlags |= binaryInvalidTypeFlags;
		if ((invalidFlags & BinaryInvalidTypeFlags.InvalidX) != 0 && (invalidFlags & BinaryInvalidTypeFlags.InvalidY) != 0)
		{
			return BuiltinDataType.Void;
		}
		if ((binaryInvalidTypeFlags & BinaryInvalidTypeFlags.InvalidX) != 0)
		{
			return BinaryRecursiveWidenType(target, ref typeY, ref typeY, strategy, ref invalidFlags);
		}
		if ((binaryInvalidTypeFlags & BinaryInvalidTypeFlags.InvalidY) != 0)
		{
			return BinaryRecursiveWidenType(target, ref typeX, ref typeX, strategy, ref invalidFlags);
		}
		if ((binaryInvalidTypeFlags & BinaryInvalidTypeFlags.Incompatible) != 0)
		{
			BinaryInvalidTypeFlags invalidFlags2 = BinaryInvalidTypeFlags.NoError;
			IDataType result = BinaryRecursiveWidenType(target, ref typeX, ref typeX, strategy, ref invalidFlags2);
			if (invalidFlags2 == BinaryInvalidTypeFlags.NoError)
			{
				return result;
			}
			invalidFlags |= BinaryInvalidTypeFlags.InvalidX;
			return BinaryRecursiveWidenType(target, ref typeY, ref typeY, strategy, ref invalidFlags);
		}
		if ((typeX.IsClass && !typeX.IsArray && !typeX.Equals(BuiltinDataType.String)) || (typeY.IsClass && !typeY.IsArray && !typeY.Equals(BuiltinDataType.String)) || typeX.IsInterface || typeY.IsInterface)
		{
			IDataType dataType = InternalTypePropagationVisitor.Widen(typeX, typeY, out var widened);
			if (widened)
			{
				typeX = dataType;
				typeY = dataType;
				return dataType;
			}
		}
		if (typeX.IsArray && typeY.IsArray)
		{
			if (typeX.GetArrayRank() != typeY.GetArrayRank())
			{
				BinaryInvalidTypeFlags invalidFlags3 = BinaryInvalidTypeFlags.NoError;
				IDataType result2 = BinaryRecursiveWidenType(target, ref typeX, ref typeX, strategy, ref invalidFlags3);
				BinaryInvalidTypeFlags invalidFlags4 = BinaryInvalidTypeFlags.NoError;
				IDataType result3 = BinaryRecursiveWidenType(target, ref typeY, ref typeY, strategy, ref invalidFlags4);
				if (invalidFlags3 != BinaryInvalidTypeFlags.NoError && invalidFlags4 != BinaryInvalidTypeFlags.NoError)
				{
					invalidFlags |= BinaryInvalidTypeFlags.InvalidX | BinaryInvalidTypeFlags.InvalidY;
					return BuiltinDataType.Void;
				}
				if (invalidFlags4 != BinaryInvalidTypeFlags.NoError)
				{
					invalidFlags |= BinaryInvalidTypeFlags.InvalidY;
					return result2;
				}
				if (invalidFlags3 != BinaryInvalidTypeFlags.NoError)
				{
					invalidFlags |= BinaryInvalidTypeFlags.InvalidX;
					return result3;
				}
				invalidFlags |= BinaryInvalidTypeFlags.Incompatible;
				return result2;
			}
			BinaryInvalidTypeFlags invalidFlags5 = BinaryInvalidTypeFlags.NoError;
			IDataType typeX2 = typeX.GetElementType();
			IDataType typeY2 = typeY.GetElementType();
			IDataType dataType2 = BinaryRecursiveWidenType(target, ref typeX2, ref typeY2, strategy, ref invalidFlags5);
			invalidFlags |= invalidFlags5;
			if ((invalidFlags & BinaryInvalidTypeFlags.InvalidX) != 0 && (invalidFlags & BinaryInvalidTypeFlags.InvalidY) != 0)
			{
				return dataType2;
			}
			if (!typeX2.Equals(typeX.GetElementType()))
			{
				typeX = typeX2.MakeArrayOrScalar(typeX.GetArrayRank());
			}
			if (!typeY2.Equals(typeY.GetElementType()))
			{
				typeY = typeY2.MakeArrayOrScalar(typeY.GetArrayRank());
			}
			return dataType2.MakeArrayOrScalar(typeX.GetArrayRank());
		}
		if (typeX.IsArray || typeY.IsArray)
		{
			bool flag = false;
			int num = -1;
			IDataType typeX3 = typeX;
			IDataType typeY3 = typeY;
			if (typeX.IsArray)
			{
				flag = true;
				typeX3 = typeX.GetElementType();
				num = typeX.GetArrayRank();
			}
			else
			{
				flag = false;
				typeY3 = typeY.GetElementType();
				num = typeY.GetArrayRank();
			}
			BinaryInvalidTypeFlags invalidFlags6 = BinaryInvalidTypeFlags.NoError;
			IDataType dataType3 = BinaryRecursiveWidenType(target, ref typeX3, ref typeY3, strategy, ref invalidFlags6);
			invalidFlags |= invalidFlags6;
			if ((invalidFlags & BinaryInvalidTypeFlags.InvalidX) != 0 && (invalidFlags & BinaryInvalidTypeFlags.InvalidY) != 0)
			{
				return dataType3;
			}
			if ((flag && (invalidFlags & BinaryInvalidTypeFlags.InvalidY) != 0) || (!flag && (invalidFlags & BinaryInvalidTypeFlags.InvalidX) != 0) || (flag && (invalidFlags & BinaryInvalidTypeFlags.Incompatible) != 0))
			{
				return dataType3.MakeArrayOrScalar(num);
			}
			if (invalidFlags != BinaryInvalidTypeFlags.NoError)
			{
				return dataType3;
			}
			if (flag)
			{
				if (!typeX.GetElementType().Equals(typeX3))
				{
					typeX = typeX3.MakeArrayOrScalar(num);
				}
				if (!typeY.Equals(typeY3))
				{
					typeY = typeY3;
				}
			}
			else
			{
				if (!typeY.GetElementType().Equals(typeY3))
				{
					typeY = typeY3.MakeArrayOrScalar(num);
				}
				if (!typeX.Equals(typeX3))
				{
					typeX = typeX3;
				}
			}
			return dataType3.MakeArrayOrScalar(num);
		}
		if (typeX.IsNumeric() && typeY.IsNumeric())
		{
			BinaryInvalidTypeFlags invalidFlags7 = BinaryInvalidTypeFlags.NoError;
			IDataType result4 = strategy.MergeNumericTypes(ref typeX, ref typeY, out invalidFlags7);
			invalidFlags |= invalidFlags7;
			return result4;
		}
		if (typeX.Equals(typeY))
		{
			return typeX;
		}
		IDataType dataType4 = InternalTypePropagationVisitor.Widen(typeX, typeY, out var widened2);
		if (widened2)
		{
			typeX = dataType4;
			typeY = dataType4;
			return dataType4;
		}
		invalidFlags |= BinaryInvalidTypeFlags.Incompatible;
		return typeX;
	}

	internal static IDataType BinaryCorrectInputsCalculateOutput(InternalTypePropagationVisitor callingVisitor, Terminal terminalX, Terminal terminalY, BinaryTypesStrategy strategy)
	{
		CorrectUnconnectedBinaryTerminals(callingVisitor, terminalX, terminalY, strategy.ReplaceBadTypeWithOtherTerminal);
		BinaryInvalidTypeFlags invalidFlags = BinaryInvalidTypeFlags.NoError;
		IDataType typeX = terminalX.DataType;
		IDataType typeY = terminalY.DataType;
		bool flag = typeX.IsEphemeral();
		bool flag2 = typeY.IsEphemeral();
		IDataType dataType = BinaryRecursiveWidenType(callingVisitor.Target, ref typeX, ref typeY, strategy, ref invalidFlags);
		bool flag3 = (invalidFlags & BinaryInvalidTypeFlags.InvalidX) != 0;
		bool flag4 = (invalidFlags & BinaryInvalidTypeFlags.InvalidY) != 0;
		bool flag5 = (invalidFlags & BinaryInvalidTypeFlags.Incompatible) != 0;
		if (flag3 && callingVisitor.IsWiredWithSourcedWire(terminalX))
		{
			terminalX.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.TypeConflict);
		}
		if ((flag4 || flag5) && callingVisitor.IsWiredWithSourcedWire(terminalY))
		{
			terminalY.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.TypeConflict);
		}
		if (flag3 && flag4)
		{
			SetTerminalDefaultType(terminalX);
			SetTerminalDefaultType(terminalY);
			BinaryInvalidTypeFlags invalidFlags2 = BinaryInvalidTypeFlags.NoError;
			typeX = terminalX.DataType;
			typeY = terminalY.DataType;
			dataType = BinaryRecursiveWidenType(callingVisitor.Target, ref typeX, ref typeY, strategy, ref invalidFlags2);
		}
		else if (strategy.ReplaceBadTypeWithOtherTerminal)
		{
			terminalX.DataType = (flag3 ? typeY : typeX);
			terminalY.DataType = ((flag4 || (!flag3 && flag5)) ? typeX : typeY);
		}
		else
		{
			if (flag3)
			{
				SetTerminalDefaultType(terminalX);
			}
			else
			{
				terminalX.DataType = typeX;
				if (flag4 || flag5)
				{
					SetTerminalDefaultType(terminalY);
				}
				else
				{
					terminalY.DataType = typeY;
				}
			}
			if (invalidFlags != BinaryInvalidTypeFlags.NoError)
			{
				BinaryInvalidTypeFlags invalidFlags3 = BinaryInvalidTypeFlags.NoError;
				typeX = terminalX.DataType;
				typeY = terminalY.DataType;
				dataType = BinaryRecursiveWidenType(callingVisitor.Target, ref typeX, ref typeY, strategy, ref invalidFlags3);
			}
		}
		if (flag && flag2)
		{
			dataType = EphemeralDataType.MakeEphemeral(dataType);
		}
		return dataType;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void NaryMathAndLogicTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		int num = primitive.Terminals.FindIndex(0, Terminal.IsInput);
		int index = primitive.Terminals.FindIndex(num + 1, Terminal.IsInput);
		Terminal terminal = primitive.Terminals[index];
		Terminal terminal2 = primitive.Terminals[num];
		Terminal terminal3 = primitive.Terminals.Find(Terminal.IsOutput);
		switch (primitive.ResourceId)
		{
		case 1050:
		case 1051:
		case 1052:
			terminal3.DataType = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			break;
		case 1053:
		{
			IDataType typeToConvert3 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			terminal3.DataType = RecursiveConvert(typeToConvert3, _FloatPromoter);
			terminal.DataType = RecursiveConvert(terminal.DataType, _FloatPromoter);
			terminal2.DataType = RecursiveConvert(terminal2.DataType, _FloatPromoter);
			break;
		}
		case 1056:
		{
			IDataType dataType2 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			QuotientAndRemainderPrimitive quotientAndRemainderPrimitive = (QuotientAndRemainderPrimitive)primitive;
			quotientAndRemainderPrimitive.QuotientTerminal.DataType = dataType2;
			quotientAndRemainderPrimitive.RemainderTerminal.DataType = dataType2;
			break;
		}
		case 1074:
		{
			IDataType dataType3 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _TakeTypeYNumericTypeMerger, replaceBadTypeWithOtherTerminal: false));
			terminal.DataType = RecursiveConvert(terminal.DataType, _To32BitIntegerDemoter);
			terminal3.DataType = dataType3;
			break;
		}
		case 1061:
		case 1062:
		case 1063:
		case 1071:
		case 1072:
		case 1073:
		case 1080:
		{
			IDataType typeToConvert5 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryBooleanNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			terminal.DataType = RecursiveConvert(terminal.DataType, _FloatDemoterUnsigned);
			terminal3.DataType = RecursiveConvert(typeToConvert5, _FloatDemoterUnsigned);
			terminal2.DataType = RecursiveConvert(terminal2.DataType, _FloatDemoterUnsigned);
			break;
		}
		case 1213:
		case 1224:
		case 1228:
		case 23062:
		{
			IDataType typeToConvert4 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			terminal3.DataType = RecursiveConvert(typeToConvert4, _FloatPromoter);
			terminal.DataType = RecursiveConvert(terminal.DataType, _FloatPromoter);
			terminal2.DataType = RecursiveConvert(terminal2.DataType, _FloatPromoter);
			break;
		}
		case 1171:
		{
			BinaryTypeVerifier typeVerifier = delegate(IAnalyzerTarget target, ref IDataType typeX, ref IDataType typeY)
			{
				BinaryInvalidTypeFlags binaryInvalidTypeFlags = _BinaryStrictlyIntegerArrayTypeVerifier(target, ref typeX, ref typeY);
				if (!binaryInvalidTypeFlags.HasFlag(BinaryInvalidTypeFlags.InvalidX) && !typeX.IsArray && typeX.SizeOfNumericType() > 4)
				{
					binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidX;
				}
				if (!binaryInvalidTypeFlags.HasFlag(BinaryInvalidTypeFlags.InvalidY) && !typeY.IsArray && typeY.SizeOfNumericType() > 4)
				{
					binaryInvalidTypeFlags |= BinaryInvalidTypeFlags.InvalidY;
				}
				return binaryInvalidTypeFlags;
			};
			NumericTypeMerger numericMerger = delegate(ref IDataType typeX, ref IDataType typeY, out BinaryInvalidTypeFlags invalidFlags)
			{
				invalidFlags = BinaryInvalidTypeFlags.NoError;
				IDataType type = InternalTypePropagationVisitor.Widen(typeX, typeY);
				int byteWidth = type.SizeOfNumericType() * 2;
				return GetUnsignedIntegerByWidth(byteWidth);
			};
			IDataType dataType = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal, terminal2, new BinaryTypesStrategy(typeVerifier, numericMerger));
			terminal3.DataType = dataType;
			break;
		}
		case 1081:
		case 1082:
		{
			Terminal terminal6 = terminal2;
			Terminal terminal7 = terminal;
			IDataType typeToConvert2 = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal7, terminal6, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _TakeTypeYNumericTypeMerger, replaceBadTypeWithOtherTerminal: false));
			terminal3.DataType = RecursiveConvert(typeToConvert2, _FloatDemoterUnsigned);
			terminal6.DataType = RecursiveConvert(terminal6.DataType, _FloatDemoterUnsigned);
			terminal7.DataType = RecursiveConvert(terminal7.DataType, _To32BitIntegerDemoter);
			break;
		}
		case 1606:
		case 1607:
		{
			CorrectUnconnectedBinaryTerminals(callingVisitor, terminal, terminal2, replaceUnconnectedWithOtherTerminalType: false);
			int num2 = primitive.Terminals.FindIndex(0, Terminal.IsOutput);
			int index2 = primitive.Terminals.FindIndex(num2 + 1, Terminal.IsOutput);
			Terminal terminal4 = primitive.Terminals[num2];
			Terminal terminal5 = primitive.Terminals[index2];
			IDataType typeToConvert = UnaryCorrectInputCalculateOutput(callingVisitor, terminal2, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			terminal2.DataType = RecursiveConvert(typeToConvert, _FloatDemoterUnsigned);
			terminal4.DataType = terminal2.DataType;
			terminal.DataType = BuiltinDataType.Boolean;
			terminal5.DataType = BuiltinDataType.Boolean;
			break;
		}
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("Unknown (binary) primitive in type prop : " + primitive);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void ComparisonTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		Terminal terminal = primitive.Terminals.Find(Terminal.IsInput);
		Terminal terminal2 = primitive.Terminals.Find(Terminal.IsOutput);
		foreach (Terminal terminal3 in primitive.Terminals)
		{
			if (Terminal.IsInput(terminal3) && !callingVisitor.IsWiredWithSourcedWire(terminal3))
			{
				SetTerminalDefaultType(terminal3);
			}
		}
		switch (primitive.ResourceId)
		{
		case 1113:
		case 1114:
		case 1115:
		case 1116:
		case 1117:
		case 1118:
		{
			IDataType typeToConvert2 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
			IDataType dataType4 = RecursiveConvert(typeToConvert2, (IDataType t) => BuiltinDataType.Boolean);
			terminal2.DataType = dataType4;
			break;
		}
		case 1102:
		case 1105:
		{
			IHasCompareAggregatesProperty hasCompareAggregatesProperty2 = (IHasCompareAggregatesProperty)primitive;
			BinaryComparisonTypeProp(callingVisitor, primitive, hasCompareAggregatesProperty2.CompareAggregates, compareEquality: true);
			break;
		}
		case 1103:
		case 1104:
		case 1110:
		case 1111:
		{
			IHasCompareAggregatesProperty hasCompareAggregatesProperty = (IHasCompareAggregatesProperty)primitive;
			BinaryComparisonTypeProp(callingVisitor, primitive, hasCompareAggregatesProperty.CompareAggregates, compareEquality: false);
			break;
		}
		case 1108:
		{
			MaxAndMinPrimitive maxAndMinPrimitive = (MaxAndMinPrimitive)primitive;
			IDataType dataType10 = BinaryComparisonTypeProp(callingVisitor, primitive, maxAndMinPrimitive.CompareAggregates, compareEquality: false);
			maxAndMinPrimitive.MaxTerminal.DataType = dataType10;
			maxAndMinPrimitive.MinTerminal.DataType = dataType10;
			break;
		}
		case 1516:
		{
			SelectPrimitive selectPrimitive = (SelectPrimitive)primitive;
			Terminal tTerminal = selectPrimitive.TTerminal;
			Terminal fTerminal = selectPrimitive.FTerminal;
			bool flag = callingVisitor.IsWiredWithSourcedWire(tTerminal);
			bool flag2 = callingVisitor.IsWiredWithSourcedWire(fTerminal);
			if (flag2 && !flag)
			{
				tTerminal.DataType = fTerminal.DataType;
			}
			else if (flag && !flag2)
			{
				fTerminal.DataType = tTerminal.DataType;
			}
			IDataType dataType7 = BinaryCorrectInputsCalculateOutput(callingVisitor, tTerminal, fTerminal, new BinaryTypesStrategy(_BinaryAllSameStructureTypeVerifier, _BasicNumericTypeMerger));
			IDataType dataType8 = selectPrimitive.STerminal.DataType;
			if (dataType8.IsArray)
			{
				if (dataType7.IsArray)
				{
					dataType8 = BuiltinDataType.Boolean.MakeArrayOrScalar(dataType7.GetArrayRank());
				}
				else
				{
					dataType8 = BuiltinDataType.Boolean.MakeArrayOrScalar(dataType8.GetArrayRank());
					dataType7 = dataType7.MakeArrayOrScalar(dataType8.GetArrayRank());
				}
			}
			else
			{
				dataType8 = BuiltinDataType.Boolean;
			}
			selectPrimitive.STerminal.DataType = dataType8;
			selectPrimitive.SelectTrueOrFalseTerminal.DataType = dataType7;
			break;
		}
		case 1128:
		{
			IDataType dataType2 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryFloatingPointArrayTypeVerifier));
			IDataType dataType3 = RecursiveConvert(dataType2, (IDataType t) => BuiltinDataType.Boolean);
			terminal.DataType = dataType2;
			terminal2.DataType = dataType3;
			break;
		}
		case 1119:
		case 1123:
		case 1124:
		case 1125:
		case 1129:
		{
			IDataType typeToConvert3 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryStringNumericArrayTypeVerifier));
			IDataType dataType9 = RecursiveConvert(typeToConvert3, (IDataType t) => BuiltinDataType.Boolean);
			terminal2.DataType = dataType9;
			break;
		}
		case 1127:
		{
			InRangeAndCoercePrimitive inRangeAndCoercePrimitive = (InRangeAndCoercePrimitive)primitive;
			IDataType dataType5 = BinaryCorrectInputsCalculateOutput(callingVisitor, inRangeAndCoercePrimitive.LowerLimitTerminal, inRangeAndCoercePrimitive.UpperLimitTerminal, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			dataType5 = BinaryCorrectInputsCalculateOutput(callingVisitor, inRangeAndCoercePrimitive.LowerLimitTerminal, inRangeAndCoercePrimitive.XTerminal, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			dataType5 = BinaryCorrectInputsCalculateOutput(callingVisitor, inRangeAndCoercePrimitive.UpperLimitTerminal, inRangeAndCoercePrimitive.XTerminal, new BinaryTypesStrategy(_BinaryNumericArrayTypeVerifier, _BasicNumericTypeMerger));
			IDataType dataType6 = RecursiveConvert(dataType5, (IDataType t) => BuiltinDataType.Boolean);
			if (inRangeAndCoercePrimitive.CompareAggregates)
			{
				if (!inRangeAndCoercePrimitive.XTerminal.DataType.IsArray)
				{
					dataType5 = inRangeAndCoercePrimitive.XTerminal.DataType.MakeArrayDataType();
					inRangeAndCoercePrimitive.XTerminal.DataType = dataType5;
				}
				if (!inRangeAndCoercePrimitive.LowerLimitTerminal.DataType.IsArray)
				{
					inRangeAndCoercePrimitive.LowerLimitTerminal.DataType = inRangeAndCoercePrimitive.LowerLimitTerminal.DataType.MakeArrayDataType();
				}
				if (!inRangeAndCoercePrimitive.UpperLimitTerminal.DataType.IsArray)
				{
					inRangeAndCoercePrimitive.UpperLimitTerminal.DataType = inRangeAndCoercePrimitive.UpperLimitTerminal.DataType.MakeArrayDataType();
				}
				inRangeAndCoercePrimitive.IsInRangeTerminal.DataType = BuiltinDataType.Boolean;
			}
			else
			{
				inRangeAndCoercePrimitive.IsInRangeTerminal.DataType = dataType6;
			}
			inRangeAndCoercePrimitive.CoercedOfXTerminal.DataType = dataType5;
			break;
		}
		case 1112:
		{
			IDataType typeToConvert = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryStringArrayTypeVerifier));
			IDataType dataType = RecursiveConvert(typeToConvert, (IDataType t) => BuiltinDataType.Boolean);
			terminal2.DataType = dataType;
			break;
		}
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("A not implemented yet Comparison primitive found in type prop : " + primitive);
		}
	}

	private static IDataType BinaryComparisonTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive, bool compareAsAggregate, bool compareEquality)
	{
		Terminal terminal = primitive.Terminals.Find(Terminal.IsOutput);
		Terminal terminal2 = primitive.Terminals.Find(Terminal.IsInput);
		int index = primitive.Terminals.FindIndex(terminal2.Index + 1, Terminal.IsInput);
		Terminal terminal3 = primitive.Terminals[index];
		BinaryTypeVerifier typeVerifier;
		if (compareAsAggregate)
		{
			typeVerifier = _BinaryAllSameStructureTypeVerifier;
		}
		else
		{
			typeVerifier = (compareEquality ? _BinaryNonVoidTypeVerifier : _BinaryComparableArrayTypeVerifier);
		}
		IDataType dataType = BinaryCorrectInputsCalculateOutput(callingVisitor, terminal3, terminal2, new BinaryTypesStrategy(typeVerifier, _BasicNumericTypeMerger));
		if (!compareEquality)
		{
			bool flag = RecursiveVerifier(callingVisitor.Target, dataType, _UnaryComparableArrayTypeVerifier);
			SemanticUserMessageCollection semanticUserMessages = terminal3.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer);
			SemanticUserMessageCollection semanticUserMessages2 = terminal2.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer);
			if (!flag || semanticUserMessages.AreAnyMessagesSet(SemanticUserMessageCategory.TypeOrSemantic) || semanticUserMessages2.AreAnyMessagesSet(SemanticUserMessageCategory.TypeOrSemantic))
			{
				primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(ComparisonPrimitivesUserMessages.NotComparableError);
				semanticUserMessages.ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
				semanticUserMessages2.ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
			}
		}
		IDataType dataType2 = BuiltinDataType.Boolean;
		if (!compareAsAggregate)
		{
			TypeConverter converter = (IDataType t) => BuiltinDataType.Boolean;
			dataType2 = RecursiveConvert(dataType, converter);
		}
		terminal.DataType = dataType2;
		return dataType;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void StringTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		Terminal inputTerminal = primitive.Terminals.Find(Terminal.IsInput);
		Terminal terminal = primitive.Terminals.Find(Terminal.IsOutput);
		foreach (Terminal terminal3 in primitive.Terminals)
		{
			if (Terminal.IsInput(terminal3) && !callingVisitor.IsWiredWithSourcedWire(terminal3))
			{
				SetTerminalDefaultType(terminal3);
			}
		}
		switch (primitive.ResourceId)
		{
		case 1503:
		case 1535:
		case 3913:
		case 3914:
			SetAllTerminalsToDefault(primitive);
			break;
		case 1502:
		{
			IDataType typeToConvert2 = UnaryCorrectInputCalculateOutput(callingVisitor, inputTerminal, new UnaryTypesStrategy(_UnaryStringArrayTypeVerifier));
			IDataType dataType = RecursiveConvert(typeToConvert2, (IDataType t) => BuiltinDataType.Int32);
			terminal.DataType = dataType;
			break;
		}
		case 1188:
		case 1189:
		case 1536:
		case 1537:
		{
			IDataType dataType2 = UnaryCorrectInputCalculateOutput(callingVisitor, inputTerminal, new UnaryTypesStrategy(_UnaryStringArrayTypeVerifier));
			terminal.DataType = dataType2;
			break;
		}
		case 1534:
		{
			ScanValuePrimitive scanValuePrimitive = (ScanValuePrimitive)primitive;
			SetTerminalDefaultType(scanValuePrimitive.StringTerminal);
			SetTerminalDefaultType(scanValuePrimitive.FormatStringTerminal);
			SetTerminalDefaultType(scanValuePrimitive.OutputStringTerminal);
			Terminal defaultTerminal = scanValuePrimitive.DefaultTerminal;
			if (callingVisitor.IsWiredWithSourcedWire(defaultTerminal))
			{
				IDataType dataType3 = defaultTerminal.DataType;
				if (!dataType3.Equals(BuiltinDataType.String) && !dataType3.Equals(BuiltinDataType.Boolean) && !dataType3.IsNumeric())
				{
					MethodInfo method = dataType3.CompiledType.GetMethod("TryParse", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
					{
						typeof(string),
						dataType3.CompiledType.MakeByRefType()
					}, null);
					if ((object)method == null)
					{
						defaultTerminal.DataType = BuiltinDataType.Double;
						defaultTerminal.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.TypeConflict);
					}
				}
			}
			scanValuePrimitive.ValueTerminal.DataType = defaultTerminal.DataType;
			break;
		}
		case 1164:
		{
			FlattenToStringPrimitive flattenToStringPrimitive = (FlattenToStringPrimitive)primitive;
			foreach (Terminal terminal4 in primitive.Terminals)
			{
				if (terminal4 != flattenToStringPrimitive.AnythingTerminal && terminal4 != flattenToStringPrimitive.ByteOrderTerminal)
				{
					SetTerminalDefaultType(terminal4);
				}
			}
			flattenToStringPrimitive.ByteOrderTerminal.DataType = BuiltinDataType.Int16;
			break;
		}
		case 1165:
		{
			UnflattenFromStringPrimitive unflattenFromStringPrimitive = (UnflattenFromStringPrimitive)primitive;
			SetTerminalDefaultType(unflattenFromStringPrimitive.BinaryStringTerminal);
			SetTerminalDefaultType(unflattenFromStringPrimitive.ErrorInTerminal);
			SetTerminalDefaultType(unflattenFromStringPrimitive.ErrorOutTerminal);
			SetTerminalDefaultType(unflattenFromStringPrimitive.IsDataIncludesArrayOrStringSizeTerminal);
			SetTerminalDefaultType(unflattenFromStringPrimitive.RestOfTheBinaryStringTerminal);
			unflattenFromStringPrimitive.ByteOrderTerminal.DataType = BuiltinDataType.Int16;
			unflattenFromStringPrimitive.ValueTerminal.DataType = unflattenFromStringPrimitive.TypeTerminal.DataType;
			break;
		}
		case 1608:
		case 1609:
			SetAllTerminalsToDefault(primitive);
			break;
		case 1180:
			terminal.DataType = SimpleNumberToStringHelper(callingVisitor, primitive, 0, _FloatDemoter64);
			break;
		case 1181:
			terminal.DataType = SimpleNumberToStringHelper(callingVisitor, primitive, 0, _FloatDemoter64);
			break;
		case 1182:
			terminal.DataType = SimpleNumberToStringHelper(callingVisitor, primitive, 0, _FloatUInt64Demoter64);
			break;
		case 1183:
		case 1505:
		case 1506:
			terminal.DataType = ExtendedNumberToStringHelper(callingVisitor, primitive);
			break;
		case 1184:
		case 1185:
		case 1186:
		case 1187:
		{
			int num = 0;
			if (primitive.ResourceId == 1187)
			{
				num = primitive.Terminals.FindIndex(0, Terminal.IsInput);
				Terminal terminalDefaultType = primitive.Terminals[num];
				SetTerminalDefaultType(terminalDefaultType);
			}
			int num2 = primitive.Terminals.FindIndex(num + 1, Terminal.IsInput);
			int num3 = primitive.Terminals.FindIndex(num2 + 1, Terminal.IsInput);
			int index = primitive.Terminals.FindIndex(num3 + 1, Terminal.IsInput);
			int num4 = primitive.Terminals.FindIndex(0, Terminal.IsOutput);
			int index2 = primitive.Terminals.FindIndex(num4 + 1, Terminal.IsOutput);
			Terminal inputTerminal2 = primitive.Terminals[index];
			Terminal terminalDefaultType2 = primitive.Terminals[num3];
			Terminal inputTerminal3 = primitive.Terminals[num2];
			Terminal terminalDefaultType3 = primitive.Terminals[index2];
			Terminal terminal2 = primitive.Terminals[num4];
			IDataType typeToConvert = UnaryCorrectInputCalculateOutput(callingVisitor, inputTerminal2, new UnaryTypesStrategy(_UnaryStringArrayTypeVerifier));
			SetTerminalDefaultType(terminalDefaultType2);
			IDataType correctedOutputType = UnaryCorrectInputCalculateOutput(callingVisitor, inputTerminal3, new UnaryTypesStrategy(_UnaryNumericScalarTypeVerifier));
			terminal2.DataType = RecursiveConvert(typeToConvert, (IDataType t) => correctedOutputType);
			SetTerminalDefaultType(terminalDefaultType3);
			break;
		}
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("A not implemented yet String primitive found in type prop : " + primitive);
		}
	}

	private static IDataType SimpleNumberToStringHelper(InternalTypePropagationVisitor callingVisitor, Primitive primitive, int firstIndex, TypeConverter converter)
	{
		int num = primitive.Terminals.FindIndex(firstIndex, Terminal.IsInput);
		int index = primitive.Terminals.FindIndex(num + 1, Terminal.IsInput);
		IDataType typeToConvert = UnaryCorrectInputCalculateOutput(callingVisitor, primitive.Terminals[index], new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier));
		if (converter != null)
		{
			primitive.Terminals[index].DataType = RecursiveConvert(typeToConvert, converter);
		}
		SetTerminalDefaultType(primitive.Terminals[num]);
		return RecursiveConvert(typeToConvert, (IDataType t) => BuiltinDataType.String);
	}

	private static IDataType ExtendedNumberToStringHelper(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		int num = primitive.Terminals.FindIndex(0, Terminal.IsInput);
		int num2 = primitive.Terminals.FindIndex(num + 1, Terminal.IsInput);
		SetTerminalDefaultType(primitive.Terminals[num]);
		SetTerminalDefaultType(primitive.Terminals[num2]);
		return SimpleNumberToStringHelper(callingVisitor, primitive, num2 + 1, null);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void ArrayTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		Terminal terminal = primitive.Terminals.Last(Terminal.IsInput);
		if (primitive.ResourceId == 1906)
		{
			terminal = primitive.Terminals.First(Terminal.IsInput);
		}
		Terminal terminal2 = primitive.Terminals.Last(Terminal.IsOutput);
		if (!callingVisitor.IsWiredWithSourcedWire(terminal))
		{
			SetTerminalDefaultType(terminal);
		}
		else if (!terminal.DataType.IsArray)
		{
			terminal.DataType = terminal.DataType.MakeArrayOrScalar(1);
		}
		switch (primitive.ResourceId)
		{
		case 1809:
		{
			ArraySizePrimitive arraySizePrimitive = (ArraySizePrimitive)primitive;
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, arraySizePrimitive.ArrayTerminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
			arraySizePrimitive.ArrayTerminal.DataType = dataType5;
			if (dataType5.GetArrayRank() > 1)
			{
				arraySizePrimitive.SizeTerminal.DataType = BuiltinDataType.Int32Array1D;
			}
			else
			{
				arraySizePrimitive.SizeTerminal.DataType = BuiltinDataType.Int32;
			}
			break;
		}
		case 1903:
		case 1904:
		{
			IDataType dataType5 = (terminal.DataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier)));
			terminal2.DataType = dataType5.GetElementType();
			break;
		}
		case 1910:
		case 1911:
		{
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryBooleanNumericArrayTypeVerifier));
			dataType5 = (terminal.DataType = RecursiveConvert(dataType5, _FloatDemoterUnsigned));
			terminal2.DataType = dataType5.GetElementType();
			break;
		}
		case 1900:
		{
			terminal.DataType = _ArrayDemoterTo1D(terminal.DataType);
			IDataType dataType5 = (terminal.DataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier)));
			terminal2.DataType = dataType5;
			break;
		}
		case 23063:
		{
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
			terminal.DataType = dataType5;
			terminal2.DataType = BuiltinDataType.Boolean;
			break;
		}
		case 1908:
		{
			Split1DArrayPrimitive split1DArrayPrimitive = (Split1DArrayPrimitive)primitive;
			split1DArrayPrimitive.ArrayTerminal.DataType = _ArrayDemoterTo1D(split1DArrayPrimitive.ArrayTerminal.DataType);
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, split1DArrayPrimitive.ArrayTerminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
			split1DArrayPrimitive.ArrayTerminal.DataType = dataType5;
			split1DArrayPrimitive.FirstSubarrayTerminal.DataType = dataType5;
			split1DArrayPrimitive.SecondSubarrayTerminal.DataType = dataType5;
			split1DArrayPrimitive.IndexTerminal.DataType = BuiltinDataType.Int32;
			break;
		}
		case 1905:
		{
			Interpolate1DArrayPrimitive interpolate1DArrayPrimitive = (Interpolate1DArrayPrimitive)primitive;
			IDataType dataType8 = interpolate1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType;
			IDataType dataType9;
			IDataType dataType10;
			if (dataType8.GetElementType() == BuiltinDataType.FromType(typeof(Point)))
			{
				dataType9 = _ArrayDemoterTo1D(interpolate1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType);
				dataType10 = BuiltinDataType.Double;
			}
			else
			{
				dataType9 = _ArrayDemoterTo1D(UnaryCorrectInputCalculateOutput(callingVisitor, interpolate1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier)));
				dataType10 = RecursiveConvert(dataType9.GetElementType(), _FloatPromoter);
				if (interpolate1DArrayPrimitive.FractionalIndexOrXTerminal.DataType.IsNumeric())
				{
					dataType10 = InternalTypePropagationVisitor.Widen(dataType10, interpolate1DArrayPrimitive.FractionalIndexOrXTerminal.DataType);
				}
			}
			interpolate1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType = dataType9;
			interpolate1DArrayPrimitive.FractionalIndexOrXTerminal.DataType = dataType10;
			interpolate1DArrayPrimitive.YValueTerminal.DataType = dataType10;
			break;
		}
		case 1901:
		{
			Search1DArrayPrimitive search1DArrayPrimitive = (Search1DArrayPrimitive)primitive;
			if (callingVisitor.IsWiredWithSourcedWire(search1DArrayPrimitive.OneDArrayTerminal) || !callingVisitor.IsWiredWithSourcedWire(search1DArrayPrimitive.ElementTerminal))
			{
				search1DArrayPrimitive.OneDArrayTerminal.DataType = _ArrayDemoterTo1D(search1DArrayPrimitive.OneDArrayTerminal.DataType);
				IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, search1DArrayPrimitive.OneDArrayTerminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
				search1DArrayPrimitive.OneDArrayTerminal.DataType = dataType5;
				search1DArrayPrimitive.ElementTerminal.DataType = dataType5.GetElementType();
			}
			else
			{
				IDataType dataType12 = UnaryCorrectInputCalculateOutput(callingVisitor, search1DArrayPrimitive.ElementTerminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
				if (dataType12.IsArray)
				{
					dataType12 = dataType12.GetElementType();
				}
				search1DArrayPrimitive.OneDArrayTerminal.DataType = dataType12.MakeArrayDataType();
				search1DArrayPrimitive.ElementTerminal.DataType = dataType12;
			}
			search1DArrayPrimitive.StartIndexTerminal.DataType = BuiltinDataType.Int32;
			search1DArrayPrimitive.IndexOfElementTerminal.DataType = BuiltinDataType.Int32;
			break;
		}
		case 1120:
		{
			IDataType dataType13 = terminal.DataType;
			if (InternalTypePropagationVisitor.ContainsVoid(dataType13))
			{
				SetTerminalDefaultType(terminal);
				dataType13 = terminal.DataType;
			}
			else
			{
				dataType13 = _ArrayDemoterTo1D(dataType13);
			}
			if (!RecursiveVerifier(callingVisitor.Target, dataType13, _UnaryComparableArrayTypeVerifier))
			{
				primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(ComparisonPrimitivesUserMessages.NotComparableError);
			}
			terminal.DataType = dataType13;
			terminal2.DataType = dataType13;
			break;
		}
		case 1906:
		{
			Rotate1DArrayPrimitive rotate1DArrayPrimitive = (Rotate1DArrayPrimitive)primitive;
			rotate1DArrayPrimitive.InputArrayTerminal.DataType = _ArrayDemoterTo1D(rotate1DArrayPrimitive.InputArrayTerminal.DataType);
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, rotate1DArrayPrimitive.InputArrayTerminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
			rotate1DArrayPrimitive.InputArrayTerminal.DataType = dataType5;
			rotate1DArrayPrimitive.OutputArrayTerminal.DataType = dataType5;
			rotate1DArrayPrimitive.NTerminal.DataType = BuiltinDataType.Int32;
			break;
		}
		case 1907:
		{
			ArrayMaxAndMinPrimitive arrayMaxAndMinPrimitive = (ArrayMaxAndMinPrimitive)primitive;
			IDataType dataType5 = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryComparableArrayTypeVerifier));
			arrayMaxAndMinPrimitive.ArrayTerminal.DataType = dataType5;
			arrayMaxAndMinPrimitive.MaxValueTerminal.DataType = dataType5.GetElementType();
			arrayMaxAndMinPrimitive.MinValueTerminal.DataType = dataType5.GetElementType();
			if (dataType5.IsArray && dataType5.GetArrayRank() > 1)
			{
				arrayMaxAndMinPrimitive.MaxIndexTerminal.DataType = BuiltinDataType.Int32Array1D;
				arrayMaxAndMinPrimitive.MinIndexTerminal.DataType = BuiltinDataType.Int32Array1D;
			}
			else
			{
				arrayMaxAndMinPrimitive.MaxIndexTerminal.DataType = BuiltinDataType.Int32;
				arrayMaxAndMinPrimitive.MinIndexTerminal.DataType = BuiltinDataType.Int32;
			}
			break;
		}
		case 1902:
			if (terminal.DataType.GetArrayRank() != 2)
			{
				terminal.DataType = terminal.DataType.GetElementType().MakeArrayDataType(2);
			}
			terminal2.DataType = UnaryCorrectInputCalculateOutput(callingVisitor, terminal, new UnaryTypesStrategy(_UnaryNonVoidScalarTypeVerifier));
			break;
		case 1909:
		{
			Threshold1DArrayPrimitive threshold1DArrayPrimitive = (Threshold1DArrayPrimitive)primitive;
			IDataType dataType = threshold1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType;
			IDataType dataType3;
			IDataType dataType4;
			IDataType dataType2;
			if (dataType.GetElementType() == BuiltinDataType.FromType(typeof(Point)))
			{
				dataType2 = _ArrayDemoterTo1D(threshold1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType);
				dataType3 = BuiltinDataType.Double;
				dataType4 = BuiltinDataType.Double;
			}
			else
			{
				dataType2 = _ArrayDemoterTo1D(UnaryCorrectInputCalculateOutput(callingVisitor, threshold1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal, new UnaryTypesStrategy(_UnaryNumericArrayTypeVerifier)));
				dataType2 = RecursiveConvert(dataType2, _FloatPromoter);
				dataType4 = dataType2.GetElementType();
				dataType3 = dataType4;
			}
			threshold1DArrayPrimitive.ArrayOfNumbersOrPointsTerminal.DataType = dataType2;
			threshold1DArrayPrimitive.ThresholdYTerminal.DataType = dataType3;
			threshold1DArrayPrimitive.StartIndexTerminal.DataType = BuiltinDataType.Int32;
			threshold1DArrayPrimitive.FractionalIndexOrXTerminal.DataType = dataType4;
			break;
		}
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("A not implemented yet Array primitive found in type prop : " + primitive);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClassAndReference", Justification = "TODO")]
	public static void ClassAndReferenceTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		primitive.Terminals.Find(Terminal.IsInput);
		primitive.Terminals.Find(Terminal.IsOutput);
		foreach (Terminal terminal in primitive.Terminals)
		{
			if (Terminal.IsInput(terminal) && !callingVisitor.IsWiredWithSourcedWire(terminal))
			{
				SetTerminalDefaultType(terminal);
			}
		}
		int resourceId = primitive.ResourceId;
		if (resourceId == 8016)
		{
			ToMoreSpecificClassPrimitive toMoreSpecificClassPrimitive = (ToMoreSpecificClassPrimitive)primitive;
			IDataType dataType = toMoreSpecificClassPrimitive.ReferenceTerminal.DataType;
			if (callingVisitor.IsWiredWithSourcedWire(toMoreSpecificClassPrimitive.ReferenceTerminal) && !dataType.IsClass)
			{
				SetTerminalDefaultType(toMoreSpecificClassPrimitive.ReferenceTerminal);
				dataType = toMoreSpecificClassPrimitive.ReferenceTerminal.DataType;
			}
			IDataType dataType2 = toMoreSpecificClassPrimitive.TargetClassTerminal.DataType;
			if ((!dataType.Equals(BuiltinDataType.Object) || dataType2.Equals(BuiltinDataType.Void)) && (!dataType2.IsClass || (!dataType2.IsSubclassOf(dataType) && !dataType2.Equals(dataType))))
			{
				toMoreSpecificClassPrimitive.TargetClassTerminal.DataType = dataType;
				dataType2 = toMoreSpecificClassPrimitive.TargetClassTerminal.DataType;
			}
			toMoreSpecificClassPrimitive.ErrorInTerminal.DataType = _ErrorClusterType;
			toMoreSpecificClassPrimitive.ErrorOutTerminal.DataType = _ErrorClusterType;
			toMoreSpecificClassPrimitive.SpecificClassReferenceTerminal.DataType = dataType2;
			return;
		}
		primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
		throw new NotImplementedException("A not implemented yet ClassAndReference primitive found in type prop : " + primitive);
	}

	public static void InputOutputTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		foreach (Terminal terminal in primitive.Terminals)
		{
			if (Terminal.IsInput(terminal) && !callingVisitor.IsWiredWithSourcedWire(terminal))
			{
				SetTerminalDefaultType(terminal);
			}
		}
		_ = primitive.ResourceId;
		primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
		throw new NotImplementedException("A not implemented yet I/O primitive found in type prop : " + primitive);
	}

	public static void MiscellaneousTypeProp(InternalTypePropagationVisitor callingVisitor, Primitive primitive)
	{
		foreach (Terminal terminal in primitive.Terminals)
		{
			if (Terminal.IsInput(terminal) && !callingVisitor.IsWiredWithSourcedWire(terminal))
			{
				SetTerminalDefaultType(terminal);
			}
		}
		switch (primitive.ResourceId)
		{
		case 1070:
			primitive.Terminals[0].DataType = BuiltinDataType.Double;
			break;
		case 1302:
			primitive.Terminals[0].DataType = BuiltinDataType.UInt32;
			primitive.Terminals[1].DataType = BuiltinDataType.UInt32;
			break;
		case 1300:
			primitive.Terminals.First(Terminal.IsOutput).DataType = BuiltinDataType.UInt32;
			break;
		default:
			primitive.GetSemanticUserMessages(callingVisitor.CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			throw new NotImplementedException("A not implemented yet Misc primitive found in type prop : " + primitive);
		}
	}
}
