using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataItemTypeRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	private DataTypeGallery _typeGallery;




	public DataItemTypeRibbonGroup(DataItemEditor editor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).DataContext = editor;
		_typeGallery = new DataTypeGallery();
		((FrameworkElement)_typeGallery).SetBinding(DataTypeGallery.GalleryEditorProperty, new Binding("GalleryEditor"));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selectTypePanel).Items).Clear();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selectTypePanel).Items).Add((object)_typeGallery);
		Binding val = new Binding("AllModelsDataType");
		val.Converter = (IValueConverter)(object)new DataTypeToImageConverter();
		((FrameworkElement)_type).SetBinding(Divelements.SandRibbon.Button.LargeImageProperty, val);
	}

}
