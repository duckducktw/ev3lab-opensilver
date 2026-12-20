using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class InternalTypePropagationVisitor : NodeVisitor
{
	internal enum TypePropPhase
	{
		FirstIteration,
		DiagramNextIteration,
		StructureNextIterationStart,
		StructureIterationEnd,
		StructureDone
	}

	internal class CaseSelectorRangeComparer : IComparer<CaseSelectorRange>
	{
		internal delegate int DataComparer(object data1, object data2);

		internal static DataComparer _NumericComparer = (object data1, object data2) => ((IComparable)data1).CompareTo((IComparable)data2);

		internal static DataComparer _StringCaseSensitiveComparer = (object data1, object data2) => string.Compare((string)data1, (string)data2, StringComparison.Ordinal);

		internal static DataComparer _StringCaseInsensitiveComparer = (object data1, object data2) => string.Compare((string)data1, (string)data2, StringComparison.OrdinalIgnoreCase);

		private DataComparer _comparerDelegate { get; set; }

		private CaseSelectorRangeComparer()
		{
			_comparerDelegate = _NumericComparer;
		}

		private CaseSelectorRangeComparer(bool caseSensitive)
		{
			if (caseSensitive)
			{
				_comparerDelegate = _StringCaseSensitiveComparer;
			}
			else
			{
				_comparerDelegate = _StringCaseInsensitiveComparer;
			}
		}

		internal static CaseSelectorRangeComparer CreateStringCaseSelectorRangeComparer(bool caseSensitive)
		{
			return new CaseSelectorRangeComparer(caseSensitive);
		}

		internal static CaseSelectorRangeComparer CreateNumericCaseSelectorRangeComparer()
		{
			return new CaseSelectorRangeComparer();
		}

		public int Compare(CaseSelectorRange range1, CaseSelectorRange range2)
		{
			if (range1.Range.LowValue != range2.Range.LowValue)
			{
				if (range1.Range.IsRangeToNegativeInfinity)
				{
					return -1;
				}
				if (range2.Range.IsRangeToNegativeInfinity)
				{
					return 1;
				}
				int num = _comparerDelegate(range1.Range.LowValue, range2.Range.LowValue);
				if (num != 0)
				{
					return num;
				}
			}
			if (range1.Range.HighValue != range2.Range.HighValue)
			{
				if (range1.Range.IsRangeToPositiveInfinity)
				{
					return 1;
				}
				if (range2.Range.IsRangeToPositiveInfinity)
				{
					return -1;
				}
				return _comparerDelegate(range1.Range.HighValue, range2.Range.HighValue);
			}
			return 0;
		}
	}

	internal struct QualifiedEntangledPropertyBinding(QualifiedName controlName, string initialPropertyName, PropertyBindingBehavior initialPropertyType, string entangledPropertyName)
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public QualifiedName ControlName = controlName;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string InitialPropertyName = initialPropertyName;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public PropertyBindingBehavior InitialPropertyType = initialPropertyType;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string EntangledPropertyName = entangledPropertyName;
	}

	private class TypePropagationAccessor : ITypePropagationAccessor
	{
		private InternalTypePropagationVisitor TypePropVisitor { get; set; }

		public TypePropagationAccessor(InternalTypePropagationVisitor typePropVisitor)
		{
			TypePropVisitor = typePropVisitor;
		}

		private static SemanticUserMessageSeverity ConvertSeverity(NationalInstruments.LabVIEW.DFIR.SemanticUserMessageSeverity dfirSeverity)
		{
			return dfirSeverity switch
			{
				NationalInstruments.LabVIEW.DFIR.SemanticUserMessageSeverity.Warning => SemanticUserMessageSeverity.Warning, 
				NationalInstruments.LabVIEW.DFIR.SemanticUserMessageSeverity.Information => SemanticUserMessageSeverity.Information, 
				_ => SemanticUserMessageSeverity.Error, 
			};
		}

		public void AddErrorToNode(NationalInstruments.LabVIEW.DFIR.Node node, NationalInstruments.LabVIEW.DFIR.SemanticUserMessageSeverity severity, string message)
		{
			node.GetSemanticUserMessages(TypePropVisitor.CallingSemanticAnalyzer).AddMessage(new SemanticUserMessage(ConvertSeverity(severity), SemanticUserMessageCategory.TypeOrSemantic, 0, message));
		}

		public bool PullInputType(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
		{
			return InternalTypePropagationVisitor.PullInputType(terminal);
		}

		public bool PullInputTypes(NationalInstruments.LabVIEW.DFIR.Node node)
		{
			return InternalTypePropagationVisitor.PullInputTypes(node);
		}

		public bool TestRecommendedTerminalConnected(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
		{
			return TypePropVisitor.TestRecommendedTerminalConnected(terminal);
		}

		public bool TestRequiredTerminalConnected(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
		{
			return TypePropVisitor.TestRequiredTerminalConnected(terminal);
		}
	}

	private Dictionary<DataItem, List<DataAccessor>> _dataItemToAccessorMap;

	private static IDataType[] _integerTypes = new IDataType[8]
	{
		BuiltinDataType.SByte,
		BuiltinDataType.Byte,
		BuiltinDataType.Int16,
		BuiltinDataType.UInt16,
		BuiltinDataType.Int32,
		BuiltinDataType.UInt32,
		BuiltinDataType.Int64,
		BuiltinDataType.UInt64
	};

	private static IDataType[] _numericTypes = new IDataType[10]
	{
		BuiltinDataType.SByte,
		BuiltinDataType.Byte,
		BuiltinDataType.Int16,
		BuiltinDataType.UInt16,
		BuiltinDataType.Int32,
		BuiltinDataType.UInt32,
		BuiltinDataType.Int64,
		BuiltinDataType.UInt64,
		BuiltinDataType.Single,
		BuiltinDataType.Double
	};

	internal static IDataType _DefaultArrayNodeBaseType = BuiltinDataType.Double;

	internal static IDataType _ArrayNodeIndexTerminalType = BuiltinDataType.Int32;

	public IAnalyzerTarget Target { get; private set; }

	public SemanticAnalyzer CallingSemanticAnalyzer { get; private set; }

	internal Dictionary<DataItem, List<DataAccessor>> DataItemToAccessorMap
	{
		get
		{
			if (_dataItemToAccessorMap == null)
			{
				VirtualInstrument vI = CallingSemanticAnalyzer.VI;
				DataItemToAccessorMapBuilder dataItemToAccessorMapBuilder = new DataItemToAccessorMapBuilder(vI);
				vI.AcceptVisitor(dataItemToAccessorMapBuilder);
				_dataItemToAccessorMap = dataItemToAccessorMapBuilder.DataItemToAccessorMap;
			}
			return _dataItemToAccessorMap;
		}
	}

	private SparseAttributeToken<uint> NumberOfRetriesAttributeToken { get; set; }

	private bool RepeatTypePropagation { get; set; }

	private SparseAttributeToken<bool> SomeShiftRegisterChangedAttributeToken { get; set; }

	private SparseAttributeToken<TypePropPhase> TypePropPhaseAttributeToken { get; set; }

	private SparseAttributeToken<bool> TunnelUsesDefaultValuesForUnwiredCases { get; set; }

	internal InternalTypePropagationVisitor(SemanticAnalyzer semanticAnalyzer)
	{
		CallingSemanticAnalyzer = semanticAnalyzer;
		TypePropPhaseAttributeToken = semanticAnalyzer.VI.CreateSparseAttributeToken<TypePropPhase>();
		NumberOfRetriesAttributeToken = semanticAnalyzer.VI.CreateSparseAttributeToken<uint>();
		SomeShiftRegisterChangedAttributeToken = semanticAnalyzer.VI.CreateSparseAttributeToken<bool>();
		TunnelUsesDefaultValuesForUnwiredCases = semanticAnalyzer.VI.GetOrCreateNamedSparseAttributeToken<bool>("UseDefaultValuesForTunnels");
		Target = semanticAnalyzer.Target;
	}

	internal TypePropPhase GetDiagramTypePropPhase(NationalInstruments.LabVIEW.DFIR.Node childNode)
	{
		return childNode.ParentDiagram.GetAttribute(TypePropPhaseAttributeToken);
	}

	private uint GetMaximumNumberOfRetries(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		return node.GetAttribute(NumberOfRetriesAttributeToken);
	}

	private bool GetSomeShiftRegisterChanged(NationalInstruments.LabVIEW.DFIR.Structure structure)
	{
		return structure.GetAttribute(SomeShiftRegisterChangedAttributeToken);
	}

	private void SetSomeShiftRegisterChangedFlag(NationalInstruments.LabVIEW.DFIR.BorderNode shiftRegister)
	{
		shiftRegister.ParentStructure.SetAttribute(SomeShiftRegisterChangedAttributeToken, value: true);
	}

	private void ClearSomeShiftRegisterChangedFlag(NationalInstruments.LabVIEW.DFIR.Structure structure)
	{
		structure.SetAttribute(SomeShiftRegisterChangedAttributeToken, value: false);
	}

	internal TypePropPhase GetStructureTypePropPhase(NationalInstruments.LabVIEW.DFIR.BorderNode borderNode)
	{
		return borderNode.ParentStructure.GetAttribute(TypePropPhaseAttributeToken);
	}

	private void SetMaximumNumberOfRetries(NationalInstruments.LabVIEW.DFIR.Node node, uint maxNumberOfRetries)
	{
		node.SetAttribute(NumberOfRetriesAttributeToken, maxNumberOfRetries);
	}

	internal void SetTypePropPhase(NationalInstruments.LabVIEW.DFIR.Node node, TypePropPhase phase)
	{
		node.SetAttribute(TypePropPhaseAttributeToken, phase);
	}

	public void TypeProp()
	{
		CallingSemanticAnalyzer.VI.GetSemanticUserMessages(CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
		int num = 0;
		foreach (DataItem dataItem in CallingSemanticAnalyzer.VI.DataItems)
		{
			VisitDataItem(dataItem, TypePropPhase.FirstIteration);
			if (dataItem.AdaptToDiagramType)
			{
				num++;
			}
		}
		int num2 = 2 + num;
		int num3 = 0;
		RepeatTypePropagation = true;
		while (RepeatTypePropagation)
		{
			RepeatTypePropagation = false;
			num3++;
			VisitStructure(CallingSemanticAnalyzer.VI);
			if (num > 0)
			{
				foreach (DataItem dataItem2 in CallingSemanticAnalyzer.VI.DataItems)
				{
					VisitDataItem(dataItem2, TypePropPhase.StructureIterationEnd);
				}
			}
			if (RepeatTypePropagation && num3 > num2)
			{
				RepeatTypePropagation = false;
				CallingSemanticAnalyzer.VI.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(VirtualInstrumentSpecificUserMessages.TypePropCouldNotConverge);
			}
		}
		foreach (DataItem dataItem3 in CallingSemanticAnalyzer.VI.DataItems)
		{
			VisitDataItem(dataItem3, TypePropPhase.StructureDone);
		}
	}

	internal static bool PullInputType(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
	{
		if (terminal.IsConnected)
		{
			IDataType dataType = terminal.ConnectedTerminal.DataType;
			if (terminal.DataType != dataType)
			{
				terminal.DataType = dataType;
				return true;
			}
		}
		return false;
	}

	internal static bool PullInputTypes(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		bool flag = false;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in node.Terminals)
		{
			if (terminal.IsConnected && NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(terminal))
			{
				flag |= PullInputType(terminal);
			}
		}
		return flag;
	}

	internal bool TestRequiredTerminalConnected(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
	{
		if (!terminal.IsConnected)
		{
			terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.RequiredTerminalUnconnected);
			return false;
		}
		return true;
	}

	internal bool TestRequiredTerminalsConnected(IEnumerable<NationalInstruments.LabVIEW.DFIR.Terminal> terminalList)
	{
		bool flag = false;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in terminalList)
		{
			if (!terminal.IsConnected)
			{
				terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.RequiredTerminalUnconnected);
				flag = true;
			}
		}
		return !flag;
	}

	internal bool TestRecommendedTerminalConnected(NationalInstruments.LabVIEW.DFIR.Terminal terminal)
	{
		if (!terminal.IsConnected)
		{
			terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.RecommendedTerminalUnconnected);
			return false;
		}
		return true;
	}

	internal bool IsWiredWithSourcedWire(NationalInstruments.LabVIEW.DFIR.Terminal nodeTerminal)
	{
		if (!nodeTerminal.IsConnected)
		{
			return false;
		}
		NationalInstruments.LabVIEW.DFIR.Wire node = (NationalInstruments.LabVIEW.DFIR.Wire)nodeTerminal.ConnectedTerminal.ParentNode;
		return !node.GetSemanticUserMessages(CallingSemanticAnalyzer).IsThisMessageSet(WireSpecificUserMessages.NoSource);
	}

	internal void MarkDownstreamNodes(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in node.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsOutput))
		{
			if (item.IsConnected)
			{
				CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(item.ConnectedTerminal.ParentNode);
			}
		}
	}

	internal static bool ContainsVoid(IDataType type)
	{
		IDataType dataType = type;
		if (type.IsArray)
		{
			dataType = dataType.GetElementType();
		}
		return dataType.Equals(BuiltinDataType.Void);
	}

	internal static bool ConvertTo(IAnalyzerTarget target, ref IDataType sourceType, IDataType targetType)
	{
		CopyCompareResult copyCompareResult = target.CompareTypesForCopy(sourceType, targetType);
		bool flag = copyCompareResult == CopyCompareResult.Identical || copyCompareResult == CopyCompareResult.ConversionRequired;
		if (flag)
		{
			bool flag2 = sourceType.IsEphemeral();
			sourceType = targetType;
			if (flag2)
			{
				sourceType = EphemeralDataType.MakeEphemeral(sourceType);
			}
		}
		return flag;
	}

	internal static bool ConvertToInteger(IAnalyzerTarget target, ref IDataType sourceType)
	{
		if (sourceType.IsInteger())
		{
			return true;
		}
		if (sourceType.IsNumeric())
		{
			sourceType = BuiltinDataType.Int32;
			return true;
		}
		IDataType[] integerTypes = _integerTypes;
		foreach (IDataType targetType in integerTypes)
		{
			if (ConvertTo(target, ref sourceType, targetType))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool ConvertToNumeric(IAnalyzerTarget target, ref IDataType sourceType)
	{
		if (sourceType.IsNumeric())
		{
			return true;
		}
		IDataType[] numericTypes = _numericTypes;
		foreach (IDataType targetType in numericTypes)
		{
			if (ConvertTo(target, ref sourceType, targetType))
			{
				return true;
			}
		}
		return false;
	}

	internal static IDataType Widen(IDataType type1, IDataType type2)
	{
		bool widened;
		return Widen(type1, type2, out widened);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal static IDataType Widen(IDataType type1, IDataType type2, out bool widened)
	{
		widened = true;
		bool flag = type1.IsEphemeral();
		bool flag2 = type2.IsEphemeral();
		if (flag && !flag2)
		{
			if (type2.Equals(BuiltinDataType.Void))
			{
				return type1;
			}
			return type2;
		}
		if (flag2 && !flag)
		{
			if (type1.Equals(BuiltinDataType.Void))
			{
				return type2;
			}
			return type1;
		}
		if (type2.Equals(BuiltinDataType.Object) || type1.Equals(BuiltinDataType.Object))
		{
			return BuiltinDataType.Object;
		}
		if (type1.Equals(BuiltinDataType.Void) || type1.Equals(type2))
		{
			return type2;
		}
		if (type2.Equals(BuiltinDataType.Void))
		{
			return type1;
		}
		if (type1.IsNumeric() && type2.IsNumeric())
		{
			if (type1.TypeCode <= type2.TypeCode)
			{
				return type2;
			}
			return type1;
		}
		if (type1.IsInterface || type2.IsInterface)
		{
			if (type1.IsInterface && Enumerable.Contains(type2.GetInterfaces(), type1))
			{
				return type1;
			}
			if (type2.IsInterface && Enumerable.Contains(type1.GetInterfaces(), type2))
			{
				return type2;
			}
		}
		else
		{
			if (type1.IsArray || type2.IsArray)
			{
				if (type1.IsArray && type2.IsArray && type1.GetArrayRank() == type2.GetArrayRank())
				{
					return Widen(type1.GetElementType(), type2.GetElementType(), out widened).MakeArrayOrScalar(type1.GetArrayRank());
				}
				widened = false;
				return type1;
			}
			if (type1.IsClass && type2.IsClass)
			{
				for (IDataType dataType = type2; dataType != BuiltinDataType.Object; dataType = dataType.BaseType)
				{
					if (type1.IsSubclassOf(dataType) || type1.Equals(dataType))
					{
						return dataType;
					}
				}
				IDataType[] interfaces = type1.GetInterfaces();
				IDataType[] interfaces2 = type2.GetInterfaces();
				IDataType[] array = interfaces2;
				foreach (IDataType dataType2 in array)
				{
					if (Enumerable.Contains(interfaces, dataType2))
					{
						return dataType2;
					}
				}
				if (CompareDataTypes.ImplicitConversionExists(type2, type1))
				{
					return type1;
				}
				if (CompareDataTypes.ImplicitConversionExists(type1, type2))
				{
					return type2;
				}
				return BuiltinDataType.Object;
			}
		}
		widened = false;
		return type1;
	}

	private bool ArrayInputCheck(NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal, int requestedDimension)
	{
		if (!TestRequiredTerminalConnected(arrayInTerminal))
		{
			return false;
		}
		if (!IsWiredWithSourcedWire(arrayInTerminal))
		{
			return false;
		}
		PullInputType(arrayInTerminal);
		IDataType dataType = arrayInTerminal.DataType;
		if (ContainsVoid(dataType))
		{
			return false;
		}
		if (!dataType.IsArray)
		{
			dataType = dataType.MakeArrayOrScalar(requestedDimension);
			arrayInTerminal.DataType = dataType;
		}
		return true;
	}

	protected override void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal = arrayIndexNode.ArrayInTerminal;
		int numberOfDimensions = arrayIndexNode.NumberOfDimensions;
		if (!ArrayInputCheck(arrayInTerminal, numberOfDimensions))
		{
			IDataType dataType = _DefaultArrayNodeBaseType;
			if (arrayInTerminal.DataType.IsEphemeral())
			{
				dataType = EphemeralDataType.MakeEphemeral(dataType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar((arrayInTerminal.IsConnected && arrayInTerminal.DataType.IsArray) ? arrayInTerminal.DataType.GetArrayRank() : numberOfDimensions);
			arrayInTerminal.DataType = dataType2;
		}
		arrayIndexNode.UpdateFromArrayTerminal();
		if (arrayIndexNode.NumberOfDimensions != arrayIndexNode.NumberOfValidDimensions)
		{
			arrayIndexNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.InvalidIndexWired);
		}
		IDataType elementType = arrayInTerminal.DataType.GetElementType();
		IDataType arrayNodeIndexTerminalType = _ArrayNodeIndexTerminalType;
		IDataType dataType3 = BuiltinDataType.Void;
		int numberOfChunks = arrayIndexNode.NumberOfChunks;
		int numberOfDimensions2 = arrayIndexNode.NumberOfDimensions;
		for (int i = 0; i < numberOfChunks; i++)
		{
			int num = 0;
			for (int j = 0; j < numberOfDimensions2; j++)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal indexTerminal = arrayIndexNode.GetIndexTerminal(i, j);
				if (indexTerminal.IsConnected)
				{
					num++;
				}
				indexTerminal.DataType = arrayNodeIndexTerminalType;
			}
			IDataType dataType4;
			if (num != 0 || i == 0)
			{
				int numDimensions = ((num != 0) ? (numberOfDimensions2 - num) : (numberOfDimensions2 - 1));
				dataType4 = elementType.MakeArrayOrScalar(numDimensions);
			}
			else
			{
				dataType4 = dataType3;
			}
			arrayIndexNode.GetElementTerminal(i).DataType = dataType4;
			dataType3 = dataType4;
		}
	}

	protected override void VisitArraySubsetNode(ArraySubsetNode arraySubsetNode)
	{
		NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal = arraySubsetNode.ArrayInTerminal;
		int numberOfDimensions = arraySubsetNode.NumberOfDimensions;
		if (!ArrayInputCheck(arrayInTerminal, numberOfDimensions))
		{
			IDataType dataType = _DefaultArrayNodeBaseType;
			if (arrayInTerminal.DataType.IsEphemeral())
			{
				dataType = EphemeralDataType.MakeEphemeral(dataType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar((arrayInTerminal.IsConnected && arrayInTerminal.DataType.IsArray) ? arrayInTerminal.DataType.GetArrayRank() : numberOfDimensions);
			arrayInTerminal.DataType = dataType2;
		}
		arraySubsetNode.UpdateFromArrayTerminal();
		if (arraySubsetNode.NumberOfDimensions != arraySubsetNode.NumberOfValidDimensions)
		{
			arraySubsetNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.InvalidIndexWired);
		}
		IDataType arrayNodeIndexTerminalType = _ArrayNodeIndexTerminalType;
		for (int i = 0; i < arraySubsetNode.NumberOfDimensions; i++)
		{
			arraySubsetNode.GetIndexTerminal(i).DataType = arrayNodeIndexTerminalType;
			arraySubsetNode.GetLengthTerminal(i).DataType = arrayNodeIndexTerminalType;
		}
		arraySubsetNode.ArrayOutTerminal.DataType = arrayInTerminal.DataType;
	}

	protected override void VisitBorderNode(NationalInstruments.LabVIEW.DFIR.BorderNode borderNode)
	{
		if (CallingSemanticAnalyzer.IsThisNodeMarkedNeedsTypeProp(borderNode))
		{
			CallingSemanticAnalyzer.ClearThisNodeNeedsTypeProp(borderNode);
			ClearTypePropRelatedNodeAndTerminalErrors(borderNode);
			borderNode.AcceptVisitor(this);
			CallingSemanticAnalyzer.Target.TargetCheckNode(borderNode, this);
		}
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		PullInputTypes(buildArrayNode);
		int num = int.MaxValue;
		int num2 = -1;
		int num3 = -1;
		bool flag = false;
		IDataType dataType = BuiltinDataType.Void;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in buildArrayNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput))
		{
			if (IsWiredWithSourcedWire(item) && !ContainsVoid(item.DataType))
			{
				IDataType dataType2 = item.DataType;
				IDataType type = dataType2;
				int num4 = 0;
				if (dataType2.IsArray)
				{
					type = dataType2.GetElementType();
					num4 = dataType2.GetArrayRank();
				}
				dataType = Widen(dataType, type);
				num = Math.Min(num, num4);
				num2 = Math.Max(num2, num4);
				if (num3 < 0)
				{
					num3 = num4;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (num3 < 0)
		{
			num3 = 0;
			num2 = 0;
			num = 0;
		}
		if (dataType.Equals(BuiltinDataType.Void))
		{
			dataType = (dataType.IsEphemeral() ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
		}
		bool flag2 = buildArrayNode.ConcatenateInputs;
		if (buildArrayNode.NumberOfInputs == 1)
		{
			flag2 = false;
		}
		else if (num2 == 0)
		{
			if (flag && flag2)
			{
				num3 = 1;
			}
			else
			{
				flag2 = false;
			}
		}
		else if (num2 != num)
		{
			flag2 = true;
		}
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		if (flag2)
		{
			if (num < num3 || num2 == num3)
			{
				num5 = num3;
				num6 = num3 - 1;
			}
			else
			{
				num5 = num3 + 1;
				num6 = num3;
			}
			num7 = num5;
		}
		else
		{
			num6 = num3;
			num5 = num6;
			num7 = num5 + 1;
		}
		IDataType dataType3 = dataType.MakeArrayOrScalar(num3);
		IDataType dataType4 = dataType.MakeArrayOrScalar(num5);
		IDataType dataType5 = dataType.MakeArrayOrScalar(num6);
		IEnumerable<NationalInstruments.LabVIEW.DFIR.Terminal> enumerable = buildArrayNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput);
		TestRequiredTerminalsConnected(enumerable);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item2 in enumerable)
		{
			if (!IsWiredWithSourcedWire(item2) || ContainsVoid(item2.DataType))
			{
				item2.DataType = dataType3;
				continue;
			}
			int num8 = 0;
			if (item2.DataType.IsArray)
			{
				num8 = item2.DataType.GetArrayRank();
			}
			if (num8 == num6)
			{
				item2.DataType = dataType5;
			}
			else
			{
				item2.DataType = dataType4;
			}
		}
		IDataType dataType6 = dataType.MakeArrayOrScalar(num7);
		buildArrayNode.ArrayOutTerminal.DataType = dataType6;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected override void VisitCaseSelector(CaseSelector caseSelector)
	{
		if (GetStructureTypePropPhase(caseSelector) != TypePropPhase.FirstIteration)
		{
			return;
		}
		NationalInstruments.LabVIEW.DFIR.Terminal outerTerminal = caseSelector.GetOuterTerminal(0);
		IDataType dataType = outerTerminal.DataType;
		PullInputType(outerTerminal);
		IDataType sourceType = outerTerminal.DataType;
		bool flag = sourceType.IsEphemeral();
		TestRequiredTerminalConnected(outerTerminal);
		if (!sourceType.Equals(PrimitiveTypePropagation._ErrorClusterType) && !sourceType.Equals(BuiltinDataType.Boolean) && !sourceType.Equals(BuiltinDataType.String) && !sourceType.IsInteger() && !ConvertToInteger(Target, ref sourceType) && !ConvertTo(Target, ref sourceType, BuiltinDataType.Boolean) && !ConvertTo(Target, ref sourceType, BuiltinDataType.String) && !ConvertTo(Target, ref sourceType, PrimitiveTypePropagation._ErrorClusterType))
		{
			sourceType = dataType;
			if (!sourceType.IsNumeric() && !sourceType.Equals(BuiltinDataType.Boolean) && !sourceType.Equals(BuiltinDataType.String))
			{
				sourceType = BuiltinDataType.Boolean;
			}
		}
		if (flag)
		{
			sourceType = EphemeralDataType.MakeEphemeral(sourceType);
		}
		if (sourceType.IsNumeric() && !sourceType.IsInteger())
		{
			sourceType = BuiltinDataType.Int32;
		}
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in caseSelector.Terminals)
		{
			terminal.DataType = sourceType;
		}
		if ((!dataType.Equals(BuiltinDataType.Boolean) && !dataType.Equals(PrimitiveTypePropagation._ErrorClusterType)) || !sourceType.IsNumeric() || caseSelector.DefaultDiagramIndex >= 0)
		{
			return;
		}
		foreach (CaseSelectorRange range in caseSelector.Ranges)
		{
			if (range.Range.IsSingleValue && range.Range.DataType.Equals(BuiltinDataType.Boolean) && (bool)range.Range.LowValue)
			{
				caseSelector.DefaultDiagramIndex = range.DiagramIndex;
				break;
			}
		}
	}

	protected override void VisitCaseStructure(CaseStructure caseStructure)
	{
		VisitStructure(caseStructure);
		bool rangeSelectorTypeMismatch = false;
		bool rangeOverlap = false;
		bool missingRangeValueAndNoDefault = false;
		CaseSelector selector = caseStructure.Selector;
		IDataType dataType = selector.GetOuterTerminal(0).DataType;
		switch (dataType.TypeCode)
		{
		case TypeCode.Boolean:
			CheckBooleanCaseSelectorRanges(selector, ref rangeSelectorTypeMismatch, ref rangeOverlap, ref missingRangeValueAndNoDefault);
			break;
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
			CheckNumericCaseSelectorRanges(selector, ref rangeSelectorTypeMismatch, ref rangeOverlap, ref missingRangeValueAndNoDefault);
			break;
		case TypeCode.String:
			CheckStringCaseSelectorRanges(selector, ref rangeSelectorTypeMismatch, ref rangeOverlap, ref missingRangeValueAndNoDefault);
			break;
		default:
			if (dataType.Equals(PrimitiveTypePropagation._ErrorClusterType))
			{
				CheckBooleanCaseSelectorRanges(selector, ref rangeSelectorTypeMismatch, ref rangeOverlap, ref missingRangeValueAndNoDefault);
			}
			else
			{
				rangeSelectorTypeMismatch = true;
			}
			break;
		}
		SemanticUserMessageCollection semanticUserMessages = caseStructure.GetSemanticUserMessages(CallingSemanticAnalyzer);
		if (rangeSelectorTypeMismatch)
		{
			semanticUserMessages.AddMessage(StructureSpecificUserMessages.RangeCaseSelectorTypeMismatch);
		}
		if (rangeOverlap)
		{
			semanticUserMessages.AddMessage(StructureSpecificUserMessages.CaseRangeOverlap);
		}
		if (missingRangeValueAndNoDefault)
		{
			semanticUserMessages.AddMessage(StructureSpecificUserMessages.CaseMissingRangeValueAndNoDefaultDiagram);
		}
		bool[] array = new bool[caseStructure.Diagrams.Count];
		foreach (CaseSelectorRange range in selector.Ranges)
		{
			array[range.DiagramIndex] = true;
		}
		if (selector.DefaultDiagramIndex >= 0)
		{
			array[selector.DefaultDiagramIndex] = true;
		}
		if (array.Any((bool diagram) => !diagram))
		{
			semanticUserMessages.AddMessage(StructureSpecificUserMessages.CaseWithNoRange);
		}
	}

	internal static bool ConvertDataRange(CaseSelector selector, CaseSelectorRange range, IDataType targetType)
	{
		DataRange dataRange = DataRange.ConvertDataRange(range.Range, targetType);
		if (dataRange != null)
		{
			int diagramIndex = range.DiagramIndex;
			int rangeIndex = selector.Ranges.IndexOf(range);
			selector.DestroyRange(rangeIndex);
			selector.CreateRange(diagramIndex, dataRange);
			return true;
		}
		return false;
	}

	internal static void CheckBooleanCaseSelectorRanges(CaseSelector caseSelector, ref bool rangeSelectorTypeMismatch, ref bool rangeOverlap, ref bool missingRangeValueAndNoDefault)
	{
		bool flag = false;
		bool flag2 = false;
		rangeSelectorTypeMismatch = false;
		rangeOverlap = false;
		missingRangeValueAndNoDefault = false;
		ReadOnlyCollection<CaseSelectorRange> ranges = caseSelector.Ranges;
		int count = ranges.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			CaseSelectorRange caseSelectorRange = ranges[num];
			if (caseSelectorRange.Range.DataType.Equals(BuiltinDataType.Boolean))
			{
				if ((bool)caseSelectorRange.Range.LowValue)
				{
					if (flag)
					{
						rangeOverlap = true;
					}
					else
					{
						flag = true;
					}
				}
				else if (flag2)
				{
					rangeOverlap = true;
				}
				else
				{
					flag2 = true;
				}
			}
			else
			{
				rangeSelectorTypeMismatch |= !ConvertDataRange(caseSelector, caseSelectorRange, BuiltinDataType.Boolean);
			}
		}
		if ((!flag || !flag2) && caseSelector.DefaultDiagramIndex < 0)
		{
			missingRangeValueAndNoDefault = true;
		}
	}

	internal static void CheckNumericCaseSelectorRanges(CaseSelector caseSelector, ref bool rangeSelectorTypeMismatch, ref bool rangeOverlap, ref bool missingRangeValueAndNoDefault)
	{
		ReadOnlyCollection<CaseSelectorRange> ranges = caseSelector.Ranges;
		IDataType dataType = caseSelector.GetOuterTerminal(0).DataType;
		rangeSelectorTypeMismatch = false;
		rangeOverlap = false;
		missingRangeValueAndNoDefault = false;
		ReadOnlyCollection<CaseSelectorRange> ranges2 = caseSelector.Ranges;
		int count = ranges2.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			CaseSelectorRange caseSelectorRange = ranges2[num];
			if (!caseSelectorRange.Range.DataType.Equals(dataType))
			{
				rangeSelectorTypeMismatch |= !ConvertDataRange(caseSelector, caseSelectorRange, dataType);
			}
		}
		if (!rangeSelectorTypeMismatch)
		{
			List<CaseSelectorRange> list = new List<CaseSelectorRange>(ranges);
			list.Sort(CaseSelectorRangeComparer.CreateNumericCaseSelectorRangeComparer());
			rangeOverlap = CheckNumericRangeOverlap(list);
			if (caseSelector.DefaultDiagramIndex < 0 && !rangeOverlap)
			{
				missingRangeValueAndNoDefault = CheckNumericRangeGap(dataType, list);
			}
		}
	}

	internal static void GetNumericMinMaxValue(TypeCode numericTypeCode, out long minValue, out ulong maxValue)
	{
		switch (numericTypeCode)
		{
		case TypeCode.Byte:
			minValue = 0L;
			maxValue = 255uL;
			break;
		case TypeCode.SByte:
			minValue = -128L;
			maxValue = 127uL;
			break;
		case TypeCode.UInt16:
			minValue = 0L;
			maxValue = 65535uL;
			break;
		case TypeCode.Int16:
			minValue = -32768L;
			maxValue = 32767uL;
			break;
		case TypeCode.UInt32:
			minValue = 0L;
			maxValue = 4294967295uL;
			break;
		case TypeCode.Int32:
			minValue = -2147483648L;
			maxValue = 2147483647uL;
			break;
		case TypeCode.UInt64:
			minValue = 0L;
			maxValue = ulong.MaxValue;
			break;
		case TypeCode.Int64:
			minValue = long.MinValue;
			maxValue = 9223372036854775807uL;
			break;
		default:
			throw new ArgumentOutOfRangeException("numericTypeCode", "The type code must be for an integer numeric.  Current value is " + numericTypeCode);
		}
	}

	internal static bool CheckNumericRangeOverlap(List<CaseSelectorRange> sortedRangeList)
	{
		int count = sortedRangeList.Count;
		if (count < 2)
		{
			return false;
		}
		if (sortedRangeList[1].Range.IsRangeToNegativeInfinity)
		{
			return true;
		}
		for (int i = 1; i < count; i++)
		{
			if (sortedRangeList[i - 1].Range.IsRangeToPositiveInfinity)
			{
				return true;
			}
			if (((IComparable)sortedRangeList[i - 1].Range.HighValue).CompareTo((IComparable)sortedRangeList[i].Range.LowValue) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	[Todo("steveno, chamons/cifra/christmas", "Determine if we should be using 'current culture' or invariant for convVal.ToType() call.")]
	internal static bool CheckNumericRangeGap(IDataType caseSelectorType, List<CaseSelectorRange> sortedRangeList)
	{
		GetNumericMinMaxValue(caseSelectorType.TypeCode, out var minValue, out var maxValue);
		int count = sortedRangeList.Count;
		if (count < 1)
		{
			return true;
		}
		if (!sortedRangeList[0].Range.IsRangeToNegativeInfinity && ((IConvertible)sortedRangeList[0].Range.LowValue).ToInt64(null) > minValue)
		{
			return true;
		}
		if (count > 1)
		{
			if (caseSelectorType.IsUnsignedInteger())
			{
				for (int i = 1; i < count; i++)
				{
					if (((IConvertible)sortedRangeList[i - 1].Range.HighValue).ToUInt64(null) + 1 != ((IConvertible)sortedRangeList[i].Range.LowValue).ToUInt64(null))
					{
						return true;
					}
				}
			}
			else
			{
				for (int j = 1; j < count; j++)
				{
					if (((IConvertible)sortedRangeList[j - 1].Range.HighValue).ToInt64(null) + 1 != ((IConvertible)sortedRangeList[j].Range.LowValue).ToInt64(null))
					{
						return true;
					}
				}
			}
		}
		if (!sortedRangeList[count - 1].Range.IsRangeToPositiveInfinity && ((IConvertible)sortedRangeList[count - 1].Range.HighValue).ToUInt64(null) != maxValue)
		{
			return true;
		}
		return false;
	}

	internal static void CheckStringCaseSelectorRanges(CaseSelector caseSelector, ref bool rangeSelectorTypeMismatch, ref bool rangeOverlap, ref bool missingRangeValueAndNoDefault)
	{
		ReadOnlyCollection<CaseSelectorRange> ranges = caseSelector.Ranges;
		rangeSelectorTypeMismatch = false;
		rangeOverlap = false;
		missingRangeValueAndNoDefault = false;
		ReadOnlyCollection<CaseSelectorRange> ranges2 = caseSelector.Ranges;
		int count = ranges2.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			CaseSelectorRange caseSelectorRange = ranges2[num];
			if (!caseSelectorRange.Range.DataType.Equals(BuiltinDataType.String))
			{
				rangeSelectorTypeMismatch |= !ConvertDataRange(caseSelector, caseSelectorRange, BuiltinDataType.String);
			}
		}
		if (!rangeSelectorTypeMismatch)
		{
			List<CaseSelectorRange> list = new List<CaseSelectorRange>(ranges);
			list.Sort(CaseSelectorRangeComparer.CreateStringCaseSelectorRangeComparer(caseSensitive: true));
			rangeOverlap = CheckStringRangeOverlap(list, out var rangeGap);
			if (caseSelector.DefaultDiagramIndex < 0 && !rangeOverlap)
			{
				missingRangeValueAndNoDefault = rangeGap;
			}
		}
	}

	internal static bool CheckStringRangeOverlap(List<CaseSelectorRange> sortedRangeList, out bool rangeGap)
	{
		int count = sortedRangeList.Count;
		rangeGap = false;
		bool flag = false;
		if (count < 2)
		{
			rangeGap = true;
			return false;
		}
		if (sortedRangeList[1].Range.IsRangeToNegativeInfinity)
		{
			return true;
		}
		for (int i = 1; i < count; i++)
		{
			if (sortedRangeList[i - 1].Range.IsRangeToPositiveInfinity)
			{
				return true;
			}
			int num = CaseSelectorRangeComparer._StringCaseSensitiveComparer(sortedRangeList[i - 1].Range.HighValue, sortedRangeList[i].Range.LowValue);
			if (num != 0)
			{
				rangeGap = true;
			}
			if (num > 0 || (num == 0 && sortedRangeList[i - 1].Range.IsSingleValue))
			{
				return true;
			}
		}
		flag = false;
		if (!sortedRangeList[0].Range.IsRangeToNegativeInfinity && CaseSelectorRangeComparer._StringCaseSensitiveComparer(sortedRangeList[0].Range.LowValue, string.Empty) != 0)
		{
			rangeGap = true;
		}
		if (!sortedRangeList[count - 1].Range.IsRangeToPositiveInfinity)
		{
			rangeGap = true;
		}
		return flag;
	}

	protected override void VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		PullInputTypes(concatenateNode);
		IEnumerable<NationalInstruments.LabVIEW.DFIR.Terminal> enumerable = concatenateNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput);
		TestRequiredTerminalsConnected(enumerable);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in enumerable)
		{
			IDataType sourceType = item.DataType;
			if (!ConvertTo(Target, ref sourceType, BuiltinDataType.String))
			{
				sourceType = ((!sourceType.IsArray) ? BuiltinDataType.String : BuiltinDataType.String.MakeArrayOrScalar(sourceType.GetArrayRank()));
			}
			item.DataType = sourceType;
		}
		concatenateNode.StringOutTerminal.DataType = BuiltinDataType.String;
	}

	protected override void VisitConstant(Constant constant)
	{
		if (!constant.OutputTerminal.IsConnected)
		{
			constant.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ConstantUserMessages.UnwiredConstant);
		}
		else
		{
			MarkDownstreamNodes(constant);
		}
	}

	private void NotifyDataAccessorsOfDataItemChange(DataItem dataItem)
	{
		IEnumerable<DataAccessor> enumerable = DataItemToAccessorMap[dataItem];
		foreach (DataAccessor item in enumerable)
		{
			if (!CallingSemanticAnalyzer.IsThisNodeMarkedNeedsTypeProp(item))
			{
				CallingSemanticAnalyzer.MarkThisNodeNeedsTypeProp(item);
			}
		}
		RepeatTypePropagation = true;
	}

	protected override void VisitDataAccessor(DataAccessor dataAccessor)
	{
		if (dataAccessor.DataItem != null)
		{
			dataAccessor.Terminal.DataType = dataAccessor.DataItem.DataType;
		}
		else
		{
			dataAccessor.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(DataAccessorAndDataItemSpecificUserMessages.NoDataItemForAccessor);
		}
		if (!dataAccessor.Terminal.IsConnected)
		{
			dataAccessor.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage((dataAccessor.Terminal.Direction == NationalInstruments.LabVIEW.DFIR.Direction.Input) ? DataAccessorAndDataItemSpecificUserMessages.UnwiredIndicator : DataAccessorAndDataItemSpecificUserMessages.UnwiredControl);
		}
	}

	internal static bool AcceptableTypesForTwoWayBinding(IDataType itemType, IDataType propertyType)
	{
		if (propertyType == null || propertyType.Equals(BuiltinDataType.Void))
		{
			return false;
		}
		if (itemType.Equals(propertyType))
		{
			return true;
		}
		if (itemType.IsArray && propertyType.IsArray)
		{
			if (itemType.GetArrayRank() == propertyType.GetArrayRank())
			{
				return AcceptableTypesForTwoWayBinding(itemType.GetElementType(), propertyType.GetElementType());
			}
			return false;
		}
		if (propertyType.Equals(BuiltinDataType.Object))
		{
			return true;
		}
		if (itemType.IsSubclassOf(propertyType) || (propertyType.IsInterface && Enumerable.Contains(itemType.GetInterfaces(), propertyType)))
		{
			return true;
		}
		if (propertyType.IsGenericType && itemType.IsGenericType && propertyType.GetGenericTypeDefinition().Equals(itemType.GetGenericTypeDefinition()) && (itemType.GetGenericTypeDefinition().Equals(BuiltinDataType.FromType(typeof(IHistoryBuffer<>))) || itemType.GetGenericTypeDefinition().Equals(BuiltinDataType.FromType(typeof(I2DHistoryBuffer<>)))))
		{
			return AcceptableTypesForTwoWayBinding(itemType.GetGenericArguments()[0], propertyType.GetGenericArguments()[0]);
		}
		if (CompareDataTypes.ImplicitConversionExists(itemType, propertyType) && CompareDataTypes.ImplicitConversionExists(propertyType, itemType))
		{
			return true;
		}
		return false;
	}

	internal bool IsDataItemTypeAcceptableToBindings(DataItem dataItem, IDataType type, bool setErrors)
	{
		bool result = true;
		IList<DataItemBindingInfo> bindingInfo = dataItem.BindingInfo;
		if (bindingInfo.Count > 0)
		{
			Type compiledType = type.CompiledType;
			Type type2 = compiledType;
			PropertyBindingBehavior newBehavior = new PropertyBindingBehavior(compiledType, dataItem.AdaptToDiagramType, dataItem.BufferSize);
			if (dataItem.BufferSize > 1)
			{
				type2 = (compiledType.IsArray ? compiledType.GetArrayRank() : 0) switch
				{
					2 => typeof(I2DHistoryBuffer<>).MakeGenericType(compiledType.GetElementType()), 
					1 => typeof(IHistoryBuffer<>).MakeGenericType(compiledType.GetElementType()), 
					_ => typeof(IHistoryBuffer<>).MakeGenericType(compiledType), 
				};
			}
			foreach (DataItemBindingInfo item in bindingInfo)
			{
				IPropertyTypeModerator moderator = item.Moderator;
				if (moderator != null)
				{
					switch (moderator.IsCompatibleBehavior(item.PropertyName, newBehavior))
					{
					case PropertyTypeCompatibility.IsNotCompatible:
						result = false;
						if (setErrors)
						{
							dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(new PropertyConflictsWithDataItemType(item.ControlName, item.PropertyName, type, dataItem.BufferSize > 1));
							continue;
						}
						goto end_IL_018a;
					case PropertyTypeCompatibility.IsCompatible:
						continue;
					}
				}
				IDataType propertyType = item.PropertyType;
				if (!AcceptableTypesForTwoWayBinding(BuiltinDataType.FromType(type2), propertyType))
				{
					result = false;
					if (!setErrors)
					{
						break;
					}
					dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(new PropertyConflictsWithDataItemType(item.ControlName, item.PropertyName, type, dataItem.BufferSize > 1));
				}
				continue;
				end_IL_018a:
				break;
			}
		}
		return result;
	}

	internal void UpdateDataItemWithNewType(DataItem dataItem, IDataType newItemType)
	{
		List<QualifiedEntangledPropertyBinding> list = new List<QualifiedEntangledPropertyBinding>();
		List<QualifiedEntangledPropertyBinding> list2 = new List<QualifiedEntangledPropertyBinding>();
		UpdateDataItemWithNewTypeHelper(dataItem, newItemType, list, list2);
		while (list2.Count > 0)
		{
			QualifiedEntangledPropertyBinding entangledProperty = list2.First();
			list2.RemoveAt(0);
			DataItem dataItem2 = FindDataItemBoundToSpecifiedProperty(entangledProperty, out var entangledPropertyBindingInfo);
			if (dataItem2 == null)
			{
				continue;
			}
			IPropertyTypeModerator moderator = entangledPropertyBindingInfo.Moderator;
			if (moderator == null)
			{
				continue;
			}
			IDataType dataType = BuiltinDataType.FromType(moderator.GetEntangledPropertyType(entangledProperty.InitialPropertyName, entangledProperty.InitialPropertyType, entangledProperty.EntangledPropertyName));
			if (dataType != dataItem2.DataType)
			{
				if (ListHelper.FindIndex(list, (QualifiedEntangledPropertyBinding p) => p.ControlName == entangledProperty.ControlName && p.EntangledPropertyName == entangledProperty.EntangledPropertyName) != -1)
				{
					SemanticUserMessageCollection semanticUserMessages = dataItem2.GetSemanticUserMessages(CallingSemanticAnalyzer);
					semanticUserMessages.AddMessage(new CycleOfEntangledProperties(entangledProperty.ControlName, entangledProperty.EntangledPropertyName));
				}
				else if (IsDataItemTypeAcceptableToBindings(dataItem2, dataType, setErrors: false))
				{
					UpdateDataItemWithNewTypeHelper(dataItem2, dataType, list, list2);
				}
				else
				{
					SemanticUserMessageCollection semanticUserMessages2 = dataItem2.GetSemanticUserMessages(CallingSemanticAnalyzer);
					semanticUserMessages2.AddMessage(new EntangledPropertyDataItemConflict(entangledProperty.ControlName, entangledProperty.EntangledPropertyName, dataType));
				}
			}
		}
	}

	internal DataItem FindDataItemBoundToSpecifiedProperty(QualifiedEntangledPropertyBinding entangledProperty, out DataItemBindingInfo entangledPropertyBindingInfo)
	{
		entangledPropertyBindingInfo = default;
		foreach (DataItem dataItem in CallingSemanticAnalyzer.VI.DataItems)
		{
			foreach (DataItemBindingInfo item in dataItem.BindingInfo)
			{
				if (item.ControlName.Equals(entangledProperty.ControlName) && item.PropertyName == entangledProperty.EntangledPropertyName)
				{
					entangledPropertyBindingInfo = item;
					return dataItem;
				}
			}
		}
		return null;
	}

	internal void UpdateDataItemWithNewTypeHelper(DataItem dataItem, IDataType newItemType, List<QualifiedEntangledPropertyBinding> updatedProperties, List<QualifiedEntangledPropertyBinding> propertiesToUpdate)
	{
		dataItem.DataType = newItemType;
		dataItem.DefaultValue = null;
		NotifyDataAccessorsOfDataItemChange(dataItem);
		PropertyBindingBehavior initialPropertyType = new PropertyBindingBehavior(newItemType.CompiledType, dataItem.AdaptToDiagramType, dataItem.BufferSize);
		foreach (DataItemBindingInfo item in dataItem.BindingInfo)
		{
			IPropertyTypeModerator moderator = item.Moderator;
			if (moderator == null)
			{
				continue;
			}
			IEnumerable<string> entangledProperties = moderator.GetEntangledProperties(item.PropertyName);
			if (entangledProperties == null)
			{
				continue;
			}
			updatedProperties.Add(new QualifiedEntangledPropertyBinding(item.ControlName, item.PropertyName, initialPropertyType, item.PropertyName));
			foreach (string item2 in entangledProperties)
			{
				if (item2 != item.PropertyName)
				{
					propertiesToUpdate.Add(new QualifiedEntangledPropertyBinding(item.ControlName, item.PropertyName, initialPropertyType, item2));
				}
			}
		}
	}

	internal void VisitDataItem(DataItem dataItem, TypePropPhase viPhase)
	{
		switch (viPhase)
		{
		case TypePropPhase.FirstIteration:
			dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
			break;
		case TypePropPhase.StructureIterationEnd:
		{
			if (!dataItem.AdaptToDiagramType)
			{
				break;
			}
			IDataType dataType = dataItem.DataType;
			IEnumerable<DataAccessor> enumerable = DataItemToAccessorMap[dataItem];
			IDataType dataType2 = BuiltinDataType.Void;
			foreach (DataAccessor item in enumerable)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = item.Terminal.ConnectedTerminal;
				if (NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(item.Terminal) && IsWiredWithSourcedWire(item.Terminal))
				{
					IDataType dataType3 = Widen(dataType2, connectedTerminal.DataType);
					if (dataType2 != dataType3 && IsDataItemTypeAcceptableToBindings(dataItem, dataType3, setErrors: false))
					{
						dataType2 = dataType3;
					}
				}
			}
			if (!dataType2.Equals(BuiltinDataType.Void) && dataType2 != dataType)
			{
				dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
				UpdateDataItemWithNewType(dataItem, dataType2);
			}
			break;
		}
		case TypePropPhase.StructureDone:
		{
			List<DataItemBindingInfo> list = new List<DataItemBindingInfo>();
			foreach (DataItemBindingInfo item2 in dataItem.BindingInfo)
			{
				if (item2.PropertyType == null)
				{
					list.Add(item2);
				}
			}
			if (list.Count > 0)
			{
				SemanticUserMessageCollection semanticUserMessages = dataItem.GetSemanticUserMessages(CallingSemanticAnalyzer);
				{
					foreach (DataItemBindingInfo item3 in list)
					{
						semanticUserMessages.AddMessage(new InvalidControlPropertyBoundToDataItemUserMessage(item3.ControlName, item3.PropertyName));
					}
					break;
				}
			}
			IsDataItemTypeAcceptableToBindings(dataItem, dataItem.DataType, setErrors: true);
			if (dataItem.IsLatched)
			{
				CheckLatchedDataItems(dataItem);
			}
			break;
		}
		case TypePropPhase.DiagramNextIteration:
		case TypePropPhase.StructureNextIterationStart:
			break;
		}
	}

	private void CheckLatchedDataItems(DataItem latchedDataItem)
	{
		if (latchedDataItem.BindingInfo.Count > 1)
		{
			latchedDataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(DataAccessorAndDataItemSpecificUserMessages.TooManyBindingsOnLatchedDataItem);
		}
		List<DataAccessor> list = DataItemToAccessorMap[latchedDataItem];
		if (list.Count > 1)
		{
			list[list.Count - 1].GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(DataAccessorAndDataItemSpecificUserMessages.TooManyDataAccessorsOnLatchedDataItem);
		}
		else if (list.Count == 1)
		{
			DataAccessor dataAccessor = list[0];
			if (dataAccessor.Terminal.Direction != NationalInstruments.LabVIEW.DFIR.Direction.Output)
			{
				dataAccessor.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(DataAccessorAndDataItemSpecificUserMessages.LatchedDataItemAccessorMustBeReadOnly);
			}
		}
		if (latchedDataItem.ConnectorPaneIndex > -1)
		{
			latchedDataItem.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(DataAccessorAndDataItemSpecificUserMessages.LatchedDataItemCannotBeOnTheConnectorPane);
		}
	}

	protected override void VisitDecimate1DArrayNode(Decimate1DArrayNode decimateArrayNode)
	{
		int num = 1;
		if (!ArrayInputCheck(decimateArrayNode.ArrayInTerminal, num))
		{
			IDataType dataType = _DefaultArrayNodeBaseType;
			if (decimateArrayNode.ArrayInTerminal.DataType.IsEphemeral())
			{
				dataType = EphemeralDataType.MakeEphemeral(dataType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar(num);
			decimateArrayNode.ArrayInTerminal.DataType = dataType2;
		}
		else if (decimateArrayNode.ArrayInTerminal.DataType.GetArrayRank() != 1)
		{
			IDataType dataType3 = decimateArrayNode.ArrayInTerminal.DataType.GetElementType().MakeArrayOrScalar(num);
			decimateArrayNode.ArrayInTerminal.DataType = dataType3;
		}
		IDataType dataType4 = decimateArrayNode.ArrayInTerminal.DataType;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in decimateArrayNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsOutput))
		{
			item.DataType = dataType4;
		}
	}

	protected override void VisitDeleteFromArrayNode(DeleteFromArrayNode deleteFromArrayNode)
	{
		NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal = deleteFromArrayNode.ArrayInTerminal;
		int numberOfDimensions = deleteFromArrayNode.NumberOfDimensions;
		if (!ArrayInputCheck(arrayInTerminal, numberOfDimensions))
		{
			IDataType dataType = _DefaultArrayNodeBaseType;
			if (arrayInTerminal.DataType.IsEphemeral())
			{
				dataType = EphemeralDataType.MakeEphemeral(dataType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar((arrayInTerminal.IsConnected && arrayInTerminal.DataType.IsArray) ? arrayInTerminal.DataType.GetArrayRank() : numberOfDimensions);
			arrayInTerminal.DataType = dataType2;
		}
		IDataType dataType3 = arrayInTerminal.DataType;
		deleteFromArrayNode.UpdateFromArrayTerminal();
		if (deleteFromArrayNode.NumberOfDimensions != deleteFromArrayNode.NumberOfValidDimensions)
		{
			deleteFromArrayNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.InvalidIndexWired);
		}
		int num = 0;
		for (int i = 0; i < deleteFromArrayNode.NumberOfDimensions; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal indexTerminal = deleteFromArrayNode.GetIndexTerminal(i);
			if (indexTerminal.IsConnected)
			{
				num++;
			}
			indexTerminal.DataType = _ArrayNodeIndexTerminalType;
		}
		if (num > 1)
		{
			deleteFromArrayNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.MoreThanOneIndexIsWired);
		}
		deleteFromArrayNode.LengthTerminal.DataType = _ArrayNodeIndexTerminalType;
		deleteFromArrayNode.ArrayOutTerminal.DataType = dataType3;
		if (deleteFromArrayNode.LengthTerminal.IsConnected)
		{
			deleteFromArrayNode.DeletedPortionTerminal.DataType = dataType3;
		}
		else
		{
			deleteFromArrayNode.DeletedPortionTerminal.DataType = dataType3.GetElementType().MakeArrayOrScalar(dataType3.GetArrayRank() - 1);
		}
	}

	protected override void VisitDiagram(NationalInstruments.LabVIEW.DFIR.Diagram diagram)
	{
		uint num = GetMaximumNumberOfRetries(diagram);
		if (num == 0)
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Node node2 in diagram.Nodes)
			{
				if (node2 is NationalInstruments.LabVIEW.DFIR.Wire node && node.GetSemanticUserMessages(CallingSemanticAnalyzer).IsThisMessageSet(WireSpecificUserMessages.CycleBackedge))
				{
					num++;
				}
			}
			num += 2;
			SetMaximumNumberOfRetries(diagram, num);
		}
		for (uint num2 = 0u; num2 < num; num2++)
		{
			bool flag = false;
			SetTypePropPhase(diagram, (num2 != 0) ? TypePropPhase.DiagramNextIteration : TypePropPhase.FirstIteration);
			foreach (NationalInstruments.LabVIEW.DFIR.Node node3 in diagram.Nodes)
			{
				VisitNode(node3);
			}
			foreach (NationalInstruments.LabVIEW.DFIR.Node node4 in diagram.Nodes)
			{
				if (CallingSemanticAnalyzer.IsThisNodeMarkedNeedsTypeProp(node4))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
	}

	protected override void VisitForLoop(ForLoop forLoop)
	{
		VisitStructure(forLoop);
		bool flag = true;
		if (forLoop.LoopMax.GetOuterTerminal(0).IsConnected)
		{
			flag = false;
		}
		if (flag)
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Tunnel tunnel in forLoop.Tunnels)
			{
				if (NationalInstruments.LabVIEW.DFIR.BorderNode.IsInput(tunnel) && tunnel.IsAutoIndexed)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			forLoop.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(StructureSpecificUserMessages.NoLoopLimit);
		}
	}

	protected override void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		PullInputTypes(formatIntoStringNode);
		formatIntoStringNode.FormatStringTerminal.DataType = BuiltinDataType.String;
		formatIntoStringNode.InputTerminal.DataType = BuiltinDataType.String;
		formatIntoStringNode.OutputTerminal.DataType = BuiltinDataType.String;
		formatIntoStringNode.ErrorInputTerminal.DataType = PrimitiveTypePropagation._ErrorClusterType;
		formatIntoStringNode.ErrorOutputTerminal.DataType = PrimitiveTypePropagation._ErrorClusterType;
		for (int i = 0; i < formatIntoStringNode.NumberOfChunks; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal elementInputTerminal = formatIntoStringNode.GetElementInputTerminal(i);
			IDataType dataType = elementInputTerminal.DataType;
			if (elementInputTerminal.IsConnected)
			{
				if (!dataType.IsNumeric() && !dataType.Equals(BuiltinDataType.String) && !dataType.Equals(BuiltinDataType.Boolean))
				{
					dataType = BuiltinDataType.Double;
				}
			}
			else
			{
				dataType = BuiltinDataType.Double;
			}
			elementInputTerminal.DataType = dataType;
			TestRequiredTerminalConnected(elementInputTerminal);
		}
	}

	protected override void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		PullInputType(initializeArrayNode.ElementTerminal);
		IDataType dataType = initializeArrayNode.ElementTerminal.DataType;
		if (!TestRequiredTerminalConnected(initializeArrayNode.ElementTerminal) || dataType.Equals(BuiltinDataType.Void) || dataType.IsArray)
		{
			dataType = (dataType.IsEphemeral() ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
			initializeArrayNode.ElementTerminal.DataType = dataType;
		}
		bool flag = true;
		bool flag2 = true;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in initializeArrayNode.Terminals)
		{
			if (NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(terminal) && terminal != initializeArrayNode.ElementTerminal)
			{
				terminal.DataType = _ArrayNodeIndexTerminalType;
				if (terminal.IsConnected)
				{
					flag = false;
				}
				else
				{
					flag2 = false;
				}
			}
		}
		if (!flag2 && !flag)
		{
			TestRequiredTerminalsConnected(initializeArrayNode.Terminals);
		}
		IDataType dataType2 = dataType.MakeArrayOrScalar(initializeArrayNode.NumberOfDimensions);
		initializeArrayNode.ArrayOutTerminal.DataType = dataType2;
	}

	protected override void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal = insertIntoArrayNode.ArrayInTerminal;
		PullInputTypes(insertIntoArrayNode);
		int numberOfDimensions = insertIntoArrayNode.NumberOfDimensions;
		bool flag = !ArrayInputCheck(arrayInTerminal, numberOfDimensions);
		bool flag2 = arrayInTerminal.IsConnected && !arrayInTerminal.ConnectedTerminal.DataType.IsArray;
		bool flag3 = arrayInTerminal.DataType.IsEphemeral();
		if (flag || flag2 || flag3)
		{
			IDataType dataType = (flag ? BuiltinDataType.Void : arrayInTerminal.DataType.GetElementType());
			for (int i = 0; i < insertIntoArrayNode.NumberOfElements; i++)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal elementTerminal = insertIntoArrayNode.GetElementTerminal(i);
				if (IsWiredWithSourcedWire(elementTerminal))
				{
					IDataType type = (elementTerminal.DataType.IsArray ? elementTerminal.DataType.GetElementType() : elementTerminal.DataType);
					dataType = Widen(dataType, type);
				}
			}
			if (dataType.Equals(BuiltinDataType.Void))
			{
				dataType = (flag3 ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar((arrayInTerminal.IsConnected && arrayInTerminal.DataType.IsArray) ? arrayInTerminal.DataType.GetArrayRank() : numberOfDimensions);
			arrayInTerminal.DataType = dataType2;
		}
		insertIntoArrayNode.UpdateFromArrayTerminal();
		if (insertIntoArrayNode.NumberOfDimensions != insertIntoArrayNode.NumberOfValidDimensions)
		{
			insertIntoArrayNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.InvalidIndexWired);
		}
		IDataType dataType3 = arrayInTerminal.DataType;
		IDataType elementType = dataType3.GetElementType();
		int arrayRank = dataType3.GetArrayRank();
		int numDimensions = arrayRank - 1;
		IDataType arrayNodeIndexTerminalType = _ArrayNodeIndexTerminalType;
		int num = 0;
		for (int j = 0; j < insertIntoArrayNode.NumberOfDimensions; j++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal indexTerminal = insertIntoArrayNode.GetIndexTerminal(j);
			if (indexTerminal.IsConnected)
			{
				num++;
			}
			indexTerminal.DataType = arrayNodeIndexTerminalType;
		}
		if (num > 1)
		{
			insertIntoArrayNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.MoreThanOneIndexIsWired);
		}
		IDataType dataType4 = elementType.MakeArrayOrScalar(numDimensions);
		IDataType dataType5 = dataType3;
		for (int k = 0; k < insertIntoArrayNode.NumberOfElements; k++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal elementTerminal2 = insertIntoArrayNode.GetElementTerminal(k);
			TestRequiredTerminalConnected(elementTerminal2);
			if (elementTerminal2.DataType.IsArray && elementTerminal2.DataType.GetArrayRank() == arrayRank)
			{
				elementTerminal2.DataType = dataType5;
			}
			else
			{
				elementTerminal2.DataType = dataType4;
			}
		}
		insertIntoArrayNode.ArrayOutTerminal.DataType = dataType3;
	}

	protected override void VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode)
	{
		PullInputTypes(interleaveArrayNode);
		IEnumerable<NationalInstruments.LabVIEW.DFIR.Terminal> enumerable = interleaveArrayNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput);
		TestRequiredTerminalsConnected(enumerable);
		IDataType dataType = BuiltinDataType.Void;
		bool flag = false;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in enumerable)
		{
			IDataType dataType2 = item.DataType;
			if (IsWiredWithSourcedWire(item))
			{
				if (dataType2.IsArray && dataType2.GetArrayRank() == 1)
				{
					dataType = Widen(dataType, dataType2.GetElementType());
				}
				if (dataType2.IsEphemeral())
				{
					flag = true;
				}
			}
		}
		if (dataType.Equals(BuiltinDataType.Void))
		{
			dataType = (flag ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
		}
		IDataType dataType3 = dataType.MakeArrayOrScalar(1);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in interleaveArrayNode.Terminals)
		{
			terminal.DataType = dataType3;
		}
	}

	protected override void VisitLeftShiftRegister(LeftShiftRegister leftShiftRegister)
	{
		bool flag = false;
		IDataType dataType = BuiltinDataType.Void;
		switch (GetStructureTypePropPhase(leftShiftRegister))
		{
		case TypePropPhase.FirstIteration:
		{
			IDataType dataType2 = EphemeralDataType.Void;
			PullInputTypes(leftShiftRegister);
			foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in leftShiftRegister.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput))
			{
				if (IsWiredWithSourcedWire(item))
				{
					dataType2 = Widen(dataType2, item.DataType);
				}
			}
			flag = true;
			dataType = dataType2;
			break;
		}
		case TypePropPhase.StructureNextIterationStart:
			flag = true;
			dataType = leftShiftRegister.AssociatedRightShiftRegister.GetInnerTerminal(0, 0).DataType;
			break;
		default:
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(leftShiftRegister);
			break;
		case TypePropPhase.StructureDone:
			break;
		}
		if (!flag)
		{
			return;
		}
		CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(leftShiftRegister.AssociatedRightShiftRegister);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in leftShiftRegister.Terminals)
		{
			terminal.DataType = dataType;
		}
	}

	protected override void VisitLoopCondition(LoopCondition loopCondition)
	{
		switch (GetStructureTypePropPhase(loopCondition))
		{
		case TypePropPhase.StructureIterationEnd:
		{
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = loopCondition.GetInnerTerminal(0, 0);
			innerTerminal.DataType = BuiltinDataType.Boolean;
			TestRequiredTerminalConnected(innerTerminal);
			break;
		}
		default:
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(loopCondition);
			break;
		case TypePropPhase.StructureDone:
			break;
		}
	}

	protected override void VisitLoopIndex(LoopIndex loopIndex)
	{
		if (GetStructureTypePropPhase(loopIndex) == TypePropPhase.FirstIteration)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = loopIndex.GetInnerTerminal(0, 0);
			innerTerminal.DataType = BuiltinDataType.Int32;
		}
	}

	protected override void VisitLoopMax(LoopMax loopMax)
	{
		if (GetStructureTypePropPhase(loopMax) == TypePropPhase.FirstIteration)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = loopMax.GetInnerTerminal(0, 0);
			NationalInstruments.LabVIEW.DFIR.Terminal outerTerminal = loopMax.GetOuterTerminal(0);
			innerTerminal.DataType = BuiltinDataType.Int32;
			outerTerminal.DataType = BuiltinDataType.Int32;
		}
	}

	protected override void VisitMethodCall(MethodCall methodCall)
	{
		if (methodCall.ResolvedOverload < 0)
		{
			methodCall.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(new NoValidTargetUserMessage(methodCall.TargetName));
		}
		else
		{
			if (!methodCall.Overloads[methodCall.ResolvedOverload].IsVirtualInstrument)
			{
				TestRequiredTerminalsConnected(methodCall.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput));
			}
			object[] customAttributes = methodCall.Overloads[methodCall.ResolvedOverload].GetCustomAttributes(typeof(ObsoleteAttribute), inherit: false);
			if (customAttributes.Count() > 0)
			{
				ObsoleteAttribute obsoleteAttribute = (ObsoleteAttribute)customAttributes[0];
				methodCall.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(new SemanticUserMessage((!obsoleteAttribute.IsError) ? SemanticUserMessageSeverity.Warning : SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This node is marked as obsolete. " + obsoleteAttribute.Message));
			}
		}
		MarkDownstreamNodes(methodCall);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool HasWireSourceChanged(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		if (node is NationalInstruments.LabVIEW.DFIR.Wire wire && wire.Terminals.Count > 0)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal = wire.Terminals[0];
			NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = terminal.ConnectedTerminal;
			if (connectedTerminal != null && connectedTerminal.DataType != terminal.DataType)
			{
				return true;
			}
		}
		return false;
	}

	protected override void VisitNode(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		if (CallingSemanticAnalyzer.IsThisNodeMarkedNeedsTypeProp(node) || HasWireSourceChanged(node))
		{
			CallingSemanticAnalyzer.ClearThisNodeNeedsTypeProp(node);
			ClearTypePropRelatedNodeAndTerminalErrors(node);
			node.AcceptVisitor(this);
			CallingSemanticAnalyzer.Target.TargetCheckNode(node, this);
		}
	}

	private void ClearTypePropRelatedNodeAndTerminalErrors(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		if (!(node is NationalInstruments.LabVIEW.DFIR.Structure))
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in node.Terminals)
			{
				SemanticUserMessageCollection semanticUserMessages = terminal.GetSemanticUserMessages(CallingSemanticAnalyzer);
				if (semanticUserMessages.AreAnyMessagesSet())
				{
					semanticUserMessages.ClearMessages(SemanticUserMessageCategory.Connection);
					semanticUserMessages.ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
					semanticUserMessages.ClearMessages(SemanticUserMessageCategory.CompileTarget);
				}
			}
		}
		SemanticUserMessageCollection semanticUserMessages2 = node.GetSemanticUserMessages(CallingSemanticAnalyzer);
		semanticUserMessages2.ClearMessages(SemanticUserMessageCategory.Connection);
		semanticUserMessages2.ClearMessages(SemanticUserMessageCategory.TypeOrSemantic);
		semanticUserMessages2.ClearMessages(SemanticUserMessageCategory.CompileTarget);
	}

	protected override void VisitPluginNode(PluginNode pluginNode)
	{
		ITypePropagationAccessor typePropagationAccessor = new TypePropagationAccessor(this);
		pluginNode.TypePropagationImplementation.DoTypePropagation(pluginNode, typePropagationAccessor);
	}

	protected override void VisitPrimitive(Primitive primitive)
	{
		PullInputTypes(primitive);
		switch (primitive.TypeSpecificData.Proc)
		{
		case PrimitiveProc.UnaryMathAndLogic:
			PrimitiveTypePropagation.UnaryMathAndLogicTypeProp(this, primitive);
			break;
		case PrimitiveProc.NaryMathAndLogic:
			PrimitiveTypePropagation.NaryMathAndLogicTypeProp(this, primitive);
			break;
		case PrimitiveProc.Comparison:
			PrimitiveTypePropagation.ComparisonTypeProp(this, primitive);
			break;
		case PrimitiveProc.String:
			PrimitiveTypePropagation.StringTypeProp(this, primitive);
			break;
		case PrimitiveProc.Array:
			PrimitiveTypePropagation.ArrayTypeProp(this, primitive);
			break;
		case PrimitiveProc.ClassAndReference:
			PrimitiveTypePropagation.ClassAndReferenceTypeProp(this, primitive);
			break;
		case PrimitiveProc.InputOutput:
			PrimitiveTypePropagation.InputOutputTypeProp(this, primitive);
			break;
		case PrimitiveProc.Miscellaneous:
			PrimitiveTypePropagation.MiscellaneousTypeProp(this, primitive);
			break;
		default:
			primitive.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(CommonNodeUserMessages.UnsupportedNode);
			break;
		}
		for (int i = 0; i < primitive.TypeSpecificData.NumTerminals; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal = primitive.Terminals[i];
			if (!terminal.IsConnected && primitive.GetTypeSpecificTerminalData(i).Required)
			{
				terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.RequiredTerminalUnconnected);
			}
			if (!terminal.IsConnected && NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(terminal) && primitive.GetTypeSpecificTerminalData(i).Recommended)
			{
				terminal.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(TerminalUserMessages.RecommendedTerminalUnconnected);
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected override void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		NationalInstruments.LabVIEW.DFIR.Terminal arrayInTerminal = replaceArraySubsetNode.ArrayInTerminal;
		PullInputTypes(replaceArraySubsetNode);
		int numberOfDimensions = replaceArraySubsetNode.NumberOfDimensions;
		bool flag = !ArrayInputCheck(arrayInTerminal, numberOfDimensions);
		bool flag2 = arrayInTerminal.IsConnected && !arrayInTerminal.ConnectedTerminal.DataType.IsArray;
		bool flag3 = arrayInTerminal.DataType.IsEphemeral();
		if (flag || flag2 || flag3)
		{
			IDataType dataType = (flag ? BuiltinDataType.Void : arrayInTerminal.DataType.GetElementType());
			for (int i = 0; i < replaceArraySubsetNode.NumberOfChunks; i++)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal elementTerminal = replaceArraySubsetNode.GetElementTerminal(i);
				if (IsWiredWithSourcedWire(elementTerminal))
				{
					IDataType type = (elementTerminal.DataType.IsArray ? elementTerminal.DataType.GetElementType() : elementTerminal.DataType);
					dataType = Widen(dataType, type);
				}
			}
			if (dataType.Equals(BuiltinDataType.Void))
			{
				dataType = (flag3 ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
			}
			IDataType dataType2 = dataType.MakeArrayOrScalar((arrayInTerminal.IsConnected && arrayInTerminal.DataType.IsArray) ? arrayInTerminal.DataType.GetArrayRank() : numberOfDimensions);
			arrayInTerminal.DataType = dataType2;
		}
		replaceArraySubsetNode.UpdateFromArrayTerminal();
		if (replaceArraySubsetNode.NumberOfDimensions != replaceArraySubsetNode.NumberOfValidDimensions)
		{
			replaceArraySubsetNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(ArrayNodeSpecificUserMessages.InvalidIndexWired);
		}
		IDataType elementType = arrayInTerminal.DataType.GetElementType();
		int numberOfDimensions2 = replaceArraySubsetNode.NumberOfDimensions;
		IDataType arrayNodeIndexTerminalType = _ArrayNodeIndexTerminalType;
		int num = 0;
		for (int j = 0; j < replaceArraySubsetNode.NumberOfChunks; j++)
		{
			int num2 = 0;
			for (int k = 0; k < numberOfDimensions2; k++)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal indexTerminal = replaceArraySubsetNode.GetIndexTerminal(j, k);
				if (indexTerminal.IsConnected)
				{
					num2++;
				}
				indexTerminal.DataType = arrayNodeIndexTerminalType;
			}
			NationalInstruments.LabVIEW.DFIR.Terminal elementTerminal2 = replaceArraySubsetNode.GetElementTerminal(j);
			IDataType dataType3 = elementTerminal2.DataType;
			int num3 = (dataType3.IsArray ? dataType3.GetArrayRank() : 0);
			if (numberOfDimensions2 == num3 && num2 == 0)
			{
				for (int l = 0; l < numberOfDimensions2; l++)
				{
					TestRequiredTerminalConnected(replaceArraySubsetNode.GetIndexTerminal(j, l));
				}
			}
			if (num2 == 0)
			{
				num2 = ((j == 0) ? 1 : num);
			}
			int num4 = numberOfDimensions2 - num2;
			bool flag4 = num4 == 0;
			bool flag5 = num4 == num3;
			if (!flag5 && flag4)
			{
				flag5 = replaceArraySubsetNode.NumberOfDimensions == num3;
				if (flag5)
				{
					num4 = replaceArraySubsetNode.NumberOfDimensions;
				}
			}
			bool flag6 = elementType.Equals(dataType3.IsArray ? dataType3.GetElementType() : dataType3);
			if (!flag5 || !flag6)
			{
				elementTerminal2.DataType = elementType.MakeArrayOrScalar(num4);
			}
			TestRequiredTerminalConnected(elementTerminal2);
			num = num2;
		}
		replaceArraySubsetNode.ArrayOutTerminal.DataType = replaceArraySubsetNode.ArrayInTerminal.DataType;
	}

	protected override void VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode)
	{
		if (!ArrayInputCheck(reshapeArrayNode.ArrayInTerminal, 1))
		{
			IDataType dataType = reshapeArrayNode.ArrayInTerminal.DataType;
			int numDimensions = ((!dataType.IsArray) ? 1 : dataType.GetArrayRank());
			IDataType baseType = (dataType.IsEphemeral() ? EphemeralDataType.MakeEphemeral(_DefaultArrayNodeBaseType) : _DefaultArrayNodeBaseType);
			IDataType dataType2 = baseType.MakeArrayOrScalar(numDimensions);
			reshapeArrayNode.ArrayInTerminal.DataType = dataType2;
		}
		IEnumerable<NationalInstruments.LabVIEW.DFIR.Terminal> enumerable = reshapeArrayNode.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput);
		TestRequiredTerminalsConnected(enumerable);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in enumerable)
		{
			if (item != reshapeArrayNode.ArrayInTerminal)
			{
				item.DataType = _ArrayNodeIndexTerminalType;
			}
		}
		IDataType dataType3 = reshapeArrayNode.ArrayInTerminal.DataType.GetElementType().MakeArrayOrScalar(reshapeArrayNode.NumberOfDimensions);
		reshapeArrayNode.ArrayOutTerminal.DataType = dataType3;
	}

	protected override void VisitRightShiftRegister(RightShiftRegister rightShiftRegister)
	{
		bool flag = false;
		switch (GetStructureTypePropPhase(rightShiftRegister))
		{
		case TypePropPhase.StructureIterationEnd:
		{
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal2 = rightShiftRegister.GetInnerTerminal(0, 0);
			IDataType dataType = rightShiftRegister.AssociatedLeftShiftRegister.GetInnerTerminal(0, 0).DataType;
			IDataType dataType2 = dataType;
			if (IsWiredWithSourcedWire(innerTerminal2))
			{
				PullInputType(innerTerminal2);
				dataType2 = ((!rightShiftRegister.AssociatedLeftShiftRegister.IsInitialized) ? innerTerminal2.DataType : Widen(dataType, innerTerminal2.DataType));
			}
			innerTerminal2.DataType = dataType2;
			if (!dataType2.Equals(dataType) || (dataType.IsEphemeral() && !dataType2.IsEphemeral()))
			{
				flag = true;
			}
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(rightShiftRegister);
			break;
		}
		case TypePropPhase.StructureDone:
		{
			NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = rightShiftRegister.GetInnerTerminal(0, 0);
			rightShiftRegister.GetOuterTerminal(0).DataType = innerTerminal.DataType;
			TestRequiredTerminalConnected(innerTerminal);
			break;
		}
		default:
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(rightShiftRegister);
			break;
		}
		if (flag)
		{
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(rightShiftRegister.AssociatedLeftShiftRegister);
			SetSomeShiftRegisterChangedFlag(rightShiftRegister);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected override void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		TestRequiredTerminalConnected(scanFromStringNode.InputTerminal);
		Constant constant = null;
		NationalInstruments.LabVIEW.DFIR.Terminal formatStringTerminal = scanFromStringNode.FormatStringTerminal;
		if (formatStringTerminal.IsConnected)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal = formatStringTerminal.ConnectedTerminal.ParentNode.Terminals[0];
			if (terminal.IsConnected)
			{
				constant = terminal.ConnectedTerminal.ParentNode as Constant;
			}
		}
		object obj = constant?.Value;
		if (obj != null && obj is string)
		{
			string input = (string)obj;
			MatchCollection matchCollection = Regex.Matches(input, "(?<!\\{)\\{(?!\\{)(([^}]|\\\\\\})*)\\}");
			int num = matchCollection.Count;
			if (num == 0)
			{
				num = 1;
				scanFromStringNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(StringNodesUserMessages.TooFewFormatSpecifiers);
			}
			if (!scanFromStringNode.TrySetNumberOfChunks(num))
			{
				scanFromStringNode.GetSemanticUserMessages(CallingSemanticAnalyzer).AddMessage(StringNodesUserMessages.InvalidElementWired);
			}
		}
		scanFromStringNode.FormatStringTerminal.DataType = BuiltinDataType.String;
		scanFromStringNode.InputTerminal.DataType = BuiltinDataType.String;
		scanFromStringNode.OutputTerminal.DataType = BuiltinDataType.String;
		scanFromStringNode.ScanOffsetTerminal.DataType = BuiltinDataType.Int32;
		scanFromStringNode.ScanPositionTerminal.DataType = BuiltinDataType.Int32;
		scanFromStringNode.ErrorInputTerminal.DataType = PrimitiveTypePropagation._ErrorClusterType;
		scanFromStringNode.ErrorOutputTerminal.DataType = PrimitiveTypePropagation._ErrorClusterType;
		int numberOfChunks = scanFromStringNode.NumberOfChunks;
		for (int i = 0; i < numberOfChunks; i++)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal elementDefaultValueTerminal = scanFromStringNode.GetElementDefaultValueTerminal(i);
			PullInputType(elementDefaultValueTerminal);
			IDataType dataType = elementDefaultValueTerminal.DataType;
			if (dataType.Equals(BuiltinDataType.Void) || (!dataType.Equals(BuiltinDataType.String) && !dataType.Equals(BuiltinDataType.Boolean) && !dataType.IsNumeric()))
			{
				IDataType dataType2 = (dataType.IsEphemeral() ? EphemeralDataType.MakeEphemeral(BuiltinDataType.Double) : BuiltinDataType.Double);
				elementDefaultValueTerminal.DataType = dataType2;
			}
			scanFromStringNode.GetElementOutputTerminal(i).DataType = elementDefaultValueTerminal.DataType;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected override void VisitStructure(NationalInstruments.LabVIEW.DFIR.Structure structure)
	{
		uint num = GetMaximumNumberOfRetries(structure);
		uint num2 = 1u;
		if (num == 0)
		{
			if (structure is Loop loop)
			{
				num2 = (uint)loop.LeftShiftRegisters.Count;
				num = 2 * num2;
			}
			num++;
			SetMaximumNumberOfRetries(structure, num);
		}
		bool flag = false;
		for (uint num3 = 0u; num3 < num; num3++)
		{
			CallingSemanticAnalyzer.ClearThisNodeNeedsTypeProp(structure);
			ClearSomeShiftRegisterChangedFlag(structure);
			SetTypePropPhase(structure, (num3 != 0) ? TypePropPhase.StructureNextIterationStart : TypePropPhase.FirstIteration);
			foreach (NationalInstruments.LabVIEW.DFIR.BorderNode borderNode in structure.BorderNodes)
			{
				VisitBorderNode(borderNode);
			}
			foreach (NationalInstruments.LabVIEW.DFIR.Diagram diagram in structure.Diagrams)
			{
				diagram.AcceptVisitor(this);
			}
			SetTypePropPhase(structure, TypePropPhase.StructureIterationEnd);
			foreach (NationalInstruments.LabVIEW.DFIR.BorderNode borderNode2 in structure.BorderNodes)
			{
				VisitBorderNode(borderNode2);
			}
			if ((GetSomeShiftRegisterChanged(structure) || CallingSemanticAnalyzer.IsThisNodeMarkedNeedsTypeProp(structure)) && (num3 < num2 || flag))
			{
				continue;
			}
			Loop loop2 = structure as Loop;
			if (flag || loop2 == null)
			{
				break;
			}
			flag = true;
			bool flag2 = false;
			foreach (LeftShiftRegister leftShiftRegister in loop2.LeftShiftRegisters)
			{
				NationalInstruments.LabVIEW.DFIR.Terminal innerTerminal = leftShiftRegister.AssociatedRightShiftRegister.GetInnerTerminal(0, 0);
				IDataType dataType = innerTerminal.DataType;
				if (dataType.IsEphemeral())
				{
					flag2 = true;
					IDataType dataType2 = EphemeralDataType.MakeUnephemeral(dataType);
					innerTerminal.DataType = dataType2;
					CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(leftShiftRegister);
				}
			}
			if (!flag2)
			{
				break;
			}
		}
		SetTypePropPhase(structure, TypePropPhase.StructureDone);
		foreach (NationalInstruments.LabVIEW.DFIR.BorderNode borderNode3 in structure.BorderNodes)
		{
			VisitBorderNode(borderNode3);
		}
	}

	protected override void VisitTunnel(NationalInstruments.LabVIEW.DFIR.Tunnel tunnel)
	{
		TypePropPhase structureTypePropPhase = GetStructureTypePropPhase(tunnel);
		if (!tunnel.HasAttribute(TunnelUsesDefaultValuesForUnwiredCases))
		{
			TestRequiredTerminalsConnected(tunnel.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput));
		}
		if (NationalInstruments.LabVIEW.DFIR.BorderNode.IsInput(tunnel))
		{
			if (structureTypePropPhase != TypePropPhase.FirstIteration)
			{
				return;
			}
			PullInputType(tunnel.GetOuterTerminal(0));
			IDataType dataType = tunnel.GetOuterTerminal(0).DataType;
			IDataType dataType2 = dataType;
			if (tunnel.IsAutoIndexed)
			{
				if (dataType.IsArray)
				{
					int arrayRank = dataType.GetArrayRank();
					dataType2 = dataType.GetElementType().MakeArrayOrScalar(arrayRank - 1);
				}
				else
				{
					dataType = dataType.MakeArrayDataType();
					tunnel.GetOuterTerminal(0).DataType = dataType;
				}
			}
			{
				foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in tunnel.Terminals)
				{
					if (NationalInstruments.LabVIEW.DFIR.Terminal.IsOutput(terminal))
					{
						terminal.DataType = dataType2;
					}
				}
				return;
			}
		}
		if (NationalInstruments.LabVIEW.DFIR.BorderNode.IsOutput(tunnel))
		{
			if (structureTypePropPhase == TypePropPhase.StructureDone)
			{
				IDataType dataType3 = BuiltinDataType.Void;
				foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal2 in tunnel.Terminals)
				{
					if (NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(terminal2) && IsWiredWithSourcedWire(terminal2))
					{
						PullInputType(terminal2);
						dataType3 = Widen(dataType3, terminal2.DataType);
					}
				}
				foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in tunnel.Terminals.Where(NationalInstruments.LabVIEW.DFIR.Terminal.IsInput))
				{
					item.DataType = dataType3;
				}
				IDataType dataType4 = dataType3;
				if (tunnel.IsAutoIndexed)
				{
					dataType4 = ((!dataType3.IsArray) ? dataType3.MakeArrayDataType() : dataType3.GetElementType().MakeArrayDataType(dataType3.GetArrayRank() + 1));
				}
				tunnel.GetOuterTerminal(0).DataType = dataType4;
			}
			else
			{
				CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(tunnel);
			}
			return;
		}
		if (structureTypePropPhase == TypePropPhase.StructureDone)
		{
			IDataType dataType5 = BuiltinDataType.Void;
			foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal3 in tunnel.Terminals)
			{
				PullInputType(terminal3);
				dataType5 = Widen(dataType5, terminal3.DataType);
			}
			{
				foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal4 in tunnel.Terminals)
				{
					terminal4.DataType = dataType5;
				}
				return;
			}
		}
		CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(tunnel);
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		TypeProp();
	}

	protected override void VisitWire(NationalInstruments.LabVIEW.DFIR.Wire wire)
	{
		if (wire.Terminals.Count <= 0)
		{
			return;
		}
		if (GetDiagramTypePropPhase(wire) == TypePropPhase.FirstIteration && wire.GetSemanticUserMessages(CallingSemanticAnalyzer).IsThisMessageSet(WireSpecificUserMessages.CycleBackedge))
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in wire.Terminals)
			{
				terminal.DataType = BuiltinDataType.Void;
				if (NationalInstruments.LabVIEW.DFIR.Terminal.IsConnectedOutput(terminal))
				{
					CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(terminal.ConnectedTerminal.ParentNode);
				}
			}
			CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(wire);
			return;
		}
		PullInputTypes(wire);
		NationalInstruments.LabVIEW.DFIR.Direction direction = wire.Terminals[0].Direction;
		IDataType dataType = BuiltinDataType.Void;
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal2 in wire.Terminals)
		{
			if (terminal2.Direction == direction)
			{
				dataType = Widen(dataType, terminal2.DataType);
			}
			else if (!NationalInstruments.LabVIEW.DFIR.Terminal.IsInput(terminal2) && terminal2.DataType != dataType)
			{
				terminal2.DataType = dataType;
				if (NationalInstruments.LabVIEW.DFIR.Terminal.IsConnectedOutput(terminal2))
				{
					CallingSemanticAnalyzer.MarkOnlyThisNodeNeedsTypeProp(terminal2.ConnectedTerminal.ParentNode);
				}
			}
		}
	}
}
