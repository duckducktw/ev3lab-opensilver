using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class CaseTab : UserControl
{
	public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("Selected", typeof(bool), typeof(CaseTab), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));

	public static readonly DependencyProperty CaseSelectedProperty = DependencyProperty.Register("CaseSelected", typeof(bool), typeof(CaseTab), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));

	public static readonly DependencyProperty CaseDisabledProperty = DependencyProperty.Register("CaseDisabled", typeof(bool), typeof(CaseTab), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));

	public static readonly DependencyProperty CaseDisabledOverlayProperty = DependencyProperty.Register("CaseDisabledOverlay", typeof(bool), typeof(CaseTab), new PropertyMetadata((object)false, (PropertyChangedCallback)NewImagesPropertyChangedCallback));






	public bool Selected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedProperty, (object)value);
		}
	}

	public bool CaseSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CaseSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CaseSelectedProperty, (object)value);
		}
	}

	public bool CaseDisabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CaseDisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CaseDisabledProperty, (object)value);
		}
	}

	public bool CaseDisabledOverlay
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CaseDisabledOverlayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CaseDisabledOverlayProperty, (object)value);
		}
	}

	public CaseTab()
	{
		InitializeComponent();
		Refresh();
	}

	private static void NewImagesPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CaseTab caseTab = d as CaseTab;
		caseTab.Refresh();
	}

	private void Refresh()
	{
		((FrameworkElement)LayoutRoot).Height = (Selected ? 25.0 : 23.0);
		string text = "CaseTab";
		string baseString = (Selected ? "Selected" : "Unselected");
		baseString = X3ViewHelper.AppendIfTrue(baseString, "_Disabled", (CaseDisabled && CaseSelected) || CaseDisabledOverlay);
		baseString = X3ViewHelper.AppendIfTrue(baseString, "_Highlighted", CaseSelected);
		Left.Source = X3ViewHelper.NameToImageSource(text + "Left" + baseString);
		Middle.Source = X3ViewHelper.NameToImageSource(text + "Middle" + baseString);
		Right.Source = X3ViewHelper.NameToImageSource(text + "Right" + baseString);
	}

	[DebuggerNonUserCode]
	static CaseTab()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
	}
}
