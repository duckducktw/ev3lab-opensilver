using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class RegionGeometry
{
	internal static readonly RegionLayoutInvalidatedEventArgs SizeEventArgs = RegionLayoutInvalidatedEventArgs.GetArgs(RegionLayoutSettings.RelativeWidth | RegionLayoutSettings.RelativeHeight);

	private readonly RegionGeometry _privateBackingFieldForProperty_Parent;

	private readonly IRegionLayoutSettingsProvider _privateBackingFieldForProperty_LayoutSettings;

	private RegionGeometryVisibility _privateBackingFieldForProperty_Visibility;

	private Size _privateBackingFieldForProperty_DesiredSize;

	private bool _privateBackingFieldForProperty_IsDefaultSize;

	public RegionGeometry Parent => _privateBackingFieldForProperty_Parent;

	public IRegionLayoutSettingsProvider LayoutSettings => _privateBackingFieldForProperty_LayoutSettings;

	public RegionGeometryVisibility Visibility
	{
		get
		{
			return _privateBackingFieldForProperty_Visibility;
		}
		set
		{
			if (!EqualityComparer<RegionGeometryVisibility>.Default.Equals(_privateBackingFieldForProperty_Visibility, value))
			{
				_privateBackingFieldForProperty_Visibility = value;
			}
		}
	}

	public Size DesiredSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _privateBackingFieldForProperty_DesiredSize;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			if (!EqualityComparer<Size>.Default.Equals(_privateBackingFieldForProperty_DesiredSize, value))
			{
				Size privateBackingFieldForProperty_DesiredSize = _privateBackingFieldForProperty_DesiredSize;
				_privateBackingFieldForProperty_DesiredSize = value;
				DesiredSizeChanged(privateBackingFieldForProperty_DesiredSize);
			}
		}
	}

	public bool IsDefaultSize
	{
		get
		{
			return _privateBackingFieldForProperty_IsDefaultSize;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsDefaultSize, value))
			{
				_privateBackingFieldForProperty_IsDefaultSize = value;
			}
		}
	}

	public abstract RegionGeometry GetChildGeometry(IRegionLayoutSettingsProvider layoutSettings);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public abstract Rect GetScreenLayoutBounds();

	public abstract Transform UpdateElementTransform(Transform existingTransform);

	public abstract Point RelativeToScreen(Point point);

	public abstract Point ScreenToRelative(Point point);

	public Point[] RelativeToScreen(params Point[] points)
	{
		return RelativeToScreen((IList<Point>)points);
	}

	public Point[] ScreenToRelative(params Point[] points)
	{
		return ScreenToRelative((IList<Point>)points);
	}

	public Point[] RelativeToScreen(IList<Point> points)
	{
		points.GuardParam("points").NotNull();
		Point[] array = new Point[points.Count];
		points.CopyTo(array, 0);
		RelativeToScreenInplace(array);
		return array;
	}

	public Point[] ScreenToRelative(IList<Point> points)
	{
		points.GuardParam("points").NotNull();
		Point[] array = new Point[points.Count];
		points.CopyTo(array, 0);
		ScreenToRelativeInplace(array);
		return array;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Inplace", Justification = "TODO")]
	public void RelativeToScreenInplace(Point[] points)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		points.GuardParam("points").NotNull();
		for (int i = 0; i < points.Length; i++)
		{
			ref Point reference = ref points[i];
			reference = RelativeToScreen(points[i]);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Inplace", Justification = "TODO")]
	public void ScreenToRelativeInplace(params Point[] points)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		points.GuardParam("points").NotNull();
		for (int i = 0; i < points.Length; i++)
		{
			ref Point reference = ref points[i];
			reference = ScreenToRelative(points[i]);
		}
	}

	public RegionFrameworkGeometry GetFrameworkGeometry(Point start, params Point[] points)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetFrameworkGeometry(RegionFrameworkGeometry.Empty, start, points);
	}

	public RegionFrameworkGeometry GetFrameworkGeometry(RegionFrameworkGeometry existingGeometry, Point start, params Point[] points)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		existingGeometry.GuardParam("existingGeometry").NotNull();
		points.GuardParam("points").NotNull().NotEmpty();
		return GetFrameworkGeometryCore(existingGeometry, start, points);
	}

	protected abstract RegionFrameworkGeometry GetFrameworkGeometryCore(RegionFrameworkGeometry existingGeometry, Point start, Point[] points);

	public bool InvalidateLayoutSettings(RegionLayoutInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		return InvalidateLayoutSettingsCore(e);
	}

	protected abstract bool InvalidateLayoutSettingsCore(RegionLayoutInvalidatedEventArgs e);

	public override string ToString()
	{
		return GetType().Name;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void DesiredSizeChanged(Size oldValue)
	{
		InvalidateLayoutSettingsCore(SizeEventArgs);
	}

	protected RegionGeometry(RegionGeometry parent, IRegionLayoutSettingsProvider layoutSettings)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		layoutSettings.GuardParam("layoutSettings").NotNull();
		_privateBackingFieldForProperty_Parent = parent;
		_privateBackingFieldForProperty_LayoutSettings = layoutSettings;
		_privateBackingFieldForProperty_Visibility = RegionGeometryVisibility.Visible;
		_privateBackingFieldForProperty_DesiredSize = Size.Empty;
	}
}
