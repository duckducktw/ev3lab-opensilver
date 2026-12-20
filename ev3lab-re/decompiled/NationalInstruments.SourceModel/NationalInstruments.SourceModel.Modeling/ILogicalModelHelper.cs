using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public static class ILogicalModelHelper
{
	public static IEnumerable<ILogicalModel> GetAncestors(this ILogicalModel modelItem)
	{
		for (ILogicalModel item = modelItem.LogicalParent; item != null; item = item.LogicalParent)
		{
			yield return item;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "thisItem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "thatItem", Justification = "TODO")]
	public static ILogicalModel GetCommonAncestor(this ILogicalModel thisItem, ILogicalModel thatItem)
	{
		return null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "descend", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "modelItem", Justification = "TODO")]
	public static IEnumerable<ILogicalModel> GetDescendents(this ILogicalModel modelItem, Predicate<ILogicalModel> descend)
	{
		return null;
	}
}
