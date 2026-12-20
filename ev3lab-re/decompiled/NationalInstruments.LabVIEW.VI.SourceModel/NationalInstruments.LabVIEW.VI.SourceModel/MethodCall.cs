using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MethodCall : Node, IFileStructure, IQualifiedDependency, IQualifiedDependent
{
	private QualifiedName _targetName;

	private HashSet<IMethodBase> _possibleMethods = new HashSet<IMethodBase>();

	private IMethodBase _selectedMethod;

	public static readonly double DefaultWidth = 28.0;

	public static readonly string ThisPointerName = "reference";

	public QualifiedName Target
	{
		get
		{
			return _targetName;
		}
		set
		{
			if (_targetName != value)
			{
				QualifiedName targetName = _targetName;
				SetTargetName(value, forUndoRedo: false);
				TransactionRecruiter.EnlistPropertyItem(this, "Target", targetName, _targetName, (QualifiedName t, TransactionItemCallbackReason _) =>
				{
					ChangeTargetForUndoRedo(t);
				}, TransactionHints.Semantic | TransactionHints.Visual);
				ChangeTargetHelper(_targetName, targetName);
			}
		}
	}

	public IMethodBase SelectedMethod => _selectedMethod;

	public IEnumerable<IMethodBase> PossibleMethods => _possibleMethods;

	public string FileName => Target.Leaf;

	public IEnumerable<IQualifiedDependency> Dependencies
	{
		get
		{
			yield return this;
		}
	}

	public IQualifiedScope ParentScope => this.GetParentScope();

	public IQualifiedDependent Dependent => this;

	public string DependentPropertyName => "Target";

	public QualifiedName Name => _targetName;

	public IEnumerable<IQualifiedObject> QualifiedObjects => _possibleMethods.OfType<IQualifiedObject>();

	protected virtual IMethodBase MethodInfoForTerminals => _selectedMethod;

	public MethodCall()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Size minimumSize = MinimumSize;
		Width = minimumSize.Width;
		Size minimumSize2 = MinimumSize;
		Height = minimumSize2.Height;
		_targetName = QualifiedName.Empty;
	}

	protected override Documentation CreateDocumentation()
	{
		return new MethodCallDocumentation(this);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitMethodCall(this);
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

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		UnregisterRule();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool CanResolve(IQualifiedObject dependency)
	{
		return dependency is IMethodBase;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public DependencyResolutionResult EvaluateResolve(IQualifiedObject matchingObject)
	{
		if (matchingObject == null)
		{
			X3Log.DebugLog.Assert(condition: false, "matchingObject == null in EvaluateResolve?");
			return DependencyResolutionResult.DependencyNotResolved;
		}
		if (ParentScope != null)
		{
			QualifiedName qualifiedName = matchingObject.MakeRelativeQualifiedName(ParentScope);
			if (qualifiedName != Target)
			{
				X3Log.DebugLog.Assert(condition: false, "Not a bug. Devs just want to know when this is happening.");
				X3Log.DebugLog.WriteLine("Trying to resolve with stale matchingObject. Ignoring.");
				return DependencyResolutionResult.DependencyNotResolved;
			}
		}
		IMethodBase methodBase = (IMethodBase)matchingObject;
		_possibleMethods.Add(methodBase);
		if (_selectedMethod == null)
		{
			_selectedMethod = methodBase;
		}
		RegisterRule();
		DoResolveSideEffects(matchingObject, MethodCallSignatureChangeReason.Replace);
		return DependencyResolutionResult.ObjectResolvesDependency;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void EvaluateUnresolve(IQualifiedObject resolvedObject, DependencyUnresolveReason reason)
	{
		UnregisterRule();
		IMethodBase methodBase = (IMethodBase)resolvedObject;
		if (_possibleMethods.Contains(methodBase))
		{
			_possibleMethods.Remove(methodBase);
		}
		if (_selectedMethod == methodBase)
		{
			_selectedMethod = null;
			_selectedMethod = _possibleMethods.FirstOrDefault();
		}
		TransactionRecruiter.EnlistPropertyItem(this, "Unresolve", 0, 0, (int t, TransactionItemCallbackReason _) =>
		{
		}, TransactionHints.Semantic);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public DependencyResolutionResult EvaluateNameChange(IQualifiedObject resolvedObject)
	{
		SetTargetName(resolvedObject.MakeRelativeQualifiedName(ParentScope), forUndoRedo: false);
		return DependencyResolutionResult.ObjectResolvesDependency;
	}

	public void EnsureStateFromQualifiedObjects()
	{
		if (_selectedMethod != null)
		{
			IQualifiedObject qualifiedObject = _selectedMethod as IQualifiedObject;
			DoResolveSideEffects(qualifiedObject, MethodCallSignatureChangeReason.Relink);
			SetTargetName(qualifiedObject.MakeRelativeQualifiedName(ParentScope), forUndoRedo: false);
		}
	}

	internal virtual void LayoutMethodCall(MethodCallSignatureChangeReason reason)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		VirtualInstrument virtualInstrument = _selectedMethod as VirtualInstrument;
		double num = DefaultWidth;
		double num2 = 14.0;
		if (virtualInstrument != null && virtualInstrument.Icon != null)
		{
			num = Math.Max(num, virtualInstrument.Icon.IconCanvasProxy.Width);
			num2 = Math.Max(num2, virtualInstrument.Icon.IconCanvasProxy.Height);
		}
		Size minimumSize = MinimumSize;
		num = Math.Max(minimumSize.Width, num);
		Size minimumSize2 = MinimumSize;
		num2 = Math.Max(minimumSize2.Height, num2);
		Width = num;
		UpdateTerminals(reason);
		if (virtualInstrument == null && Terminals.OfType<NodeTerminal>().Any())
		{
			num2 = Terminals.OfType<NodeTerminal>().Max((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds = x.Bounds;
				return bounds.Y;
			}) + 14.0;
		}
		Size minimumSize3 = MinimumSize;
		Height = Math.Max(minimumSize3.Height, num2);
	}

	private void SetTargetName(QualifiedName newTargetName, bool forUndoRedo)
	{
		_targetName = newTargetName;
		if (!forUndoRedo)
		{
			TransactionRecruiter.EnlistPropertyChanged(this, "TargetNameChangeNotificationHack");
		}
		TargetNameChanged();
	}

	protected virtual void TargetNameChanged()
	{
	}

	private void ChangeTargetForUndoRedo(QualifiedName newTargetName)
	{
		QualifiedName targetName = _targetName;
		SetTargetName(newTargetName, forUndoRedo: true);
		ChangeTargetHelper(newTargetName, targetName);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newTargetName", Justification = "TODO")]
	protected virtual void ChangeTargetHelper(QualifiedName newTargetName, QualifiedName oldTargetName)
	{
		if (Dependent != null && Dependent.ParentScope is Definition)
		{
			bool resolveShouldManagePostTransactionDelegate = false;
			(Dependent.ParentScope as Definition).UpdateQualifiedDependencyTargetName(this, oldTargetName, resolveShouldManagePostTransactionDelegate);
		}
	}

	private void RegisterRule()
	{
		if (_selectedMethod is Element element)
		{
			element.RuleRegistrar.RegisterInstanceRule(this, typeof(MethodCallTargetRule), element);
		}
	}

	private void UnregisterRule()
	{
		if (_selectedMethod is Element element)
		{
			IActiveTransaction activeTransaction = null;
			if (element.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction)
			{
				activeTransaction = element.TransactionManager.BeginTransaction("UnregisterRule for delete", TransactionPurpose.NonUser);
			}
			element.RuleRegistrar.UnregisterInstanceRule(this, typeof(MethodCallTargetRule), element);
			activeTransaction?.Commit();
		}
	}

	protected void UpdateTerminals(MethodCallSignatureChangeReason reason)
	{
		IMethodBase methodInfoForTerminals = MethodInfoForTerminals;
		if (methodInfoForTerminals == null)
		{
			return;
		}
		List<NodeTerminal> list = new List<NodeTerminal>();
		if (!methodInfoForTerminals.IsStatic)
		{
			AddTerminalsForThisPointer(methodInfoForTerminals.DeclaringType, list, methodInfoForTerminals.IsConstructor);
		}
		IParameterInfo[] parameters = methodInfoForTerminals.GetParameters();
		foreach (IParameterInfo parameter in parameters)
		{
			AddTerminalsForParameter(parameter, list);
		}
		IParameterInfo parameterInfo = ((!(methodInfoForTerminals is IMethodInfo methodInfo)) ? null : methodInfo.ReturnParameter);
		if (parameterInfo != null && parameterInfo.ParameterType != BuiltinDataType.Void)
		{
			AddTerminalsForParameter(parameterInfo, list);
		}
		IEnumerable<Mapping<Terminal>> enumerable = ((reason != MethodCallSignatureChangeReason.Relink) ? TerminalMapper.GetTerminalMapper(this).MapTerminalsForReplace(Terminals, list.Cast<Terminal>()).ToList() : TerminalMapper.GetTerminalMapper(this).MapTerminalsForRelink(Terminals, list.Cast<Terminal>()).ToList());
		bool flag = false;
		foreach (Mapping<Terminal> item2 in enumerable)
		{
			if (item2.From != null && item2.To != null)
			{
				if (!item2.From.IsEquivalentForUpdateTerminals(item2.To))
				{
					item2.From.CopyOtherIntoThisForUpdateTerminals(item2.To);
					flag = true;
				}
			}
			else if (item2.From != null && item2.To == null)
			{
				item2.From.Delete();
				flag = true;
			}
			else if (item2.From == null && item2.To != null)
			{
				Terminals.Add(item2.To);
				flag = true;
			}
		}
		for (int num = Enumerable.Count(list) - 1; num > 0; num--)
		{
			Terminal terminal = list[num];
			if (Terminals[num].Identifier != terminal.Identifier)
			{
				flag = true;
				Terminal item = Terminals.Single((Terminal t) => t.Identifier == terminal.Identifier && t.Direction == terminal.Direction);
				Terminals.Remove(item);
				Terminals.Insert(num, item);
			}
		}
		if (flag)
		{
			TransactionRecruiter.EnlistPropertyChanged(this, "AnyRealTerminalChange");
		}
	}

	protected virtual NodeTerminal CreateTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new NodeTerminal(direction, dataType, identifier, name, bounds, hotPoint);
	}

	private static void AddIfNotNull(List<NodeTerminal> terminals, NodeTerminal terminal)
	{
		if (terminal != null)
		{
			terminals.Add(terminal);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected void AddTerminalsForParameter(IParameterInfo parameter, List<NodeTerminal> terminals)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		GetBoundsAndHotspotForParameter(parameter, terminals, out var bounds, out var hotspot);
		string name = parameter.Name;
		IDataType terminalDataTypeFromParameter = GetTerminalDataTypeFromParameter(parameter);
		if (parameter.IsRetval || parameter.IsOut)
		{
			AddIfNotNull(terminals, CreateTerminal(Direction.Output, terminalDataTypeFromParameter, name, name, bounds, hotspot));
			return;
		}
		if (parameter.IsIn || (!parameter.ParameterType.IsByRef && parameter.ParameterType.IsDataflowValueType()))
		{
			AddIfNotNull(terminals, CreateTerminal(Direction.Input, terminalDataTypeFromParameter, name, name, bounds, hotspot));
			return;
		}
		string text = name + " in";
		string text2 = name + " out";
		AddIfNotNull(terminals, CreateTerminal(Direction.Input, terminalDataTypeFromParameter, text, text, bounds, hotspot));
		bounds.X = Width - 14.0;
		hotspot.X = 1.0;
		AddIfNotNull(terminals, CreateTerminal(Direction.Output, terminalDataTypeFromParameter, text2, text2, bounds, hotspot));
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", Justification = "Iknowbetter")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected virtual void GetBoundsAndHotspotForParameter(IParameterInfo parameter, List<NodeTerminal> terminals, out Rect bounds, out Point hotspot)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		bounds = new Rect(0.0, 0.0, 14.0, 14.0);
		hotspot = new Point(0.0, 0.5);
		IMethodBase selectedMethod = SelectedMethod;
		if (!selectedMethod.IsStatic)
		{
			bounds.Y += 14.0;
		}
		bool flag = false;
		if (parameter is DataItem)
		{
			bounds.Y = 14 * (parameter as DataItem).CallIndex;
			flag = true;
		}
		if (parameter.IsRetval || parameter.IsOut)
		{
			bounds.X = Width - 14.0;
			hotspot.X = 1.0;
			if (flag || !terminals.Any())
			{
				return;
			}
			IEnumerable<NodeTerminal> outputs = terminals.Where((NodeTerminal n) => n.Direction == Direction.Output);
			if (!outputs.Any())
			{
				return;
			}
			if (outputs.FirstOrDefault((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds5 = x.Bounds;
				return bounds5.Y == 0.0;
			}) == null)
			{
				bounds.Y = 0.0;
				return;
			}
			Rect bounds2 = outputs.First((NodeTerminal n) => outputs.FirstOrDefault((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds5 = x.Bounds;
				double y = bounds5.Y;
				Rect bounds6 = n.Bounds;
				return y == bounds6.Y + 14.0;
			}) == null).Bounds;
			bounds.Y = bounds2.Y + 14.0;
		}
		else if (parameter.IsIn || (!parameter.ParameterType.IsByRef && parameter.ParameterType.IsDataflowValueType()))
		{
			if (flag || !terminals.Any())
			{
				return;
			}
			IEnumerable<NodeTerminal> inputs = terminals.Where((NodeTerminal n) => n.Direction == Direction.Input);
			if (!inputs.Any())
			{
				return;
			}
			if (inputs.FirstOrDefault((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds5 = x.Bounds;
				return bounds5.Y == 0.0;
			}) == null)
			{
				bounds.Y = 0.0;
				return;
			}
			Rect bounds3 = inputs.First((NodeTerminal n) => inputs.FirstOrDefault((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds5 = x.Bounds;
				double y = bounds5.Y;
				Rect bounds6 = n.Bounds;
				return y == bounds6.Y + 14.0;
			}) == null).Bounds;
			bounds.Y = bounds3.Y + 14.0;
		}
		else
		{
			if (flag || !terminals.Any())
			{
				return;
			}
			Rect bounds4 = terminals.First((NodeTerminal n) => terminals.FirstOrDefault((NodeTerminal x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds5 = x.Bounds;
				double y = bounds5.Y;
				Rect bounds6 = n.Bounds;
				return y == bounds6.Y + 14.0;
			}) == null).Bounds;
			bounds.Y = bounds4.Y + 14.0;
		}
	}

	protected static IDataType GetTerminalDataTypeFromParameter(IParameterInfo parameter)
	{
		IDataType result = parameter.ParameterType;
		if (parameter.ParameterType.IsByRef || parameter.ParameterType.IsPointer)
		{
			result = parameter.ParameterType.GetElementType();
		}
		return result;
	}

	private void AddTerminalsForThisPointer(IDataType thisPointer, List<NodeTerminal> terminals, bool isConstructor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = new Rect(0.0, 0.0, 14.0, 14.0);
		Point hotPoint = new Point(0.0, 0.5);
		string thisPointerName = ThisPointerName;
		string text = thisPointerName + " in";
		string text2 = thisPointerName + " out";
		if (!isConstructor)
		{
			terminals.Add(new NodeTerminal(Direction.Input, thisPointer, text, text, bounds, hotPoint));
		}
		bounds.X = Width - 14.0;
		hotPoint.X = 1.0;
		terminals.Add(new NodeTerminal(Direction.Output, thisPointer, text2, text2, bounds, hotPoint));
	}

	protected virtual void DoResolveSideEffects(IQualifiedObject matchingObject, MethodCallSignatureChangeReason reason)
	{
		LayoutMethodCall(reason);
		TransactionRecruiter.EnlistPropertyChanged(this, "Target");
		TransactionRecruiter.EnlistPropertyChanged(this, "SelectedMethod");
		TransactionRecruiter.EnlistPropertyItem(this, "SemanticProperty", null, null, (object t, TransactionItemCallbackReason _) =>
		{
		}, TransactionHints.Semantic);
	}
}
