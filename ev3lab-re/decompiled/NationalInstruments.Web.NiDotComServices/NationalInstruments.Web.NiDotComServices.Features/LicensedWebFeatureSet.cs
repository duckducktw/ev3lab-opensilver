using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices.Features;

public class LicensedWebFeatureSet
{
	private List<LicensedWebFeature> _features;

	public IEnumerable<LicensedWebFeature> Features => _features;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public LicensedWebFeatureSet(List<LicensedWebFeature> features)
	{
		_features = features;
	}
}
