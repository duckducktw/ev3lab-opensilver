using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class CommentControlAdorner : UserControl
{


	private Comment Model { get; set; }

	private CommentEditor Editor { get; set; }

	public CommentControlAdorner(CommentEditor editor)
	{
		InitializeComponent();
		Model = editor.Comment;
		Editor = editor;
		((FrameworkElement)this).DataContext = Editor;
		_sizeMode.Command = VIDiagramNodeCommands.CommentSizeMode;
		editor.AddCommandBindings((UIElement)(object)this);
		CreateAttachedStyleContent();
	}

	private void CreateAttachedStyleContent()
	{
	}

}
