using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public abstract class Primitive : Node
{
	private static TypeSpecificPrimitiveData[] _typeSpecificDataSortedByResourceName = new TypeSpecificPrimitiveData[190]
	{
		AbsoluteValuePrimitive.StaticTypeSpecificData,
		AddPrimitive.StaticTypeSpecificData,
		AddArrayElementsPrimitive.StaticTypeSpecificData,
		AndPrimitive.StaticTypeSpecificData,
		AndArrayElementsPrimitive.StaticTypeSpecificData,
		AppendTrueOrFalseStringPrimitive.StaticTypeSpecificData,
		ArrayMaxAndMinPrimitive.StaticTypeSpecificData,
		ArraySizePrimitive.StaticTypeSpecificData,
		ArrayToClusterPrimitive.StaticTypeSpecificData,
		ArrayToSpreadsheetStringPrimitive.StaticTypeSpecificData,
		BooleanArrayToNumberPrimitive.StaticTypeSpecificData,
		BooleanTo0Or1Primitive.StaticTypeSpecificData,
		ByteArrayToStringPrimitive.StaticTypeSpecificData,
		CastUnitBasesPrimitive.StaticTypeSpecificData,
		ClusterToArrayPrimitive.StaticTypeSpecificData,
		CoerceToTypePrimitive.StaticTypeSpecificData,
		ComplexConjugatePrimitive.StaticTypeSpecificData,
		ComplexToPolarPrimitive.StaticTypeSpecificData,
		ComplexToReOrImPrimitive.StaticTypeSpecificData,
		CosecantPrimitive.StaticTypeSpecificData,
		CosinePrimitive.StaticTypeSpecificData,
		CotangentPrimitive.StaticTypeSpecificData,
		DateOrTimeToSecondsPrimitive.StaticTypeSpecificData,
		IsDecimalDigitPrimitive.StaticTypeSpecificData,
		DecimalStringToNumberPrimitive.StaticTypeSpecificData,
		DecrementPrimitive.StaticTypeSpecificData,
		DividePrimitive.StaticTypeSpecificData,
		IsEmptyArrayPrimitive.StaticTypeSpecificData,
		IsEmptyStringOrPathPrimitive.StaticTypeSpecificData,
		IsEqualTo0Primitive.StaticTypeSpecificData,
		IsEqualPrimitive.StaticTypeSpecificData,
		ExclusiveOrPrimitive.StaticTypeSpecificData,
		ExponentialPrimitive.StaticTypeSpecificData,
		ExponentialArgMinus1Primitive.StaticTypeSpecificData,
		FlattenToStringPrimitive.StaticTypeSpecificData,
		FlattenToXMLPrimitive.StaticTypeSpecificData,
		IsFloatingPointEqualPrimitive.StaticTypeSpecificData,
		FormatDateTimeStringPrimitive.StaticTypeSpecificData,
		FormatValuePrimitive.StaticTypeSpecificData,
		FractOrExpStringToNumberPrimitive.StaticTypeSpecificData,
		GetDateOrTimeInSecondsPrimitive.StaticTypeSpecificData,
		GetDateOrTimeStringPrimitive.StaticTypeSpecificData,
		IsGreaterOrEqualTo0Primitive.StaticTypeSpecificData,
		IsGreaterOrEqualPrimitive.StaticTypeSpecificData,
		IsGreaterThan0Primitive.StaticTypeSpecificData,
		IsGreaterPrimitive.StaticTypeSpecificData,
		IsHexDigitPrimitive.StaticTypeSpecificData,
		HexadecimalStringToNumberPrimitive.StaticTypeSpecificData,
		HyperbolicCosecantPrimitive.StaticTypeSpecificData,
		HyperbolicCosinePrimitive.StaticTypeSpecificData,
		HyperbolicCotangentPrimitive.StaticTypeSpecificData,
		HyperbolicSecantPrimitive.StaticTypeSpecificData,
		HyperbolicSinePrimitive.StaticTypeSpecificData,
		HyperbolicTangentPrimitive.StaticTypeSpecificData,
		ImpliesPrimitive.StaticTypeSpecificData,
		InRangeAndCoercePrimitive.StaticTypeSpecificData,
		IncrementPrimitive.StaticTypeSpecificData,
		IndexStringArrayPrimitive.StaticTypeSpecificData,
		Interpolate1DArrayPrimitive.StaticTypeSpecificData,
		InverseCosecantPrimitive.StaticTypeSpecificData,
		InverseCosinePrimitive.StaticTypeSpecificData,
		InverseCotangentPrimitive.StaticTypeSpecificData,
		InverseHyperbolicCosecantPrimitive.StaticTypeSpecificData,
		InverseHyperbolicCosinePrimitive.StaticTypeSpecificData,
		InverseHyperbolicCotangentPrimitive.StaticTypeSpecificData,
		InverseHyperbolicSecantPrimitive.StaticTypeSpecificData,
		InverseHyperbolicSinePrimitive.StaticTypeSpecificData,
		InverseHyperbolicTangentPrimitive.StaticTypeSpecificData,
		InverseSecantPrimitive.StaticTypeSpecificData,
		InverseSinePrimitive.StaticTypeSpecificData,
		InverseTangentPrimitive.StaticTypeSpecificData,
		InverseTangent2InputPrimitive.StaticTypeSpecificData,
		JoinNumbersPrimitive.StaticTypeSpecificData,
		IsLessOrEqualTo0Primitive.StaticTypeSpecificData,
		IsLessOrEqualPrimitive.StaticTypeSpecificData,
		IsLessThan0Primitive.StaticTypeSpecificData,
		IsLessPrimitive.StaticTypeSpecificData,
		LexicalClassPrimitive.StaticTypeSpecificData,
		LogarithmBase10Primitive.StaticTypeSpecificData,
		LogarithmBase2Primitive.StaticTypeSpecificData,
		LogarithmBaseXPrimitive.StaticTypeSpecificData,
		LogicalShiftPrimitive.StaticTypeSpecificData,
		MantissaAndExponentPrimitive.StaticTypeSpecificData,
		MatchFirstStringPrimitive.StaticTypeSpecificData,
		MatchPatternPrimitive.StaticTypeSpecificData,
		MatchTrueOrFalseStringPrimitive.StaticTypeSpecificData,
		MaxAndMinPrimitive.StaticTypeSpecificData,
		MultiplyPrimitive.StaticTypeSpecificData,
		MultiplyArrayElementsPrimitive.StaticTypeSpecificData,
		NaturalLogarithmPrimitive.StaticTypeSpecificData,
		NaturalLogArgPlus1Primitive.StaticTypeSpecificData,
		NegatePrimitive.StaticTypeSpecificData,
		NotPrimitive.StaticTypeSpecificData,
		IsNotANumberOrPathOrRefnumPrimitive.StaticTypeSpecificData,
		NotAndPrimitive.StaticTypeSpecificData,
		IsNotEqualTo0Primitive.StaticTypeSpecificData,
		IsNotEqualPrimitive.StaticTypeSpecificData,
		NotExclusiveOrPrimitive.StaticTypeSpecificData,
		NotOrPrimitive.StaticTypeSpecificData,
		NumberToBooleanArrayPrimitive.StaticTypeSpecificData,
		NumberToDecimalStringPrimitive.StaticTypeSpecificData,
		NumberToEngineeringStringPrimitive.StaticTypeSpecificData,
		NumberToExponentialStringPrimitive.StaticTypeSpecificData,
		NumberToFractionalStringPrimitive.StaticTypeSpecificData,
		NumberToHexadecimalStringPrimitive.StaticTypeSpecificData,
		NumberToOctalStringPrimitive.StaticTypeSpecificData,
		IsOctalDigitPrimitive.StaticTypeSpecificData,
		OctalStringToNumberPrimitive.StaticTypeSpecificData,
		OrPrimitive.StaticTypeSpecificData,
		OrArrayElementsPrimitive.StaticTypeSpecificData,
		PickLinePrimitive.StaticTypeSpecificData,
		PolarToComplexPrimitive.StaticTypeSpecificData,
		PolarToReOrImPrimitive.StaticTypeSpecificData,
		PowerOf10Primitive.StaticTypeSpecificData,
		PowerOf2Primitive.StaticTypeSpecificData,
		PowerOfXPrimitive.StaticTypeSpecificData,
		IsPrintablePrimitive.StaticTypeSpecificData,
		QuotientAndRemainderPrimitive.StaticTypeSpecificData,
		RandomNumber0To1Primitive.StaticTypeSpecificData,
		ReOrImToComplexPrimitive.StaticTypeSpecificData,
		ReOrImToPolarPrimitive.StaticTypeSpecificData,
		ReciprocalPrimitive.StaticTypeSpecificData,
		ReplaceSubstringPrimitive.StaticTypeSpecificData,
		Reverse1DArrayPrimitive.StaticTypeSpecificData,
		ReverseStringPrimitive.StaticTypeSpecificData,
		RotatePrimitive.StaticTypeSpecificData,
		Rotate1DArrayPrimitive.StaticTypeSpecificData,
		RotateLeftWithCarryPrimitive.StaticTypeSpecificData,
		RotateRightWithCarryPrimitive.StaticTypeSpecificData,
		RotateStringPrimitive.StaticTypeSpecificData,
		RoundToNearestPrimitive.StaticTypeSpecificData,
		RoundTowardPlusInfinityPrimitive.StaticTypeSpecificData,
		RoundTowardMinusInfinityPrimitive.StaticTypeSpecificData,
		ScaleByPowerOf2Primitive.StaticTypeSpecificData,
		ScanStringForTokensPrimitive.StaticTypeSpecificData,
		ScanValuePrimitive.StaticTypeSpecificData,
		Search1DArrayPrimitive.StaticTypeSpecificData,
		SearchAndReplaceStringPrimitive.StaticTypeSpecificData,
		SearchOrSplitStringPrimitive.StaticTypeSpecificData,
		SecantPrimitive.StaticTypeSpecificData,
		SecondsToDateOrTimePrimitive.StaticTypeSpecificData,
		SelectPrimitive.StaticTypeSpecificData,
		SignPrimitive.StaticTypeSpecificData,
		SincPrimitive.StaticTypeSpecificData,
		SinePrimitive.StaticTypeSpecificData,
		SineAndCosinePrimitive.StaticTypeSpecificData,
		Sort1DArrayPrimitive.StaticTypeSpecificData,
		SortArrayOfStringPrimitive.StaticTypeSpecificData,
		Split1DArrayPrimitive.StaticTypeSpecificData,
		SplitNumberPrimitive.StaticTypeSpecificData,
		SpreadsheetStringToArrayPrimitive.StaticTypeSpecificData,
		SquarePrimitive.StaticTypeSpecificData,
		SquareRootPrimitive.StaticTypeSpecificData,
		StringLengthPrimitive.StaticTypeSpecificData,
		StringSubsetPrimitive.StaticTypeSpecificData,
		StringToByteArrayPrimitive.StaticTypeSpecificData,
		SubtractPrimitive.StaticTypeSpecificData,
		SwapBytesPrimitive.StaticTypeSpecificData,
		SwapVectorElementPrimitive.StaticTypeSpecificData,
		SwapWordsPrimitive.StaticTypeSpecificData,
		TangentPrimitive.StaticTypeSpecificData,
		TextToUTFMinus8Primitive.StaticTypeSpecificData,
		Threshold1DArrayPrimitive.StaticTypeSpecificData,
		TickCountPrimitive.StaticTypeSpecificData,
		ToDoublePrecisionComplexPrimitive.StaticTypeSpecificData,
		ToDoublePrecisionFloatPrimitive.StaticTypeSpecificData,
		ToExtendedPrecisionComplexPrimitive.StaticTypeSpecificData,
		ToExtendedPrecisionFloatPrimitive.StaticTypeSpecificData,
		ToLowerCasePrimitive.StaticTypeSpecificData,
		ToMoreSpecificClassPrimitive.StaticTypeSpecificData,
		ToSigned16BitIntegerPrimitive.StaticTypeSpecificData,
		ToSigned32BitIntegerPrimitive.StaticTypeSpecificData,
		ToSigned64BitIntegerPrimitive.StaticTypeSpecificData,
		ToSigned8BitIntegerPrimitive.StaticTypeSpecificData,
		ToSinglePrecisionComplexPrimitive.StaticTypeSpecificData,
		ToSinglePrecisionFloatPrimitive.StaticTypeSpecificData,
		ToTimeStampPrimitive.StaticTypeSpecificData,
		ToUnsigned16BitIntegerPrimitive.StaticTypeSpecificData,
		ToUnsigned32BitIntegerPrimitive.StaticTypeSpecificData,
		ToUnsigned64BitIntegerPrimitive.StaticTypeSpecificData,
		ToUnsigned8BitIntegerPrimitive.StaticTypeSpecificData,
		ToUpperCasePrimitive.StaticTypeSpecificData,
		Transpose2DArrayPrimitive.StaticTypeSpecificData,
		TypeCastPrimitive.StaticTypeSpecificData,
		UTFMinus8ToTextPrimitive.StaticTypeSpecificData,
		UnflattenFromStringPrimitive.StaticTypeSpecificData,
		UnflattenFromXMLPrimitive.StaticTypeSpecificData,
		WaitPrimitive.StaticTypeSpecificData,
		IsWhiteSpacePrimitive.StaticTypeSpecificData,
		YthRootOfXPrimitive.StaticTypeSpecificData
	};

	public override bool CausesRuntimeSideEffects => !TypeSpecificData.Functional;

	public override bool CausesVIInvariantSideEffects => !TypeSpecificData.Functional;

	public override bool IsYielding => TypeSpecificData.Async;

	public override bool ReliesOnRuntimeState => !TypeSpecificData.Functional;

	public override bool ReliesOnVIInvariantState => !TypeSpecificData.Functional;

	public abstract int ResourceId { get; }

	public abstract TypeSpecificPrimitiveData TypeSpecificData { get; }

	public static void ValidateTypeSpecificPrimitive(Primitive primitive, int resourceId)
	{
		if (primitive.ResourceId != resourceId)
		{
			throw new SanityException("Invalid resource ID for type specific Primitive");
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	public static TypeSpecificPrimitiveData GetTypeSpecificPrimitiveData(int resourceId)
	{
		TypeSpecificPrimitiveData result = null;
		switch (resourceId)
		{
		case 1044:
			result = ComplexToReOrImPrimitive.StaticTypeSpecificData;
			break;
		case 1045:
			result = ComplexToPolarPrimitive.StaticTypeSpecificData;
			break;
		case 1046:
			result = ReOrImToComplexPrimitive.StaticTypeSpecificData;
			break;
		case 1047:
			result = PolarToComplexPrimitive.StaticTypeSpecificData;
			break;
		case 1048:
			result = ComplexConjugatePrimitive.StaticTypeSpecificData;
			break;
		case 1049:
			result = SignPrimitive.StaticTypeSpecificData;
			break;
		case 1050:
			result = AddPrimitive.StaticTypeSpecificData;
			break;
		case 1051:
			result = SubtractPrimitive.StaticTypeSpecificData;
			break;
		case 1052:
			result = MultiplyPrimitive.StaticTypeSpecificData;
			break;
		case 1053:
			result = DividePrimitive.StaticTypeSpecificData;
			break;
		case 1054:
			result = AbsoluteValuePrimitive.StaticTypeSpecificData;
			break;
		case 1055:
			result = RoundToNearestPrimitive.StaticTypeSpecificData;
			break;
		case 1056:
			result = QuotientAndRemainderPrimitive.StaticTypeSpecificData;
			break;
		case 1057:
			result = IncrementPrimitive.StaticTypeSpecificData;
			break;
		case 1058:
			result = DecrementPrimitive.StaticTypeSpecificData;
			break;
		case 1059:
			result = ReciprocalPrimitive.StaticTypeSpecificData;
			break;
		case 1060:
			result = SquareRootPrimitive.StaticTypeSpecificData;
			break;
		case 1061:
			result = AndPrimitive.StaticTypeSpecificData;
			break;
		case 1062:
			result = OrPrimitive.StaticTypeSpecificData;
			break;
		case 1063:
			result = ExclusiveOrPrimitive.StaticTypeSpecificData;
			break;
		case 1064:
			result = NotPrimitive.StaticTypeSpecificData;
			break;
		case 1069:
			result = NegatePrimitive.StaticTypeSpecificData;
			break;
		case 1070:
			result = RandomNumber0To1Primitive.StaticTypeSpecificData;
			break;
		case 1071:
			result = NotAndPrimitive.StaticTypeSpecificData;
			break;
		case 1072:
			result = NotOrPrimitive.StaticTypeSpecificData;
			break;
		case 1073:
			result = NotExclusiveOrPrimitive.StaticTypeSpecificData;
			break;
		case 1074:
			result = ScaleByPowerOf2Primitive.StaticTypeSpecificData;
			break;
		case 1075:
			result = RoundTowardMinusInfinityPrimitive.StaticTypeSpecificData;
			break;
		case 1076:
			result = RoundTowardPlusInfinityPrimitive.StaticTypeSpecificData;
			break;
		case 1079:
			result = CastUnitBasesPrimitive.StaticTypeSpecificData;
			break;
		case 1080:
			result = ImpliesPrimitive.StaticTypeSpecificData;
			break;
		case 1081:
			result = LogicalShiftPrimitive.StaticTypeSpecificData;
			break;
		case 1082:
			result = RotatePrimitive.StaticTypeSpecificData;
			break;
		case 1102:
			result = IsEqualPrimitive.StaticTypeSpecificData;
			break;
		case 1103:
			result = IsGreaterOrEqualPrimitive.StaticTypeSpecificData;
			break;
		case 1104:
			result = IsLessOrEqualPrimitive.StaticTypeSpecificData;
			break;
		case 1105:
			result = IsNotEqualPrimitive.StaticTypeSpecificData;
			break;
		case 1108:
			result = MaxAndMinPrimitive.StaticTypeSpecificData;
			break;
		case 1110:
			result = IsGreaterPrimitive.StaticTypeSpecificData;
			break;
		case 1111:
			result = IsLessPrimitive.StaticTypeSpecificData;
			break;
		case 1112:
			result = IsEmptyStringOrPathPrimitive.StaticTypeSpecificData;
			break;
		case 1113:
			result = IsEqualTo0Primitive.StaticTypeSpecificData;
			break;
		case 1114:
			result = IsGreaterOrEqualTo0Primitive.StaticTypeSpecificData;
			break;
		case 1115:
			result = IsLessOrEqualTo0Primitive.StaticTypeSpecificData;
			break;
		case 1116:
			result = IsNotEqualTo0Primitive.StaticTypeSpecificData;
			break;
		case 1117:
			result = IsGreaterThan0Primitive.StaticTypeSpecificData;
			break;
		case 1118:
			result = IsLessThan0Primitive.StaticTypeSpecificData;
			break;
		case 1119:
			result = IsDecimalDigitPrimitive.StaticTypeSpecificData;
			break;
		case 1120:
			result = Sort1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1123:
			result = IsHexDigitPrimitive.StaticTypeSpecificData;
			break;
		case 1124:
			result = IsPrintablePrimitive.StaticTypeSpecificData;
			break;
		case 1125:
			result = IsWhiteSpacePrimitive.StaticTypeSpecificData;
			break;
		case 1126:
			result = LexicalClassPrimitive.StaticTypeSpecificData;
			break;
		case 1127:
			result = InRangeAndCoercePrimitive.StaticTypeSpecificData;
			break;
		case 1128:
			result = IsNotANumberOrPathOrRefnumPrimitive.StaticTypeSpecificData;
			break;
		case 1129:
			result = IsOctalDigitPrimitive.StaticTypeSpecificData;
			break;
		case 1140:
			result = ToSigned8BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1141:
			result = ToSigned16BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1142:
			result = ToSigned32BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1143:
			result = ToUnsigned8BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1144:
			result = ToUnsigned16BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1145:
			result = ToUnsigned32BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1146:
			result = ToSinglePrecisionFloatPrimitive.StaticTypeSpecificData;
			break;
		case 1147:
			result = ToDoublePrecisionFloatPrimitive.StaticTypeSpecificData;
			break;
		case 1149:
			result = ToExtendedPrecisionFloatPrimitive.StaticTypeSpecificData;
			break;
		case 1150:
			result = MantissaAndExponentPrimitive.StaticTypeSpecificData;
			break;
		case 1151:
			result = ToSinglePrecisionComplexPrimitive.StaticTypeSpecificData;
			break;
		case 1152:
			result = ToDoublePrecisionComplexPrimitive.StaticTypeSpecificData;
			break;
		case 1154:
			result = ToExtendedPrecisionComplexPrimitive.StaticTypeSpecificData;
			break;
		case 1155:
			result = ToSigned64BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1156:
			result = ToUnsigned64BitIntegerPrimitive.StaticTypeSpecificData;
			break;
		case 1160:
			result = Unnamed1160Primitive.StaticTypeSpecificData;
			break;
		case 1161:
			result = Unnamed1161Primitive.StaticTypeSpecificData;
			break;
		case 1162:
			result = SwapBytesPrimitive.StaticTypeSpecificData;
			break;
		case 1163:
			result = SwapWordsPrimitive.StaticTypeSpecificData;
			break;
		case 1164:
			result = FlattenToStringPrimitive.StaticTypeSpecificData;
			break;
		case 1165:
			result = UnflattenFromStringPrimitive.StaticTypeSpecificData;
			break;
		case 1166:
			result = TypeCastPrimitive.StaticTypeSpecificData;
			break;
		case 1167:
			result = BooleanTo0Or1Primitive.StaticTypeSpecificData;
			break;
		case 1168:
			result = ArrayToClusterPrimitive.StaticTypeSpecificData;
			break;
		case 1169:
			result = ClusterToArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1170:
			result = SplitNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1171:
			result = JoinNumbersPrimitive.StaticTypeSpecificData;
			break;
		case 1180:
			result = NumberToDecimalStringPrimitive.StaticTypeSpecificData;
			break;
		case 1181:
			result = NumberToHexadecimalStringPrimitive.StaticTypeSpecificData;
			break;
		case 1182:
			result = NumberToOctalStringPrimitive.StaticTypeSpecificData;
			break;
		case 1183:
			result = NumberToEngineeringStringPrimitive.StaticTypeSpecificData;
			break;
		case 1184:
			result = DecimalStringToNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1185:
			result = HexadecimalStringToNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1186:
			result = OctalStringToNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1187:
			result = FractOrExpStringToNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1188:
			result = ToUpperCasePrimitive.StaticTypeSpecificData;
			break;
		case 1189:
			result = ToLowerCasePrimitive.StaticTypeSpecificData;
			break;
		case 1200:
			result = SinePrimitive.StaticTypeSpecificData;
			break;
		case 1201:
			result = CosinePrimitive.StaticTypeSpecificData;
			break;
		case 1202:
			result = TangentPrimitive.StaticTypeSpecificData;
			break;
		case 1203:
			result = SecantPrimitive.StaticTypeSpecificData;
			break;
		case 1204:
			result = CosecantPrimitive.StaticTypeSpecificData;
			break;
		case 1205:
			result = CotangentPrimitive.StaticTypeSpecificData;
			break;
		case 1206:
			result = InverseSinePrimitive.StaticTypeSpecificData;
			break;
		case 1207:
			result = InverseCosinePrimitive.StaticTypeSpecificData;
			break;
		case 1208:
			result = InverseTangentPrimitive.StaticTypeSpecificData;
			break;
		case 1209:
			result = NaturalLogarithmPrimitive.StaticTypeSpecificData;
			break;
		case 1210:
			result = LogarithmBase10Primitive.StaticTypeSpecificData;
			break;
		case 1211:
			result = ExponentialPrimitive.StaticTypeSpecificData;
			break;
		case 1212:
			result = PowerOf10Primitive.StaticTypeSpecificData;
			break;
		case 1213:
			result = PowerOfXPrimitive.StaticTypeSpecificData;
			break;
		case 1214:
			result = HyperbolicSinePrimitive.StaticTypeSpecificData;
			break;
		case 1215:
			result = HyperbolicCosinePrimitive.StaticTypeSpecificData;
			break;
		case 1216:
			result = HyperbolicTangentPrimitive.StaticTypeSpecificData;
			break;
		case 1217:
			result = InverseHyperbolicSinePrimitive.StaticTypeSpecificData;
			break;
		case 1218:
			result = InverseHyperbolicCosinePrimitive.StaticTypeSpecificData;
			break;
		case 1219:
			result = InverseHyperbolicTangentPrimitive.StaticTypeSpecificData;
			break;
		case 1220:
			result = SineAndCosinePrimitive.StaticTypeSpecificData;
			break;
		case 1221:
			result = NaturalLogArgPlus1Primitive.StaticTypeSpecificData;
			break;
		case 1222:
			result = ExponentialArgMinus1Primitive.StaticTypeSpecificData;
			break;
		case 1223:
			result = PowerOf2Primitive.StaticTypeSpecificData;
			break;
		case 1224:
			result = LogarithmBaseXPrimitive.StaticTypeSpecificData;
			break;
		case 1225:
			result = LogarithmBase2Primitive.StaticTypeSpecificData;
			break;
		case 1227:
			result = SincPrimitive.StaticTypeSpecificData;
			break;
		case 1228:
			result = InverseTangent2InputPrimitive.StaticTypeSpecificData;
			break;
		case 1300:
			result = TickCountPrimitive.StaticTypeSpecificData;
			break;
		case 1302:
			result = WaitPrimitive.StaticTypeSpecificData;
			break;
		case 1303:
			result = GetDateOrTimeInSecondsPrimitive.StaticTypeSpecificData;
			break;
		case 1308:
			result = DateOrTimeToSecondsPrimitive.StaticTypeSpecificData;
			break;
		case 1309:
			result = SecondsToDateOrTimePrimitive.StaticTypeSpecificData;
			break;
		case 1502:
			result = StringLengthPrimitive.StaticTypeSpecificData;
			break;
		case 1503:
			result = StringSubsetPrimitive.StaticTypeSpecificData;
			break;
		case 1505:
			result = NumberToExponentialStringPrimitive.StaticTypeSpecificData;
			break;
		case 1506:
			result = NumberToFractionalStringPrimitive.StaticTypeSpecificData;
			break;
		case 1510:
			result = PickLinePrimitive.StaticTypeSpecificData;
			break;
		case 1511:
			result = AppendTrueOrFalseStringPrimitive.StaticTypeSpecificData;
			break;
		case 1512:
			result = FormatValuePrimitive.StaticTypeSpecificData;
			break;
		case 1516:
			result = SelectPrimitive.StaticTypeSpecificData;
			break;
		case 1531:
			result = IndexStringArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1532:
			result = MatchFirstStringPrimitive.StaticTypeSpecificData;
			break;
		case 1533:
			result = MatchTrueOrFalseStringPrimitive.StaticTypeSpecificData;
			break;
		case 1534:
			result = ScanValuePrimitive.StaticTypeSpecificData;
			break;
		case 1535:
			result = MatchPatternPrimitive.StaticTypeSpecificData;
			break;
		case 1536:
			result = RotateStringPrimitive.StaticTypeSpecificData;
			break;
		case 1537:
			result = ReverseStringPrimitive.StaticTypeSpecificData;
			break;
		case 1538:
			result = SearchOrSplitStringPrimitive.StaticTypeSpecificData;
			break;
		case 1539:
			result = SpreadsheetStringToArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1540:
			result = ArrayToSpreadsheetStringPrimitive.StaticTypeSpecificData;
			break;
		case 1600:
			result = GetDateOrTimeStringPrimitive.StaticTypeSpecificData;
			break;
		case 1606:
			result = RotateLeftWithCarryPrimitive.StaticTypeSpecificData;
			break;
		case 1607:
			result = RotateRightWithCarryPrimitive.StaticTypeSpecificData;
			break;
		case 1608:
			result = StringToByteArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1609:
			result = ByteArrayToStringPrimitive.StaticTypeSpecificData;
			break;
		case 1809:
			result = ArraySizePrimitive.StaticTypeSpecificData;
			break;
		case 1814:
			result = NumberToBooleanArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1815:
			result = BooleanArrayToNumberPrimitive.StaticTypeSpecificData;
			break;
		case 1900:
			result = Reverse1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1901:
			result = Search1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1902:
			result = Transpose2DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1903:
			result = AddArrayElementsPrimitive.StaticTypeSpecificData;
			break;
		case 1904:
			result = MultiplyArrayElementsPrimitive.StaticTypeSpecificData;
			break;
		case 1905:
			result = Interpolate1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1906:
			result = Rotate1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1907:
			result = ArrayMaxAndMinPrimitive.StaticTypeSpecificData;
			break;
		case 1908:
			result = Split1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1909:
			result = Threshold1DArrayPrimitive.StaticTypeSpecificData;
			break;
		case 1910:
			result = OrArrayElementsPrimitive.StaticTypeSpecificData;
			break;
		case 1911:
			result = AndArrayElementsPrimitive.StaticTypeSpecificData;
			break;
		case 1912:
			result = SwapVectorElementPrimitive.StaticTypeSpecificData;
			break;
		case 2402:
			result = CoerceToTypePrimitive.StaticTypeSpecificData;
			break;
		case 3913:
			result = ReplaceSubstringPrimitive.StaticTypeSpecificData;
			break;
		case 3914:
			result = SearchAndReplaceStringPrimitive.StaticTypeSpecificData;
			break;
		case 5560:
			result = ToTimeStampPrimitive.StaticTypeSpecificData;
			break;
		case 8016:
			result = ToMoreSpecificClassPrimitive.StaticTypeSpecificData;
			break;
		case 8100:
			result = FormatDateTimeStringPrimitive.StaticTypeSpecificData;
			break;
		case 8101:
			result = ScanStringForTokensPrimitive.StaticTypeSpecificData;
			break;
		case 8400:
			result = FlattenToXMLPrimitive.StaticTypeSpecificData;
			break;
		case 8401:
			result = UnflattenFromXMLPrimitive.StaticTypeSpecificData;
			break;
		case 23050:
			result = InverseCosecantPrimitive.StaticTypeSpecificData;
			break;
		case 23051:
			result = InverseSecantPrimitive.StaticTypeSpecificData;
			break;
		case 23052:
			result = InverseCotangentPrimitive.StaticTypeSpecificData;
			break;
		case 23053:
			result = HyperbolicCosecantPrimitive.StaticTypeSpecificData;
			break;
		case 23054:
			result = HyperbolicSecantPrimitive.StaticTypeSpecificData;
			break;
		case 23055:
			result = HyperbolicCotangentPrimitive.StaticTypeSpecificData;
			break;
		case 23056:
			result = InverseHyperbolicCosecantPrimitive.StaticTypeSpecificData;
			break;
		case 23057:
			result = InverseHyperbolicSecantPrimitive.StaticTypeSpecificData;
			break;
		case 23058:
			result = InverseHyperbolicCotangentPrimitive.StaticTypeSpecificData;
			break;
		case 23059:
			result = SquarePrimitive.StaticTypeSpecificData;
			break;
		case 23060:
			result = ReOrImToPolarPrimitive.StaticTypeSpecificData;
			break;
		case 23061:
			result = PolarToReOrImPrimitive.StaticTypeSpecificData;
			break;
		case 23062:
			result = YthRootOfXPrimitive.StaticTypeSpecificData;
			break;
		case 23063:
			result = IsEmptyArrayPrimitive.StaticTypeSpecificData;
			break;
		case 23064:
			result = IsFloatingPointEqualPrimitive.StaticTypeSpecificData;
			break;
		case 23065:
			result = SortArrayOfStringPrimitive.StaticTypeSpecificData;
			break;
		case 23066:
			result = TextToUTFMinus8Primitive.StaticTypeSpecificData;
			break;
		case 23067:
			result = UTFMinus8ToTextPrimitive.StaticTypeSpecificData;
			break;
		}
		return result;
	}

	public static TypeSpecificPrimitiveData GetTypeSpecificPrimitiveData(Primitive primitive)
	{
		return GetTypeSpecificPrimitiveData(primitive.ResourceId);
	}

	public static bool ArePrimitiveTypesAndAttributesEqual(Primitive first, Primitive second)
	{
		if (first.ResourceId != second.ResourceId)
		{
			return false;
		}
		switch (first.ResourceId)
		{
		case 1815:
		{
			BooleanArrayToNumberPrimitive booleanArrayToNumberPrimitive = (BooleanArrayToNumberPrimitive)first;
			BooleanArrayToNumberPrimitive booleanArrayToNumberPrimitive2 = (BooleanArrayToNumberPrimitive)second;
			return booleanArrayToNumberPrimitive.SignExtension == booleanArrayToNumberPrimitive2.SignExtension;
		}
		case 1164:
		{
			FlattenToStringPrimitive flattenToStringPrimitive = (FlattenToStringPrimitive)first;
			FlattenToStringPrimitive flattenToStringPrimitive2 = (FlattenToStringPrimitive)second;
			if (flattenToStringPrimitive.Convert40 == flattenToStringPrimitive2.Convert40 && flattenToStringPrimitive.LV7xStyle == flattenToStringPrimitive2.LV7xStyle)
			{
				return flattenToStringPrimitive.ExposeTypedef == flattenToStringPrimitive2.ExposeTypedef;
			}
			return false;
		}
		case 1127:
		{
			InRangeAndCoercePrimitive inRangeAndCoercePrimitive = (InRangeAndCoercePrimitive)first;
			InRangeAndCoercePrimitive inRangeAndCoercePrimitive2 = (InRangeAndCoercePrimitive)second;
			if (inRangeAndCoercePrimitive.CompareAggregates == inRangeAndCoercePrimitive2.CompareAggregates && inRangeAndCoercePrimitive.IncludeHigh == inRangeAndCoercePrimitive2.IncludeHigh)
			{
				return inRangeAndCoercePrimitive.IncludeLow == inRangeAndCoercePrimitive2.IncludeLow;
			}
			return false;
		}
		case 1102:
		{
			IsEqualPrimitive isEqualPrimitive = (IsEqualPrimitive)first;
			IsEqualPrimitive isEqualPrimitive2 = (IsEqualPrimitive)second;
			return isEqualPrimitive.CompareAggregates == isEqualPrimitive2.CompareAggregates;
		}
		case 1103:
		{
			IsGreaterOrEqualPrimitive isGreaterOrEqualPrimitive = (IsGreaterOrEqualPrimitive)first;
			IsGreaterOrEqualPrimitive isGreaterOrEqualPrimitive2 = (IsGreaterOrEqualPrimitive)second;
			return isGreaterOrEqualPrimitive.CompareAggregates == isGreaterOrEqualPrimitive2.CompareAggregates;
		}
		case 1110:
		{
			IsGreaterPrimitive isGreaterPrimitive = (IsGreaterPrimitive)first;
			IsGreaterPrimitive isGreaterPrimitive2 = (IsGreaterPrimitive)second;
			return isGreaterPrimitive.CompareAggregates == isGreaterPrimitive2.CompareAggregates;
		}
		case 1104:
		{
			IsLessOrEqualPrimitive isLessOrEqualPrimitive = (IsLessOrEqualPrimitive)first;
			IsLessOrEqualPrimitive isLessOrEqualPrimitive2 = (IsLessOrEqualPrimitive)second;
			return isLessOrEqualPrimitive.CompareAggregates == isLessOrEqualPrimitive2.CompareAggregates;
		}
		case 1111:
		{
			IsLessPrimitive isLessPrimitive = (IsLessPrimitive)first;
			IsLessPrimitive isLessPrimitive2 = (IsLessPrimitive)second;
			return isLessPrimitive.CompareAggregates == isLessPrimitive2.CompareAggregates;
		}
		case 1105:
		{
			IsNotEqualPrimitive isNotEqualPrimitive = (IsNotEqualPrimitive)first;
			IsNotEqualPrimitive isNotEqualPrimitive2 = (IsNotEqualPrimitive)second;
			return isNotEqualPrimitive.CompareAggregates == isNotEqualPrimitive2.CompareAggregates;
		}
		case 1108:
		{
			MaxAndMinPrimitive maxAndMinPrimitive = (MaxAndMinPrimitive)first;
			MaxAndMinPrimitive maxAndMinPrimitive2 = (MaxAndMinPrimitive)second;
			return maxAndMinPrimitive.CompareAggregates == maxAndMinPrimitive2.CompareAggregates;
		}
		case 3914:
		{
			SearchAndReplaceStringPrimitive searchAndReplaceStringPrimitive = (SearchAndReplaceStringPrimitive)first;
			SearchAndReplaceStringPrimitive searchAndReplaceStringPrimitive2 = (SearchAndReplaceStringPrimitive)second;
			return searchAndReplaceStringPrimitive.RegularExpression == searchAndReplaceStringPrimitive2.RegularExpression;
		}
		case 1538:
		{
			SearchOrSplitStringPrimitive searchOrSplitStringPrimitive = (SearchOrSplitStringPrimitive)first;
			SearchOrSplitStringPrimitive searchOrSplitStringPrimitive2 = (SearchOrSplitStringPrimitive)second;
			return searchOrSplitStringPrimitive.MatchSingleCharacter == searchOrSplitStringPrimitive2.MatchSingleCharacter;
		}
		case 1166:
		{
			TypeCastPrimitive typeCastPrimitive = (TypeCastPrimitive)first;
			TypeCastPrimitive typeCastPrimitive2 = (TypeCastPrimitive)second;
			return typeCastPrimitive.Convert40 == typeCastPrimitive2.Convert40;
		}
		case 1165:
		{
			UnflattenFromStringPrimitive unflattenFromStringPrimitive = (UnflattenFromStringPrimitive)first;
			UnflattenFromStringPrimitive unflattenFromStringPrimitive2 = (UnflattenFromStringPrimitive)second;
			return unflattenFromStringPrimitive.Convert40 == unflattenFromStringPrimitive2.Convert40;
		}
		default:
			return true;
		}
	}

	public static TypeSpecificPrimitiveData GetTypeSpecificPrimitiveData(string resourceName)
	{
		if (resourceName == null)
		{
			return null;
		}
		int num = _typeSpecificDataSortedByResourceName.Length;
		int num2 = 0;
		int num3 = num;
		while (num2 < num3)
		{
			int num4 = (num2 + num3) / 2;
			int num5 = string.Compare(_typeSpecificDataSortedByResourceName[num4].ResourceName, resourceName, StringComparison.Ordinal);
			if (num5 > 0)
			{
				num3 = num4;
				continue;
			}
			if (num5 < 0)
			{
				num2 = num4 + 1;
				continue;
			}
			return _typeSpecificDataSortedByResourceName[num4];
		}
		return null;
	}

	public static TypeSpecificTerminalData GetTypeSpecificTerminalData(Terminal terminal)
	{
		if (terminal.ParentNode is Primitive primitive)
		{
			TypeSpecificPrimitiveData typeSpecificPrimitiveData = GetTypeSpecificPrimitiveData(primitive);
			if (typeSpecificPrimitiveData != null)
			{
				int index = terminal.Index;
				return typeSpecificPrimitiveData.TerminalData[index];
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static Primitive CreatePrimitiveOnDiagram(int resourceId, Diagram diagram)
	{
		return resourceId switch
		{
			1044 => (Primitive)ComplexToReOrImPrimitive.Create(diagram), 
			1045 => ComplexToPolarPrimitive.Create(diagram), 
			1046 => ReOrImToComplexPrimitive.Create(diagram), 
			1047 => PolarToComplexPrimitive.Create(diagram), 
			1048 => ComplexConjugatePrimitive.Create(diagram), 
			1049 => SignPrimitive.Create(diagram), 
			1050 => AddPrimitive.Create(diagram), 
			1051 => SubtractPrimitive.Create(diagram), 
			1052 => MultiplyPrimitive.Create(diagram), 
			1053 => DividePrimitive.Create(diagram), 
			1054 => AbsoluteValuePrimitive.Create(diagram), 
			1055 => RoundToNearestPrimitive.Create(diagram), 
			1056 => QuotientAndRemainderPrimitive.Create(diagram), 
			1057 => IncrementPrimitive.Create(diagram), 
			1058 => DecrementPrimitive.Create(diagram), 
			1059 => ReciprocalPrimitive.Create(diagram), 
			1060 => SquareRootPrimitive.Create(diagram), 
			1061 => AndPrimitive.Create(diagram), 
			1062 => OrPrimitive.Create(diagram), 
			1063 => ExclusiveOrPrimitive.Create(diagram), 
			1064 => NotPrimitive.Create(diagram), 
			1069 => NegatePrimitive.Create(diagram), 
			1070 => RandomNumber0To1Primitive.Create(diagram), 
			1071 => NotAndPrimitive.Create(diagram), 
			1072 => NotOrPrimitive.Create(diagram), 
			1073 => NotExclusiveOrPrimitive.Create(diagram), 
			1074 => ScaleByPowerOf2Primitive.Create(diagram), 
			1075 => RoundTowardMinusInfinityPrimitive.Create(diagram), 
			1076 => RoundTowardPlusInfinityPrimitive.Create(diagram), 
			1079 => CastUnitBasesPrimitive.Create(diagram), 
			1080 => ImpliesPrimitive.Create(diagram), 
			1081 => LogicalShiftPrimitive.Create(diagram), 
			1082 => RotatePrimitive.Create(diagram), 
			1102 => IsEqualPrimitive.Create(diagram), 
			1103 => IsGreaterOrEqualPrimitive.Create(diagram), 
			1104 => IsLessOrEqualPrimitive.Create(diagram), 
			1105 => IsNotEqualPrimitive.Create(diagram), 
			1108 => MaxAndMinPrimitive.Create(diagram), 
			1110 => IsGreaterPrimitive.Create(diagram), 
			1111 => IsLessPrimitive.Create(diagram), 
			1112 => IsEmptyStringOrPathPrimitive.Create(diagram), 
			1113 => IsEqualTo0Primitive.Create(diagram), 
			1114 => IsGreaterOrEqualTo0Primitive.Create(diagram), 
			1115 => IsLessOrEqualTo0Primitive.Create(diagram), 
			1116 => IsNotEqualTo0Primitive.Create(diagram), 
			1117 => IsGreaterThan0Primitive.Create(diagram), 
			1118 => IsLessThan0Primitive.Create(diagram), 
			1119 => IsDecimalDigitPrimitive.Create(diagram), 
			1120 => Sort1DArrayPrimitive.Create(diagram), 
			1123 => IsHexDigitPrimitive.Create(diagram), 
			1124 => IsPrintablePrimitive.Create(diagram), 
			1125 => IsWhiteSpacePrimitive.Create(diagram), 
			1126 => LexicalClassPrimitive.Create(diagram), 
			1127 => InRangeAndCoercePrimitive.Create(diagram), 
			1128 => IsNotANumberOrPathOrRefnumPrimitive.Create(diagram), 
			1129 => IsOctalDigitPrimitive.Create(diagram), 
			1140 => ToSigned8BitIntegerPrimitive.Create(diagram), 
			1141 => ToSigned16BitIntegerPrimitive.Create(diagram), 
			1142 => ToSigned32BitIntegerPrimitive.Create(diagram), 
			1143 => ToUnsigned8BitIntegerPrimitive.Create(diagram), 
			1144 => ToUnsigned16BitIntegerPrimitive.Create(diagram), 
			1145 => ToUnsigned32BitIntegerPrimitive.Create(diagram), 
			1146 => ToSinglePrecisionFloatPrimitive.Create(diagram), 
			1147 => ToDoublePrecisionFloatPrimitive.Create(diagram), 
			1149 => ToExtendedPrecisionFloatPrimitive.Create(diagram), 
			1150 => MantissaAndExponentPrimitive.Create(diagram), 
			1151 => ToSinglePrecisionComplexPrimitive.Create(diagram), 
			1152 => ToDoublePrecisionComplexPrimitive.Create(diagram), 
			1154 => ToExtendedPrecisionComplexPrimitive.Create(diagram), 
			1155 => ToSigned64BitIntegerPrimitive.Create(diagram), 
			1156 => ToUnsigned64BitIntegerPrimitive.Create(diagram), 
			1160 => Unnamed1160Primitive.Create(diagram), 
			1161 => Unnamed1161Primitive.Create(diagram), 
			1162 => SwapBytesPrimitive.Create(diagram), 
			1163 => SwapWordsPrimitive.Create(diagram), 
			1164 => FlattenToStringPrimitive.Create(diagram), 
			1165 => UnflattenFromStringPrimitive.Create(diagram), 
			1166 => TypeCastPrimitive.Create(diagram), 
			1167 => BooleanTo0Or1Primitive.Create(diagram), 
			1168 => ArrayToClusterPrimitive.Create(diagram), 
			1169 => ClusterToArrayPrimitive.Create(diagram), 
			1170 => SplitNumberPrimitive.Create(diagram), 
			1171 => JoinNumbersPrimitive.Create(diagram), 
			1180 => NumberToDecimalStringPrimitive.Create(diagram), 
			1181 => NumberToHexadecimalStringPrimitive.Create(diagram), 
			1182 => NumberToOctalStringPrimitive.Create(diagram), 
			1183 => NumberToEngineeringStringPrimitive.Create(diagram), 
			1184 => DecimalStringToNumberPrimitive.Create(diagram), 
			1185 => HexadecimalStringToNumberPrimitive.Create(diagram), 
			1186 => OctalStringToNumberPrimitive.Create(diagram), 
			1187 => FractOrExpStringToNumberPrimitive.Create(diagram), 
			1188 => ToUpperCasePrimitive.Create(diagram), 
			1189 => ToLowerCasePrimitive.Create(diagram), 
			1200 => SinePrimitive.Create(diagram), 
			1201 => CosinePrimitive.Create(diagram), 
			1202 => TangentPrimitive.Create(diagram), 
			1203 => SecantPrimitive.Create(diagram), 
			1204 => CosecantPrimitive.Create(diagram), 
			1205 => CotangentPrimitive.Create(diagram), 
			1206 => InverseSinePrimitive.Create(diagram), 
			1207 => InverseCosinePrimitive.Create(diagram), 
			1208 => InverseTangentPrimitive.Create(diagram), 
			1209 => NaturalLogarithmPrimitive.Create(diagram), 
			1210 => LogarithmBase10Primitive.Create(diagram), 
			1211 => ExponentialPrimitive.Create(diagram), 
			1212 => PowerOf10Primitive.Create(diagram), 
			1213 => PowerOfXPrimitive.Create(diagram), 
			1214 => HyperbolicSinePrimitive.Create(diagram), 
			1215 => HyperbolicCosinePrimitive.Create(diagram), 
			1216 => HyperbolicTangentPrimitive.Create(diagram), 
			1217 => InverseHyperbolicSinePrimitive.Create(diagram), 
			1218 => InverseHyperbolicCosinePrimitive.Create(diagram), 
			1219 => InverseHyperbolicTangentPrimitive.Create(diagram), 
			1220 => SineAndCosinePrimitive.Create(diagram), 
			1221 => NaturalLogArgPlus1Primitive.Create(diagram), 
			1222 => ExponentialArgMinus1Primitive.Create(diagram), 
			1223 => PowerOf2Primitive.Create(diagram), 
			1224 => LogarithmBaseXPrimitive.Create(diagram), 
			1225 => LogarithmBase2Primitive.Create(diagram), 
			1227 => SincPrimitive.Create(diagram), 
			1228 => InverseTangent2InputPrimitive.Create(diagram), 
			1300 => TickCountPrimitive.Create(diagram), 
			1302 => WaitPrimitive.Create(diagram), 
			1303 => GetDateOrTimeInSecondsPrimitive.Create(diagram), 
			1308 => DateOrTimeToSecondsPrimitive.Create(diagram), 
			1309 => SecondsToDateOrTimePrimitive.Create(diagram), 
			1502 => StringLengthPrimitive.Create(diagram), 
			1503 => StringSubsetPrimitive.Create(diagram), 
			1505 => NumberToExponentialStringPrimitive.Create(diagram), 
			1506 => NumberToFractionalStringPrimitive.Create(diagram), 
			1510 => PickLinePrimitive.Create(diagram), 
			1511 => AppendTrueOrFalseStringPrimitive.Create(diagram), 
			1512 => FormatValuePrimitive.Create(diagram), 
			1516 => SelectPrimitive.Create(diagram), 
			1531 => IndexStringArrayPrimitive.Create(diagram), 
			1532 => MatchFirstStringPrimitive.Create(diagram), 
			1533 => MatchTrueOrFalseStringPrimitive.Create(diagram), 
			1534 => ScanValuePrimitive.Create(diagram), 
			1535 => MatchPatternPrimitive.Create(diagram), 
			1536 => RotateStringPrimitive.Create(diagram), 
			1537 => ReverseStringPrimitive.Create(diagram), 
			1538 => SearchOrSplitStringPrimitive.Create(diagram), 
			1539 => SpreadsheetStringToArrayPrimitive.Create(diagram), 
			1540 => ArrayToSpreadsheetStringPrimitive.Create(diagram), 
			1600 => GetDateOrTimeStringPrimitive.Create(diagram), 
			1606 => RotateLeftWithCarryPrimitive.Create(diagram), 
			1607 => RotateRightWithCarryPrimitive.Create(diagram), 
			1608 => StringToByteArrayPrimitive.Create(diagram), 
			1609 => ByteArrayToStringPrimitive.Create(diagram), 
			1809 => ArraySizePrimitive.Create(diagram), 
			1814 => NumberToBooleanArrayPrimitive.Create(diagram), 
			1815 => BooleanArrayToNumberPrimitive.Create(diagram), 
			1900 => Reverse1DArrayPrimitive.Create(diagram), 
			1901 => Search1DArrayPrimitive.Create(diagram), 
			1902 => Transpose2DArrayPrimitive.Create(diagram), 
			1903 => AddArrayElementsPrimitive.Create(diagram), 
			1904 => MultiplyArrayElementsPrimitive.Create(diagram), 
			1905 => Interpolate1DArrayPrimitive.Create(diagram), 
			1906 => Rotate1DArrayPrimitive.Create(diagram), 
			1907 => ArrayMaxAndMinPrimitive.Create(diagram), 
			1908 => Split1DArrayPrimitive.Create(diagram), 
			1909 => Threshold1DArrayPrimitive.Create(diagram), 
			1910 => OrArrayElementsPrimitive.Create(diagram), 
			1911 => AndArrayElementsPrimitive.Create(diagram), 
			1912 => SwapVectorElementPrimitive.Create(diagram), 
			2402 => CoerceToTypePrimitive.Create(diagram), 
			3913 => ReplaceSubstringPrimitive.Create(diagram), 
			3914 => SearchAndReplaceStringPrimitive.Create(diagram), 
			5560 => ToTimeStampPrimitive.Create(diagram), 
			8016 => ToMoreSpecificClassPrimitive.Create(diagram), 
			8100 => FormatDateTimeStringPrimitive.Create(diagram), 
			8101 => ScanStringForTokensPrimitive.Create(diagram), 
			8400 => FlattenToXMLPrimitive.Create(diagram), 
			8401 => UnflattenFromXMLPrimitive.Create(diagram), 
			23050 => InverseCosecantPrimitive.Create(diagram), 
			23051 => InverseSecantPrimitive.Create(diagram), 
			23052 => InverseCotangentPrimitive.Create(diagram), 
			23053 => HyperbolicCosecantPrimitive.Create(diagram), 
			23054 => HyperbolicSecantPrimitive.Create(diagram), 
			23055 => HyperbolicCotangentPrimitive.Create(diagram), 
			23056 => InverseHyperbolicCosecantPrimitive.Create(diagram), 
			23057 => InverseHyperbolicSecantPrimitive.Create(diagram), 
			23058 => InverseHyperbolicCotangentPrimitive.Create(diagram), 
			23059 => SquarePrimitive.Create(diagram), 
			23060 => ReOrImToPolarPrimitive.Create(diagram), 
			23061 => PolarToReOrImPrimitive.Create(diagram), 
			23062 => YthRootOfXPrimitive.Create(diagram), 
			23063 => IsEmptyArrayPrimitive.Create(diagram), 
			23064 => IsFloatingPointEqualPrimitive.Create(diagram), 
			23065 => SortArrayOfStringPrimitive.Create(diagram), 
			23066 => TextToUTFMinus8Primitive.Create(diagram), 
			23067 => UTFMinus8ToTextPrimitive.Create(diagram), 
			_ => null, 
		};
	}

	protected Primitive(Diagram parentDiagram)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
	}

	protected Primitive(Diagram newParentDiagram, Primitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public sealed override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitPrimitive(this);
	}

	public abstract TypeSpecificTerminalData GetTypeSpecificTerminalData(int index);

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		Primitive primitive = CreatePrimitiveOnDiagram(ResourceId, (Diagram)newParentNode);
		primitive.SourceNodeId = SourceNodeId;
		copyInfo.AddOldToNewMapping(this, primitive);
		foreach (Node orderUpstreamNode in OrderUpstreamNodes)
		{
			if (copyInfo.TryGetMappingFor(orderUpstreamNode, out var newNode))
			{
				Node.CreateOrderConnection(newNode, this);
			}
		}
		foreach (Node orderDownstreamNode in OrderDownstreamNodes)
		{
			if (copyInfo.TryGetMappingFor(orderDownstreamNode, out var newNode2))
			{
				Node.CreateOrderConnection(this, newNode2);
			}
		}
		foreach (Terminal terminal2 in Terminals)
		{
			if (terminal2.ParentNode == this)
			{
				Terminal terminal = primitive.Terminals[terminal2.Index];
				terminal.DataType = terminal2.DataType;
				if (terminal2.IsConnected && copyInfo.TryGetMappingFor(terminal2.ConnectedTerminal, out var newTerminal))
				{
					terminal.ConnectTo(newTerminal);
				}
				terminal.SourceTerminalId = terminal2.SourceTerminalId;
				copyInfo.AddOldToNewMapping(terminal2, terminal);
			}
		}
		return primitive;
	}
}
