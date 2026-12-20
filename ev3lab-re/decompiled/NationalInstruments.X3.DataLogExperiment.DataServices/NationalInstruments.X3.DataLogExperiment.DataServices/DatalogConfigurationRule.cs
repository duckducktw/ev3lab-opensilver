using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

[ExportMetadata("ModelName", "DataLogExperiment")]
[Export(typeof(ModelBatchRule))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class DatalogConfigurationRule : ModelBatchRule
{
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		HandleConfigurationChange(transactions);
		return TransactionResultStatus.Success;
	}

	private static void HandleConfigurationChange(List<TransactionItem> transactions)
	{
		List<ParentChildTransactionItem> list = (from t in transactions.OfType<ParentChildTransactionItem>()
			where t.TargetElement is DatalogExpPortConfigInfo && t.ChangeType == ParentChildChangeType.Remove
			select t).ToList();
		if (list.Count > 0)
		{
			((DataLogExperimentDataService)list[0].OldParent.Parent).UpdateAxes();
			return;
		}
		string[] propertiesICareAbout = new string[4] { "SelectedHardware", "SelectedMode", "SelectedPort", "SelectedPlotColor" };
		List<PropertyTransactionItem> list2 = (from a in transactions.OfType<PropertyTransactionItem>()
			where Enumerable.Contains(propertiesICareAbout, a.PropertyName)
			select a).Distinct().ToList();
		if (list2.Count > 0)
		{
			((DataLogExperimentDataService)((DatalogExpPortConfigInfo)list2[0].TargetElement).Parent.Parent).UpdateAxes();
			return;
		}
		string[] propertiesICareAboutAlso = new string[1] { "VerticalAxisID" };
		List<PropertyTransactionItem> list3 = (from a in transactions.OfType<PropertyTransactionItem>()
			where Enumerable.Contains(propertiesICareAboutAlso, a.PropertyName)
			select a).Distinct().ToList();
		if (list3.Count > 0)
		{
			((DataLogExperimentDataService)((DatalogDataSet)list3[0].TargetElement).Parent).UpdateAxes();
		}
	}
}
