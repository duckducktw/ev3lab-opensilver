using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

[ExportMetadata("ModelName", "VirtualInstrument")]
[Export(typeof(ModelBatchRule))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ConfigurableCaseStructureRule : ModelBatchRule
{
	private Expression<Func<ConfigurableCaseStructure, IDataType>> _selectorTypeExpression = (ConfigurableCaseStructure x) => x.SelectorType;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		HandleBuiltInMethodLockingAndMovement(transactions);
		HandleInitialPositioning(transactions, context);
		HandleReparenting(transactions);
		HandleBoundsChanges(transactions);
		EnsureDefaultAlwaysExists(transactions);
		HandleBooleanRestrictions(transactions);
		return TransactionResultStatus.Success;
	}

	private static void HandleInitialPositioning(List<TransactionItem> transactions, TransactionContext context)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseStructure && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			((ConfigurableCaseStructure)item.TargetElement).SnapPairedNodeToSide();
			((ConfigurableCaseStructure)item.TargetElement).SnapBuiltInsToSides();
			((ConfigurableCaseStructure)item.TargetElement).KeepSequenceTerminalsInLine();
		}
		IEnumerable<ParentChildTransactionItem> enumerable2 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseDiagram && t.ChangeType == ParentChildChangeType.Insert && context.ParentTransaction.GetTag("ParseTransaction") == null
			select t;
		foreach (ParentChildTransactionItem item2 in enumerable2)
		{
			ConfigurableCaseDiagram configurableCaseDiagram = (ConfigurableCaseDiagram)item2.TargetElement;
			configurableCaseDiagram.SnapBuiltInsToSides();
			configurableCaseDiagram.KeepSequenceTerminalsInLine();
			configurableCaseDiagram.ConfigurableCaseStructure.ApplySequenceDimensions(configurableCaseDiagram.LeftSequenceNode);
			configurableCaseDiagram.ConfigurableCaseStructure.ApplySequenceDimensions(configurableCaseDiagram.RightSequenceNode);
		}
	}

	private static void HandleReparenting(List<TransactionItem> transactions)
	{
		IEnumerable<ParentChildTransactionItem> enumerable = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseStructure && t.ChangeType == ParentChildChangeType.Move
			select t;
		foreach (ParentChildTransactionItem item in enumerable)
		{
			ConfigurableCaseStructure configurableCaseStructure = (ConfigurableCaseStructure)item.TargetElement;
			if (configurableCaseStructure.Parent != configurableCaseStructure.PairedConfigurableMethodCall.Parent)
			{
				configurableCaseStructure.Parent.Children.Add(configurableCaseStructure.PairedConfigurableMethodCall);
				configurableCaseStructure.SnapPairedNodeToSide();
				configurableCaseStructure.KeepSequenceTerminalsInLine();
			}
		}
		IEnumerable<ParentChildTransactionItem> enumerable2 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is PairedConfigurableMethodCall && t.ChangeType == ParentChildChangeType.Move
			select t;
		foreach (ParentChildTransactionItem item2 in enumerable2)
		{
			PairedConfigurableMethodCall pairedConfigurableMethodCall = (PairedConfigurableMethodCall)item2.TargetElement;
			if (pairedConfigurableMethodCall.Parent != pairedConfigurableMethodCall.PairedStructure.Parent)
			{
				pairedConfigurableMethodCall.Parent.Children.Add(pairedConfigurableMethodCall.PairedStructure);
				pairedConfigurableMethodCall.PairedStructure.SnapPairedNodeToSide();
				pairedConfigurableMethodCall.PairedStructure.KeepSequenceTerminalsInLine();
			}
		}
		IEnumerable<ParentChildTransactionItem> enumerable3 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is ConfigurableCaseStructure && t.ChangeType == ParentChildChangeType.Remove
			select t;
		foreach (ParentChildTransactionItem item3 in enumerable3)
		{
			ConfigurableCaseStructure configurableCaseStructure2 = (ConfigurableCaseStructure)item3.TargetElement;
			if (configurableCaseStructure2.PairedConfigurableMethodCall.Parent != null)
			{
				configurableCaseStructure2.PairedConfigurableMethodCall.Delete();
			}
		}
		IEnumerable<ParentChildTransactionItem> enumerable4 = from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is PairedConfigurableMethodCall && t.ChangeType == ParentChildChangeType.Remove
			select t;
		foreach (ParentChildTransactionItem item4 in enumerable4)
		{
			PairedConfigurableMethodCall pairedConfigurableMethodCall2 = (PairedConfigurableMethodCall)item4.TargetElement;
			if (pairedConfigurableMethodCall2.PairedStructure.Parent != null)
			{
				pairedConfigurableMethodCall2.PairedStructure.Delete();
			}
		}
	}

	private static void HandleBuiltInMethodLockingAndMovement(List<TransactionItem> transactions)
	{
		List<BoundsChange<SequenceNode>> list = transactions.BoundsChanges<SequenceNode>().ToList();
		foreach (BoundsChange<SequenceNode> item in list)
		{
			((ConfigurableCaseStructure)item.TargetElement.StructureBuiltInHelper.Structure).SnapSidesToBuiltIns((ConfigurableCaseDiagram)item.TargetElement.Diagram);
			((ConfigurableCaseStructure)item.TargetElement.StructureBuiltInHelper.Structure).KeepSequenceTerminalsInLine();
		}
		List<BoundsChange<PairedConfigurableMethodCall>> list2 = transactions.BoundsChanges<PairedConfigurableMethodCall>().ToList();
		foreach (BoundsChange<PairedConfigurableMethodCall> item2 in list2)
		{
			item2.TargetElement.PairedStructure.SnapPairedNodeToSide();
			item2.TargetElement.PairedStructure.KeepSequenceTerminalsInLine();
		}
		List<BoundsChange<ConfigurableCaseStructure>> list3 = transactions.BoundsChanges<ConfigurableCaseStructure>().ToList();
		foreach (BoundsChange<ConfigurableCaseStructure> item3 in list3)
		{
			item3.TargetElement.SnapPairedNodeToSide();
			item3.TargetElement.SnapBuiltInsToSides();
			item3.TargetElement.KeepSequenceTerminalsInLine();
		}
	}

	private static void HandleBoundsChanges(List<TransactionItem> transactions)
	{
		List<BoundsChange<SequenceNode>> list = transactions.BoundsChanges<SequenceNode>().ToList();
		foreach (BoundsChange<SequenceNode> item in list)
		{
			((ConfigurableCaseDiagram)item.TargetElement.Diagram).KeepSequenceTerminalsInLine();
			((ConfigurableCaseDiagram)item.TargetElement.Diagram).SnapSidesToBuiltIns();
		}
		List<BoundsChange<NodeTerminal>> list2 = (from t in transactions.BoundsChanges<NodeTerminal>()
			where t.TargetElement.Node is ConfigurableCaseStructure && t.TargetElement.DataType == X3SequenceWireDataType.DataType
			select t).ToList();
		foreach (BoundsChange<NodeTerminal> item2 in list2)
		{
			((ConfigurableCaseStructure)item2.TargetElement.Node).KeepSequenceTerminalsInLine();
		}
		List<BoundsChange<NodeTerminal>> list3 = (from t in transactions.BoundsChanges<NodeTerminal>()
			where t.TargetElement.Node is PairedConfigurableMethodCall && t.TargetElement.DataType == X3SequenceWireDataType.DataType
			select t).ToList();
		foreach (BoundsChange<NodeTerminal> item3 in list3)
		{
			((PairedConfigurableMethodCall)item3.TargetElement.Node).PairedStructure.KeepSequenceTerminalsInLine();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void EnsureDefaultAlwaysExists(List<TransactionItem> transactions)
	{
		List<ConfigurableCaseStructure> list = (from a in (from a in transactions.ParentChanges<CaseDiagram, ConfigurableCaseStructure>().SelectMany((ParentChildChange<CaseDiagram, ConfigurableCaseStructure> a) => new List<ConfigurableCaseStructure> { a.OldParent, a.NewParent })
				where a != null
				select a).Distinct()
			where a.DefaultCase == null
			select a).ToList();
		foreach (ConfigurableCaseStructure item in list)
		{
			if (item.NestedDiagrams.Count > 0)
			{
				item.DefaultCase = (CaseDiagram)item.NestedDiagrams[0];
			}
		}
	}

	private void HandleBooleanRestrictions(List<TransactionItem> transactions)
	{
		List<ConfigurableCaseStructure> list = (from a in transactions.ParentChanges<CaseDiagram, ConfigurableCaseStructure>().SelectMany((ParentChildChange<CaseDiagram, ConfigurableCaseStructure> a) => new List<ConfigurableCaseStructure> { a.OldParent, a.NewParent }).Concat(from a in transactions.PropertyChanges(_selectorTypeExpression)
				select a.TargetElement)
			where a != null
			select a).Distinct().ToList();
		foreach (ConfigurableCaseStructure item in list)
		{
			if (item.SelectorType != BuiltinDataType.Boolean)
			{
				continue;
			}
			if (item.NestedDiagrams.Count > 0)
			{
				((CaseDiagram)item.NestedDiagrams[0]).Ranges = new List<DataRange> { DataRange.CreateSingleValueRange(true) };
			}
			if (item.NestedDiagrams.Count > 1)
			{
				((CaseDiagram)item.NestedDiagrams[1]).Ranges = new List<DataRange> { DataRange.CreateSingleValueRange(false) };
			}
			if (item.NestedDiagrams.Count > 2)
			{
				for (int num = 2; num < item.NestedDiagrams.Count; num++)
				{
					((CaseDiagram)item.NestedDiagrams[num]).Ranges = new List<DataRange> { DataRange.CreateSingleValueRange("Unused") };
				}
			}
		}
	}
}
