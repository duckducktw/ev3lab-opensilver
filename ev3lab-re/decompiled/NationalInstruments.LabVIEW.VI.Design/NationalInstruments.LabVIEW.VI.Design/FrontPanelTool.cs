using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class FrontPanelTool : UserControl, IDesignerTool
{
	public static readonly DependencyProperty FrontPanelToolProperty = DependencyProperty.RegisterAttached("FrontPanelTool", typeof(FrontPanelTool), typeof(FrontPanelTool), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));



	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public FrontPanelTool()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)this, HandleMouseDoubleClick);
	}

	public static FrontPanelTool GetFrontPanelTool(DependencyObject source)
	{
		return source.GetInheritedValue(FrontPanelToolProperty) as FrontPanelTool;
	}

	private void HandleMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, ((MouseEventArgs)e).GetPosition((UIElement)((sender is UIElement) ? sender : null)), null);
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementAtPosition);
		if (selectableElement != null)
		{
			XamlElement proxy = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectableElement) as XamlElement;
			DataItem defaultPropertyDataItem = proxy.GetDefaultPropertyDataItem();
			if (defaultPropertyDataItem != null)
			{
				DataItemEditor dataItemEditor = new DataItemEditor(defaultPropertyDataItem);
				dataItemEditor.FindTerminals(selectableElement);
				e.Handled = true;
			}
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(FrontPanelToolProperty, (object)this);
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
	}

	public void CancelPendingOperations()
	{
	}

}
