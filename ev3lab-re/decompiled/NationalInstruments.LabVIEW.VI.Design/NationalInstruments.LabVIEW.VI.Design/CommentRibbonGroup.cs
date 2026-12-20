using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class CommentRibbonGroup : RibbonTab, IRibbonSelectionChanged
{


	private CommentEditor Editor
	{
		get
		{
			return ((FrameworkElement)this).DataContext as CommentEditor;
		}
		set
		{
			if (Editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			((FrameworkElement)this).DataContext = value;
			if (Editor != null)
			{
				Editor.AddCommandBindings((UIElement)(object)this);
			}
		}
	}

	public CommentRibbonGroup()
	{
		InitializeComponent();
		_sizeMode.Command = VIDiagramNodeCommands.CommentSizeMode;
		CreateAttachedStyleContent();
		CreateSizeModeContent();
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<Comment> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<Comment>();
		Editor = (enumerable.Any() ? new CommentEditor(enumerable) : null);
	}

	public void Detach()
	{
		Editor = null;
	}

	private void CreateSizeModeContent()
	{
		((PresentationFrameworkCollection<object>)(object)_sizeMode.Items).Add((object)RibbonMenuItem.Create("Auto", "SizeMode", (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(CommentRibbonGroup), "Designer/Resources/BlockDiagram/auto_size16.png"), CommentSizeMode.Auto));
		((PresentationFrameworkCollection<object>)(object)_sizeMode.Items).Add((object)RibbonMenuItem.Create("Manual", "SizeMode", (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(CommentRibbonGroup), "Designer/Resources/BlockDiagram/manual_size16.png"), CommentSizeMode.User));
		((PresentationFrameworkCollection<object>)(object)_sizeMode.Items).Add((object)RibbonMenuItem.Create("Collapsed", "SizeMode", (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(CommentRibbonGroup), "Designer/Resources/BlockDiagram/collapsed_size16.png"), CommentSizeMode.Collapsed));
	}

	private void CreateAttachedStyleContent()
	{
	}

}
