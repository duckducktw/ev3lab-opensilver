using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
public class LVCheckBox : CheckBox
{
	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty ContentVisibilityProperty;

	[Category("Value")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "GetValue is distinct from Value")]
	public bool Value
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility ContentVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ContentVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ContentVisibilityProperty, (object)value);
		}
	}

	public LVCheckBox()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(LVCheckBox);
		((ToggleButton)this).Checked += UpdateValue;
		((ToggleButton)this).Unchecked += UpdateValue;
		((ToggleButton)this).Indeterminate += UpdateValue;
	}

	private static void ValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LVCheckBox lVCheckBox = d.AssertType<LVCheckBox>(new string[0]);
		lVCheckBox.UpdateIsChecked();
	}

	private void UpdateIsChecked()
	{
		((ToggleButton)this).IsChecked = Value;
	}

	private void UpdateValue(object sender, EventArgs e)
	{
		Value = ((ToggleButton)this).IsChecked == true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LVCheckBox()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		ValueProperty = DependencyProperty.Register("Value", typeof(bool), typeof(LVCheckBox), new PropertyMetadata((object)false, (PropertyChangedCallback)ValueChanged));
		ContentVisibilityProperty = DependencyProperty.Register("ContentVisibility", typeof(Visibility), typeof(LVCheckBox), new PropertyMetadata((object)(Visibility)0));
	}
}
