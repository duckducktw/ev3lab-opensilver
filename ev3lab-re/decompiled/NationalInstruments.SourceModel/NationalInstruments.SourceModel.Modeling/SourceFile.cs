using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Modeling;

[Export(typeof(SourceFile))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public sealed class SourceFile : Element, IModel, IPartImportsSatisfiedNotification, IMessageGroupScope, ITransactionManagerOwner, IRuleRegistrar, ITransactionEvaluator, ITransactionHelper
{
	public const string ParseTagName = "ParseTransaction";

	private TransactionManager _localTransactionManager;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private ModelParserResult _parseResult;

	private MessageGroup _messageGroup;

	private TypeFilteredCollection<Namespace, Element> _namespaces;

	private TypeFilteredCollection<Definition, Element> _definitions;

	private Dictionary<Type, ModelBatchRule> _activeBatchModelBatchRules = new Dictionary<Type, ModelBatchRule>();

	private Dictionary<Type, ModelBatchRule> _inactiveBatchModelBatchRules = new Dictionary<Type, ModelBatchRule>();

	private Dictionary<Type, int> _modelBatchRuleRegistrationCount = new Dictionary<Type, int>();

	private readonly Dictionary<Element, Dictionary<Element, InstanceRule>> _instanceRules;

	private readonly Dictionary<Type, InstanceRuleData> _inactiveInstanceRules;

	private readonly Dictionary<Element, List<TouchRule>> _touchRules;

	private readonly Dictionary<Type, TouchRuleData> _inactiveTouchRules;

	private ModelBatchRule _initiatingRule;

	private Transaction _nestedTransaction;

	private Transaction _dummyTransaction;

	public static readonly Version CurrentVersion = new Version(1, 0, 2, 10);

	[Import]
	public ICompositionHost Host { get; set; }

	public Envoy Envoy { get; internal set; }

	public Definition MainDefinition => GetDescendantsDepthFirst(null).OfType<Definition>().FirstOrDefault();

	public RootScope RootScope => GetFirstAncestorOfType<RootScope>();

	public IList<Namespace> Namespaces
	{
		get
		{
			if (_namespaces == null)
			{
				_namespaces = new TypeFilteredCollection<Namespace, Element>(Children);
			}
			return _namespaces;
		}
	}

	public IList<Definition> Definitions
	{
		get
		{
			if (_definitions == null)
			{
				_definitions = new TypeFilteredCollection<Definition, Element>(Children);
			}
			return _definitions;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<ModelBatchRule, IRuleInfo>> Rules { get; set; }

	[Import(AllowRecomposition = true)]
	public ITransactionLogger TransactionLogger { get; set; }

	public Version LoadedVersion { get; internal set; }

	public override SourceFile File => this;

	public override IMessageGroupScope MessageScope => this;

	public override IModel Model => this;

	public override ITransactionManager TransactionManager => _localTransactionManager;

	public override ITransactionRecruiter TransactionRecruiter => _localTransactionManager;

	public override IRuleRegistrar RuleRegistrar => this;

	public string ModelName => "SourceFile";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IList<ModelBatchRule> ModelBatchRules => null;

	public IMessageGroupScope ParentMessageGroupScope
	{
		get
		{
			if (Parent != null)
			{
				return Parent.MessageScope;
			}
			return null;
		}
	}

	public MessageGroup AllMessages
	{
		get
		{
			if (_messageGroup == null)
			{
				_messageGroup = new MessageGroup();
			}
			return _messageGroup;
		}
	}

	public SourceFile()
	{
		_instanceRules = new Dictionary<Element, Dictionary<Element, InstanceRule>>();
		_touchRules = new Dictionary<Element, List<TouchRule>>();
		_inactiveTouchRules = new Dictionary<Type, TouchRuleData>();
		_inactiveInstanceRules = new Dictionary<Type, InstanceRuleData>();
		LoadedVersion = null;
	}

	public void Save(Stream stream)
	{
		byte[] array = Save();
		stream.Write(array, 0, array.Length);
		stream.Flush();
	}

	public byte[] Save()
	{
		using MemoryStream memoryStream = new MemoryStream();
		SourceFileGenerator sourceFileGenerator = Host.CreateInstance<SourceFileGenerator>();
		sourceFileGenerator.Initialize(memoryStream);
		sourceFileGenerator.GenerateSourceFile(this);
		return memoryStream.ToArray();
	}

	public void NotifyBackgroundLoadComplete()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Background load complete", TransactionPurpose.NonUser);
		activeTransaction.AddTag(new BasicTag("ParseTransaction"));
		foreach (Content item in GetDescendantsDepthFirst(null).OfType<Content>())
		{
			item.OnSourceFileBackgroundLoadComplete();
		}
		activeTransaction.Commit();
	}

	private void DeleteContents()
	{
		Children.Clear();
	}

	public void Load(Stream stream)
	{
		Load(stream, default);
	}

	public void Load(Stream stream, ModelParserOptions options)
	{
		DeleteContents();
		SourceFileParser sourceFileParser = Host.CreateInstance<SourceFileParser>();
		sourceFileParser.Initialize(stream, options);
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Load", TransactionPurpose.NonUser))
		{
			activeTransaction.AddTag(new BasicTag("ParseTransaction"));
			_parseResult = sourceFileParser.ParseSourceFile(this);
			List<ValidationContext> list = new List<ValidationContext>();
			foreach (Element item in GetDescendantsDepthFirst(null))
			{
				ValidationContext validationContext = new ValidationContext(item, ValidationState.PostParse);
				list.Add(validationContext);
				item.Validate(validationContext);
			}
			activeTransaction.Commit();
			TransactionManager.DiscardAllTransactions();
		}
		if (_parseResult != null && _parseResult.RequiresDirtying)
		{
			TransactionManager.DefaultDirtyState = true;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitSourceFile(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "RootScope", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is RootScope, "invalid parent; must be a RootScope");
		foreach (Element child in Children)
		{
			context.Assert(child is Namespace || child is Definition, "invalid child; must derive from Namespace, Using or Definition");
		}
		return base.CheckModel(context);
	}

	internal override ITransactionRecruiter ReleaseUnattachedRecruiter()
	{
		return null;
	}

	public IModelGenerator CreateGenerator()
	{
		return null;
	}

	public void OnImportsSatisfied()
	{
		_localTransactionManager = Host.CreateInstance<TransactionManager>();
		_localTransactionManager.SetTransactionEvaluator(this);
		_localTransactionManager.SetRuleRegistrar(this);
		_localTransactionManager.SetTransactionHelper(this);
	}

	public void RegisterRulesForModel(IModel model)
	{
		if (model.ModelBatchRules != null)
		{
			List<ModelBatchRule> list = model.ModelBatchRules.ToList();
			foreach (ModelBatchRule item in list)
			{
				RegisterRule(item);
				EnlistRuleItem(item, RuleTransactionType.Register, TransactionHints.Semantic);
			}
		}
		foreach (Lazy<ModelBatchRule, IRuleInfo> rule in Rules)
		{
			string modelName = rule.Metadata.ModelName;
			if (modelName == model.ModelName)
			{
				ModelBatchRule value = rule.Value;
				RegisterRule(value);
				EnlistRuleItem(value, RuleTransactionType.Register, TransactionHints.Semantic);
			}
		}
	}

	public void RegisterBatchRule(ModelBatchRule rule)
	{
	}

	public InstanceRule RegisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		return RegisterInstanceRuleInternal(registeringElement, instanceRuleType, targetElement, shouldTransact: true);
	}

	public void UnregisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		UnregisterInstanceRuleInternal(registeringElement, instanceRuleType, targetElement, shouldTransact: true);
	}

	public TouchRule RegisterTouchRule(Type touchRuleType, Element targetElement)
	{
		return RegisterTouchRuleInternal(touchRuleType, targetElement, shouldTransact: true);
	}

	public void UnregisterTouchRule(Type touchRuleType, Element targetElement)
	{
		UnregisterTouchRuleInternal(touchRuleType, targetElement, shouldTransact: true);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Type> GetActiveRuleTypes()
	{
		List<Type> list = new List<Type>();
		foreach (KeyValuePair<Type, ModelBatchRule> activeBatchModelBatchRule in _activeBatchModelBatchRules)
		{
			list.Add(activeBatchModelBatchRule.Key);
		}
		foreach (List<TouchRule> value in _touchRules.Values)
		{
			foreach (TouchRule item in value)
			{
				list.Add(item.GetType());
			}
		}
		foreach (Dictionary<Element, InstanceRule> value2 in _instanceRules.Values)
		{
			foreach (InstanceRule value3 in value2.Values)
			{
				list.Add(value3.GetType());
			}
		}
		return list;
	}

	public void DisableRule(Type ruleType)
	{
		if (ruleType.IsSubclassOf(typeof(InstanceRule)))
		{
			DeactivateInstanceRuleOfType(ruleType);
			return;
		}
		if (ruleType.IsSubclassOf(typeof(TouchRule)))
		{
			DeactivateTouchRuleOfType(ruleType);
			return;
		}
		if (ruleType.IsSubclassOf(typeof(ModelBatchRule)))
		{
			DeactivateBatchRuleOfType(ruleType);
			return;
		}
		throw new InvalidOperationException("Cannot disable unknown category of rule");
	}

	public void EnableRule(Type ruleType)
	{
		if (ruleType.IsSubclassOf(typeof(InstanceRule)))
		{
			ReactivateInstanceRuleOfType(ruleType);
			return;
		}
		if (ruleType.IsSubclassOf(typeof(TouchRule)))
		{
			ReactivateTouchRuleOfType(ruleType);
			return;
		}
		if (ruleType.IsSubclassOf(typeof(ModelBatchRule)))
		{
			ReactivateBatchRuleOfType(ruleType);
			return;
		}
		throw new InvalidOperationException("Cannot disable unknown category of rule");
	}

	public void DisableAllRules()
	{
		List<Type> activeRuleTypes = GetActiveRuleTypes();
		foreach (Type item in activeRuleTypes)
		{
			DisableRule(item);
		}
	}

	public void EnableAllRules()
	{
		List<Type> inactiveRuleTypes = GetInactiveRuleTypes();
		foreach (Type item in inactiveRuleTypes)
		{
			EnableRule(item);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void ProcessMergedTransactionItem(TransactionItem item)
	{
		if (item is RuleTransactionItem)
		{
			ProcessMergedRuleTransaction(item as RuleTransactionItem);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public TransactionResultStatus GetEffectiveResult(List<TransactionResultStatus> results)
	{
		if (results != null && results.Count > 0)
		{
			TransactionResultStatus transactionResultStatus = results.Where((TransactionResultStatus r) => r == TransactionResultStatus.FatalError).FirstOrDefault();
			if (transactionResultStatus != TransactionResultStatus.FatalError)
			{
				transactionResultStatus = results.Where((TransactionResultStatus r) => r == TransactionResultStatus.AllowableError).FirstOrDefault();
			}
			return transactionResultStatus;
		}
		return TransactionResultStatus.Success;
	}

	public bool IsDescendantOfTargetElementChanged(Element targetElement, TransactionItem transactionItem)
	{
		Element item = transactionItem.TargetElement as Element;
		if (transactionItem is ParentChildTransactionItem { ChangeType: ParentChildChangeType.Remove } parentChildTransactionItem)
		{
			if (parentChildTransactionItem.OldParent == targetElement)
			{
				return true;
			}
			item = parentChildTransactionItem.OldParent;
		}
		List<Element> list = targetElement.GetDescendantsDepthFirst(null).ToList();
		if (list.Contains(item))
		{
			return true;
		}
		return false;
	}

	public bool IsAncestorOfTargetElementChanged(Element targetElement, TransactionItem transactionItem)
	{
		List<Element> list = targetElement.GetAncestors().ToList();
		if (list.Contains(transactionItem.TargetElement as Element))
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public Dictionary<ParentChildTransactionItem, ParentChildTransactionItem> GetMoveTransactions(List<TransactionItem> transactions, Type childElementBaseType)
	{
		Dictionary<ParentChildTransactionItem, ParentChildTransactionItem> dictionary = new Dictionary<ParentChildTransactionItem, ParentChildTransactionItem>();
		foreach (TransactionItem transaction in transactions)
		{
			if (!(transaction is ParentChildTransactionItem parentChildTransactionItem) || Enumerable.Contains(dictionary.Keys, parentChildTransactionItem) || ((object)parentChildTransactionItem.TargetElement.GetType() != childElementBaseType && !parentChildTransactionItem.TargetElement.GetType().IsSubclassOf(childElementBaseType)) || parentChildTransactionItem.ChangeType != ParentChildChangeType.Remove)
			{
				continue;
			}
			int num = transactions.IndexOf(transaction) + 1;
			for (int i = num; i < transactions.Count; i++)
			{
				TransactionItem transactionItem = transactions.ElementAt(i);
				if (transactionItem is ParentChildTransactionItem parentChildTransactionItem2 && ((object)parentChildTransactionItem2.TargetElement.GetType() == childElementBaseType || parentChildTransactionItem2.TargetElement.GetType().IsSubclassOf(childElementBaseType)) && parentChildTransactionItem2.ChangeType == ParentChildChangeType.Insert)
				{
					dictionary[parentChildTransactionItem2] = parentChildTransactionItem;
					break;
				}
			}
		}
		return dictionary;
	}

	public void TransactionItemAdded(TransactionItem itemAdded, TransactionContext context)
	{
		if (_initiatingRule != null)
		{
			itemAdded.InitiatingRule = _initiatingRule;
		}
	}

	public void EvaluateTransaction(Transaction transaction, TransactionContext context, bool runRules)
	{
		if (runRules)
		{
			ExecuteModelBatchRules(transaction, context);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public bool ValidateObjectsInTransaction(List<ValidationContext> contexts, Transaction transaction, ValidationState validationTime)
	{
		switch (validationTime)
		{
		case ValidationState.PreCommit:
			TransactionLogger.LogBeginPreValidation();
			break;
		case ValidationState.PostCommit:
			TransactionLogger.LogBeginPostValidation();
			break;
		}
		foreach (TransactionItem transaction2 in transaction.Transactions)
		{
			if (transaction2.TargetElement is Element element)
			{
				ValidationContext validationContext = new ValidationContext(element, validationTime);
				element.Validate(validationContext);
				contexts.Add(validationContext);
				if (!validationContext.IsValid)
				{
					transaction.Messages.AddRange(validationContext.Messages);
				}
			}
		}
		IEnumerable<ValidationContext> source = contexts.Where((ValidationContext c) => !c.IsValid);
		switch (validationTime)
		{
		case ValidationState.PreCommit:
			TransactionLogger.LogEndPreValidation(!source.Any(), string.Empty);
			break;
		case ValidationState.PostCommit:
			TransactionLogger.LogEndPostValidation(!source.Any(), string.Empty);
			break;
		}
		return !source.Any();
	}

	public void CommitSucceeded(Transaction transaction)
	{
		TransitionToDetachedState(transaction);
	}

	public void TransitionRemovedElementsToEndState(Transaction transaction)
	{
		TransitionToEndState(transaction);
	}

	public bool AreRulesRunning()
	{
		if (_initiatingRule == null)
		{
			return false;
		}
		return true;
	}

	private void TrackItemForInstanceRules(TransactionItem itemAdded, Dictionary<Element, List<TransactionItem>> instanceRuleFilteredItems)
	{
		List<TransactionItem> value = null;
		if (itemAdded.TargetElement is Element key && _instanceRules.ContainsKey(key))
		{
			if (!instanceRuleFilteredItems.TryGetValue(key, out value))
			{
				value = new List<TransactionItem>();
				instanceRuleFilteredItems.Add(key, value);
			}
			value.Add(itemAdded);
		}
	}

	private void ProcessMergedRuleTransaction(RuleTransactionItem ruleTransactionItem)
	{
		Type ruleType = ruleTransactionItem.RuleType;
		if (ruleTransactionItem.RuleTransactionType == RuleTransactionType.Register)
		{
			if (ruleType.IsSubclassOf(typeof(InstanceRule)))
			{
				RegisterInstanceRuleInternal(ruleTransactionItem.RegisteringElement, ruleType, ruleTransactionItem.RuleTargetElement, shouldTransact: false);
			}
			else if (ruleType.IsSubclassOf(typeof(TouchRule)))
			{
				RegisterTouchRuleInternal(ruleType, ruleTransactionItem.RuleTargetElement, shouldTransact: false);
			}
			else
			{
				if (!ruleType.IsSubclassOf(typeof(ModelBatchRule)))
				{
					throw new InvalidOperationException("Unknown rule type");
				}
				RegisterRule(ruleTransactionItem.Rule);
			}
		}
		else if (ruleTransactionItem.RuleTransactionType == RuleTransactionType.Unregister)
		{
			if (ruleType.IsSubclassOf(typeof(InstanceRule)))
			{
				UnregisterInstanceRuleInternal(ruleTransactionItem.RegisteringElement, ruleType, ruleTransactionItem.RuleTargetElement, shouldTransact: false);
			}
			else if (ruleType.IsSubclassOf(typeof(TouchRule)))
			{
				UnregisterTouchRuleInternal(ruleType, ruleTransactionItem.RuleTargetElement, shouldTransact: false);
			}
			else
			{
				if (!ruleType.IsSubclassOf(typeof(ModelBatchRule)))
				{
					throw new InvalidOperationException("Unknown rule type");
				}
				UnregisterRule(ruleTransactionItem.Rule);
			}
		}
		ruleTransactionItem.SourceFile = this;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "RegisterRule", Justification = "TODO")]
	internal void RegisterRule(ModelBatchRule rule)
	{
		if (rule is InstanceRule || rule is TouchRule)
		{
			throw new InvalidOperationException("Cannot register touch nor instance rule with RegisterRule");
		}
		if (_activeBatchModelBatchRules.ContainsKey(rule.GetType()))
		{
			_modelBatchRuleRegistrationCount[rule.GetType()]++;
			return;
		}
		_activeBatchModelBatchRules[rule.GetType()] = rule;
		_modelBatchRuleRegistrationCount[rule.GetType()] = 1;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "UnregisterRule", Justification = "TODO")]
	internal void UnregisterRule(ModelBatchRule rule)
	{
		if (rule is InstanceRule || rule is TouchRule)
		{
			throw new InvalidOperationException("Cannot unregister touch nor instance rule with UnregisterRule");
		}
		Type type = rule.GetType();
		if (_activeBatchModelBatchRules.ContainsKey(type))
		{
			_modelBatchRuleRegistrationCount[type]--;
			if (_modelBatchRuleRegistrationCount[type] == 0)
			{
				_activeBatchModelBatchRules.Remove(type);
			}
			return;
		}
		if (_inactiveBatchModelBatchRules.ContainsKey(type))
		{
			_modelBatchRuleRegistrationCount[type]--;
			if (_modelBatchRuleRegistrationCount[type] == 0)
			{
				_inactiveBatchModelBatchRules.Remove(type);
			}
			return;
		}
		throw new InvalidOperationException("Could not find rule to unregister");
	}

	internal void EnlistRuleItem(Type ruleType, Element registeringElement, Element targetElement, RuleTransactionType action, TransactionHints indicator)
	{
		RuleTransactionItem item = new RuleTransactionItem(ruleType, registeringElement, targetElement, action, indicator, this);
		TransactionRecruiter.RecordTransaction(item);
	}

	internal void EnlistRuleItem(ModelBatchRule rule, RuleTransactionType action, TransactionHints indicator)
	{
		RuleTransactionItem item = new RuleTransactionItem(rule, action, indicator, this);
		TransactionRecruiter.RecordTransaction(item);
	}

	internal TouchRule RegisterTouchRuleInternal(Type touchRuleType, Element targetElement, bool shouldTransact)
	{
		TouchRule touchRule = null;
		if (_touchRules.TryGetValue(targetElement, out var value))
		{
			touchRule = value.Where((TouchRule rule) => (object)rule.GetType() == touchRuleType).FirstOrDefault();
			if (touchRule == null)
			{
				touchRule = (TouchRule)Activator.CreateInstance(touchRuleType, null);
				touchRule.TargetElement = targetElement;
				value.Add(touchRule);
			}
		}
		else
		{
			value = new List<TouchRule>();
			touchRule = (TouchRule)Activator.CreateInstance(touchRuleType, null);
			touchRule.TargetElement = targetElement;
			value.Add(touchRule);
			_touchRules[targetElement] = value;
		}
		if (shouldTransact)
		{
			EnlistRuleItem(touchRuleType, null, targetElement, RuleTransactionType.Register, TransactionHints.Semantic);
		}
		return touchRule;
	}

	internal void UnregisterTouchRuleInternal(Type touchRuleType, Element targetElement, bool shouldTransact)
	{
		bool flag = false;
		if (_touchRules.TryGetValue(targetElement, out var value))
		{
			TouchRule touchRule = value.Where((TouchRule rule) => (object)rule.GetType() == touchRuleType).FirstOrDefault();
			if (touchRule != null)
			{
				value.Remove(touchRule);
				flag = true;
			}
		}
		else
		{
			TouchRuleData value2 = null;
			if (_inactiveTouchRules.TryGetValue(touchRuleType, out value2))
			{
				_inactiveTouchRules.Remove(touchRuleType);
				flag = true;
			}
		}
		if (flag)
		{
			if (shouldTransact)
			{
				EnlistRuleItem(touchRuleType, null, targetElement, RuleTransactionType.Unregister, TransactionHints.None);
			}
			return;
		}
		throw new InvalidOperationException("Failed to find touch rule to unregister");
	}

	internal InstanceRule RegisterInstanceRuleInternal(Element registeringElement, Type instanceRuleType, Element targetElement, bool shouldTransact)
	{
		InstanceRule value = null;
		if (_instanceRules.TryGetValue(targetElement, out var value2))
		{
			if (value2.TryGetValue(registeringElement, out value))
			{
				if ((object)instanceRuleType == value.GetType())
				{
					return value;
				}
				throw new InvalidOperationException("Cannot register multiple instance rules for the same target element and registering element");
			}
			value = (InstanceRule)Activator.CreateInstance(instanceRuleType, null);
			value.RegisteringElement = registeringElement;
			value.TargetElement = targetElement;
			value2[registeringElement] = value;
		}
		else
		{
			value2 = new Dictionary<Element, InstanceRule>();
			value = (InstanceRule)Activator.CreateInstance(instanceRuleType, null);
			value.RegisteringElement = registeringElement;
			value.TargetElement = targetElement;
			value2[registeringElement] = value;
			_instanceRules[targetElement] = value2;
		}
		if (shouldTransact)
		{
			EnlistRuleItem(instanceRuleType, registeringElement, targetElement, RuleTransactionType.Register, TransactionHints.Semantic);
		}
		return value;
	}

	internal void UnregisterInstanceRuleInternal(Element registeringElement, Type instanceRuleType, Element targetElement, bool shouldTransact)
	{
		bool flag = false;
		if (_instanceRules.TryGetValue(targetElement, out var value))
		{
			if (value.TryGetValue(registeringElement, out var _))
			{
				value.Remove(registeringElement);
				flag = true;
			}
		}
		else
		{
			InstanceRuleData value3 = null;
			if (_inactiveInstanceRules.TryGetValue(instanceRuleType, out value3))
			{
				_inactiveInstanceRules.Remove(instanceRuleType);
				flag = true;
			}
		}
		if (flag && shouldTransact)
		{
			EnlistRuleItem(instanceRuleType, registeringElement, targetElement, RuleTransactionType.Unregister, TransactionHints.None);
		}
	}

	private List<Type> GetInactiveRuleTypes()
	{
		List<Type> list = new List<Type>();
		foreach (Type key in _inactiveBatchModelBatchRules.Keys)
		{
			list.Add(key);
		}
		foreach (Type key2 in _inactiveInstanceRules.Keys)
		{
			list.Add(key2);
		}
		foreach (Type key3 in _inactiveTouchRules.Keys)
		{
			list.Add(key3);
		}
		return list;
	}

	private void ReactivateBatchRuleOfType(Type ruleType)
	{
		ModelBatchRule value = null;
		if (_inactiveBatchModelBatchRules.TryGetValue(ruleType, out value))
		{
			_activeBatchModelBatchRules[ruleType] = value;
			_inactiveBatchModelBatchRules.Remove(ruleType);
		}
	}

	private void ReactivateTouchRuleOfType(Type ruleType)
	{
		TouchRuleData value = null;
		if (_inactiveTouchRules.TryGetValue(ruleType, out value))
		{
			_touchRules[value.TargetElement].Add(value.Rule);
			_inactiveTouchRules.Remove(ruleType);
		}
	}

	private void ReactivateInstanceRuleOfType(Type ruleType)
	{
		InstanceRuleData value = null;
		if (_inactiveInstanceRules.TryGetValue(ruleType, out value))
		{
			_instanceRules[value.TargetElement][value.RegisteringElement] = value.Rule;
			_inactiveInstanceRules.Remove(ruleType);
		}
	}

	private void DeactivateBatchRuleOfType(Type ruleType)
	{
		ModelBatchRule value = null;
		if (_activeBatchModelBatchRules.TryGetValue(ruleType, out value))
		{
			_inactiveBatchModelBatchRules[ruleType] = value;
			_activeBatchModelBatchRules.Remove(ruleType);
		}
	}

	private void DeactivateInstanceRuleOfType(Type ruleType)
	{
		foreach (KeyValuePair<Element, Dictionary<Element, InstanceRule>> instanceRule in _instanceRules)
		{
			foreach (KeyValuePair<Element, InstanceRule> item in instanceRule.Value)
			{
				if ((object)item.Value.GetType() == ruleType)
				{
					InstanceRuleData instanceRuleData = new InstanceRuleData();
					instanceRuleData.RegisteringElement = item.Key;
					instanceRuleData.TargetElement = instanceRule.Key;
					instanceRuleData.Rule = item.Value;
					_inactiveInstanceRules[ruleType] = instanceRuleData;
					_instanceRules[instanceRule.Key].Clear();
					return;
				}
			}
		}
	}

	private void DeactivateTouchRuleOfType(Type ruleType)
	{
		foreach (KeyValuePair<Element, List<TouchRule>> touchRule in _touchRules)
		{
			foreach (TouchRule item in touchRule.Value)
			{
				if ((object)item.GetType() == ruleType)
				{
					TouchRuleData touchRuleData = new TouchRuleData();
					touchRuleData.TargetElement = touchRule.Key;
					touchRuleData.Rule = item;
					_inactiveTouchRules[ruleType] = touchRuleData;
					touchRule.Value.Remove(item);
					return;
				}
			}
		}
	}

	private void ExecuteModelBatchRules(Transaction transaction, TransactionContext context)
	{
		TransactionLogger.LogBeginRules();
		GetTransactionItemsRulesShouldRunOn(transaction, context.CurrentItemsForRuleExecution);
		while (context.CurrentItemsForRuleExecution.Any() && transaction.Status != TransactionResultStatus.FatalError)
		{
			Dictionary<Element, List<TransactionItem>> instanceRuleFilteredItems = new Dictionary<Element, List<TransactionItem>>();
			PopulateInstanceRuleItems(context.CurrentItemsForRuleExecution, instanceRuleFilteredItems);
			ExecuteAllRules(transaction, context, context.CurrentItemsForRuleExecution, instanceRuleFilteredItems);
			NationalInstruments.SourceModel.Modeling.TransactionManager.CollapseTransactions(transaction, skipAlreadyRunRules: true);
			context.ClearCurrentItemsForRuleExecution();
			GetTransactionItemsRulesShouldRunOn(transaction, context.CurrentItemsForRuleExecution);
		}
		TransactionLogger.LogEndRules();
	}

	private void PopulateInstanceRuleItems(List<TransactionItem> items, Dictionary<Element, List<TransactionItem>> instanceRuleFilteredItems)
	{
		if (!_instanceRules.Any())
		{
			return;
		}
		foreach (TransactionItem item in items)
		{
			TrackItemForInstanceRules(item, instanceRuleFilteredItems);
		}
	}

	private void ExecuteAllRules(Transaction transaction, TransactionContext context, List<TransactionItem> items, Dictionary<Element, List<TransactionItem>> instanceRuleFilteredItems)
	{
		foreach (ModelBatchRule value2 in _activeBatchModelBatchRules.Values)
		{
			ModelBatchRule modelBatchRule = (_initiatingRule = value2);
			long ticks = DateTime.Now.Ticks;
			TransactionResultStatus result = modelBatchRule.Execute(items, context);
			long timeElapsed = DateTime.Now.Ticks - ticks;
			TransactionLogger.LogRanRule(modelBatchRule.GetType(), result, timeElapsed);
			UpdateTransactionResult(transaction, result);
			_initiatingRule = null;
		}
		foreach (List<TouchRule> value3 in _touchRules.Values)
		{
			foreach (TouchRule item in value3)
			{
				TouchRule touchRule = (TouchRule)(_initiatingRule = item);
				long ticks2 = DateTime.Now.Ticks;
				TransactionResultStatus result2 = touchRule.Execute(items, context);
				long timeElapsed2 = DateTime.Now.Ticks - ticks2;
				TransactionLogger.LogRanRule(touchRule.GetType(), result2, timeElapsed2);
				UpdateTransactionResult(transaction, result2);
				_initiatingRule = null;
			}
		}
		InstanceRule[] array = _instanceRules.SelectMany((KeyValuePair<Element, Dictionary<Element, InstanceRule>> r) => r.Value.Values).ToArray();
		InstanceRule[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			InstanceRule instanceRule = (InstanceRule)(_initiatingRule = array2[num]);
			PreExecuteInstanceRule(instanceRule);
			long ticks3 = DateTime.Now.Ticks;
			List<TransactionItem> value = null;
			TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
			if (instanceRuleFilteredItems.TryGetValue(instanceRule.TargetElement, out value))
			{
				transactionResultStatus = instanceRule.Execute(value, context);
			}
			long timeElapsed3 = DateTime.Now.Ticks - ticks3;
			TransactionLogger.LogRanRule(instanceRule.GetType(), transactionResultStatus, timeElapsed3);
			PostExecuteInstanceRule(transactionResultStatus, instanceRule);
			UpdateTransactionResult(transaction, transactionResultStatus);
			_initiatingRule = null;
		}
		foreach (TransactionItem item2 in items)
		{
			item2.RulesHaveRun = true;
		}
	}

	private void PreExecuteInstanceRule(InstanceRule instanceRule)
	{
		Element registeringElement = instanceRule.RegisteringElement;
		Element targetElement = instanceRule.TargetElement;
		if (DoElementsSpanTransactionManagers(registeringElement, targetElement))
		{
			TransactionManager nestedManager = registeringElement.TransactionManager as TransactionManager;
			_localTransactionManager.CreateTransactionLink(nestedManager, out _nestedTransaction, out _dummyTransaction);
		}
	}

	private void PostExecuteInstanceRule(TransactionResultStatus executionResult, InstanceRule rule)
	{
		if (_nestedTransaction != null)
		{
			Element registeringElement = rule.RegisteringElement;
			TransactionManager nestedManager = registeringElement.TransactionManager as TransactionManager;
			_localTransactionManager.CloseTransactionLink(executionResult, nestedManager, _nestedTransaction, _dummyTransaction);
			_nestedTransaction = null;
			_dummyTransaction = null;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool DoElementsSpanTransactionManagers(Element element1, Element element2)
	{
		if (element1.TransactionManager == null || element2.TransactionManager == null)
		{
			return false;
		}
		return element1.TransactionManager != element2.TransactionManager;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateTransactionResult(Transaction transaction, TransactionResultStatus result)
	{
		if (result == TransactionResultStatus.FatalError || transaction.Status == TransactionResultStatus.FatalError)
		{
			transaction.Status = TransactionResultStatus.FatalError;
		}
		else if (result == TransactionResultStatus.AllowableError || transaction.Status == TransactionResultStatus.AllowableError)
		{
			transaction.Status = TransactionResultStatus.AllowableError;
		}
		else
		{
			transaction.Status = TransactionResultStatus.Success;
		}
	}

	private void GetTransactionItemsRulesShouldRunOn(Transaction transaction, List<TransactionItem> items)
	{
		if (_activeBatchModelBatchRules.Count <= 0)
		{
			return;
		}
		foreach (TransactionItem transaction3 in transaction.Transactions)
		{
			Transaction transaction2 = transaction3 as Transaction;
			if (transaction2 == null && !transaction3.RulesHaveRun)
			{
				items.Add(transaction3);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void TransitionToDetachedState(Transaction transaction)
	{
		IEnumerable<Content> enumerable = from t in transaction.Transactions
			where t.TargetElement is Content && ((Content)t.TargetElement).State == ContentState.CommitDetached
			select t.TargetElement as Content;
		foreach (Content item in enumerable)
		{
			item.ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				if (c.State != ContentState.Detached)
				{
					c.ChangeState(ContentTransition.Detach);
				}
			});
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void TransitionToEndState(Transaction transaction)
	{
		foreach (Element trueRemoval in transaction.TrueRemovals)
		{
			trueRemoval.ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				if (c.State == ContentState.Detached)
				{
					c.ChangeState(ContentTransition.Discard);
				}
			});
		}
	}
}
