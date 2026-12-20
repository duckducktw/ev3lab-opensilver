using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class AxisPropertyEditor : UserControl
{
	private XamlElement _axisModel;

	private XamlElement _graphModel;

	internal AxisPropertyEditorInteractor Interactor;

	public static readonly DependencyProperty AxisProperty = DependencyProperty.Register("Axis", typeof(DoubleAxis), typeof(AxisPropertyEditor), new PropertyMetadata((PropertyChangedCallback)OnAxisChanged));





	internal XamlElement AxisModel => _axisModel;

	public DoubleAxis Axis
	{
		get
		{
			return (DoubleAxis)((DependencyObject)this).GetValue(AxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxisProperty, (object)value);
		}
	}

	public AxisPropertyEditor()
	{
		InitializeComponent();
		Interactor = new AxisPropertyEditorInteractor(this);
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Interactor.LaunchDialog();
	}

	private static void OnAxisChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		if (!(sender is AxisPropertyEditor axisPropertyEditor))
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)axisPropertyEditor);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IList<FrameworkElement> list = (from item in exportedValue.ActiveSelection
			where item.Model is IntensityGraphModelElement
			select item.View).ToList();
		int count = list.Count;
		if (count > 1)
		{
			((UIElement)axisPropertyEditor._editButton).Visibility = (Visibility)1;
			((UIElement)axisPropertyEditor._mixedMessage).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)axisPropertyEditor._editButton).Visibility = (Visibility)0;
			((UIElement)axisPropertyEditor._mixedMessage).Visibility = (Visibility)1;
			axisPropertyEditor._graphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)list[0]) as XamlElement;
		}
		if (axisPropertyEditor._graphModel == null)
		{
			return;
		}
		if (axisPropertyEditor._graphModel is GraphModelElement)
		{
			axisPropertyEditor._axisModel = ((GraphModelElement)axisPropertyEditor._graphModel).SelectedAxis;
		}
		else if (axisPropertyEditor._graphModel is IntensityGraphModelElement)
		{
			if ((int)axisPropertyEditor.Axis.Orientation == 1)
			{
				axisPropertyEditor._axisModel = axisPropertyEditor._graphModel.GetReferenceProperty(new PropertyIdentifier("HorizontalAxis"));
			}
			else
			{
				axisPropertyEditor._axisModel = axisPropertyEditor._graphModel.GetReferenceProperty(new PropertyIdentifier("VerticalAxis"));
			}
		}
	}

	[DebuggerNonUserCode]
	static AxisPropertyEditor()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
