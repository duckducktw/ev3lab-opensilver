using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("{RuleTransactionType}{RuleType.Name}onSourceFile{SourceFile.MainDefinition.Name}")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RuleTransactionItem : TransactionItem
{
	private Element _registeringElement;

	private Element _ruleTargetElement;

	private Type _ruleType;

	private ModelBatchRule _rule;

	private RuleTransactionType _transactionType;

	private SourceFile _sourceFile;

	public SourceFile SourceFile
	{
		get
		{
			return _sourceFile;
		}
		set
		{
			_sourceFile = value;
		}
	}

	public ModelBatchRule Rule
	{
		get
		{
			return _rule;
		}
		set
		{
			_rule = value;
		}
	}

	public Type RuleType
	{
		get
		{
			return _ruleType;
		}
		set
		{
			_ruleType = value;
		}
	}

	internal RuleTransactionType RuleTransactionType
	{
		get
		{
			return _transactionType;
		}
		set
		{
			_transactionType = value;
		}
	}

	public Element RuleTargetElement
	{
		get
		{
			return _ruleTargetElement;
		}
		set
		{
			_ruleTargetElement = value;
		}
	}

	public Element RegisteringElement
	{
		get
		{
			return _registeringElement;
		}
		set
		{
			_registeringElement = value;
		}
	}

	public RuleTransactionItem(Type ruleType, Element registeringElement, Element ruleTargetElement, RuleTransactionType action, TransactionHints indicator, SourceFile file)
		: base(new DummyElement())
	{
		_registeringElement = registeringElement;
		_ruleTargetElement = ruleTargetElement;
		_ruleType = ruleType;
		_transactionType = action;
		_sourceFile = file;
		Hints = indicator;
	}

	public RuleTransactionItem(ModelBatchRule rule, RuleTransactionType action, TransactionHints indicator, SourceFile file)
		: this(rule.GetType(), null, null, action, indicator, file)
	{
		_rule = rule;
	}

	public override bool CanMerge(TransactionItem olderTransaction)
	{
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "transctions", Justification = "TODO")]
	public override CollapseCommand Merge(TransactionItem olderTransaction)
	{
		throw new InvalidOperationException("Cannot merge rule transctions");
	}

	public override void Recommit(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (_transactionType == RuleTransactionType.Register)
		{
			RegisterRule();
		}
		else if (_transactionType == RuleTransactionType.Unregister)
		{
			UnregisterRule();
		}
	}

	private void UnregisterRule()
	{
		if (_ruleType.IsSubclassOf(typeof(InstanceRule)))
		{
			_sourceFile.UnregisterInstanceRuleInternal(_registeringElement, _ruleType, _ruleTargetElement, shouldTransact: false);
			return;
		}
		if (_ruleType.IsSubclassOf(typeof(TouchRule)))
		{
			_sourceFile.UnregisterTouchRuleInternal(_ruleType, _ruleTargetElement, shouldTransact: false);
			return;
		}
		if (_ruleType.IsSubclassOf(typeof(ModelBatchRule)))
		{
			_sourceFile.UnregisterRule(_rule);
			return;
		}
		throw new InvalidOperationException("Unknown rule type");
	}

	private void RegisterRule()
	{
		if (_ruleType.IsSubclassOf(typeof(InstanceRule)))
		{
			_sourceFile.RegisterInstanceRuleInternal(_registeringElement, _ruleType, _ruleTargetElement, shouldTransact: false);
			return;
		}
		if (_ruleType.IsSubclassOf(typeof(TouchRule)))
		{
			_sourceFile.RegisterTouchRuleInternal(_ruleType, _ruleTargetElement, shouldTransact: false);
			return;
		}
		if (_ruleType.IsSubclassOf(typeof(ModelBatchRule)))
		{
			_sourceFile.RegisterRule(_rule);
			return;
		}
		throw new InvalidOperationException("Unknown rule type");
	}

	public override void Rollback(bool reportEvents, TransactionItemCallbackReason reason)
	{
		if (_transactionType == RuleTransactionType.Register)
		{
			UnregisterRule();
		}
		else if (_transactionType == RuleTransactionType.Unregister)
		{
			RegisterRule();
		}
	}

	public override void EnqueueEvents(TransactedEventManager eventManager, NotificationOrder order)
	{
	}
}
