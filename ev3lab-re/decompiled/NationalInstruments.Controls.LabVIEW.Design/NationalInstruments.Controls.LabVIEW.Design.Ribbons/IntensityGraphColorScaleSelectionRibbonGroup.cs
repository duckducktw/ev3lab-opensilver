using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class IntensityGraphColorScaleSelectionRibbonGroup : IntensityGraphRibbonGroupBase, IWeakEventListener
{



	public IntensityGraphColorScaleSelectionRibbonGroup(XamlElement graphModel, IntensityGraphColorScaleViewModel vm)
		: base(graphModel, vm)
	{
		InitializeComponent();
		SetupBindings();
	}

	private void SetupBindings()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		if (_MarkersList != null)
		{
			((DependencyObject)_MarkersList).ClearValue(Selector.SelectedItemProperty);
			((DependencyObject)_MarkersList).ClearValue(ItemsControl.ItemsSourceProperty);
			Binding val = new Binding();
			val.Source = ((FrameworkElement)this).DataContext;
			val.Path = new PropertyPath("Collection", new object[0]);
			((FrameworkElement)_MarkersList).SetBinding(ItemsControl.ItemsSourceProperty, val);
			Binding val2 = new Binding();
			val2.Source = ((FrameworkElement)this).DataContext;
			val2.Path = new PropertyPath("SelectedItem", new object[0]);
			val2.Mode = (BindingMode)3;
			((FrameworkElement)_MarkersList).SetBinding(Selector.SelectedItemProperty, val2);
		}
	}

	public override void OnColorScaleViewModelChanged(IntensityGraphColorScaleViewModel oldModel, IntensityGraphColorScaleViewModel newModel)
	{
		base.OnColorScaleViewModelChanged(oldModel, newModel);
		SetupBindings();
		if (oldModel != null)
		{
			PropertyChangedEventManager.RemoveListener(oldModel, this, "Collection");
			PropertyChangedEventManager.RemoveListener(oldModel, this, "SelectedIndex");
		}
		PropertyChangedEventManager.AddListener(ColorScaleModel, this, "Collection");
		PropertyChangedEventManager.AddListener(ColorScaleModel, this, "SelectedIndex");
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Collection" || e2.PropertyName == "SelectedItem")
			{
				SetupBindings();
			}
		}
		return result;
	}

}
