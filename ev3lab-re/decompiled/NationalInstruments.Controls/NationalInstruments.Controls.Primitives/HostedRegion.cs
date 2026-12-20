using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.Controls.Primitives;

public abstract class HostedRegion : Region
{
	public static readonly DependencyProperty OffsetProperty;

	public static readonly DependencyProperty LengthProperty;

	public object Adjacency { get; set; }

	public object Offset
	{
		get
		{
			return ((DependencyObject)this).GetValue(OffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OffsetProperty, value);
		}
	}

	public object Length
	{
		get
		{
			return ((DependencyObject)this).GetValue(LengthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LengthProperty, value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static HostedRegion()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		OffsetProperty = DependencyProperty.Register("Offset", typeof(object), typeof(HostedRegion), new PropertyMetadata((object)null));
		LengthProperty = DependencyProperty.Register("Length", typeof(object), typeof(HostedRegion), new PropertyMetadata((object)null));
	}
}
