using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public sealed partial class ConfigurableFlatCaseStructureFrame : UserControl, INestedDiagramFrame
{
	public static readonly DependencyProperty FlatCaseFrameTopVariantProperty = DependencyProperty.Register("NullableFlatCaseFrameTopVariant", typeof(FlatCaseFrameTopVariant?), typeof(ConfigurableFlatCaseStructureFrame), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty FlatCaseFrameBottomVariantProperty = DependencyProperty.Register("NullableFlatCaseFrameBottomVariant", typeof(FlatCaseFrameBottomVariant?), typeof(ConfigurableFlatCaseStructureFrame), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty FlatCaseFrameHitRectVariantProperty = DependencyProperty.Register("NullableFlatCaseFrameHitRectVariant", typeof(FlatCaseFrameHitRectVariant?), typeof(ConfigurableFlatCaseStructureFrame), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));





	public CasePickerItemViewModel ViewModel => ((FrameworkElement)this).DataContext as CasePickerItemViewModel;

	public FlatCaseFrameTopVariant? NullableFlatCaseFrameTopVariant
	{
		get
		{
			return (FlatCaseFrameTopVariant?)((DependencyObject)this).GetValue(FlatCaseFrameTopVariantProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FlatCaseFrameTopVariantProperty, (object)value);
		}
	}

	public FlatCaseFrameBottomVariant? NullableFlatCaseFrameBottomVariant
	{
		get
		{
			return (FlatCaseFrameBottomVariant?)((DependencyObject)this).GetValue(FlatCaseFrameBottomVariantProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FlatCaseFrameBottomVariantProperty, (object)value);
		}
	}

	public FlatCaseFrameHitRectVariant? NullableFlatCaseFrameHitRectVariant
	{
		get
		{
			return (FlatCaseFrameHitRectVariant?)((DependencyObject)this).GetValue(FlatCaseFrameHitRectVariantProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FlatCaseFrameHitRectVariantProperty, (object)value);
		}
	}

	public NestedDiagram Diagram
	{
		get
		{
			if (ViewModel != null)
			{
				return ViewModel.Model;
			}
			return null;
		}
	}

	public ConfigurableFlatCaseStructureFrame()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(FlatCaseFrameTopVariantProperty, new Binding("FlatCaseFrameTopVariant"));
		((FrameworkElement)this).SetBinding(FlatCaseFrameBottomVariantProperty, new Binding("FlatCaseFrameBottomVariant"));
		((FrameworkElement)this).SetBinding(FlatCaseFrameHitRectVariantProperty, new Binding("FlatCaseFrameHitRectVariant"));
		Refresh();
	}

	private void Refresh()
	{
		if (NullableFlatCaseFrameTopVariant.HasValue && NullableFlatCaseFrameBottomVariant.HasValue && NullableFlatCaseFrameHitRectVariant.HasValue)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)TopContainer).Children).Clear();
			UIElement val = null;
			switch (NullableFlatCaseFrameTopVariant.Value)
			{
			case FlatCaseFrameTopVariant.Thin:
				val = (UIElement)(object)new ConfigurableFlatCaseStructureFrameTopThin();
				break;
			case FlatCaseFrameTopVariant.Selector:
				val = (UIElement)(object)new ConfigurableFlatCaseStructureFrameTopSelector();
				break;
			case FlatCaseFrameTopVariant.Thick:
				val = (UIElement)(object)new ConfigurableFlatCaseStructureFrameTopThick();
				break;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)TopContainer).Children).Add(val);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)BottomContainer).Children).Clear();
			UIElement val2 = null;
			switch (NullableFlatCaseFrameBottomVariant.Value)
			{
			case FlatCaseFrameBottomVariant.Selector:
				val2 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameBottomSelector();
				break;
			case FlatCaseFrameBottomVariant.Thick:
				val2 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameBottomThick();
				break;
			case FlatCaseFrameBottomVariant.Thin:
				val2 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameBottomThin();
				break;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)BottomContainer).Children).Add(val2);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)HitRectContainer).Children).Clear();
			UIElement val3 = null;
			switch (NullableFlatCaseFrameHitRectVariant.Value)
			{
			case FlatCaseFrameHitRectVariant.First:
				val3 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameHitRectFirst();
				break;
			case FlatCaseFrameHitRectVariant.Middle:
				val3 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameHitRectMiddle();
				break;
			case FlatCaseFrameHitRectVariant.Last:
				val3 = (UIElement)(object)new ConfigurableFlatCaseStructureFrameHitRectLast();
				break;
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)HitRectContainer).Children).Add(val3);
		}
	}

	private static void OnRefreshRequiringChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ConfigurableFlatCaseStructureFrame configurableFlatCaseStructureFrame = (ConfigurableFlatCaseStructureFrame)(object)sender;
		configurableFlatCaseStructureFrame.Refresh();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void SetNewRect(Rect newRect)
	{
		NestedDiagram diagram = Diagram;
		double num = newRect.Left - diagram.Left;
		double num2 = newRect.Top - diagram.Top;
		double num3 = newRect.Width - diagram.Width;
		double num4 = newRect.Height - diagram.Height;
		diagram.Structure.Left += num;
		diagram.Structure.Top += num2;
		diagram.Structure.Width += num3;
		diagram.Height += num4;
		diagram.Structure.Height += num4;
	}

	[DebuggerNonUserCode]
	static ConfigurableFlatCaseStructureFrame()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
	}
}
