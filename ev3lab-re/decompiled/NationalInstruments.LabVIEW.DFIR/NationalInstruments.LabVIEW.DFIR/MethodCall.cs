using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class MethodCall : Node
{
	private List<IMethodBase> _overloads;

	private int _resolvedOverload;

	private int[] _callIndexByTerminalIndex;

	public override bool CausesRuntimeSideEffects => true;

	public override bool CausesVIInvariantSideEffects => true;

	public QualifiedName TargetName { get; private set; }

	public override bool IsYielding => true;

	public override bool ReliesOnRuntimeState => true;

	public override bool ReliesOnVIInvariantState => true;

	public int ResolvedOverload
	{
		get
		{
			return _resolvedOverload;
		}
		set
		{
			value.Verify(value >= -1 && value < _overloads.Count, ExceptionGenerator.ArgumentOutOfRange, "value");
			_resolvedOverload = value;
		}
	}

	public ReadOnlyCollection<IMethodBase> Overloads => _overloads.AsReadOnly();

	private MethodCall(Diagram parentDiagram, IList<IMethodBase> overloads, int numTerminals, QualifiedName targetName)
		: base(parentDiagram)
	{
		overloads.VerifyArgumentIsNotNull("overloads");
		foreach (IMethodBase overload in overloads)
		{
			overload.VerifyArgumentIsNotNull("overloads' member");
		}
		numTerminals.Verify(numTerminals >= 0, ExceptionGenerator.Argument, "numTerminals");
		TargetName = targetName;
		_overloads = new List<IMethodBase>(overloads);
		ResolvedOverload = -1;
		for (int i = 0; i < numTerminals; i++)
		{
			CreateTerminal(Direction.Unknown);
		}
		_callIndexByTerminalIndex = new int[numTerminals];
	}

	private MethodCall(Diagram newParentDiagram, MethodCall nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		TargetName = nodeToCopy.TargetName;
		_overloads = new List<IMethodBase>(nodeToCopy.Overloads);
		ResolvedOverload = nodeToCopy.ResolvedOverload;
		_callIndexByTerminalIndex = (int[])nodeToCopy._callIndexByTerminalIndex.Clone();
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new MethodCall((Diagram)newParentNode, this, copyInfo);
	}

	public int GetCallIndexFromTerminal(Terminal terminal)
	{
		return _callIndexByTerminalIndex[terminal.Index];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static MethodCall Create(Diagram parentDiagram, IList<IMethodBase> overloads, int numTerminals, QualifiedName targetName)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new MethodCall(parentDiagram, overloads, numTerminals, targetName);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitMethodCall(this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void UpdateTerminals()
	{
		if (ResolvedOverload < 0)
		{
			return;
		}
		IMethodBase methodBase = Overloads[ResolvedOverload];
		IParameterInfo[] parameters = methodBase.GetParameters();
		int num = parameters.Length;
		if (!methodBase.IsStatic)
		{
			num++;
			if (!methodBase.IsConstructor)
			{
				num++;
			}
		}
		num += parameters.Count((IParameterInfo pi) => ParameterNeedsTwoTerminals(pi));
		IParameterInfo parameterInfo = ((!(methodBase is IMethodInfo)) ? null : (methodBase as IMethodInfo).ReturnParameter);
		bool flag = parameterInfo != null && parameterInfo.ParameterType != BuiltinDataType.Void;
		if (flag)
		{
			num++;
		}
		SetNumberOfTerminals(num);
		_callIndexByTerminalIndex = new int[num];
		int num2 = 0;
		if (!methodBase.IsStatic)
		{
			Terminal terminal = null;
			if (!methodBase.IsConstructor)
			{
				_callIndexByTerminalIndex[num2] = -1;
				terminal = Terminals[num2++];
				terminal.Direction = Direction.Input;
				terminal.DataType = methodBase.DeclaringType;
			}
			_callIndexByTerminalIndex[num2] = -1;
			terminal = Terminals[num2++];
			terminal.Direction = Direction.Output;
			terminal.DataType = methodBase.DeclaringType;
		}
		IParameterInfo[] array = parameters;
		foreach (IParameterInfo parameterInfo2 in array)
		{
			_callIndexByTerminalIndex[num2] = parameterInfo2.Position;
			Terminal terminal2 = Terminals[num2++];
			terminal2.Direction = (parameterInfo2.IsOut ? Direction.Output : Direction.Input);
			IDataType dataType = (terminal2.DataType = (parameterInfo2.ParameterType.IsByRef ? parameterInfo2.ParameterType.GetElementType() : parameterInfo2.ParameterType));
			if (ParameterNeedsTwoTerminals(parameterInfo2))
			{
				_callIndexByTerminalIndex[num2] = parameterInfo2.Position;
				terminal2 = Terminals[num2++];
				terminal2.Direction = Direction.Output;
				terminal2.DataType = dataType;
			}
		}
		if (flag)
		{
			Terminal terminal3 = Terminals[num2];
			_callIndexByTerminalIndex[num2] = parameterInfo.Position;
			terminal3.Direction = Direction.Output;
			terminal3.DataType = parameterInfo.ParameterType;
		}
	}

	public static bool ParameterNeedsTwoTerminals(IParameterInfo parameter)
	{
		parameter.VerifyArgumentIsNotNull("parameter");
		if (!parameter.IsOut && !parameter.IsIn)
		{
			if (!parameter.ParameterType.IsByRef)
			{
				return !IsValueOrImmutableClass(parameter.ParameterType);
			}
			return true;
		}
		return false;
	}

	private static bool IsValueOrImmutableClass(IDataType iDataType)
	{
		iDataType.VerifyArgumentIsNotNull("iDataType");
		if (!iDataType.IsValueType)
		{
			return iDataType == BuiltinDataType.String;
		}
		return true;
	}
}
