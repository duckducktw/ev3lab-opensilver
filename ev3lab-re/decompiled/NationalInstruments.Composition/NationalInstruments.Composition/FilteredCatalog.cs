using System;
using System.ComponentModel.Composition.Primitives;
using System.Linq;

namespace NationalInstruments.Composition;

internal sealed class FilteredCatalog : ComposablePartCatalog
{
	private IQueryable<ComposablePartDefinition> _partsBacking;

	public override IQueryable<ComposablePartDefinition> Parts => _partsBacking;

	public FilteredCatalog(ComposablePartCatalog catalogToFilter, Func<ComposablePartDefinition, bool> filter)
	{
		if (catalogToFilter == null)
		{
			throw new ArgumentNullException("catalogToFilter");
		}
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		_partsBacking = catalogToFilter.Parts.Where((ComposablePartDefinition part) => filter(part));
	}
}
