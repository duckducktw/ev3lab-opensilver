using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public class PropertyFilter : IPropertyFilter
{
	private Collection<IPropertyFilterPredicate> _predicates = new Collection<IPropertyFilterPredicate>();

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Collection<IPropertyFilterPredicate> Predicates
	{
		get
		{
			return _predicates;
		}
		set
		{
			_predicates = value;
		}
	}

	public bool Match(PropertyEntry target)
	{
		foreach (IPropertyFilterPredicate predicate in Predicates)
		{
			if (!predicate.MatchesPredicate(target))
			{
				return false;
			}
		}
		return true;
	}
}
