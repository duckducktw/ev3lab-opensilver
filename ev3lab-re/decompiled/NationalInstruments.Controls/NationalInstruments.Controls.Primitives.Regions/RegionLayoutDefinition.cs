using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class RegionLayoutDefinition : FrameworkElement, IRegionLayoutSettingsProvider
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private DependencyPropertyListener[] _listeners;

	private IRegionPanel _privateBackingFieldForProperty_Owner;

	private EventHandler<RegionLayoutInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	protected abstract double RelativeWidth { get; }

	protected abstract double RelativeHeight { get; }

	protected abstract double RelativeHorizontalPosition { get; }

	protected abstract double RelativeVerticalPosition { get; }

	protected virtual RelativeAlignment RelativeHorizontalAlignment => RelativeAlignment.Near;

	protected virtual RelativeAlignment RelativeVerticalAlignment => RelativeAlignment.Near;

	double IRegionLayoutSettingsProvider.RelativeWidth => RelativeWidth;

	double IRegionLayoutSettingsProvider.RelativeHeight => RelativeHeight;

	double IRegionLayoutSettingsProvider.RelativeHorizontalPosition => RelativeHorizontalPosition;

	double IRegionLayoutSettingsProvider.RelativeVerticalPosition => RelativeVerticalPosition;

	RelativeAlignment IRegionLayoutSettingsProvider.RelativeHorizontalAlignment => RelativeHorizontalAlignment;

	RelativeAlignment IRegionLayoutSettingsProvider.RelativeVerticalAlignment => RelativeVerticalAlignment;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on layout definitions.")]
	RelativeOrientation IRegionLayoutSettingsProvider.RelativeOrientation => RelativeOrientation.Perpendicular;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on layout definitions.")]
	Thickness IRegionLayoutSettingsProvider.Padding
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on layout definitions.")]
	Thickness IRegionLayoutSettingsProvider.OcclusionMargin
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return MathUtility.AutoThickness;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on layout definitions.")]
	RegionLayoutOptions IRegionLayoutSettingsProvider.LayoutOptions => RegionLayoutOptions.None;

	internal RegionGeometry Geometry { get; set; }

	internal IRegionPanel Owner
	{
		get
		{
			return _privateBackingFieldForProperty_Owner;
		}
		set
		{
			if (!EqualityComparer<IRegionPanel>.Default.Equals(_privateBackingFieldForProperty_Owner, value))
			{
				_privateBackingFieldForProperty_Owner = value;
			}
		}
	}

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

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Protected OnInvalidated method exposes functionality of Invalidate method.")]
	void IRegionLayoutSettingsProvider.Invalidate(RegionLayoutInvalidatedEventArgs e)
	{
		OnInvalidated(e);
	}

	internal RegionLayoutDefinition()
	{
		InitializeSLDependencyPropertyListeners();
	}

	internal static void LayoutSettingsChanged(DependencyObject d, RegionLayoutSettings settings)
	{
		RegionLayoutDefinition regionLayoutDefinition = d.AssertType<RegionLayoutDefinition>(new string[0]);
		RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(settings);
		regionLayoutDefinition.OnInvalidated(args);
	}

	private void InitializeSLDependencyPropertyListeners()
	{
		_listeners = RegionLayoutSettingsProvider.GetFrameworkElementLayoutPropertyListeners((FrameworkElement)(object)this, LayoutPropertyChanged);
	}

	private static void LayoutPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		RegionLayoutSettings settings = EnumUtility.Parse<RegionLayoutSettings>(e.PropertyName);
		LayoutSettingsChanged(e.Source, settings);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionLayoutDefinition()
	{
	}

	protected virtual void OnInvalidated(RegionLayoutInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RegionLayoutInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
