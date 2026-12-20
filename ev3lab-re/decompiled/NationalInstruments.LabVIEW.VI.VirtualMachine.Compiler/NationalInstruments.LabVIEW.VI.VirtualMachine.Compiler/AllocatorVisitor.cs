using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;

public class AllocatorVisitor : NodeVisitor
{
	private ModuleBuilder _moduleBuilder;

	private ViBuilder _viBuilder;

	private static Dictionary<TypeCode, object> _typeCodeToNegativeInfinity;

	private static Dictionary<TypeCode, object> _typeCodeToPositiveInfinity;

	private AllocatorDictionary AllocatorDictionary => _moduleBuilder.AllocatorDictionary;

	public AllocatorVisitor(ModuleBuilder builder)
	{
		_moduleBuilder = builder;
		InitializeInfinityMaps();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void InitializeInfinityMaps()
	{
		_typeCodeToNegativeInfinity = new Dictionary<TypeCode, object>();
		_typeCodeToNegativeInfinity.Add(TypeCode.Byte, (byte)0);
		_typeCodeToNegativeInfinity.Add(TypeCode.SByte, sbyte.MinValue);
		_typeCodeToNegativeInfinity.Add(TypeCode.Int16, short.MinValue);
		_typeCodeToNegativeInfinity.Add(TypeCode.Int32, int.MinValue);
		_typeCodeToNegativeInfinity.Add(TypeCode.UInt16, (ushort)0);
		_typeCodeToNegativeInfinity.Add(TypeCode.UInt32, 0u);
		_typeCodeToNegativeInfinity.Add(TypeCode.Int64, int.MinValue);
		_typeCodeToNegativeInfinity.Add(TypeCode.UInt64, uint.MaxValue);
		_typeCodeToPositiveInfinity = new Dictionary<TypeCode, object>();
		_typeCodeToPositiveInfinity.Add(TypeCode.Byte, byte.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.SByte, sbyte.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.Int16, short.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.Int32, int.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.UInt16, ushort.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.UInt32, uint.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.Int64, int.MaxValue);
		_typeCodeToPositiveInfinity.Add(TypeCode.UInt64, uint.MaxValue);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "type", Justification = "TODO")]
	public void AddIfNew(string constantName, IDataType type, object value)
	{
		AllocatorDictionary.TryGetValue(constantName, out var value2);
		if (value2 == null)
		{
			value2 = _moduleBuilder.DefineConstant(value);
			AllocatorDictionary.Add(constantName, value2);
		}
	}

	public void AddIfNew(string name, DataBuilder db)
	{
		AllocatorDictionary.TryGetValue(name, out var value);
		if (value == null)
		{
			AllocatorDictionary.Add(name, db);
		}
	}

	protected override void VisitConstant(Constant constant)
	{
		if (constant.OutputTerminal.IsConnected)
		{
			DataBuilder value = ((!constant.DataType.IsArray && constant.DataType != BuiltinDataType.String) ? _moduleBuilder.DefineConstant(constant.Value) : _moduleBuilder.DefineGlobal(constant.DataType, constant.Value));
			AllocatorDictionary.Add(constant.Terminals[0], value);
		}
	}

	protected override void VisitWire(Wire wire)
	{
		Terminal terminal = wire.Terminals.Where((Terminal terminal2) => terminal2.Direction == Direction.Input).Single();
		LogicException.Assert(terminal.ConnectedTerminal != null);
		DataBuilder dataBuilder = AllocatorDictionary.Find(terminal.ConnectedTerminal);
		if (dataBuilder == null)
		{
			return;
		}
		foreach (Terminal terminal2 in wire.Terminals)
		{
			if (terminal2.Direction == Direction.Output && terminal2.IsConnected)
			{
				AllocatorDictionary.Add(terminal2.ConnectedTerminal, dataBuilder);
			}
		}
	}

