using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EditorSelectionDogEar : UserControl, INotifyPropertyChanged
{
	private double _bindableHeight;



	public double BindableHeight
	{
		get
		{
			return _bindableHeight;
		}
		set
		{
			if (_bindableHeight != value)
			{
				_bindableHeight = value;
				NotifyPropertyChanged("BindableHeight");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public EditorSelectionDogEar()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		object obj = ((FrameworkElement)(object)this).TryFindResource("RootReference");
		if (obj != null)
		{
			Binding val = new Binding("Value.Editors");
			val.Source = obj;
			((FrameworkElement)_itemsControl).SetBinding(ItemsControl.ItemsSourceProperty, val);
		}
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Size result = base.ArrangeOverride(finalSize);
		BindableHeight = finalSize.Height;
		return result;
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

}
