using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NationalInstruments.SourceModel.Modeling;

public class DPathConjunctivePredicate : DPathPredicate
{
	private IEnumerable<DPathPredicate> _factors;

	public DPathConjunctivePredicate(IEnumerable<DPathPredicate> factors)
	{
		_factors = factors;
	}

	public override bool Match(Element el)
	{
		return _factors.All((DPathPredicate p) => p.Match(el));
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (DPathPredicate factor in _factors)
		{
			if (!flag)
			{
				stringBuilder.Append(" and ");
			}
			flag = false;
			stringBuilder.Append(factor.ToString());
		}
		return stringBuilder.ToString();
	}
}
