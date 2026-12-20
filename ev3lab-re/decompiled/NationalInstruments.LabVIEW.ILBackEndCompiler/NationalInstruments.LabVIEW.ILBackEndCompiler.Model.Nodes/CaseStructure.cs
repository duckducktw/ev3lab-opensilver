using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class CaseStructure : Structure
{
	private List<List<DataRange>> _ranges;

	private int _defaultCaseDiagramIndex;

	private readonly bool _caseSensitiveCompare;

	private Tunnel CaseSelector { get; set; }

	internal int DefaultCaseDiagramIndex => _defaultCaseDiagramIndex;

	internal override bool DiagramShouldGenerateMethod => true;

	internal ReadOnlyCollection<ReadOnlyCollection<DataRange>> Ranges => _ranges.Aggregate(new List<ReadOnlyCollection<DataRange>>(), (List<ReadOnlyCollection<DataRange>> outerList, List<DataRange> list) =>
	{
		outerList.Add(list.AsReadOnly());
		return outerList;
	}).AsReadOnly();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nodeid", Justification = "TODO")]
	public CaseStructure(Element parent, int nodeid)
		: base(parent, nodeid, "CaseStructure")
	{
		_ranges = new List<List<DataRange>>();
		_defaultCaseDiagramIndex = -1;
		_caseSensitiveCompare = true;
	}

	public void AddRange(DataRange range, int diagramIndex)
	{
		while (_ranges.Count <= diagramIndex)
		{
			_ranges.Add(new List<DataRange>());
		}
		_ranges[diagramIndex].Add(range);
	}

	public void SetDefaultCase(int diagramIndex)
	{
		if (_defaultCaseDiagramIndex >= 0)
		{
			throw new InvalidOperationException("Can only set one default case.");
		}
		_defaultCaseDiagramIndex = diagramIndex;
	}

	public Tunnel CreateCaseSelector()
	{
		CaseSelector = new Tunnel(this, Id, BorderNodeDirection.Input, isIndexing: false);
		return CaseSelector;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		Label arg = generator.DefineLabel();
		if (_defaultCaseDiagramIndex == -1)
		{
			_defaultCaseDiagramIndex = 0;
			for (int i = 1; i < Diagrams.Count; i++)
			{
				if (_ranges[i].Count > _ranges[_defaultCaseDiagramIndex].Count)
				{
					_defaultCaseDiagramIndex = i;
				}
			}
		}
		IStackObject stackObject = CaseSelector.GetOuterTerminal();
		if (stackObject.GetStackType() != CaseSelector.GetOuterTerminal().InputWire.InputTerminal.TerminalType)
		{
			stackObject = new LocalStackObject(CaseSelector.GetOuterTerminal().TerminalType);
			CaseSelector.GetOuterTerminal().LoadOnStack(generator);
			stackObject.StoreFromStack(generator);
		}
		else if (stackObject.GetStackType() == BuiltinDataType.FromType(typeof(Error)))
		{
			stackObject = new LocalStackObject(BuiltinDataType.Boolean);
			CaseSelector.GetOuterTerminal().LoadOnStack(generator);
			generator.ConvertStackValue(CaseSelector.GetOuterTerminal().GetStackType(), BuiltinDataType.Boolean);
			stackObject.StoreFromStack(generator);
		}
		int num = -1;
		foreach (Diagram diagram in Diagrams)
		{
			_ = diagram;
			num++;
			if (num == _defaultCaseDiagramIndex)
			{
				continue;
			}
			Label label = generator.DefineLabel();
			Label label2 = generator.DefineLabel();
			DataRange dataRange = _ranges[num][_ranges[num].Count - 1];
			foreach (DataRange item in _ranges[num])
			{
				bool isLastRange = item == dataRange;
				if (stackObject.GetStackType() == BuiltinDataType.Boolean)
				{
					GenerateBooleanRangeCheck(generator, stackObject, item, isLastRange, label, label2);
				}
				else if (stackObject.GetStackType() == BuiltinDataType.String)
				{
					GenerateStringRangeCheck(generator, stackObject, item, isLastRange, label, label2);
				}
				else
				{
					GenerateNumericRangeCheck(generator, stackObject, item, isLastRange, label, label2);
				}
			}
			generator.MarkLabel(label);
			GenerateCallToSubdiagramMethod(generator, Diagrams[num].MethodBuilder);
			generator.Emit(OpCodes.Br, arg);
			generator.MarkLabel(label2);
		}
		if (_defaultCaseDiagramIndex >= 0)
		{
			GenerateCallToSubdiagramMethod(generator, Diagrams[_defaultCaseDiagramIndex].MethodBuilder);
		}
		generator.MarkLabel(arg);
		foreach (Diagram diagram2 in Diagrams)
		{
			foreach (BorderNode borderNode in BorderNodes)
			{
				borderNode.Initialize(diagram2);
				borderNode.CompileAtBeginningOfDiagram(diagram2);
			}
			diagram2.Compile();
			foreach (BorderNode borderNode2 in BorderNodes)
			{
				borderNode2.CompileAtEndOfDiagram(diagram2);
				borderNode2.Finish(diagram2);
			}
			diagram2.ILGenerator.Emit(OpCodes.Ret);
		}
		Compiled = true;
	}

	internal override void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
		foreach (Diagram diagram in Diagrams)
		{
			diagram.DefineMethod(typeBuilderInfo, isSubDiagram: true, MethodAttributes.Private);
		}
		base.CompileTypes(typeBuilderInfo);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GenerateNumericRangeCheck(ILGeneratorWrapper generator, IStackObject caseSelector, DataRange range, bool isLastRange, Label executeCaseLabel, Label skipCaseLabel)
	{
		if (range.IsSingleValue)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.LowValue, caseSelector.GetStackType());
			if (isLastRange)
			{
				generator.Emit(OpCodes.Bne_Un, skipCaseLabel);
			}
			else
			{
				generator.Emit(OpCodes.Beq, executeCaseLabel);
			}
			return;
		}
		Label arg = generator.DefineLabel();
		bool flag = false;
		if (!range.IsRangeToNegativeInfinity)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.LowValue, caseSelector.GetStackType());
			if (isLastRange)
			{
				generator.EmitTypedOp(OpCodes.Blt, skipCaseLabel, caseSelector.GetStackType());
			}
			else if (!range.IsRangeToPositiveInfinity)
			{
				flag = true;
				generator.EmitTypedOp(OpCodes.Blt, skipCaseLabel, caseSelector.GetStackType());
			}
			else
			{
				generator.EmitTypedOp(OpCodes.Bge, executeCaseLabel, caseSelector.GetStackType());
			}
		}
		if (!range.IsRangeToPositiveInfinity)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.HighValue, caseSelector.GetStackType());
			if (isLastRange)
			{
				generator.EmitTypedOp(OpCodes.Bgt, skipCaseLabel, caseSelector.GetStackType());
			}
			else
			{
				generator.EmitTypedOp(OpCodes.Ble, executeCaseLabel, caseSelector.GetStackType());
			}
		}
		if (flag)
		{
			generator.MarkLabel(arg);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GenerateBooleanRangeCheck(ILGeneratorWrapper generator, IStackObject caseSelector, DataRange range, bool isLastRange, Label executeCaseLabel, Label skipCaseLabel)
	{
		if (range.IsSingleValue)
		{
			caseSelector.LoadOnStack(generator);
			bool flag = (bool)range.LowValue;
			if (isLastRange)
			{
				if (flag)
				{
					generator.Emit(OpCodes.Brfalse, skipCaseLabel);
				}
				else
				{
					generator.Emit(OpCodes.Brtrue, skipCaseLabel);
				}
			}
			else if (flag)
			{
				generator.Emit(OpCodes.Brtrue, executeCaseLabel);
			}
			else
			{
				generator.Emit(OpCodes.Brfalse, executeCaseLabel);
			}
			return;
		}
		throw new InvalidOperationException("Is it possible to have a boolean range?");
	}

	private void GenerateStringRangeCheck(ILGeneratorWrapper generator, IStackObject caseSelector, DataRange range, bool isLastRange, Label executeCaseLabel, Label skipCaseLabel)
	{
		MethodInfo method = typeof(string).GetMethod("Compare", new Type[3]
		{
			typeof(string),
			typeof(string),
			typeof(StringComparison)
		});
		StringComparison stringComparison = (_caseSensitiveCompare ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
		ConstantStackObject constantStackObject = new ConstantStackObject(stringComparison);
		if (range.IsSingleValue)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.LowValue, caseSelector.GetStackType());
			constantStackObject.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Ldc_I4_0);
			if (isLastRange)
			{
				generator.Emit(OpCodes.Bne_Un, skipCaseLabel);
			}
			else
			{
				generator.Emit(OpCodes.Beq, executeCaseLabel);
			}
			return;
		}
		Label arg = generator.DefineLabel();
		bool flag = false;
		if (!range.IsRangeToNegativeInfinity)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.LowValue, caseSelector.GetStackType());
			constantStackObject.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Ldc_I4_0);
			if (isLastRange)
			{
				generator.EmitTypedOp(OpCodes.Blt, skipCaseLabel, BuiltinDataType.Int32);
			}
			else if (!range.IsRangeToPositiveInfinity)
			{
				flag = true;
				generator.EmitTypedOp(OpCodes.Blt, arg, BuiltinDataType.Int32);
			}
			else
			{
				generator.EmitTypedOp(OpCodes.Bge, executeCaseLabel, BuiltinDataType.Int32);
			}
		}
		if (!range.IsRangeToPositiveInfinity)
		{
			caseSelector.LoadOnStack(generator);
			generator.LoadConstantOnTheStack(range.HighValue, caseSelector.GetStackType());
			constantStackObject.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Ldc_I4_0);
			if (isLastRange)
			{
				generator.EmitTypedOp(OpCodes.Bge, skipCaseLabel, BuiltinDataType.Int32);
			}
			else
			{
				generator.EmitTypedOp(OpCodes.Blt, executeCaseLabel, BuiltinDataType.Int32);
			}
		}
		if (flag)
		{
			generator.MarkLabel(arg);
		}
	}
}
