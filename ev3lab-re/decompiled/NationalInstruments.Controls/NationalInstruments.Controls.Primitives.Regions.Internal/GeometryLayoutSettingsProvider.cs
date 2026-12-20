using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal sealed class GeometryLayoutSettingsProvider : IRegionLayoutSettingsProvider
{
	private const string LogCategory = "Geometry Layout Settings";

	private const RegionLayoutSettings FixedSettings = RegionLayoutSettings.RelativeOrientation;

	private double _privateBackingFieldForProperty_RelativeWidth;

	private double _privateBackingFieldForProperty_RelativeHeight;

	private double _privateBackingFieldForProperty_RelativeHorizontalPosition;

	private double _privateBackingFieldForProperty_RelativeVerticalPosition;

	private EventHandler<RegionLayoutInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	private readonly IRegionLayoutSettingsProvider _baselineProvider;

	private Point[] _normalizedPoints;

	public double RelativeWidth
	{
		get
		{
			return _privateBackingFieldForProperty_RelativeWidth;
		}
		set
		{
			RelativeWidthCoerce(ref value);
			if (!EqualityComparer<double>.Default.Equals(_privateBackingFieldForProperty_RelativeWidth, value))
			{
				double privateBackingFieldForProperty_RelativeWidth = _privateBackingFieldForProperty_RelativeWidth;
				_privateBackingFieldForProperty_RelativeWidth = value;
				RelativeWidthChanged(privateBackingFieldForProperty_RelativeWidth);
			}
		}
	}

	public double RelativeHeight
	{
		get
		{
			return _privateBackingFieldForProperty_RelativeHeight;
		}
		set
		{
			RelativeHeightCoerce(ref value);
			if (!EqualityComparer<double>.Default.Equals(_privateBackingFieldForProperty_RelativeHeight, value))
			{
				double privateBackingFieldForProperty_RelativeHeight = _privateBackingFieldForProperty_RelativeHeight;
				_privateBackingFieldForProperty_RelativeHeight = value;
				RelativeHeightChanged(privateBackingFieldForProperty_RelativeHeight);
			}
		}
	}

	public double RelativeHorizontalPosition
	{
		get
		{
			return _privateBackingFieldForProperty_RelativeHorizontalPosition;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_privateBackingFieldForProperty_RelativeHorizontalPosition, value))
			{
				double privateBackingFieldForProperty_RelativeHorizontalPosition = _privateBackingFieldForProperty_RelativeHorizontalPosition;
				_privateBackingFieldForProperty_RelativeHorizontalPosition = value;
				RelativeHorizontalPositionChanged(privateBackingFieldForProperty_RelativeHorizontalPosition);
			}
		}
	}

	public double RelativeVerticalPosition
	{
		get
		{
			return _privateBackingFieldForProperty_RelativeVerticalPosition;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_privateBackingFieldForProperty_RelativeVerticalPosition, value))
			{
				double privateBackingFieldForProperty_RelativeVerticalPosition = _privateBackingFieldForProperty_RelativeVerticalPosition;
				_privateBackingFieldForProperty_RelativeVerticalPosition = value;
				RelativeVerticalPositionChanged(privateBackingFieldForProperty_RelativeVerticalPosition);
			}
		}
	}

	public object State { get; set; }

	public Point[] NormalizedPoints => _normalizedPoints;

	double IRegionLayoutSettingsProvider.MinWidth => _baselineProvider.MinWidth;

	double IRegionLayoutSettingsProvider.MaxWidth => _baselineProvider.MaxWidth;

	double IRegionLayoutSettingsProvider.MinHeight => _baselineProvider.MinHeight;

	double IRegionLayoutSettingsProvider.MaxHeight => _baselineProvider.MaxHeight;

	Thickness IRegionLayoutSettingsProvider.Margin
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _baselineProvider.Margin;
		}
	}

	Thickness IRegionLayoutSettingsProvider.Padding
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _baselineProvider.Padding;
		}
	}

	Thickness IRegionLayoutSettingsProvider.OcclusionMargin
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _baselineProvider.OcclusionMargin;
		}
	}

	RegionLayoutOptions IRegionLayoutSettingsProvider.LayoutOptions => _baselineProvider.LayoutOptions;

	public RelativeOrientation RelativeOrientation => RelativeOrientation.Perpendicular;

	RelativeAlignment IRegionLayoutSettingsProvider.RelativeHorizontalAlignment => _baselineProvider.RelativeHorizontalAlignment;

	RelativeAlignment IRegionLayoutSettingsProvider.RelativeVerticalAlignment => _baselineProvider.RelativeVerticalAlignment;

	public event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	private GeometryLayoutSettingsProvider()
	{
		_privateBackingFieldForProperty_RelativeWidth = double.NaN;
		_privateBackingFieldForProperty_RelativeHeight = double.NaN;
		_privateBackingFieldForProperty_RelativeHorizontalPosition = 0.0;
		_privateBackingFieldForProperty_RelativeVerticalPosition = 0.0;
	}

	private void OnInvalidated(RegionLayoutInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RegionLayoutInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	public GeometryLayoutSettingsProvider(IRegionLayoutSettingsProvider baselineProvider)
		: this()
	{
		_baselineProvider = baselineProvider ?? RegionLayout.EmptyLayoutSettings;
		_baselineProvider.Invalidated += BaselineProviderInvalidated;
		_normalizedPoints = Default<Point>.EmptyArray;
	}

	public bool EnsureLength(int length)
	{
		bool flag = NormalizedPoints.Length != length;
		if (flag)
		{
			_normalizedPoints = new Point[length];
		}
		return flag;
	}

	void IRegionLayoutSettingsProvider.Invalidate(RegionLayoutInvalidatedEventArgs e)
	{
		OnInvalidated(e);
	}

	private void Invalidate(RegionLayoutSettings settings)
	{
		RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(settings);
		OnInvalidated(args);
	}

	private void BaselineProviderInvalidated(object sender, RegionLayoutInvalidatedEventArgs e)
	{
		RegionLayoutSettings settings = e.Settings;
		RegionLayoutSettings regionLayoutSettings = settings & ~RegionLayoutSettings.RelativeOrientation;
		if (regionLayoutSettings != RegionLayoutSettings.Other || settings == RegionLayoutSettings.Other)
		{
			Invalidate(regionLayoutSettings);
		}
		if (regionLayoutSettings != settings)
		{
			RegionLayoutSettings regionLayoutSettings2 = settings & RegionLayoutSettings.RelativeOrientation;
			Log.Warning("Geometry Layout Settings", "Baseline {0} '{1}' raised Invalidated event containing settings ignored by {2}: {3}", typeof(IRegionLayoutSettingsProvider).Name, _baselineProvider, typeof(RegionFrameworkGeometry).Name, regionLayoutSettings2);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RelativeWidthChanged(double oldValue)
	{
		Invalidate(RegionLayoutSettings.RelativeWidth);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RelativeHeightChanged(double oldValue)
	{
		Invalidate(RegionLayoutSettings.RelativeHeight);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RelativeHorizontalPositionChanged(double oldValue)
	{
		Invalidate(RegionLayoutSettings.RelativeHorizontalPosition);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RelativeVerticalPositionChanged(double oldValue)
	{
		Invalidate(RegionLayoutSettings.RelativeVerticalPosition);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RelativeWidthCoerce(ref double value)
	{
		CoerceRelativeSize(ref value);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
	private void RelativeHeightCoerce(ref double value)
	{
		CoerceRelativeSize(ref value);
	}

	private static void CoerceRelativeSize(ref double value)
	{
		if (value == 0.0)
		{
			value = double.NaN;
		}
	}
}
