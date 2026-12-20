using NationalInstruments.Controls.Primitives.Regions.Internal;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RadialLayout : RegionLayout
{
	public override RegionGeometry CreateRootGeometry(IRegionLayoutSettingsProvider layoutSettings)
	{
		return new RadialGeometry(null, layoutSettings);
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
