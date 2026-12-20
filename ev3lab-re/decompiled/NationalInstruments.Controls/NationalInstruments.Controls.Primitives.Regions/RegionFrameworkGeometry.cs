using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionFrameworkGeometry
{
	public static readonly RegionFrameworkGeometry Empty = new RegionFrameworkGeometry(null, null, null);

	private Geometry _geometry;

	private readonly Func<RegionFrameworkGeometry, Geometry> _privateBackingFieldForProperty_GetGeometry;

	private readonly RegionGeometry _privateBackingFieldForProperty_Bounds;

	private readonly IRegionLayoutSettingsProvider _privateBackingFieldForProperty_LayoutSettings;

	private double _privateBackingFieldForProperty_StretchFactor;

	private DoubleCollection _privateBackingFieldForProperty_CornerRounding;

	public Geometry Geometry
	{
		get
		{
			if (_geometry == null && GetGeometry != null)
			{
				_geometry = GetGeometry(this);
			}
			return _geometry;
		}
	}

	private Func<RegionFrameworkGeometry, Geometry> GetGeometry => _privateBackingFieldForProperty_GetGeometry;

	public RegionGeometry Bounds => _privateBackingFieldForProperty_Bounds;

	public IRegionLayoutSettingsProvider LayoutSettings => _privateBackingFieldForProperty_LayoutSettings;

	public double StretchFactor
	{
		get
		{
			return _privateBackingFieldForProperty_StretchFactor;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_privateBackingFieldForProperty_StretchFactor, value))
			{
				StretchFactorChanging(value);
				_privateBackingFieldForProperty_StretchFactor = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Matches existing usage pattern.")]
	public DoubleCollection CornerRounding
	{
		get
		{
			return _privateBackingFieldForProperty_CornerRounding;
		}
		set
		{
			if (!EqualityComparer<DoubleCollection>.Default.Equals(_privateBackingFieldForProperty_CornerRounding, value))
			{
				CornerRoundingChanging(value);
				_privateBackingFieldForProperty_CornerRounding = value;
			}
		}
	}

	public RegionFrameworkGeometry(IRegionLayoutSettingsProvider baselineSettings)
		: this(null, null, baselineSettings)
	{
		baselineSettings.GuardParam("baselineSettings").NotNull();
	}

	public RegionFrameworkGeometry(Func<RegionFrameworkGeometry, Geometry> getGeometry, RegionGeometry bounds)
		: this(getGeometry, bounds, bounds.GetValueOrDefault((RegionGeometry b) => b.LayoutSettings))
	{
		getGeometry.GuardParam("getGeometry").NotNull();
		bounds.GuardParam("bounds").NotNull();
	}

	public void UpdateGeometry()
	{
		this.GuardValue("this").Satisfies(Bounds != null, "Geometry can only be updated when Bounds is provided.", new object[0]);
		_geometry = GetGeometry(this);
	}

	public void Apply(RegionFrameworkGeometry existingGeometry)
	{
		existingGeometry.GuardParam("existingGeometry").NotNull();
		GuardNotEmpty();
		StretchFactor = existingGeometry.StretchFactor;
		CornerRounding = existingGeometry.CornerRounding;
	}

	public override string ToString()
	{
		Geometry geometry = Geometry;
		RegionGeometry bounds = Bounds;
		IRegionLayoutSettingsProvider layoutSettings = LayoutSettings;
		string format;
		if (layoutSettings == null)
		{
			format = "Empty";
		}
		else
		{
			format = ((geometry != null) ? "RegionFrameworkGeometry: Geometry={0}, Bounds={1}" : "RegionFrameworkGeometry: LayoutSettings={2}");
		}
		return format.FormatWithCurrentCulture(geometry, bounds, layoutSettings);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void StretchFactorChanging(double newValue)
	{
		GuardNotEmpty();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void CornerRoundingChanging(DoubleCollection newValue)
	{
		GuardNotEmpty();
	}

	private void GuardNotEmpty()
	{
		this.GuardValue("this").Satisfies(LayoutSettings != null, "Properties on empty geometry cannot be modified.", new object[0]);
	}

	private RegionFrameworkGeometry(Func<RegionFrameworkGeometry, Geometry> getGeometry, RegionGeometry bounds, IRegionLayoutSettingsProvider layoutSettings)
	{
		_privateBackingFieldForProperty_GetGeometry = getGeometry;
		_privateBackingFieldForProperty_Bounds = bounds;
		_privateBackingFieldForProperty_LayoutSettings = layoutSettings;
		_privateBackingFieldForProperty_StretchFactor = 1.0;
	}
}
