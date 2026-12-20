using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class EdgeDefinition : RegionLayoutDefinition
{
	private enum UpdateSource
	{
		Near,
		Far,
		Location
	}

	private struct SettingValues(double near, double far, EdgeLocation location, bool horizontal)
	{
		private readonly bool _horizontal = horizontal;

		public double RelativeSize = EdgePositionToRelative(near, far);

		public double RelativePosition = near;

		public RelativeAlignment RelativeAlignment = EdgePositionToAlignment(near, far, location);

		public RegionLayoutSettings Update(UpdateSource source, double near, double far, EdgeLocation location)
		{
			RegionLayoutSettings regionLayoutSettings = RegionLayoutSettings.Other;
			regionLayoutSettings |= UpdateSetting(EdgePositionToAlignment(near, far, location), RegionLayoutSettings.RelativeHorizontalAlignment, ref RelativeAlignment);
			if (source == UpdateSource.Near || source == UpdateSource.Far)
			{
				regionLayoutSettings |= UpdateSetting(EdgePositionToRelative(near, far), RegionLayoutSettings.RelativeWidth, ref RelativeSize);
				if (source == UpdateSource.Near)
				{
					regionLayoutSettings |= UpdateSetting(near, RegionLayoutSettings.RelativeHorizontalPosition, ref RelativePosition);
				}
			}
			return regionLayoutSettings;
		}

		private RegionLayoutSettings UpdateSetting(double newValue, RegionLayoutSettings horizontalFlag, ref double value)
		{
			return UpdateSetting(value != newValue, newValue, horizontalFlag, ref value);
		}

		private RegionLayoutSettings UpdateSetting(RelativeAlignment newValue, RegionLayoutSettings horizontalFlag, ref RelativeAlignment value)
		{
			return UpdateSetting(value != newValue, newValue, horizontalFlag, ref value);
		}

		private RegionLayoutSettings UpdateSetting<T>(bool changed, T newValue, RegionLayoutSettings horizontalFlag, ref T value)
		{
			if (changed)
			{
				value = newValue;
				return GetFlag(horizontalFlag, _horizontal);
			}
			return RegionLayoutSettings.Other;
		}

		private static RegionLayoutSettings GetFlag(RegionLayoutSettings horizontalFlag, bool horizontal)
		{
			if (horizontal)
			{
				return horizontalFlag;
			}
			return horizontalFlag switch
			{
				RegionLayoutSettings.RelativeHorizontalPosition => RegionLayoutSettings.RelativeVerticalPosition, 
				RegionLayoutSettings.RelativeHorizontalAlignment => RegionLayoutSettings.RelativeVerticalAlignment, 
				_ => RegionLayoutSettings.RelativeHeight, 
			};
		}
	}

	private SettingValues _horizontalValues;

	private SettingValues _verticalValues;

	public static readonly DependencyProperty ParentProperty;

	public static readonly DependencyProperty FromProperty;

	public static readonly DependencyProperty ToProperty;

	public static readonly DependencyProperty LocationProperty;

	private bool _privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL;

	protected override double RelativeWidth => _horizontalValues.RelativeSize;

	protected override double RelativeHeight => _verticalValues.RelativeSize;

	protected override double RelativeHorizontalPosition => _horizontalValues.RelativePosition;

	protected override double RelativeVerticalPosition => _verticalValues.RelativePosition;

	protected override RelativeAlignment RelativeHorizontalAlignment => _horizontalValues.RelativeAlignment;

	protected override RelativeAlignment RelativeVerticalAlignment => _verticalValues.RelativeAlignment;

	public string Parent
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ParentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ParentProperty, (object)value);
		}
	}

	public Point From
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(FromProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FromProperty, (object)value);
		}
	}

	public Point To
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(ToProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ToProperty, (object)value);
		}
	}

	public EdgeLocation Location
	{
		get
		{
			return (EdgeLocation)((DependencyObject)this).GetValue(LocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LocationProperty, (object)value);
		}
	}

	public EdgeDefinition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Point val = From;
		Point to = To;
		EdgeLocation location = Location;
		_horizontalValues = new SettingValues(val.X, to.X, location, horizontal: true);
		_verticalValues = new SettingValues(val.Y, to.Y, location, horizontal: false);
	}

	public override string ToString()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		return "{0}: Name='{1}', From={2}, To={3}".FormatWithCurrentCulture(typeof(EdgeDefinition).Name, ((FrameworkElement)this).Name, From, To);
	}

	private static double EdgePositionToRelative(double near, double far)
	{
		if (near != far)
		{
			return far - near;
		}
		return double.NaN;
	}

	private static RelativeAlignment EdgePositionToAlignment(double near, double far, EdgeLocation location)
	{
		if (near == far && !((location != EdgeLocation.Outside) ? (near < 0.5) : (near > 0.5)))
		{
			return RelativeAlignment.Far;
		}
		return RelativeAlignment.Near;
	}

	private static void ParentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionLayoutDefinition.LayoutSettingsChanged(d, RegionLayoutSettings.Other);
	}

	private void OnFromChanged(Point oldFrom, Point newFrom)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Point to = To;
		EdgeLocation location = Location;
		RegionLayoutSettings regionLayoutSettings = RegionLayoutSettings.Other;
		if (oldFrom.X != newFrom.X)
		{
			regionLayoutSettings |= _horizontalValues.Update(UpdateSource.Near, newFrom.X, to.X, location);
		}
		if (oldFrom.Y != newFrom.Y)
		{
			regionLayoutSettings |= _verticalValues.Update(UpdateSource.Near, newFrom.Y, to.Y, location);
		}
		RegionLayoutDefinition.LayoutSettingsChanged((DependencyObject)(object)this, regionLayoutSettings);
	}

	private void OnToChanged(Point oldTo, Point newTo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Point val = From;
		EdgeLocation location = Location;
		RegionLayoutSettings regionLayoutSettings = RegionLayoutSettings.Other;
		if (oldTo.X != newTo.X)
		{
			regionLayoutSettings |= _horizontalValues.Update(UpdateSource.Far, val.X, newTo.X, location);
		}
		if (oldTo.Y != newTo.Y)
		{
			regionLayoutSettings |= _verticalValues.Update(UpdateSource.Far, val.Y, newTo.Y, location);
		}
		RegionLayoutDefinition.LayoutSettingsChanged((DependencyObject)(object)this, regionLayoutSettings);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldLocation", Justification = "TODO")]
	private void OnLocationChanged(EdgeLocation oldLocation, EdgeLocation newLocation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Point val = From;
		Point to = To;
		RegionLayoutSettings regionLayoutSettings = RegionLayoutSettings.Other;
		regionLayoutSettings |= _horizontalValues.Update(UpdateSource.Location, val.X, to.X, newLocation);
		regionLayoutSettings |= _verticalValues.Update(UpdateSource.Location, val.Y, to.Y, newLocation);
		RegionLayoutDefinition.LayoutSettingsChanged((DependencyObject)(object)this, regionLayoutSettings);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static EdgeDefinition()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		ParentProperty = DependencyProperty.Register("Parent", typeof(string), typeof(EdgeDefinition), new PropertyMetadata((object)null, (PropertyChangedCallback)ParentChanged));
		FromProperty = DependencyProperty.Register("From", typeof(Point), typeof(EdgeDefinition), new PropertyMetadata((object)new Point(0.0, 1.0), (PropertyChangedCallback)FromChangedShim));
		ToProperty = DependencyProperty.Register("To", typeof(Point), typeof(EdgeDefinition), new PropertyMetadata((object)new Point(1.0, 1.0), (PropertyChangedCallback)ToChangedShim));
		LocationProperty = DependencyProperty.Register("Location", typeof(EdgeLocation), typeof(EdgeDefinition), new PropertyMetadata((object)EdgeLocation.Outside, (PropertyChangedCallback)LocationChangedShim));
	}

	private static void FromChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		EdgeDefinition edgeDefinition = (EdgeDefinition)(object)d;
		edgeDefinition.OnFromChanged((Point)e.OldValue, (Point)e.NewValue);
	}

	private static void ToChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		EdgeDefinition edgeDefinition = (EdgeDefinition)(object)d;
		edgeDefinition.OnToChanged((Point)e.OldValue, (Point)e.NewValue);
	}

	private static void LocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		EdgeDefinition edgeDefinition = (EdgeDefinition)(object)d;
		if (!edgeDefinition._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<EdgeLocation>(newValue))
			{
				edgeDefinition._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)edgeDefinition).SetValue(LocationProperty, e.OldValue);
				edgeDefinition._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Location'.", newValue);
			}
			edgeDefinition.OnLocationChanged((EdgeLocation)e.OldValue, (EdgeLocation)e.NewValue);
		}
	}
}
