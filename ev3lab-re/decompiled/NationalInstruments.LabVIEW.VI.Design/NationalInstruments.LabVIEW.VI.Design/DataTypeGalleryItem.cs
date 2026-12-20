using System;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public class DataTypeGalleryItem
{
	public bool Show
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)Visual).Visibility == 0;
		}
		set
		{
			((UIElement)Visual).Visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public bool Checked
	{
		get
		{
			return Visual.IsChecked;
		}
		set
		{
			Visual.IsChecked = value;
		}
	}

	public Type DataType { get; set; }

	public RibbonButton Visual { get; private set; }

	public DataTypeGalleryItem(RibbonButton button, Type type)
	{
		DataType = type;
		Visual = button;
		Show = true;
	}
}
