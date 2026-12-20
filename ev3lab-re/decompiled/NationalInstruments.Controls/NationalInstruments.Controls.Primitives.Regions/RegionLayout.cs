using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class RegionLayout : DependencyObject, IFreezable
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct EmptyRegionLayoutSettingsProvider : IRegionLayoutSettingsProvider
	{
		public double MinWidth => 0.0;

		public double MaxWidth => double.PositiveInfinity;

		public double MinHeight => 0.0;

		public double MaxHeight => double.PositiveInfinity;

		public double RelativeWidth => double.NaN;

		public double RelativeHeight => double.NaN;

		public double RelativeHorizontalPosition => 0.0;

		public double RelativeVerticalPosition => 0.0;

		public RelativeAlignment RelativeHorizontalAlignment => RelativeAlignment.Near;

		public RelativeAlignment RelativeVerticalAlignment => RelativeAlignment.Near;

		public RelativeOrientation RelativeOrientation => RelativeOrientation.None;

		public Thickness Margin
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
		}

		public Thickness Padding
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
		}

		public Thickness OcclusionMargin
		{
			get
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return MathUtility.AutoThickness;
			}
		}

		public RegionLayoutOptions LayoutOptions => RegionLayoutOptions.None;

		public event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Invalidate(RegionLayoutInvalidatedEventArgs e)
		{
			throw ExceptionBuilderBase.NotSupported("Empty layout settings provider does not support invalidation.");
		}

		public override string ToString()
		{
			return "Empty";
		}
	}

	public static readonly IRegionLayoutSettingsProvider EmptyLayoutSettings = default(EmptyRegionLayoutSettingsProvider);

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	public abstract RegionGeometry CreateRootGeometry(IRegionLayoutSettingsProvider layoutSettings);

	public override string ToString()
	{
		return ((object)this).GetType().Name;
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	protected virtual void FreezeProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
