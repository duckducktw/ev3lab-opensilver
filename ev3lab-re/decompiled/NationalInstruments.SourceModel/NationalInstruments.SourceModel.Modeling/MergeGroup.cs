using System.Collections.ObjectModel;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeGroup
{
	public DPath MatchStartingLocation { get; set; }

	public Collection<MergeParameter> Parameters { get; private set; }

	public Collection<MergeItem> ItemsToAdd { get; private set; }

	public MergeGroup(DPath matchStartingLocation)
	{
		MatchStartingLocation = matchStartingLocation;
		Parameters = new Collection<MergeParameter>();
		ItemsToAdd = new Collection<MergeItem>();
	}

	public MergeGroup()
	{
		MatchStartingLocation = DPath.Parse("/descendant-or-self::*");
		Parameters = new Collection<MergeParameter>();
		ItemsToAdd = new Collection<MergeItem>();
	}
}
