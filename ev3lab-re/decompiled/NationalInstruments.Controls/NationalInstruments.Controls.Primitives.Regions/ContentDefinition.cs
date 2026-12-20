using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class ContentDefinition : RegionLayoutDefinition
{
	public static readonly DependencyProperty RelativeOffsetProperty;

	public static readonly DependencyProperty RelativeLengthProperty;

	protected override double RelativeWidth => RelativeLength;

	protected override double RelativeHeight => 1.0;

	protected override double RelativeHorizontalPosition => RelativeOffset;

	protected override double RelativeVerticalPosition => 0.0;

	public double RelativeOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeOffsetProperty, (object)value);
		}
	}

	public double RelativeLength
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeLengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeLengthProperty, (object)value);
		}
	}

	public override string ToString()
	{
		return "{0}: Name='{1}', RelativeOffset={2}, RelativeLength={3}".FormatWithCurrentCulture(typeof(ContentDefinition).Name, ((FrameworkElement)this).Name, RelativeOffset, RelativeLength);
	}

	private static void RelativeLengthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionLayoutDefinition.LayoutSettingsChanged(d, RegionLayoutSettings.RelativeWidth);
	}

	private static void RelativeOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionLayoutDefinition.LayoutSettingsChanged(d, RegionLayoutSettings.RelativeHorizontalPosition);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ContentDefinition()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		RelativeOffsetProperty = DependencyProperty.Register("RelativeOffset", typeof(double), typeof(ContentDefinition), new PropertyMetadata((object)0.0, (PropertyChangedCallback)RelativeOffsetChanged));
		RelativeLengthProperty = DependencyProperty.Register("RelativeLength", typeof(double), typeof(ContentDefinition), new PropertyMetadata((object)1.0, (PropertyChangedCallback)RelativeLengthChanged));
	}
}
