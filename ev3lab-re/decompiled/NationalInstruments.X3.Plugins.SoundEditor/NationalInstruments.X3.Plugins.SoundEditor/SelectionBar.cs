using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public partial class SelectionBar : UserControl
{
	public static readonly DependencyProperty IsLeftProperty = DependencyProperty.Register("IsLeft", typeof(bool), typeof(SelectionBar), new PropertyMetadata((object)false));

	public bool IsLeft
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsLeftProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsLeftProperty, (object)value);
		}
	}

	public SelectionBar()
	{
		InitializeComponent();
	}

	static SelectionBar()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}
