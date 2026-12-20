using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IRuleRegistrar
{
	void RegisterRulesForModel(IModel model);

	void RegisterBatchRule(ModelBatchRule rule);

	InstanceRule RegisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement);

	void UnregisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement);

	TouchRule RegisterTouchRule(Type touchRuleType, Element targetElement);

	void UnregisterTouchRule(Type touchRuleType, Element targetElement);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	List<Type> GetActiveRuleTypes();

	void DisableRule(Type ruleType);

	void EnableRule(Type ruleType);

	void DisableAllRules();

	void EnableAllRules();

	void ProcessMergedTransactionItem(TransactionItem item);
}
