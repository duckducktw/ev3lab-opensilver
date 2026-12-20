using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class TransactionContext
{
	private ITransactionHelper _transactionHelper;

	private TransactionManager _transactionManager;

	private CommitLevel _commitLevel;

	private List<PathNode> _pathNodes;

	private List<TransactionItem> _currentItemsForRuleExecution = new List<TransactionItem>();

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<TransactionItem> CurrentItemsForRuleExecution => _currentItemsForRuleExecution;

	internal List<PathNode> PathNodes => _pathNodes;

	public CommitLevel CommitLevel
	{
		get
		{
			return _commitLevel;
		}
		set
		{
			_commitLevel = value;
		}
	}

	public ITransactionHelper TransactionHelper => _transactionHelper;

	public IActiveTransaction ParentTransaction => _transactionManager.ActiveCompositeTransaction;

	public TransactionContext(TransactionManager transactionManager, ITransactionHelper transactionHelper)
	{
		_transactionHelper = transactionHelper;
		_transactionManager = transactionManager;
	}

	public void ReportMessage(Message message, TransactionItem forItem)
	{
		_transactionManager.ReportMessageForTransactionItem(message, forItem);
	}

	internal void Clear()
	{
		ClearPathNodes();
		ClearCurrentItemsForRuleExecution();
	}

	internal void ClearCurrentItemsForRuleExecution()
	{
		_currentItemsForRuleExecution.Clear();
	}

	internal void ClearPathNodes()
	{
		_pathNodes.Clear();
	}

	internal void Initialize()
	{
		_pathNodes = new List<PathNode>();
	}
}
