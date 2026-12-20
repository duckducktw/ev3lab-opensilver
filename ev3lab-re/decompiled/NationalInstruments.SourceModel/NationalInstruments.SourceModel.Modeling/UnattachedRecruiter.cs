using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class UnattachedRecruiter : ITransactionRecruiter, IRuleRegistrar
{
	private List<TransactionItem> _items;

	public RecruiterType RecruiterType { get; private set; }

	public IList<TransactionItem> Items => _items;

	public UnattachedRecruiter()
	{
		RecruiterType = RecruiterType.Unrooted;
		_items = new List<TransactionItem>();
	}

	public void RecordTransaction(TransactionItem item)
	{
		_items.Add(item);
	}

	public void MergeRecruiter(ITransactionRecruiter nestedRecruiter)
	{
		if (nestedRecruiter == null)
		{
			return;
		}
		foreach (TransactionItem item in nestedRecruiter.Items)
		{
			_items.Add(item);
		}
		nestedRecruiter.Items.Clear();
	}

	public InstanceRule RegisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		RuleTransactionItem item = new RuleTransactionItem(instanceRuleType, registeringElement, targetElement, RuleTransactionType.Register, TransactionHints.None, null);
		_items.Add(item);
		return null;
	}

	public void UnregisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		foreach (TransactionItem item in _items.Where((TransactionItem i) => i is RuleTransactionItem))
		{
			RuleTransactionItem ruleTransactionItem = item as RuleTransactionItem;
			if (ruleTransactionItem.RegisteringElement == registeringElement && ruleTransactionItem.RuleTargetElement == targetElement && (object)ruleTransactionItem.RuleType == instanceRuleType)
			{
				_items.Remove(ruleTransactionItem);
				break;
			}
		}
	}

	public TouchRule RegisterTouchRule(Type touchRuleType, Element targetElement)
	{
		RuleTransactionItem item = new RuleTransactionItem(touchRuleType, null, targetElement, RuleTransactionType.Register, TransactionHints.None, null);
		_items.Add(item);
		return null;
	}

	public void UnregisterTouchRule(Type touchRuleType, Element targetElement)
	{
		foreach (TransactionItem item in _items.Where((TransactionItem i) => i is RuleTransactionItem))
		{
			RuleTransactionItem ruleTransactionItem = item as RuleTransactionItem;
			if (ruleTransactionItem.RegisteringElement == null && ruleTransactionItem.RuleTargetElement == targetElement && (object)ruleTransactionItem.RuleType == touchRuleType)
			{
				_items.Remove(ruleTransactionItem);
				break;
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void RegisterRulesForModel(IModel model)
	{
		throw new InvalidOperationException("Unattached recruiter does not handle registering model rules; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public List<Type> GetActiveRuleTypes()
	{
		throw new InvalidOperationException("Unattached recruiter does not track active rules; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void DisableRule(Type ruleType)
	{
		throw new InvalidOperationException("Unattached recruiter does not track active rules and so cannot disable a rule; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void EnableRule(Type ruleType)
	{
		throw new InvalidOperationException("Unattached recruiter does not track active rules an so cannot enable a rule; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void DisableAllRules()
	{
		throw new InvalidOperationException("Unattached recruiter does not track active rules and so cannot disable all rules; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void EnableAllRules()
	{
		throw new InvalidOperationException("Unattached recruiter does not track active rules and so cannot enable all rules; first attach elements to SourceFile");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	public void RegisterBatchRule(ModelBatchRule rule)
	{
		throw new InvalidOperationException("Unattached recruiter does not register batch rules; first attach elements to SourceFile");
	}

	public void ProcessMergedTransactionItem(TransactionItem item)
	{
	}
}
