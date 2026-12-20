using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionLayoutInvalidatedEventArgs : EventArgs
{
	private readonly RegionLayoutSettings _privateBackingFieldForProperty_Settings;

	private static LazyMap<RegionLayoutSettings, RegionLayoutInvalidatedEventArgs> _cache = new LazyMap<RegionLayoutSettings, RegionLayoutInvalidatedEventArgs>(CreateArgs);

	public RegionLayoutSettings Settings => _privateBackingFieldForProperty_Settings;

	private RegionLayoutInvalidatedEventArgs(RegionLayoutSettings settings)
	{
		_privateBackingFieldForProperty_Settings = settings;
	}

	public static RegionLayoutInvalidatedEventArgs GetArgs(RegionLayoutSettings settings)
	{
		settings.GuardParam("settings").EnumIsDefined();
		return settings.IsExplicitlyDefined() ? _cache[settings] : new RegionLayoutInvalidatedEventArgs(settings);
	}

	public override string ToString()
	{
		return "{0}: Settings={1}".FormatWithCurrentCulture(GetType().Name, Settings);
	}

	private static RegionLayoutInvalidatedEventArgs CreateArgs(RegionLayoutSettings settings)
	{
		return new RegionLayoutInvalidatedEventArgs(settings);
	}
}
