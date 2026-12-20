using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Primitive : Node
{
	private PrimitiveKind _kind;

	private QualifiedName _signatureName;

	private static readonly ParameterGeometry _swapVectorElementGeometry = ParameterGeometry.GetBuiltin("ThreeLeftThreeRight").Direct(new Direction[6]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _sortArrayOfStringGeometry = ParameterGeometry.GetBuiltin("OneLeftOneRight").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _polarToComplexGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Direct(new Direction[3]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _realAndImaginaryToComplexGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Direct(new Direction[3]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _logicalShiftGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Direct(new Direction[3]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _rotateGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Direct(new Direction[3]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _castUnitBasesGeometry = ParameterGeometry.GetBuiltin("Three").Rotate(90f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Input,
		Direction.Output
	});

	private static readonly ParameterGeometry _realAndImaginaryToPolarGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _polarToRealAndImaginaryGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _isFloatingPointEqualGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _searchSplitStringGeometry = ParameterGeometry.GetBuiltin("ThreeLeftThreeRight").Direct(new Direction[6]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _indexStringArrayGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _appendBooleanStringGeometry = ParameterGeometry.GetBuiltin("FourLeftOneRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _pickLineGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _matchFirstStringGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _matchBooleanStringGeometry = ParameterGeometry.GetBuiltin("ThreeLeftTwoRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _rotateLeftWithCarryGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _rotateRightWithCarryGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _flattenGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Rotate(180f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Output,
		Direction.Output
	});

	private static readonly ParameterGeometry _unflattenGeometry = ParameterGeometry.GetBuiltin("TwoLeftTwoRight").Direct(new Direction[4]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _flattenToXmlGeometry = ParameterGeometry.GetBuiltin("FourLeftFourRight").Direct(new Direction[8]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Output
	});

	private static readonly ParameterGeometry _unflattenFromXmlGeometry = ParameterGeometry.GetBuiltin("FourLeftFourRight").Direct(new Direction[8]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Output
	});

	private static readonly ParameterGeometry _typeCastGeometry = ParameterGeometry.GetBuiltin("Three").Rotate(90f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Input,
		Direction.Output
	});

	private static readonly ParameterGeometry _coerceToTypeGeometry = ParameterGeometry.GetBuiltin("Three").Rotate(90f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Input,
		Direction.Output
	});

	private static readonly ParameterGeometry _scanStringForTokensGeometry = ParameterGeometry.GetBuiltin("FourLeftTwoMiddleFourRight").Direct(new Direction[10]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _textToUtf8Geometry = ParameterGeometry.GetBuiltin("FourLeftFourMiddleFourRight").Direct(new Direction[12]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Output,
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _utf8ToTextGeometry = ParameterGeometry.GetBuiltin("FourLeftFourMiddleFourRight").Direct(new Direction[12]
	{
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Output,
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _numberToExponentialStringGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneMiddleOneRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _numberToFractionalStringGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneMiddleOneRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _numberToEngineeringStringGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneMiddleOneRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _decimalStringToNumberGeometry = ParameterGeometry.GetBuiltin("ThreeLeftTwoRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _hexadecimalStringToNumberGeometry = ParameterGeometry.GetBuiltin("ThreeLeftTwoRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _octalStringToNumberGeometry = ParameterGeometry.GetBuiltin("ThreeLeftTwoRight").Direct(new Direction[5]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _fractionalExponentStringToNumberGeometry = ParameterGeometry.GetBuiltin("ThreeLeftOneMiddleTwoRight").Direct(new Direction[6]
	{
		Direction.Output,
		Direction.Output,
		Direction.Input,
		Direction.Input,
		Direction.Input,
		Direction.Input
	});

	private static readonly ParameterGeometry _complexConjugateGeometry = ParameterGeometry.GetBuiltin("OneLeftOneRight").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _complexToPolarGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Rotate(180f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Output,
		Direction.Output
	});

	private static readonly ParameterGeometry _complexToRealImaginaryGeometry = ParameterGeometry.GetBuiltin("TwoLeftOnRight").Rotate(180f).Direct(new Direction[3]
	{
		Direction.Input,
		Direction.Output,
		Direction.Output
	});

	private static readonly ParameterGeometry _toByteIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toWordIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toLongIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toQuadIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toUnsignedByteIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toUnsignedWordIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toUnsignedLongIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toUnsignedQuadIntegerGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toSinglePrecisionFloatGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toDoublePrecisionFloatGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toExtendedPrecisionFloatGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toSinglePrecisionComplexGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toDoublePrecisionComplexGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	private static readonly ParameterGeometry _toExtendedPrecisionComplexGeometry = ParameterGeometry.GetBuiltin("Conversion").Direct(new Direction[2]
	{
		Direction.Output,
		Direction.Input
	});

	public PrimitiveKind Kind
	{
		get
		{
			return _kind;
		}
		set
		{
			ChangeKind(value);
			_kind = value;
		}
	}

	public QualifiedName SignatureName
	{
		get
		{
			return _signatureName;
		}
		set
		{
			_signatureName = value;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitPrimitive(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	protected override Documentation CreateDocumentation()
	{
		return new PrimitiveDocumentation(this);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	private void ChangeKind(PrimitiveKind kind)
	{
		switch (kind)
		{
		case PrimitiveKind.ArrayMaxAndMin:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "max value", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "max index(es)", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "min value", PrimitiveGeometries.Output3TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "min index(es)", PrimitiveGeometries.Output4TerminalGeometry));
			break;
		case PrimitiveKind.Threshold1DArray:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "fractional index or x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "start index (0)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "threshold y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array of numbers or points", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Interpolate1DArray:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "y value", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "fractional index or x", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array of numbers or points", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Sort1DArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "sorted array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Reverse1DArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "reversed array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Search1DArray:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "index of element", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "start index (0)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "element", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "1D array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Transpose2DArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray2D, "transposed array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray2D, "2D array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.AddArrayElements:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sum", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "numeric array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.MultiplyArrayElements:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "product", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "numeric array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.OrArrayElements:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "logical OR", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.BooleanArray1D, "Boolean array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.AndArrayElements:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "logical AND", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.BooleanArray1D, "Boolean array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Rotate1DArray:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "array (last n elements first)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "n", PrimitiveGeometries.Input2TerminalGeometry));
			break;
		case PrimitiveKind.Split1DArray:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "second subarray", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "first subarray", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "index", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SwapVectorElement:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "swapped element value", _swapVectorElementGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "returned index", _swapVectorElementGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "returned vector", _swapVectorElementGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "element value", _swapVectorElementGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "index", _swapVectorElementGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "vector", _swapVectorElementGeometry.TerminalGeometries[5]));
			break;
		case PrimitiveKind.IsEmptyArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "empty?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SortArrayOfString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.StringArray1D, "sorted array", _sortArrayOfStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.StringArray1D, "array", _sortArrayOfStringGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.PowerOfX:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x^y", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			break;
		case PrimitiveKind.LogarithmBaseX:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "logx(y)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			break;
		case PrimitiveKind.PolarToComplex:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexDouble, "r * e^(i*theta)", _polarToComplexGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "theta", _polarToComplexGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "r", _polarToComplexGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.RealAndImaginaryToComplex:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexDouble, "x + iy", _realAndImaginaryToComplexGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", _realAndImaginaryToComplexGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _realAndImaginaryToComplexGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.InverseTangent2:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "atan2(y,x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			break;
		case PrimitiveKind.And:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x .and. y?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NotAnd:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, ".not. (x .and. y)?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Or:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x .or. y?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", new TerminalGeometry(4.5, 14.0, 9.5, 14.0, 0.0, 0.5)));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", new TerminalGeometry(4.5, 0.0, 9.5, 14.0, 0.0, 0.5)));
			break;
		case PrimitiveKind.NotOr:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, ".not. (x .or. y)?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", new TerminalGeometry(4.5, 14.0, 9.5, 14.0, 0.0, 0.5)));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", new TerminalGeometry(4.5, 0.0, 9.5, 14.0, 0.0, 0.5)));
			break;
		case PrimitiveKind.ExclusiveOr:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x .xor. y?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NotExclusiveOr:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, ".not. (x .xor. y)?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Implies:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x .implies. y?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.LogicalShift:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "x << y", _logicalShiftGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "x", _logicalShiftGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.SByte, "y", _logicalShiftGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.Rotate:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "x rotated left by y", _rotateGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "x", _rotateGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.SByte, "y", _rotateGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.Add:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x+y", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Subtract:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x-y", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Multiply:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x*y", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Divide:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x/y", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ScaleByPowerOf2:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x*2^n", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "n", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.QuotientAndRemainder:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "floor(x/y)", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x-y*floor(x/y)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.CastUnitBases:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _castUnitBasesGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "unit (none)", _castUnitBasesGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x", _castUnitBasesGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.RealAndImaginaryToPolar:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "theta", _realAndImaginaryToPolarGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "r", _realAndImaginaryToPolarGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", _realAndImaginaryToPolarGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _realAndImaginaryToPolarGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.PolarToRealAndImaginary:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "y", _polarToRealAndImaginaryGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x", _polarToRealAndImaginaryGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "theta", _polarToRealAndImaginaryGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "r", _polarToRealAndImaginaryGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.YthRootOfX:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "y-th root(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
			break;
		case PrimitiveKind.IsFloatingPointEqual:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x ~ y?", _isFloatingPointEqualGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", _isFloatingPointEqualGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "tolerance", _isFloatingPointEqualGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _isFloatingPointEqualGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.StringSubset:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "substring", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "length (rest)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset (0)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SearchSplitString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset of match", _searchSplitStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "match + rest of string", _searchSplitStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.String, "substring before match", _searchSplitStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset (0)", _searchSplitStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "search string/char (-)", _searchSplitStringGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _searchSplitStringGeometry.TerminalGeometries[5]));
			break;
		case PrimitiveKind.IndexStringArray:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", _indexStringArrayGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "index", _indexStringArrayGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.StringArray1D, "string array", _indexStringArrayGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string (\"\")", _indexStringArrayGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.AppendBooleanString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", _appendBooleanStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "selector", _appendBooleanStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.String, "false string", _appendBooleanStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "true string", _appendBooleanStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string (\"\")", _appendBooleanStringGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.FormatValue:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "value (0)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.String, "format string", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string (\"\")", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.PickLine:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", _pickLineGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "line index", _pickLineGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.String, "multi-line string", _pickLineGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string (\"\")", _pickLineGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.MatchFirstString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "index", _matchFirstStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", _matchFirstStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.StringArray1D, "string array", _matchFirstStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _matchFirstStringGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.MatchBooleanString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "selection", _matchBooleanStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", _matchBooleanStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.String, "false string", _matchBooleanStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "true string", _matchBooleanStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _matchBooleanStringGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.MatchPattern:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "regular expression", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset (0)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.String, "before substring", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.String, "match substring", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(5, new NodeTerminal(Direction.Output, BuiltinDataType.String, "after substring", PrimitiveGeometries.Output3TerminalGeometry));
			Terminals.Insert(6, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past match", PrimitiveGeometries.Output4TerminalGeometry));
			break;
		case PrimitiveKind.SpreadsheetStringToArray:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "delimiter (Tab)", PrimitiveGeometries.Input4TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array type (2D Dbl)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "spreadsheet string", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "format string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ArrayToSpreadsheetString:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "spreadsheet string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "delimiter (Tab)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "format string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.TickCount:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt32, "millisecond timer value", PrimitiveGeometries.Output1TerminalGeometry));
			break;
		case PrimitiveKind.GetDateTimeInSeconds:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "current time", PrimitiveGeometries.Output1TerminalGeometry));
			break;
		case PrimitiveKind.DateTimeToSeconds:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "time stamp", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "is UTC (F)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "date time rec", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SecondsToDateTime:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "date time rec", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "to UTC (F)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "time stamp", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.RandomNumber:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "number (0 to 1)", PrimitiveGeometries.Output1TerminalGeometry));
			break;
		case PrimitiveKind.Select:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "s? t:f", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "f", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "s", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "t", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ArraySize:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "size(s)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.GetDateTimeString:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "time string", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "date string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "want seconds? (F)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "time stamp", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "date format (0)", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.RotateLeftWithCarry:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "value", _rotateLeftWithCarryGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "msb carry out", _rotateLeftWithCarryGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "value", _rotateLeftWithCarryGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "carry", _rotateLeftWithCarryGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.RotateRightWithCarry:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "value", _rotateRightWithCarryGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "lsb carry out", _rotateRightWithCarryGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "value", _rotateRightWithCarryGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "carry", _rotateRightWithCarryGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.NumberToBooleanArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "Boolean array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.UInt32, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.BooleanArrayToNumber:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt32, "number", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.BooleanArray1D, "Boolean array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.StringToByteArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.SByteArray1D, "unsigned byte array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ByteArrayToString:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.SByteArray1D, "unsigned byte array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Flatten:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Void, string.Empty, _flattenGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int16Array1D, string.Empty, _flattenGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.String, string.Empty, _flattenGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.Unflatten:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, string.Empty, _unflattenGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, string.Empty, _unflattenGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Void, string.Empty, _unflattenGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, string.Empty, _unflattenGeometry.TerminalGeometries[3]));
			break;
		case PrimitiveKind.FlattenToXML:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.String, "xml string", _flattenToXmlGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[5]));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "anything", _flattenToXmlGeometry.TerminalGeometries[6]));
			Terminals.Insert(7, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _flattenToXmlGeometry.TerminalGeometries[7]));
			break;
		case PrimitiveKind.UnflattenFromXML:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "error out", _unflattenFromXmlGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "value", _unflattenFromXmlGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _unflattenFromXmlGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _unflattenFromXmlGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "error in (no error)", _unflattenFromXmlGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "type", _unflattenFromXmlGeometry.TerminalGeometries[5]));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.String, "xml string", _unflattenFromXmlGeometry.TerminalGeometries[6]));
			Terminals.Insert(7, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _unflattenFromXmlGeometry.TerminalGeometries[7]));
			break;
		case PrimitiveKind.TypeCast:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _typeCastGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "type", _typeCastGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "*(type *) &x", _typeCastGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.ArrayToCluster:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "cluster", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ClusterToArray:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "array", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "cluster", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.CoerceToType:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", _coerceToTypeGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "type", _coerceToTypeGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "coerced x", _coerceToTypeGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.FormatDateTimeString:
			Width = 28.0;
			Height = 42.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "date/time string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "UTC format", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "time stamp", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "time format string (%c)", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ScanStringForTokens:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "token index", _scanStringForTokensGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "token string", _scanStringForTokensGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past token", _scanStringForTokensGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.String, "string out", _scanStringForTokensGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "use cached delim/oper data? (F)", _scanStringForTokensGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "allow empty tokens? (F)", _scanStringForTokensGeometry.TerminalGeometries[5]));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.StringArray1D, "delimiters (\\s,\\t,\\r,\\n)", _scanStringForTokensGeometry.TerminalGeometries[6]));
			Terminals.Insert(7, new NodeTerminal(Direction.Input, BuiltinDataType.StringArray1D, "operators (none)", _scanStringForTokensGeometry.TerminalGeometries[7]));
			Terminals.Insert(8, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset", _scanStringForTokensGeometry.TerminalGeometries[8]));
			Terminals.Insert(9, new NodeTerminal(Direction.Input, BuiltinDataType.String, "input string", _scanStringForTokensGeometry.TerminalGeometries[9]));
			break;
		case PrimitiveKind.ReplaceSubstring:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "replaced substring", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "result string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "length (len. of substring)", PrimitiveGeometries.Input4TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset (0)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "substring (\"\")", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SearchAndReplaceString:
			Width = 28.0;
			Height = 112.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.String, "input string", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "replace all? (F)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "ignore case? (F)", PrimitiveGeometries.Input4TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "multiline? (F)", PrimitiveGeometries.Input5TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.String, "result string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.String, "search string", PrimitiveGeometries.Input6TerminalGeometry));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.String, "replace string (\"\")", PrimitiveGeometries.Input7TerminalGeometry));
			Terminals.Insert(7, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "number of replacements", PrimitiveGeometries.Output3TerminalGeometry));
			Terminals.Insert(8, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset (0)", PrimitiveGeometries.Input8TerminalGeometry));
			Terminals.Insert(9, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past replacement", PrimitiveGeometries.Output4TerminalGeometry));
			Terminals.Insert(10, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "error in (no error)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(11, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "error out", PrimitiveGeometries.Output2TerminalGeometry));
			break;
		case PrimitiveKind.FlattenToString:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "error out", PrimitiveGeometries.Output4TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int16Array1D, "type string (7.x only)", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.String, "data string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "error in (no error)", PrimitiveGeometries.Input4TerminalGeometry));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Int16, "byte order (0:big-endian, network order)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "prepend array or string size? (T)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "anything", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.UnflattenFromString:
			Width = 28.0;
			Height = 56.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "error out", PrimitiveGeometries.Output4TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "value", PrimitiveGeometries.Output2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.String, "rest of the binary string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "type", new TerminalGeometry(7.0, 0.0, 14.0, 14.0, 0.5, 0.0)));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "error in (no error)", PrimitiveGeometries.Input4TerminalGeometry));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.Int16, "byte order (0:big-endian, network order)", PrimitiveGeometries.Input3TerminalGeometry));
			Terminals.Insert(6, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "data includes array or string size? (T)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(7, new NodeTerminal(Direction.Input, BuiltinDataType.String, "binary string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.TextToUTF8:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "error out", _textToUtf8Geometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.String, "utf-8 text", _textToUtf8Geometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[5]));
			Terminals.Insert(6, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[6]));
			Terminals.Insert(7, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[7]));
			Terminals.Insert(8, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "error in", _textToUtf8Geometry.TerminalGeometries[8]));
			Terminals.Insert(9, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[9]));
			Terminals.Insert(10, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _textToUtf8Geometry.TerminalGeometries[10]));
			Terminals.Insert(11, new NodeTerminal(Direction.Input, BuiltinDataType.String, "text", _textToUtf8Geometry.TerminalGeometries[11]));
			break;
		case PrimitiveKind.UTF8ToText:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "error out", _utf8ToTextGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.String, "text", _utf8ToTextGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[5]));
			Terminals.Insert(6, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[6]));
			Terminals.Insert(7, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[7]));
			Terminals.Insert(8, new NodeTerminal(Direction.Input, BuiltinDataType.Void, "error in", _utf8ToTextGeometry.TerminalGeometries[8]));
			Terminals.Insert(9, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[9]));
			Terminals.Insert(10, new NodeTerminal(Direction.None, BuiltinDataType.Void, string.Empty, _utf8ToTextGeometry.TerminalGeometries[10]));
			Terminals.Insert(11, new NodeTerminal(Direction.Input, BuiltinDataType.String, "utf-8 text", _utf8ToTextGeometry.TerminalGeometries[11]));
			break;
		case PrimitiveKind.IsEqualTo0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x = 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsGreaterOrEqualTo0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x >= 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsLessOrEqualTo0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x <= 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsNotEqualTo0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x != 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsGreaterThan0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x > 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsLessThan0:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x < 0?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsEmptyStringPath:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "empty?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string/path", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsDecimalDigit:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "digit?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsHexDigit:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "hex?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsOctalDigit:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "octal?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsPrintable:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "printable ASCII?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsWhiteSpace:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "space, h/v tab, cr, lf, ff?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.LexicalClass:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int16Array1D, "class number", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "char", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.IsNotANumberOrPathOrRefnum:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "NaN?", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NumberToDecimalString:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "decimal integer string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NumberToHexadecimalString:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "hex integer string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NumberToOctalString:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "octal integer string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", PrimitiveGeometries.Input2TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NumberToExponentialString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "E-format string", _numberToExponentialStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "use system decimal point (T)", _numberToExponentialStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "precision (6)", _numberToExponentialStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", _numberToExponentialStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _numberToExponentialStringGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.NumberToFractionalString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "F-format string", _numberToFractionalStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "use system decimal point (T)", _numberToFractionalStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "precision (6)", _numberToFractionalStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", _numberToFractionalStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _numberToFractionalStringGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.NumberToEngineeringString:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "Engineering string", _numberToEngineeringStringGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "use system decimal point (T)", _numberToEngineeringStringGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "precision (6)", _numberToEngineeringStringGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int16Array1D, "width (-)", _numberToEngineeringStringGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _numberToEngineeringStringGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.DecimalStringToNumber:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "number", _decimalStringToNumberGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past number", _decimalStringToNumberGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "default (0 I32)", _decimalStringToNumberGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset", _decimalStringToNumberGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _decimalStringToNumberGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.HexadecimalStringToNumber:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "number", _hexadecimalStringToNumberGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past number", _hexadecimalStringToNumberGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "default (0 U32)", _hexadecimalStringToNumberGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset", _hexadecimalStringToNumberGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _hexadecimalStringToNumberGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.OctalStringToNumber:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "number", _octalStringToNumberGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past number", _octalStringToNumberGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "default (0 U32)", _octalStringToNumberGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset", _octalStringToNumberGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _octalStringToNumberGeometry.TerminalGeometries[4]));
			break;
		case PrimitiveKind.FractionalExponentStringToNumber:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "number", _fractionalExponentStringToNumberGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offset past number", _fractionalExponentStringToNumberGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "use system decimal point (T)", _fractionalExponentStringToNumberGeometry.TerminalGeometries[2]));
			Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "default (0 DBL)", _fractionalExponentStringToNumberGeometry.TerminalGeometries[3]));
			Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "offset", _fractionalExponentStringToNumberGeometry.TerminalGeometries[4]));
			Terminals.Insert(5, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", _fractionalExponentStringToNumberGeometry.TerminalGeometries[5]));
			break;
		case PrimitiveKind.ToUpperCase:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "all upper case string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ToLowerCase:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "all lower case string", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.StringLength:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "length", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ReverseString:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "reversed", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.RotateString:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "first char last", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Not:
			Width = 14.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, ".not. x?", new TerminalGeometry(7.0, 0.0, 10.0, 14.0, 1.0, 0.5)));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "x", new TerminalGeometry(0.0, 0.0, 7.0, 14.0, 0.0, 0.5)));
			break;
		case PrimitiveKind.RoundToNearest:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "nearest integer value", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Increment:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x+1", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Decrement:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x-1", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.RoundTowardNegativeInfinity:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "floor(x): largest int <= x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.AbsoluteValue:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "abs(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Reciprocal:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "1/x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Negate:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "-x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SquareRoot:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sqrt(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.RoundTowardPositiveInfinity:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "ceil(x): smallest int >= x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Sign:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "-1, 0, 1", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ComplexConjugate:
			Width = 32.0;
			Height = 32.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexDouble, "x - iy", _complexConjugateGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.ComplexDouble, "x + iy", _complexConjugateGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ComplexToPolar:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.ComplexDouble, "r * e^(i*theta)", _complexToPolarGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "r", _complexToPolarGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "theta", _complexToPolarGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.ComplexToRealImaginary:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.ComplexDouble, "x + iy", _complexToRealImaginaryGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x", _complexToRealImaginaryGeometry.TerminalGeometries[1]));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "y", _complexToRealImaginaryGeometry.TerminalGeometries[2]));
			break;
		case PrimitiveKind.Exponential:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "exp(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NaturalLogarithm:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "ln(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Exponential2:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "exp(x) -1", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.NaturalLogarithm2:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "ln(x+1)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.PowerOf10:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "10^x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.LogarithmBase10:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "log(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.PowerOf2:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "2^x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.LogarithmBase2:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "log2(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.ToByteInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.SByte, "8bit integer", _toByteIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toByteIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToWordInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int16Array1D, "16bit integer", _toWordIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toWordIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToLongInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "32bit integer", _toLongIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toLongIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToQuadInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int64, "64bit integer", _toQuadIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toQuadIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToUnsignedByteInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Byte, "unsigned 8bit integer", _toUnsignedByteIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toUnsignedByteIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToUnsignedWordInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt16, "unsigned 16bit integer", _toUnsignedWordIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toUnsignedWordIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToUnsignedLongInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt32, "unsigned 32bit integer", _toUnsignedLongIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toUnsignedLongIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToUnsignedQuadInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt64, "unsigned 64bit integer", _toUnsignedQuadIntegerGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toUnsignedQuadIntegerGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToSinglePrecisionFloat:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Single, "single precision float", _toSinglePrecisionFloatGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toSinglePrecisionFloatGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToDoublePrecisionFloat:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "double precision float", _toDoublePrecisionFloatGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toDoublePrecisionFloatGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToExtendedPrecisionFloat:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "extended precision float", _toExtendedPrecisionFloatGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toExtendedPrecisionFloatGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToSinglePrecisionComplex:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexSingle, "single precision complex", _toSinglePrecisionComplexGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toSinglePrecisionComplexGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToDoublePrecisionComplex:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexDouble, "double precision complex", _toDoublePrecisionComplexGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toDoublePrecisionComplexGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.ToExtendedPrecisionComplex:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.ComplexDouble, "extended precision complex", _toExtendedPrecisionComplexGeometry.TerminalGeometries[0]));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", _toExtendedPrecisionComplexGeometry.TerminalGeometries[1]));
			break;
		case PrimitiveKind.MantissaAndExponent:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "mantissa", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "exponent", PrimitiveGeometries.Output2TerminalGeometry));
			break;
		case PrimitiveKind.BooleanToInteger:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Int16Array1D, "0, 1", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "Boolean", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SwapBytes:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt16, "byte swapped", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.UInt16, "data", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SwapWords:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.UInt32, "word swapped", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.UInt32, "data", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Sine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sin(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Cosine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "cos(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Tangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "tan(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Cosecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "1/sin(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Secant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "1/cos(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Cotangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "1/tan(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseSine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arcsin(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseCosine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccos(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseTangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arctan(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicSine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sinh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicCosine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "cosh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicTangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "tanh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicSine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arcsinh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicCosine:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccosh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicTangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arctanh(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Sinc:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sin(x)/x", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.SineAndCosine:
			Width = 28.0;
			Height = 28.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sin(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "cos(x)", PrimitiveGeometries.Output2TerminalGeometry));
			break;
		case PrimitiveKind.ToTimeStamp:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Void, "time stamp", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "number", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseCosecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccsc(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseSecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arcsec(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseCotangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccot(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicCosecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "csch(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicSecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "sech(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.HyperbolicCotangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "coth(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicCosecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccsch(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicSecant:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arcsech(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.InverseHyperbolicCotangent:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "arccoth(x)", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		case PrimitiveKind.Square:
			Width = 28.0;
			Height = 14.0;
			Terminals.Clear();
			Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "x^2", PrimitiveGeometries.Output1TerminalGeometry));
			Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
			break;
		}
	}
}
