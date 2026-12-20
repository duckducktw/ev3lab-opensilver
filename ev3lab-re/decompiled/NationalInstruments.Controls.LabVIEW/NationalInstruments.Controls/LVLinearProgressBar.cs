using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class LVLinearProgressBar : LVProgressBar
{
	public static readonly DependencyProperty IsSegmentedProperty;

	[Category("Appearance")]
	public bool IsSegmented
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSegmentedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSegmentedProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LVLinearProgressBar()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		IsSegmentedProperty = DependencyProperty.Register("IsSegmented", typeof(bool), typeof(LVLinearProgressBar), new PropertyMetadata((object)false));
	}

	public LVLinearProgressBar()
	{
		base.DefaultStyleKey = typeof(LVLinearProgressBar);
	}
}
