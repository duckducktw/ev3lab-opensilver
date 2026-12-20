using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Divelements.SandDock;
using Divelements.SandDock.Primitives;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class DocumentRootWindow : DocumentWindow
{
	private bool _closePending;

	private bool _forceClose;

	private WindowTab _windowTab;

	private DateTime _lastTabClick;

	public new Document Document
	{
		get
		{
			if (Editor != null)
			{
				return Editor.Document;
			}
			return null;
		}
	}

	public bool SilentClose { get; set; }

	private StudioWindow Owner { get; set; }

	private WindowTab WindowTab
	{
		get
		{
			if (_windowTab == null)
			{
				_ = WindowGroup;
				_windowTab = VisualTreeWalker.FindVisualChild<WindowTab>((DependencyObject)(object)Owner, (Func<WindowTab, bool>)((WindowTab tab) => object.ReferenceEquals(tab.Window, this)));
			}
			return _windowTab;
		}
		set
		{
			_windowTab = value;
		}
	}

	internal DocumentEditor Editor
	{
		get
		{
			return ((ContentControl)this).Content as DocumentEditor;
		}
		set
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			((DependencyObject)this).ClearValue(ToolWindow.TitleProperty);
			if (value != null)
			{
				Binding val = new Binding("Document.DirtyDocumentName");
				val.Source = value;
				((FrameworkElement)this).SetBinding(ToolWindow.TitleProperty, val);
			}
			((ContentControl)this).Content = value;
			if (value != null)
			{
				TabImage = value.Document.SmallDocumentIcon;
			}
			value?.Document.ConnectCommands((UIElement)(object)this);
		}
	}

	public DocumentRootWindow(StudioWindow owner, DockSite site)
		: base(site, string.Empty)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		DockingRules.AllowFloat = false;
		Owner = owner;
		SilentClose = false;
		CloseMethod = WindowCloseMethod.Detach;
		Closing += DocumentRootWindow_Closing;
		Closed += DocumentRootWindow_Closed;
		((FrameworkElement)this).Loaded += DocumentRootWindow_Loaded;
		((FrameworkElement)this).Unloaded += DocumentRootWindow_Unloaded;
	}

	internal static void CanCloseEditorDefaultSave(Dispatcher dispatcher, IDocumentManager documentManager, Document document, SaveComplete complete)
	{
		dispatcher.BeginInvoke((Action)(() =>
		{
			documentManager.PromptToSaveOnClose(document, prompt: true, complete);
		}));
	}

	private void DocumentRootWindow_Closing(object sender, CancelEventArgs e)
	{
		if (_forceClose || SilentClose)
		{
			return;
		}
		if (_closePending)
		{
			e.Cancel = true;
			return;
		}
		DocumentCloseEditorState documentCloseEditorState = Document.CanCloseEditors(GetCreatedEditors(), CanCloseComplete);
		switch (documentCloseEditorState)
		{
		case DocumentCloseEditorState.WaitForDelegate:
		case DocumentCloseEditorState.PromptUser:
			if (documentCloseEditorState == DocumentCloseEditorState.PromptUser)
			{
				CanCloseEditorDefaultSave(((DependencyObject)this).Dispatcher, Owner.DocumentManager, Document, CanCloseComplete);
			}
			_closePending = true;
			e.Cancel = true;
			break;
		case DocumentCloseEditorState.CancelClose:
			e.Cancel = true;
			break;
		}
	}

	private void DocumentRootWindow_Closed(object sender, EventArgs e)
	{
		if (Editor != null)
		{
			Editor.Document.DisconnectCommands((UIElement)(object)this);
			Editor.Close();
		}
		bool flag = false;
		if (Owner.ActiveEditor == Editor && !Owner.SwitchToPreviousEditor(this))
		{
			Owner.UpdateActiveEditor(null, force: false);
			flag = true;
		}
		Editor = null;
	}

	private void DocumentRootWindow_Loaded(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		if (WindowTab != null)
		{
			((UIElement)WindowTab).AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnTabClick), true);
		}
	}

	private void DocumentRootWindow_Unloaded(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (WindowTab != null)
		{
			((UIElement)WindowTab).RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnTabClick));
			WindowTab = null;
		}
	}

	private void OnTabClick(object sender, MouseButtonEventArgs e)
	{
		if (Owner.ActiveEditor != Editor)
		{
			return;
		}
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		TextBlock val = (TextBlock)((originalSource is TextBlock) ? originalSource : null);
		if (val == null)
		{
			return;
		}
		DateTime now = DateTime.Now;
		if ((now - _lastTabClick).TotalMilliseconds >= 300.0)
		{
			_lastTabClick = now;
			return;
		}
		_lastTabClick = default;
		if (DocumentCommands.DocumentTabDoubleClick.CanExecute(WindowTab, this as IInputElement))
		{
			DocumentCommands.DocumentTabDoubleClick.Execute(WindowTab, this);
		}
	}

	private void CanCloseComplete(bool success, Exception e)
	{
		if (success)
		{
			_forceClose = true;
			Close();
		}
		else
		{
			_closePending = false;
			_forceClose = false;
		}
	}

	private IList<DocumentEditControl> GetCreatedEditors()
	{
		List<DocumentEditControl> list = new List<DocumentEditControl>();
		if (Editor != null)
		{
			foreach (DocumentEditorItem item in from editor in Editor.Editors.OfType<DocumentEditorItem>()
				where editor.EditControlCreated
				select editor)
			{
				list.Add(item.EditControl);
			}
		}
		return list;
	}
}