	protected override void VisitCaseSelector(NationalInstruments.LabVIEW.DFIR.CaseSelector caseSelector)
	{
		foreach (Terminal terminal in caseSelector.Terminals)
		{
			if (terminal.Direction == Direction.Output)
			{
				DataBuilder value = AllocatorDictionary.Find(caseSelector.GetOuterTerminal(0));
				AllocatorDictionary.Add(terminal, value);
			}
		}
	}

	protected override void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		DataBuilder value = _viBuilder.DefineLocal(formatIntoStringNode.OutputTerminal.DataType, string.Empty);
		AllocatorDictionary.Add(formatIntoStringNode.OutputTerminal, value);
	}

	protected override void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		foreach (Terminal terminal in scanFromStringNode.Terminals)
		{
			if (terminal.Direction == Direction.Input && !terminal.IsConnected && terminal.DataType != BuiltinDataType.FromType(typeof(Error)))
			{
				DataBuilder value = _moduleBuilder.DefineGlobal(terminal.DataType, null);
				AllocatorDictionary.Add(terminal, value);
			}
			else if (terminal.Direction == Direction.Output && terminal.DataType != BuiltinDataType.FromType(typeof(Error)))
			{
				DataBuilder value2 = _viBuilder.DefineLocal(terminal.DataType);
				AllocatorDictionary.Add(terminal, value2);
			}
		}
	}

	protected override void VisitNode(Node node)
	{
		foreach (Terminal terminal in node.Terminals)
		{
			if (terminal.Direction == Direction.Input && !terminal.IsConnected)
			{
				DataBuilder value = _moduleBuilder.DefineGlobal(terminal.DataType, null);
				AllocatorDictionary.Add(terminal, value);
			}
			else if (terminal.Direction == Direction.Output)
			{
				DataBuilder value2 = _viBuilder.DefineLocal(terminal.DataType);
				AllocatorDictionary.Add(terminal, value2);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool TreatParameterAsInOutTerminalPair(IParameterInfo parameterInfo)
	{
		if (parameterInfo.ParameterType.IsByRef)
		{
			return true;
		}
		object[] customAttributes = parameterInfo.GetCustomAttributes(typeof(InOutTerminal), inherit: false);
		return customAttributes.Length > 0;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected override void VisitMethodCall(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall)
	{
		IDataType dataType = X3SequenceWireDataType.DataType;
		IParameterInfo[] parameters = methodCall.Overloads[methodCall.ResolvedOverload].GetParameters();
		DataBuilder dataBuilder = null;
		IMethodInfo methodInfo = (IMethodInfo)methodCall.Overloads[methodCall.ResolvedOverload];
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(CustomTargetMnemonic), inherit: false);
		if (customAttributes.Length == 1 && (customAttributes[0] as CustomTargetMnemonic).Value.Equals("StartBlock"))
		{
			DataBuilder db = _moduleBuilder.DefineGlobal(BuiltinDataType.Byte, null);
			string name = "StartBlock:" + methodCall.VI.Name + ":" + methodCall.SourceNodeId;
			AddIfNew(name, db);
			{
				foreach (Terminal terminal in methodCall.Terminals)
				{
					if (terminal.Direction == Direction.Output && terminal.DataType != dataType)
					{
						DataBuilder value = _viBuilder.DefineLocal(terminal.DataType);
						AllocatorDictionary.Add(terminal, value);
					}
				}
				return;
			}
		}
		if (customAttributes.Length == 1 && (customAttributes[0] as CustomTargetMnemonic).Value.Equals("Global"))
		{
			if (methodCall.TargetName.Leaf.Equals(Globals.SetGlobalVariable))
			{
				DataBuilder db2 = _moduleBuilder.DefineGlobal(methodCall.Terminals[1].DataType, null);
				string name2 = (string)AllocatorDictionary.Find(methodCall.Terminals[0]).Value;
				AddIfNew(name2, db2);
			}
			else
			{
				DataBuilder value2 = _viBuilder.DefineLocal(methodCall.Terminals[1].DataType);
				AllocatorDictionary.Add(methodCall.Terminals[1], value2);
			}
			return;
		}
		if (customAttributes.Length == 1 && (customAttributes[0] as CustomTargetMnemonic).Value.Equals("RxeSysCall"))
		{
			int num = 0;
			{
				foreach (Terminal terminal2 in methodCall.Terminals)
				{
					DataBuilder value = AllocatorDictionary.Find(terminal2);
					dataBuilder = (TreatParameterAsInOutTerminalPair(parameters[num]) ? value : null);
					if (terminal2.Direction == Direction.Output)
					{
						value = _viBuilder.DefineLocal(terminal2.DataType);
						AllocatorDictionary.Add(terminal2, value);
					}
				}
				return;
			}
		}
		int num2 = 0;
		foreach (Terminal terminal3 in methodCall.Terminals)
		{
			if (terminal3.Direction == Direction.Input && terminal3.DataType != dataType)
			{
				if (terminal3.IsConnected)
				{
					DataBuilder value = AllocatorDictionary.Find(terminal3);
					LogicException.Assert(AllocatorDictionary.Find(terminal3) != null);
					dataBuilder = (TreatParameterAsInOutTerminalPair(parameters[num2]) ? value : null);
				}
			}
			else if (terminal3.Direction == Direction.Output && terminal3.DataType != dataType)
			{
				DataBuilder value;
				if (dataBuilder != null)
				{
					value = dataBuilder;
					dataBuilder = null;
					num2--;
				}
				else
				{
					value = _viBuilder.DefineLocal(terminal3.DataType);
				}
				AllocatorDictionary.Add(terminal3, value);
			}
			num2++;
		}
		if (methodCall.Overloads[methodCall.ResolvedOverload] is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument)
		{
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = methodCall.Overloads[methodCall.ResolvedOverload] as NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument;
			DataBuilder dataBuilder2 = _moduleBuilder.DefineMutex();
			string name3 = virtualInstrument.Name.ToString();
			AddIfNew(name3, dataBuilder2);
			ViBuilder viBuilder = _moduleBuilder.CreateOrGetVI(virtualInstrument.Name.ToString(), virtualInstrument.IsReentrant);
			DataBuilder callingClumpStore = viBuilder.DefineLocal(BuiltinDataType.UInt32, null);
			viBuilder.RootClump.CallingClumpStore = callingClumpStore;
			viBuilder.MyMutex = dataBuilder2;
			viBuilder.IsSubVI = true;
		}
	}

	protected override void VisitVirtualInstrument(NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument)
	{
		_viBuilder = _moduleBuilder.CreateOrGetVI(virtualInstrument.Name, virtualInstrument.IsReentrant);
		virtualInstrument.Diagrams[0].AcceptVisitor(this);
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
	}

	protected override void VisitLoop(NationalInstruments.LabVIEW.DFIR.Loop loop)
	{
		VisitStructure(loop);
	}

	protected override void VisitStructure(Structure structure)
	{
		foreach (BorderNode item in structure.BorderNodes.Where((BorderNode node) => node.Direction == Direction.Input))
		{
			item.AcceptVisitor(this);
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
		}
		foreach (BorderNode item2 in structure.BorderNodes.Where((BorderNode node) => node.Direction == Direction.Output && !(node is NationalInstruments.LabVIEW.DFIR.LoopCondition)))
		{
			item2.AcceptVisitor(this);
		}
	}

	protected override void VisitCaseStructure(NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure)
	{
		foreach (CaseSelectorRange range in caseStructure.Selector.Ranges)
		{
			IDataType dataType = range.Range.DataType;
			if (range.DiagramIndex != caseStructure.Selector.DefaultDiagramIndex)
			{
				if (range.Range.IsSingleValue)
				{
					DataBuilder dataBuilder = null;
					IDataType dataType2 = range.Range.LowValue.GetDataType();
					dataBuilder = ((!dataType2.IsArray && dataType2 != BuiltinDataType.String) ? _moduleBuilder.DefineConstant(range.Range.LowValue) : _moduleBuilder.DefineGlobal(dataType2, range.Range.LowValue));
					AllocatorDictionary.Add(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.Low), dataBuilder);
					continue;
				}
				LogicException.Assert(_typeCodeToNegativeInfinity.ContainsKey(dataType.TypeCode), "Range TypeCode for negative infinity is not valid integer type");
				LogicException.Assert(_typeCodeToPositiveInfinity.ContainsKey(dataType.TypeCode), "Range TypeCode for positive infinity is not valid integer type");
				object obj = _typeCodeToNegativeInfinity[dataType.TypeCode];
				object obj2 = _typeCodeToPositiveInfinity[dataType.TypeCode];
				object value = (range.Range.IsRangeToNegativeInfinity ? obj : range.Range.LowValue);
				object value2 = (range.Range.IsRangeToPositiveInfinity ? obj2 : range.Range.HighValue);
				DataBuilder value3 = _moduleBuilder.DefineConstant(value);
				DataBuilder value4 = _moduleBuilder.DefineConstant(value2);
				AllocatorDictionary.Add(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.Low), value3);
				AllocatorDictionary.Add(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.High), value4);
			}
		}
		VisitStructure(caseStructure);
	}

	protected override void VisitWhileLoop(NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop)
	{
		VisitLoop(whileLoop);
	}

	protected override void VisitLeftShiftRegister(NationalInstruments.LabVIEW.DFIR.LeftShiftRegister leftShiftRegister)
	{
		DataBuilder value = _viBuilder.DefineLocal(leftShiftRegister.Terminals[0].DataType);
		AllocatorDictionary.Add(leftShiftRegister.GetInnerTerminal(0, 0), value);
		value = _viBuilder.DefineLocal(leftShiftRegister.Terminals[0].DataType);
		AllocatorDictionary.Add(leftShiftRegister, value);
	}

	protected override void VisitRightShiftRegister(NationalInstruments.LabVIEW.DFIR.RightShiftRegister rightShiftRegister)
	{
		DataBuilder value = AllocatorDictionary.Find(rightShiftRegister.GetInnerTerminal(0, 0));
		AllocatorDictionary.Add(rightShiftRegister.GetOuterTerminal(0), value);
	}

	protected override void VisitTunnel(Tunnel tunnel)
	{
		if (tunnel.Direction == Direction.Input)
		{
			DataBuilder value = AllocatorDictionary.Find(tunnel.GetOuterTerminal(0));
			{
				foreach (Terminal item in tunnel.Terminals.Where((Terminal t) => t.Direction == Direction.Output))
				{
					AllocatorDictionary.Add(item, value);
				}
				return;
			}
		}
		if (tunnel.ParentStructure is NationalInstruments.LabVIEW.DFIR.CaseStructure)
		{
			DataBuilder value = _viBuilder.DefineLocal(tunnel.Terminals[0].DataType);
			AllocatorDictionary.Add(tunnel.GetOuterTerminal(0), value);
		}
		else
		{
			DataBuilder value = AllocatorDictionary.Find(tunnel.GetInnerTerminal(0, 0));
			AllocatorDictionary.Add(tunnel.GetOuterTerminal(0), value);
		}
	}

	protected override void VisitDataAccessor(NationalInstruments.LabVIEW.DFIR.DataAccessor dataAccessor)
	{
		if (dataAccessor.DataItem.DataType == X3SequenceWireDataType.DataType)
		{
			return;
		}
		bool flag = true;
		DataBuilder dataBuilder;
		if (dataAccessor.Terminal.DataType.TypeCode == TypeCode.String || dataAccessor.Terminal.DataType.IsArray)
		{
			dataBuilder = AllocatorDictionary.Find(dataAccessor.DataItem);
			if (dataBuilder == null)
			{
				object value = dataAccessor.DataItem.DefaultValue ?? dataAccessor.Terminal.DataType.CreateDefaultValue();
				dataBuilder = ((!_viBuilder.IsSubVI) ? _moduleBuilder.DefineGlobal(dataAccessor.Terminal.DataType, value) : _viBuilder.DefineLocal(dataAccessor.Terminal.DataType, value));
				AllocatorDictionary.Add(dataAccessor.DataItem, dataBuilder);
			}
			else
			{
				flag = false;
			}
		}
		else
		{
			dataBuilder = AllocatorDictionary.Find(dataAccessor.DataItem);
			if (dataBuilder == null)
			{
				dataBuilder = ((dataAccessor.DataItem.DefaultValue != null) ? _viBuilder.DefineLocal(dataAccessor.Terminal.DataType, dataAccessor.DataItem.DefaultValue) : _viBuilder.DefineLocal(dataAccessor.Terminal.DataType));
				AllocatorDictionary.Add(dataAccessor.DataItem, dataBuilder);
			}
			else
			{
				flag = false;
			}
		}
		if (dataAccessor.Terminal.Direction == Direction.Input)
		{
			AllocatorDictionary.Add(dataAccessor, dataBuilder);
		}
		else
		{
			AllocatorDictionary.Add(dataAccessor.Terminal, dataBuilder);
		}
		DataItemConnectorPaneConfiguration connectorPaneConfiguration = dataAccessor.DataItem.ConnectorPaneConfiguration;
		if (connectorPaneConfiguration != DataItemConnectorPaneConfiguration.None && flag)
		{
			Parameter item = new Parameter(dataBuilder, dataBuilder.BuilderType, dataAccessor.DataItem.ConnectorPaneIndex, connectorPaneConfiguration == DataItemConnectorPaneConfiguration.Input || connectorPaneConfiguration == DataItemConnectorPaneConfiguration.InputOutput, connectorPaneConfiguration == DataItemConnectorPaneConfiguration.Output || connectorPaneConfiguration == DataItemConnectorPaneConfiguration.InputOutput);
			_moduleBuilder.CreateOrGetVI(dataAccessor.VI.Name, dataAccessor.VI.IsReentrant).Parameters.Add(item);
		}
	}

	protected override void VisitPrimitive(NationalInstruments.LabVIEW.DFIR.Primitive primitive)
	{
		if (primitive is StringSubsetPrimitive stringSubsetPrimitive)
		{
			{
				foreach (Terminal terminal in stringSubsetPrimitive.Terminals)
				{
					if (terminal.Direction == Direction.Input && !terminal.IsConnected)
					{
						if (terminal != stringSubsetPrimitive.LengthTerminal)
						{
							DataBuilder value = _moduleBuilder.DefineGlobal(terminal.DataType, null);
							AllocatorDictionary.Add(terminal, value);
						}
					}
					else if (terminal.Direction == Direction.Output)
					{
						DataBuilder value2 = _viBuilder.DefineLocal(terminal.DataType);
						AllocatorDictionary.Add(terminal, value2);
					}
				}
				return;
			}
		}
		VisitNode(primitive);
	}

	protected override void VisitConfigurableGlobal(ConfigurableGlobal configurableGlobal)
	{
		foreach (Terminal terminal in configurableGlobal.Terminals)
		{
			string text = configurableGlobal.Identifier + terminal.DataType.ToString();
			if (!AllocatorDictionary.TryGetValue(text, out var value))
			{
				object value2 = (terminal.DataType.Equals(BuiltinDataType.String) ? string.Empty : null);
				value = _moduleBuilder.DefineGlobal(terminal.DataType, value2);
				AddIfNew(text, value);
			}
			if (terminal.Direction == Direction.Output)
			{
				DataBuilder value3 = _viBuilder.DefineLocal(terminal.DataType);
				AllocatorDictionary.Add(terminal, value3);
			}
		}
	}
}
