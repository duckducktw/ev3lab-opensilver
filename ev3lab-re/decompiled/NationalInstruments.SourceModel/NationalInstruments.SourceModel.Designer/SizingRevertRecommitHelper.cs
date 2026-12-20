using System;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public static class SizingRevertRecommitHelper
{
	public static ICompletedTransaction RevertRecommitAction(ITransactionManager manager, object startData, string actionName, Func<object, Point, IActiveTransaction, bool> action, Func<ICompletedTransaction> revertAction)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		ICompletedTransaction completedTransaction = revertAction();
		ICompletedTransaction completedTransaction2 = null;
		using (IActiveTransaction activeTransaction = manager.BeginTransaction(actionName, TransactionPurpose.NonUser))
		{
			if (action(startData, default, activeTransaction))
			{
				completedTransaction2 = activeTransaction.Commit();
			}
		}
		if (completedTransaction2.Status == TransactionResultStatus.FatalError)
		{
			ITag tag = completedTransaction2.Tags.FirstOrDefault((ITag x) => x.TagName == CoreBatchRule.ResizeTooSmallTransactionTag);
			if (tag != null)
			{
				Point arg = (Point)((ObjectTag)tag).TagValue;
				completedTransaction2.RemoveTag(CoreBatchRule.ResizeTooSmallTransactionTag);
				using IActiveTransaction activeTransaction2 = manager.BeginTransaction(actionName, TransactionPurpose.NonUser);
				if (action(startData, arg, activeTransaction2))
				{
					completedTransaction2 = activeTransaction2.Commit();
				}
			}
		}
		if (completedTransaction2.Status == TransactionResultStatus.FatalError && completedTransaction != null)
		{
			completedTransaction.RecommitCommittedNestedTransaction();
			return completedTransaction;
		}
		if (completedTransaction2.Status != TransactionResultStatus.FatalError)
		{
			return completedTransaction2;
		}
		return null;
	}
}
