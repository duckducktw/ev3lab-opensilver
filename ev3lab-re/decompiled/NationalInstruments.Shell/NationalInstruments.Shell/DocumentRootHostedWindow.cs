using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class DocumentRootHostedWindow : UserControl, IHostedDocumentEditor, IDisposable
{
	private StudioWindow _owner;

	private bool _closePending;

	private bool _forceClose;



	public Document Document
	{
		get
		{
			if (DocumentEditor != null)
			{
				return DocumentEditor.Document;
			}
			return null;
		}
	}

	public bool SilentClose { get; set; }

	public FrameworkElement Editor => (FrameworkElement)(object)this;

	public DocumentEditor DocumentEditor
	{
		get
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Count > 0)
			{
				return (DocumentEditor)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children)[0];
			}
			return null;
		}
		set
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Count != 0)
			{
				DocumentEditor.Document.DisconnectCommands((UIElement)(object)this);
				DocumentEditor.Close();
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Clear();
			}
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Add((UIElement)(object)value);
				value.Document.ConnectCommands((UIElement)(object)this);
			}
		}
	}

	public DocumentRootHostedWindow(StudioWindow owner)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		_owner = owner;
		InitializeComponent();
		_owner.RegisterHostedDocumentEditor(this);
		((UIElement)this).GotFocus += HandleGotFocus;
		((FrameworkElement)this).Loaded += HandleLoaded;
		DocumentEditControl.AddDocumentEditControlActivatedHandler((DependencyObject)(object)this, HandleDocumentEditControlActivated);
		DocumentEditControl.AddSelectionChangedHandler((DependencyObject)(object)this, OnSelectionChanged);
		DocumentEditControl.AddNewObjectAddedHandler((DependencyObject)(object)this, OnPlacementRelease);
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (DocumentEditor != null)
		{
			DocumentEditor.Activate();
		}
	}

	private void OnPlacementRelease(object sender, RoutedEventArgs e)
	{
		e.SetHandled(handled: true);
	}

	private void OnSelectionChanged(object sender, RoutedEventArgs e)
	{
		e.SetHandled(handled: true);
	}

	private void HandleDocumentEditControlActivated(object sender, RoutedEventArgs e)
	{
		e.SetHandled(handled: true);
	}

	private void HandleGotFocus(object sender, RoutedEventArgs e)
	{
		if (_owner != null && DocumentEditor != null)
		{
			DocumentEditor.Activate();
		}
	}

	public bool Preclose(SaveComplete precloseComplete)
	{
		if (_forceClose || SilentClose)
		{
			return true;
		}
		if (_closePending)
		{
			return false;
		}
		switch (Document.CanCloseEditors(GetCreatedEditors(), precloseComplete))
		{
		case DocumentCloseEditorState.PromptUser:
			DocumentRootWindow.CanCloseEditorDefaultSave(((DependencyObject)this).Dispatcher, _owner.DocumentManager, Document, precloseComplete);
			break;
		default:
			_closePending = true;
			return false;
		case DocumentCloseEditorState.CloseImmediately:
			break;
		}
		return true;
	}

	public void Close()
	{
		if (DocumentEditor != null)
		{
			DocumentEditor.Document.DisconnectCommands((UIElement)(object)this);
			DocumentEditor.Close();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Clear();
		}
		DocumentEditor = null;
	}

	private IList<DocumentEditControl> GetCreatedEditors()
	{
		List<DocumentEditControl> list = new List<DocumentEditControl>();
		if (DocumentEditor != null)
		{
			foreach (DocumentEditorItem item in from editor in DocumentEditor.Editors.OfType<DocumentEditorItem>()
				where editor.EditControlCreated
				select editor)
			{
				list.Add(item.EditControl);
			}
		}
		return list;
	}

	~DocumentRootHostedWindow()
	{
		try
		{
			Dispose(disposing: false);
		}
		finally
		{
			
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_owner.UnRegisterHostedDocumentEditor(this);
			if (DocumentEditor != null)
			{
				Close();
			}
		}
	}

}
