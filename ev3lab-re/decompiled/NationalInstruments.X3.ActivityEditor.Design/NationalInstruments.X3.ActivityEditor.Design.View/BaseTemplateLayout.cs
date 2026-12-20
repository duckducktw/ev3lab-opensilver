using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class BaseTemplateLayout : UserControl, ITemplateLayoutControl
{
	public static readonly DependencyProperty CurrentGuidedHelpSizeProperty = DependencyProperty.Register("CurrentGuidedHelpSize", typeof(GuidedHelpSize?), typeof(BaseTemplateLayout), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateTemplate));

	private bool _refreshOnLoad;

	private List<SimpleControl> _simpleControls = new List<SimpleControl>();

	private List<TextBlock> _heightTextboxes = new List<TextBlock>();

	private List<TextBlock> _widthTextboxes = new List<TextBlock>();



	public TemplateGridLayoutData TemplateGridLayoutData { get; set; }

	public GuidedHelpSize? CurrentGuidedHelpSize
	{
		get
		{
			return (GuidedHelpSize?)((DependencyObject)this).GetValue(CurrentGuidedHelpSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentGuidedHelpSizeProperty, (object)value);
		}
	}

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public static void UpdateTemplate(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender != null && e.NewValue != null)
		{
			BaseTemplateLayout baseTemplateLayout = (BaseTemplateLayout)(object)sender;
			baseTemplateLayout.RefreshTemplateLayout((GuidedHelpSize)e.NewValue);
		}
	}

	public BaseTemplateLayout()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(CurrentGuidedHelpSizeProperty, new Binding("SlideProperties.GuidedHelpSize"));
		((FrameworkElement)this).Loaded += BaseTemplateLayout_Loaded;
	}

	private void BaseTemplateLayout_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= BaseTemplateLayout_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			if (_refreshOnLoad && CurrentGuidedHelpSize.HasValue)
			{
				RefreshTemplateLayout(CurrentGuidedHelpSize.Value);
				_refreshOnLoad = false;
			}
		}
	}

	public void RefreshTemplateLayout(GuidedHelpSize size)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected Obj, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected Obj, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected Obj, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Expected Obj, but got Unknown
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected Obj, but got Unknown
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Expected Obj, but got Unknown
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Expected Obj, but got Unknown
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected Obj, but got Unknown
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected Obj, but got Unknown
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Expected Obj, but got Unknown
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Expected Obj, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected Obj, but got Unknown
		if (LayoutRoot == null || TemplateGridLayoutData == null)
		{
			_refreshOnLoad = true;
			return;
		}
		_refreshOnLoad = false;
		((PresentationFrameworkCollection<RowDefinition>)(object)LayoutRoot.RowDefinitions).Clear();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Clear();
		double num;
		double num2;
		switch (size)
		{
		case GuidedHelpSize.SmallHorizontal:
			num = ActivitySizingHelper.SmallHorizontalTemplateHeightMinusTitle;
			num2 = ActivitySizingHelper.SmallHorizontalTemplateWidth;
			break;
		case GuidedHelpSize.SmallVertical:
			num = ActivitySizingHelper.SmallVerticalTemplateHeightMinusTitle;
			num2 = ActivitySizingHelper.SmallVerticalTemplateWidth;
			break;
		default:
			num = ActivitySizingHelper.LargeTemplateHeightMinusTitle;
			num2 = ActivitySizingHelper.LargeTemplateWidth;
			break;
		}
		RowDefinitionCollection rowDefinitions = LayoutRoot.RowDefinitions;
		RowDefinition val = new RowDefinition();
		val.Height = new GridLength(ActivitySizingHelper.TemplateTitleHeight, (GridUnitType)2);
		((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions).Add(val);
		RowDefinitionCollection rowDefinitions2 = LayoutRoot.RowDefinitions;
		RowDefinition val2 = new RowDefinition();
		val2.Height = new GridLength(ActivitySizingHelper.MarginBetweenTextBoxes, (GridUnitType)2);
		((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions2).Add(val2);
		RowDefinitionCollection rowDefinitions3 = LayoutRoot.RowDefinitions;
		RowDefinition val3 = new RowDefinition();
		val3.Height = new GridLength(num, (GridUnitType)2);
		((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions3).Add(val3);
		Grid val4 = new Grid();
		((DependencyObject)val4).SetValue(Grid.RowProperty, (object)0);
		double num3 = num2 - ActivitySizingHelper.TemplateTitleRightMargin;
		ColumnDefinitionCollection columnDefinitions = val4.ColumnDefinitions;
		ColumnDefinition val5 = new ColumnDefinition();
		val5.Width = new GridLength(num3, (GridUnitType)2);
		((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions).Add(val5);
		ColumnDefinitionCollection columnDefinitions2 = val4.ColumnDefinitions;
		ColumnDefinition val6 = new ColumnDefinition();
		val6.Width = new GridLength(ActivitySizingHelper.TemplateTitleRightMargin, (GridUnitType)2);
		((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions2).Add(val6);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)val4);
		SimpleControl simpleControl = new SimpleControl();
		simpleControl.TemplateDataIndex = 0;
		((FrameworkElement)simpleControl).SetBinding(SimpleControl.SimpleControlUniqueIDProperty, new Binding("TemplateData.TemplateParts[" + 0 + "].UniqueID"));
		((FrameworkElement)simpleControl).SetBinding(SimpleControl.GuidedHelpSizeProperty, new Binding("SlideProperties.GuidedHelpSize"));
		((DependencyObject)simpleControl).SetValue(Grid.ColumnProperty, (object)0);
		simpleControl.LargeTemplateHeight = ActivitySizingHelper.TemplateTitleHeight;
		simpleControl.LargeTemplateWidth = num3;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)simpleControl);
		Grid val7 = new Grid();
		((DependencyObject)val7).SetValue(Grid.RowProperty, (object)2);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)val7);
		List<double> list = AdjustToExactPixel(TemplateGridLayoutData.RowHeights, num);
		List<double> list2 = AdjustToExactPixel(TemplateGridLayoutData.ColumnWidths, num2);
		for (int i = 0; i < list.Count; i++)
		{
			RowDefinitionCollection rowDefinitions4 = val7.RowDefinitions;
			RowDefinition val8 = new RowDefinition();
			val8.Height = new GridLength(list[i], (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions4).Add(val8);
			if (i + 1 != list.Count)
			{
				RowDefinitionCollection rowDefinitions5 = val7.RowDefinitions;
				RowDefinition val9 = new RowDefinition();
				val9.Height = new GridLength(ActivitySizingHelper.SimpleControlSeperatorMargins, (GridUnitType)2);
				((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions5).Add(val9);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			ColumnDefinitionCollection columnDefinitions3 = val7.ColumnDefinitions;
			ColumnDefinition val10 = new ColumnDefinition();
			val10.Width = new GridLength(list2[j], (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions3).Add(val10);
			if (j + 1 != list2.Count)
			{
				ColumnDefinitionCollection columnDefinitions4 = val7.ColumnDefinitions;
				ColumnDefinition val11 = new ColumnDefinition();
				val11.Width = new GridLength(ActivitySizingHelper.SimpleControlSeperatorMargins, (GridUnitType)2);
				((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions4).Add(val11);
			}
		}
		for (int k = 0; k < TemplateGridLayoutData.Cells.Count; k++)
		{
			LayoutCell layoutCell = TemplateGridLayoutData.Cells[k];
			SimpleControl simpleControl2 = new SimpleControl();
			simpleControl2.TemplateDataIndex = k + 1;
			((FrameworkElement)simpleControl2).SetBinding(SimpleControl.SimpleControlUniqueIDProperty, new Binding("TemplateData.TemplateParts[" + (k + 1) + "].UniqueID"));
			((FrameworkElement)simpleControl2).SetBinding(SimpleControl.GuidedHelpSizeProperty, new Binding("SlideProperties.GuidedHelpSize"));
			((DependencyObject)simpleControl2).SetValue(Grid.RowProperty, (object)(layoutCell.Row * 2));
			((DependencyObject)simpleControl2).SetValue(Grid.RowSpanProperty, (object)(layoutCell.RowSpan * 2 - 1));
			((DependencyObject)simpleControl2).SetValue(Grid.ColumnProperty, (object)(layoutCell.Column * 2));
			((DependencyObject)simpleControl2).SetValue(Grid.ColumnSpanProperty, (object)(layoutCell.ColumnSpan * 2 - 1));
			simpleControl2.LargeTemplateHeight = CalculatePixelHeight(layoutCell, TemplateGridLayoutData.RowHeights);
			simpleControl2.LargeTemplateWidth = CalculatePixelWidth(layoutCell, TemplateGridLayoutData.ColumnWidths);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val7).Children).Add((UIElement)(object)simpleControl2);
			if (ConfigTokens.ShowTemplateSizes)
			{
				((FrameworkElement)simpleControl2).SizeChanged += SimpleControl_SizeChanged;
				Border val12 = new Border();
				val12.Background = (Brush)(object)Brushes.Orange;
				((FrameworkElement)val12).HorizontalAlignment = (HorizontalAlignment)0;
				((FrameworkElement)val12).VerticalAlignment = (VerticalAlignment)2;
				((UIElement)val12).IsHitTestVisible = false;
				Border val13 = val12;
				((DependencyObject)val13).SetValue(Grid.RowProperty, (object)(layoutCell.Row * 2));
				((DependencyObject)val13).SetValue(Grid.RowSpanProperty, (object)(layoutCell.RowSpan * 2 - 1));
				((DependencyObject)val13).SetValue(Grid.ColumnProperty, (object)(layoutCell.Column * 2));
				((DependencyObject)val13).SetValue(Grid.ColumnSpanProperty, (object)(layoutCell.ColumnSpan * 2 - 1));
				StackPanel val14 = new StackPanel();
				val14.Orientation = (Orientation)1;
				StackPanel val15 = val14;
				TextBlock val16 = new TextBlock();
				val16.Text = "w:";
				TextBlock val17 = val16;
				TextBlock val18 = new TextBlock();
				TextBlock val19 = new TextBlock();
				val19.Text = " ";
				TextBlock val20 = val19;
				TextBlock val21 = new TextBlock();
				val21.Text = "h:";
				TextBlock val22 = val21;
				TextBlock val23 = new TextBlock();
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val15).Children).Add((UIElement)(object)val17);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val15).Children).Add((UIElement)(object)val18);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val15).Children).Add((UIElement)(object)val20);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val15).Children).Add((UIElement)(object)val22);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val15).Children).Add((UIElement)(object)val23);
				val13.Child = (UIElement)(object)val15;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val7).Children).Add((UIElement)(object)val13);
				Rectangle val24 = new Rectangle();
				((Shape)val24).Fill = (Brush)(object)Brushes.Transparent;
				DoubleCollection val25 = new DoubleCollection();
				((PresentationFrameworkCollection<double>)(object)val25).Add(10.0);
				((PresentationFrameworkCollection<double>)(object)val25).Add(5.0);
				((Shape)val24).StrokeDashArray = val25;
				((Shape)val24).StrokeThickness = 1.0;
				((Shape)val24).Stroke = (Brush)(object)Brushes.Red;
				((UIElement)val24).IsHitTestVisible = false;
				Rectangle val26 = val24;
				((DependencyObject)val26).SetValue(Grid.RowProperty, (object)(layoutCell.Row * 2));
				((DependencyObject)val26).SetValue(Grid.RowSpanProperty, (object)(layoutCell.RowSpan * 2 - 1));
				((DependencyObject)val26).SetValue(Grid.ColumnProperty, (object)(layoutCell.Column * 2));
				((DependencyObject)val26).SetValue(Grid.ColumnSpanProperty, (object)(layoutCell.ColumnSpan * 2 - 1));
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val7).Children).Add((UIElement)(object)val26);
				_simpleControls.Add(simpleControl2);
				_widthTextboxes.Add(val18);
				_heightTextboxes.Add(val23);
			}
		}
	}

	private List<double> AdjustToExactPixel(List<double> list, double pixelTotal)
	{
		X3Log.DebugLog.Assert(list.Count != 0, "Warning: list.Count == 0 in AdjustToExactPixel");
		double num = (double)(list.Count - 1) * ActivitySizingHelper.SimpleControlSeperatorMargins;
		double num2 = pixelTotal - num;
		double num3 = list.Sum();
		List<double> list2 = new List<double>();
		foreach (double item in list)
		{
			double num4 = item;
			list2.Add(num4 / num3 * num2);
		}
		return list2;
	}

	private double CalculatePixelWidth(LayoutCell cell, List<double> columnRatios)
	{
		double num = columnRatios.Sum();
		double num2 = ActivitySizingHelper.LargeTemplateWidth / num;
		double num3 = 0.0;
		for (int i = cell.Column; i < cell.Column + cell.ColumnSpan; i++)
		{
			num3 += columnRatios[i] * num2;
			if (i != cell.Column)
			{
				num3 += 22.0;
			}
		}
		return num3;
	}

	private double CalculatePixelHeight(LayoutCell cell, List<double> rowRatios)
	{
		double num = rowRatios.Sum();
		double num2 = ActivitySizingHelper.LargeTemplateHeightMinusTitle / num;
		double num3 = 0.0;
		for (int i = cell.Row; i < cell.Row + cell.RowSpan; i++)
		{
			num3 += rowRatios[i] * num2;
			if (i != cell.Row)
			{
				num3 += 22.0;
			}
		}
		return num3;
	}

	private void SimpleControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		SimpleControl sc = (SimpleControl)sender;
		int index = ListHelper.FindIndex(_simpleControls, (SimpleControl a) => a == sc);
		_heightTextboxes[index].Text = ((FrameworkElement)sc).ActualHeight.ToString();
		_widthTextboxes[index].Text = ((FrameworkElement)sc).ActualWidth.ToString();
	}

	[DebuggerNonUserCode]
	static BaseTemplateLayout()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
	}
}
