using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class SingleParentRegionChild : RegionChild
{
	private RegionPanel _parent;

	protected RegionPanel ParentRegion => _parent;

	protected override void RegisterParent(RegionPanel parent)
	{
		_parent.GuardValue("_parent").Satisfies(object.ReferenceEquals(_parent, null), "RegionChild must not have a parent when registering a new parent.", new object[0]);
		_parent = parent;
	}

	protected override void UnregisterParent(RegionPanel parent)
	{
		parent.GuardParam("parent").NotNull();
		if (object.ReferenceEquals(_parent, parent))
		{
			_parent = null;
		}
	}
}
