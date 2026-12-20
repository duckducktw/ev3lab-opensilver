using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.BrickServerShared;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class StorageLocationToggleControl : UserControl
{
	public static readonly DependencyProperty IsSDCardPresentProperty = DependencyProperty.Register("IsSDCardPresent", typeof(bool), typeof(StorageLocationToggleControl), new PropertyMetadata((object)true, (PropertyChangedCallback)OnIsSDCardPresentChanged));

	public static readonly DependencyProperty CurrentStorageLocationProperty = DependencyProperty.Register("CurrentStorageLocation", typeof(FileStorageLocation), typeof(StorageLocationToggleControl), new PropertyMetadata((object)FileStorageLocation.Brick));







	public bool HideComputerOption { get; set; }

	public bool IsSDCardPresent
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSDCardPresentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSDCardPresentProperty, (object)value);
		}
	}

	public FileStorageLocation CurrentStorageLocation
	{
		get
		{
			return (FileStorageLocation)((DependencyObject)this).GetValue(CurrentStorageLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentStorageLocationProperty, (object)value);
		}
	}

	private static void OnIsSDCardPresentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StorageLocationToggleControl storageLocationToggleControl = (StorageLocationToggleControl)(object)d;
		if ((bool)e.NewValue)
		{
			((Control)storageLocationToggleControl.SDCardRadioButton).IsEnabled = true;
		}
		else
		{
			((Control)storageLocationToggleControl.SDCardRadioButton).IsEnabled = false;
		}
	}

	public StorageLocationToggleControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)RadioButtons).DataContext = this;
		((FrameworkElement)this).Loaded += StorageLocationToggleControl_Loaded;
		((FrameworkElement)RadioButtons).LayoutUpdated += RadioButtons_LayoutUpdated;
	}

	private void StorageLocationToggleControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (HideComputerOption)
		{
			SDCardRadioButton.CornerRadius = new CornerRadius(0.0, 4.0, 4.0, 0.0);
			SDCardRadioButton.SeparatorVisibility = (Visibility)1;
			((UIElement)ComputerRadioButton).Visibility = (Visibility)1;
		}
		else
		{
			SDCardRadioButton.CornerRadius = new CornerRadius(0.0, 0.0, 0.0, 0.0);
			((UIElement)ComputerRadioButton).Visibility = (Visibility)0;
			SDCardRadioButton.SeparatorVisibility = (Visibility)0;
		}
	}

	private void RadioButtons_LayoutUpdated(object sender, EventArgs e)
	{
		double num = Math.Max(((FrameworkElement)BrickRadioButton).ActualWidth, Math.Max(((FrameworkElement)ComputerRadioButton).ActualWidth, ((FrameworkElement)SDCardRadioButton).ActualWidth));
		if (num > 0.0)
		{
			((FrameworkElement)BrickRadioButton).Width = num;
			((FrameworkElement)ComputerRadioButton).Width = num;
			((FrameworkElement)SDCardRadioButton).Width = num;
		}
	}

	[DebuggerNonUserCode]
	static StorageLocationToggleControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
