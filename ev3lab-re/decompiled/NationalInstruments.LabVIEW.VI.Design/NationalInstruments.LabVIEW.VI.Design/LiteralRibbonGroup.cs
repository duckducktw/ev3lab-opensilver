using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LiteralRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonTab, IRibbonSelectionChanged
{
	private LiteralEditor _editor;

	private DataTypeGallery _typeGallery;





	private LiteralEditor Editor
	{
		get
		{
			return _editor;
		}
		set
		{
			if (_editor != value)
			{
				if (_editor != null)
				{
					((UIElement)(object)this).GetCommandBindings().Clear();
				}
				_editor = value;
				((FrameworkElement)this).DataContext = _editor;
				if (_editor != null)
				{
					_editor.AddCommandBindings((UIElement)(object)this);
				}
			}
		}
	}

	public LiteralRibbonGroup()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		InitializeComponent();
		_changeToControl.Command = VIDiagramNodeCommands.LiteralChangeToTerminalCommand;
		_type.Command = VIDiagramNodeCommands.DataItemDataTypeCommand;
		_typeGallery = new DataTypeGallery();
		_typeGallery.ShowAdaptToType = false;
		_typeGallery.ShowUsed = false;
		_typeGallery.ShowArrayDimEdit = false;
		((FrameworkElement)_typeGallery).SetBinding(DataTypeGallery.GalleryEditorProperty, new Binding("GalleryEditor"));
		_selectTypePanel.Child = (UIElement)(object)_typeGallery;
		Binding val = new Binding("DataType");
		val.Converter = (IValueConverter)(object)new DataTypeToImageConverter();
		((FrameworkElement)_type).SetBinding(Divelements.SandRibbon.Button.LargeImageProperty, val);
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<Literal> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<Literal>();
		Editor = (enumerable.Any() ? new LiteralEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

}
