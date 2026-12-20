using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class SequenceInWiringBump : UserControl
{
	public static readonly DependencyProperty DisabledProperty = DependencyProperty.Register("Disabled", typeof(bool), typeof(SequenceInWiringBump), new PropertyMetadata((object)false, (PropertyChangedCallback)DisabledPropertyChangedCallback));



	public bool Disabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DisabledProperty, (object)value);
		}
	}

	private static void DisabledPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SequenceInWiringBump sequenceInWiringBump = d as SequenceInWiringBump;
		sequenceInWiringBump.RefreshImage();
	}

	public SequenceInWiringBump()
	{
		InitializeComponent();
		RefreshImage();
	}

	private void RefreshImage()
	{
		string baseString = "SequenceIn";
		baseString = X3ViewHelper.AppendIfTrue(baseString, "_Disabled", Disabled);
		_image.Source = X3ViewHelper.NameToImageSource(baseString);
	}

	[DebuggerNonUserCode]
	static SequenceInWiringBump()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
