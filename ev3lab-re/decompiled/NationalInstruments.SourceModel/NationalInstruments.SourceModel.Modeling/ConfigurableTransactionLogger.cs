using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.SourceModel.Modeling;

[PartNotDiscoverable]
[Export(typeof(ITransactionLogger))]
public class ConfigurableTransactionLogger : ITransactionLogger
{
	private Dictionary<Type, long> _aggregateRuleTimes;

	private long _totalRuleTime;

	public string LoggerDescription { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<TransactionLoggingCondition> Conditions { get; set; }

	public bool PassAllConditions { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Stack<TransactionScope> Scope { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Stack<string> TransactionDescription { get; set; }

	public Type TransactionType { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Stack<TransactionPurpose> Purpose { get; set; }

	public bool PreValidationFailed { get; set; }

	public TransactionResultStatus? RuleResult { get; set; }

	public bool PostValidationFailed { get; set; }

	public TransactionChangeReason? TransactionResult { get; set; }

	public Action<string> LogMessageAction { get; set; }

	[SuppressMessage("Microsoft.Globalization", "CA1304:SpecifyCultureInfo", MessageId = "System.String.ToLower", Justification = "don't care")]
	public ConfigurableTransactionLogger()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected Obj, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected Obj, but got Unknown
		Scope = new Stack<TransactionScope>();
		TransactionDescription = new Stack<string>();
		Purpose = new Stack<TransactionPurpose>();
		Conditions = new List<TransactionLoggingCondition>();
		TransactionLoggingCondition scopeCondition = new TransactionLoggingCondition("Transaction scope is ");
		ComboBox val = new ComboBox();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Add((object)TransactionScope.Inner);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Add((object)TransactionScope.Outer);
		((Selector)val).SelectedIndex = 0;
		scopeCondition.ConfigurationVisual = (FrameworkElement)(object)val;
		scopeCondition.Condition = () =>
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return Scope.Peek() == (TransactionScope)((Selector)(ComboBox)scopeCondition.ConfigurationVisual).SelectedItem;
		};
		Conditions.Add(scopeCondition);
		TransactionLoggingCondition descriptionCondition = new TransactionLoggingCondition("Description contains ");
		descriptionCondition.ConfigurationVisual = (FrameworkElement)new TextBox();
		descriptionCondition.Condition = () =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			return TransactionDescription.Peek().ToLower().Contains(((TextBox)descriptionCondition.ConfigurationVisual).Text.ToLower());
		};
		Conditions.Add(descriptionCondition);
		TransactionLoggingCondition transactionLoggingCondition = new TransactionLoggingCondition("ParentChild Transactions");
		Condition condition = () => (object)TransactionType == typeof(ParentChildTransactionItem);
		transactionLoggingCondition.Condition = condition;
		Conditions.Add(transactionLoggingCondition);
		TransactionLoggingCondition item = new TransactionLoggingCondition("Property Transactions")
		{
			Condition = () => (object)TransactionType == typeof(PropertyTransactionItem)
		};
		Conditions.Add(item);
		TransactionLoggingCondition purposeCondition = new TransactionLoggingCondition("Transaction purpose is ");
		ListBox val2 = new ListBox();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionPurpose.User);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionPurpose.NonUser);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionPurpose.UserNonDirtying);
		val2.SelectionMode = (SelectionMode)1;
		purposeCondition.ConfigurationVisual = (FrameworkElement)(object)val2;
		purposeCondition.Condition = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return ((ListBox)purposeCondition.ConfigurationVisual).SelectedItems.Cast<TransactionPurpose>().Any((TransactionPurpose t) => t == Purpose.Peek());
		};
		Conditions.Add(purposeCondition);
		TransactionLoggingCondition item2 = new TransactionLoggingCondition("Pre-validation failed")
		{
			Condition = () => PreValidationFailed
		};
		Conditions.Add(item2);
		TransactionLoggingCondition ruleResultCondition = new TransactionLoggingCondition("Rule result is ");
		val2 = new ListBox();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionResultStatus.AllowableError);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionResultStatus.FatalError);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionResultStatus.Success);
		val2.SelectionMode = (SelectionMode)1;
		ruleResultCondition.ConfigurationVisual = (FrameworkElement)(object)val2;
		ruleResultCondition.Condition = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return ((ListBox)ruleResultCondition.ConfigurationVisual).SelectedItems.Cast<TransactionResultStatus>().Any((TransactionResultStatus t) => t == RuleResult);
		};
		Conditions.Add(ruleResultCondition);
		TransactionLoggingCondition item3 = new TransactionLoggingCondition("Post-validation failed")
		{
			Condition = () => PostValidationFailed
		};
		Conditions.Add(item3);
		TransactionLoggingCondition transactionResultCondition = new TransactionLoggingCondition("Transaction result is ");
		val2 = new ListBox();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.Cancelled);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.Completed);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.Redone);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.RuleFailed);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.Started);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.Undone);
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)val2).Items).Add((object)TransactionChangeReason.ValidationFailed);
		val2.SelectionMode = (SelectionMode)1;
		transactionResultCondition.ConfigurationVisual = (FrameworkElement)(object)val2;
		transactionResultCondition.Condition = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return ((ListBox)transactionResultCondition.ConfigurationVisual).SelectedItems.Cast<TransactionChangeReason>().Any((TransactionChangeReason t) => t == TransactionResult);
		};
		Conditions.Add(transactionResultCondition);
		PassAllConditions = true;
		ResetRuleTimes();
		LogMessageAction = (string s) =>
		{
			DebugHostSupport.LogMessage(s + "\n");
		};
	}

	public void ResetRuleTimes()
	{
		if (_aggregateRuleTimes == null)
		{
			_aggregateRuleTimes = new Dictionary<Type, long>();
		}
		List<Type> list = _aggregateRuleTimes.Keys.ToList();
		foreach (Type item in list)
		{
			_aggregateRuleTimes[item] = 0L;
		}
		_totalRuleTime = 0L;
	}

	public void LogRuleTimes()
	{
		_aggregateRuleTimes.ForEach((KeyValuePair<Type, long> p) =>
		{
			LogMessage(p.Key.Name + ": " + p.Value + " (" + 100.0 * ((double)p.Value / (double)_totalRuleTime) + " %)");
		});
	}

	private void AddRuleTime(Type key, long value)
	{
		if (_aggregateRuleTimes.ContainsKey(key))
		{
			_aggregateRuleTimes[key] += value;
		}
		else
		{
			_aggregateRuleTimes[key] = value;
		}
		_totalRuleTime += value;
	}

	private bool CheckConditions()
	{
		if (PassAllConditions)
		{
			return Conditions.All((TransactionLoggingCondition c) => c.CheckCondition(ifDisabled: true));
		}
		if (Conditions.All((TransactionLoggingCondition c) => !c.Enabled))
		{
			return true;
		}
		return Conditions.Any((TransactionLoggingCondition c) => c.CheckCondition(ifDisabled: false));
	}

	private void LogMessage(string message)
	{
		string obj = string.Concat(new object[5]
		{
			DateTime.Now,
			"\t",
			LoggerDescription,
			"\t",
			message
		});
		LogMessageAction(obj);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string CombineTypeAndId(string name, string id, Type type)
	{
		return name + ": id = " + id + ", type = " + type.Name;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private string GetElementIdentifier(Element ele)
	{
		if (ele == null)
		{
			return "null";
		}
		if (ele is Connectable)
		{
			return ((Connectable)ele).Identifier;
		}
		if (ele is Terminal)
		{
			return ((Terminal)ele).Identifier;
		}
		return string.Empty;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void LogTransactionItem(TransactionItem transaction)
	{
		Element ele = transaction.TargetElement as Element;
		if (transaction is ParentChildTransactionItem)
		{
			ParentChildTransactionItem parentChildTransactionItem = (ParentChildTransactionItem)transaction;
			LogAddParentChildTransaction(GetElementIdentifier(parentChildTransactionItem.OldParent), (parentChildTransactionItem.OldParent != null) ? parentChildTransactionItem.OldParent.GetType() : typeof(Nullable), GetElementIdentifier(parentChildTransactionItem.NewParent), (parentChildTransactionItem.NewParent != null) ? parentChildTransactionItem.NewParent.GetType() : typeof(Nullable), GetElementIdentifier(ele), (parentChildTransactionItem.TargetElement != null) ? parentChildTransactionItem.TargetElement.GetType() : typeof(Nullable));
		}
		else if (transaction is PropertyTransactionItem)
		{
			PropertyTransactionItem propertyTransactionItem = (PropertyTransactionItem)transaction;
			LogAddPropertyTransaction(GetElementIdentifier(ele), (propertyTransactionItem.TargetElement != null) ? propertyTransactionItem.TargetElement.GetType() : typeof(Nullable), propertyTransactionItem.PropertyName ?? string.Empty, (propertyTransactionItem.OldValue ?? string.Empty).ToString(), (propertyTransactionItem.NewValue ?? string.Empty).ToString());
		}
	}

	public void LogBeginTransaction(TransactionScope transactionLevel, string description, TransactionPurpose transactionType)
	{
		Scope.Push(transactionLevel);
		TransactionDescription.Push(description);
		Purpose.Push(transactionType);
		PreValidationFailed = false;
		RuleResult = null;
		PostValidationFailed = false;
		TransactionResult = null;
		TransactionType = null;
		if (CheckConditions())
		{
			LogMessage(string.Concat(new object[7] { "Starting ", transactionLevel, " ", transactionType, " transaction \"", description, "\"" }));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ParentChildTransaction", Justification = "TODO")]
	public void LogAddParentChildTransaction(string oldParentId, Type oldParentType, string newParentId, Type newParentType, string targetId, Type targetType)
	{
		TransactionType = typeof(ParentChildTransactionItem);
		if (CheckConditions())
		{
			LogMessage("Added ParentChildTransaction. " + CombineTypeAndId("OldParent", oldParentId, oldParentType) + ", " + CombineTypeAndId("NewParent", newParentId, newParentType) + ", " + CombineTypeAndId("Target", targetId, targetType));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "PropertyTransaction", Justification = "TODO")]
	public void LogAddPropertyTransaction(string targetElementId, Type targetElementType, string propertyName, string oldPropertyValue, string newPropertyValue)
	{
		TransactionType = typeof(PropertyTransactionItem);
		if (CheckConditions())
		{
			LogMessage("Added PropertyTransaction. " + CombineTypeAndId("TargetElement", targetElementId, targetElementType) + ", Property: " + propertyName + ", Old Value: " + oldPropertyValue + ", New Value: " + newPropertyValue);
		}
	}

	public void LogBeginPreValidation()
	{
		TransactionType = null;
		if (CheckConditions())
		{
			LogMessage("Started pre-validation.");
		}
	}

	public void LogEndPreValidation(bool result, string errorMessage)
	{
		PreValidationFailed = !result;
		if (CheckConditions())
		{
			LogMessage("Pre-validation " + (result ? "successful" : "failed"));
		}
	}

	public void LogBeginRules()
	{
		if (CheckConditions())
		{
			LogMessage("Started rules");
		}
	}

	public void LogRanRule(Type ruleClass, TransactionResultStatus result, long timeElapsed)
	{
		TransactionType = null;
		RuleResult = result;
		if (CheckConditions())
		{
			LogMessage(string.Concat(new object[6] { "Ran ", ruleClass.Name, " with result ", result, " in ", timeElapsed }));
		}
		AddRuleTime(ruleClass, timeElapsed);
	}

	public void LogEndRules()
	{
		if (CheckConditions())
		{
			LogMessage("Finished rules");
		}
	}

	public void LogBeginPostValidation()
	{
		if (CheckConditions())
		{
			LogMessage("Started post-validation");
		}
	}

	public void LogEndPostValidation(bool result, string errorMessage)
	{
		PostValidationFailed = !result;
		if (CheckConditions())
		{
			LogMessage("Post-validation " + (result ? "successful" : "failed"));
		}
	}

	public void LogEndTransaction(TransactionChangeReason result)
	{
		TransactionResult = result;
		if (CheckConditions())
		{
			LogMessage(string.Concat(new object[8]
			{
				"Ended ",
				Scope.Peek(),
				" ",
				Purpose.Peek(),
				" transaction \"",
				TransactionDescription.Peek(),
				"\" with result ",
				result
			}));
		}
		Scope.Pop();
		Purpose.Pop();
		TransactionDescription.Pop();
	}
}
