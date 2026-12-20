using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class CaseStructureBatchRule : ModelBatchRule
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleParenting(transactions, context));
		list.Add(HandleCaseDiagrams(transactions, context));
		list.Add(HandleCaseStructure(transactions, context));
		CoreBatchRule.HandleBorderNodeChanges<CaseStructure>(transactions, context);
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus HandleCaseDiagrams(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is CaseDiagram && t.AnyParent is CaseStructure
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			if (item.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null)
			{
				CaseDiagram caseDiagram = item.TargetElement as CaseDiagram;
				caseDiagram.Structure.EnsureView();
				foreach (Tunnel borderNode in caseDiagram.Structure.BorderNodes)
				{
					if (borderNode is CaseTunnel caseTunnel && caseTunnel.GetPrimaryTerminal(caseDiagram) == null)
					{
						caseTunnel.AddInnerTerminal(caseDiagram);
					}
				}
			}
			else
			{
				if (item.ChangeType != ParentChildChangeType.Remove)
				{
					continue;
				}
				CaseStructure caseStructure = item.OldParent as CaseStructure;
				CaseDiagram caseDiagram2 = item.TargetElement as CaseDiagram;
				if (!caseStructure.NestedDiagrams.Any())
				{
					return TransactionResultStatus.FatalError;
				}
				caseStructure.ValidateSelectedCase();
				if (caseStructure.DefaultCase == caseDiagram2)
				{
					caseStructure.DefaultCase = null;
				}
				foreach (Terminal terminal in caseDiagram2.Terminals)
				{
					if (terminal.Parent is CaseTunnel caseTunnel2)
					{
						caseTunnel2.RemoveInnerTerminal(terminal);
					}
				}
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	private TransactionResultStatus HandleParenting(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<CaseSelector> source = transactions.ChildRemoveChanges<CaseSelector, CaseStructure>();
		if (source.Any())
		{
			return TransactionResultStatus.FatalError;
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private TransactionResultStatus HandleCaseStructure(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<BoundsChange<CaseStructure>> enumerable = transactions.BoundsChanges<CaseStructure>();
		foreach (BoundsChange<CaseStructure> item in enumerable)
		{
			CaseStructure targetElement = item.TargetElement;
			Rect oldBounds = item.OldBounds;
			Rect newBounds = item.NewBounds;
			if (newBounds.Width == oldBounds.Width && newBounds.Height == oldBounds.Height)
			{
				continue;
			}
			double num = newBounds.Left - oldBounds.Left;
			double num2 = newBounds.Top - oldBounds.Top;
			double width = newBounds.Width;
			Size minimumSize = targetElement.MinimumSize;
			if (width < minimumSize.Width)
			{
				if (newBounds.X != oldBounds.X)
				{
					double num3 = oldBounds.X + oldBounds.Width;
					Size minimumSize2 = targetElement.MinimumSize;
					newBounds.X = num3 - minimumSize2.Width;
				}
				Size minimumSize3 = targetElement.MinimumSize;
				newBounds.Width = minimumSize3.Width;
			}
			double height = newBounds.Height;
			Size minimumSize4 = targetElement.MinimumSize;
			if (height < minimumSize4.Height)
			{
				if (newBounds.Y != oldBounds.Y)
				{
					double num4 = oldBounds.Y + oldBounds.Height;
					Size minimumSize5 = targetElement.MinimumSize;
					newBounds.Y = num4 - minimumSize5.Height;
				}
				Size minimumSize6 = targetElement.MinimumSize;
				newBounds.Height = minimumSize6.Height;
			}
			foreach (BorderNode borderNode in targetElement.BorderNodes)
			{
				if (BorderNode.GetBorderNodeDockingAxis(borderNode.Docking) == BorderNodeDockingAxis.Horizontal)
				{
					borderNode.Left -= num;
				}
				else
				{
					borderNode.Top -= num2;
				}
				borderNode.EnsureDocking();
			}
		}
		return TransactionResultStatus.Success;
	}
}
