using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Divelements.SandDock;
using NationalInstruments.Core.Restricted;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell.Extensions;

public partial class SourceFileMessageControl : UserControl, IMessageWindow
{
	private static readonly DependencyProperty _allMessagesProperty = DependencyProperty.Register("AllMessages", typeof(MessageGroup), typeof(SourceFileMessageControl), new PropertyMetadata((PropertyChangedCallback)OnAllMessagesDependencyPropertyChanged));

	private SortedMessagesCollection _sortedMessages;




	private MessageGroup AllMessages
	{
		get
		{
			return (MessageGroup)((DependencyObject)this).GetValue(_allMessagesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(_allMessagesProperty, (object)value);
		}
	}

	public SortedMessagesCollection AllMessagesSorted
	{
		get
		{
			if (_sortedMessages == null)
			{
				_sortedMessages = new SortedMessagesCollection();
			}
			return _sortedMessages;
		}
	}

	public void HighlightMessage(Message message)
	{
		_messageGrid.SelectedItem = message;
	}

	public void HighlightMessages(IList<Message> messages)
	{
		if (messages.Count > 0)
		{
			_messageGrid.SelectedItem = messages[0];
		}
	}

	public SourceFileMessageControl()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		DesignerEditControl.InitializeShowMessageAdorners();
		InitializeComponent();
		Binding val = new Binding();
		val.Path = new PropertyPath("Value.ActiveDocument.SourceFile.AllMessages", new object[0]);
		val.Mode = (BindingMode)1;
		Binding val2 = val;
		((FrameworkElement)this).SetBinding(_allMessagesProperty, val2);
		AutomationProperties.SetName((DependencyObject)(object)_messageGrid, "MessageGrid");
		NationalInstruments.ShellControls.DataGrid messageGrid = _messageGrid;
		DependencyProperty itemsSourceProperty = System.Windows.Controls.DataGrid.ItemsSourceProperty;
		Binding val3 = new Binding("AllMessagesSorted");
		val3.Source = this;
		((FrameworkElement)messageGrid).SetBinding(itemsSourceProperty, val3);
	}

	private static void OnAllMessagesDependencyPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is SourceFileMessageControl sourceFileMessageControl)
		{
			sourceFileMessageControl.UpdateSortedMessages();
		}
	}

	private void UpdateSortedMessages()
	{
		if (AllMessagesSorted != null)
		{
			_sortedMessages.AllMessages = AllMessages;
		}
	}

	private void OnShowNode(object sender, RoutedEventArgs e)
	{
		HighlightSelectedMessage();
	}

	private void HandleGridDoubleClick(object sender, MouseButtonEventArgs e)
	{
		HighlightSelectedMessage();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void HighlightSelectedMessage()
	{
		if (!(_messageGrid.SelectedItem is Message message) || !(((StudioWindow)((BindingHelper)((FrameworkElement)this).DataContext).Value).ActiveDocument is SourceFileDocument) || message.HintElement == null)
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		((Control)(DocumentEditor)(object)editSite.DocumentEditor).Focus();
		DependencyObject val = (DependencyObject)(object)this;
		while (val != null && !(val is ToolWindow))
		{
			val = VisualTreeWalker.GetParent(val);
		}
		if (val != null)
		{
			ToolWindow toolWindow = val as ToolWindow;
			if (!toolWindow.IsPinned)
			{
				toolWindow.IsPinned = true;
				toolWindow.IsPinned = false;
			}
		}
		editSite.FindFrameworkElementForModelElement(message.HintElement, select: true, clearSelectionFirst: true, highlight: true, null);
	}

	[DebuggerNonUserCode]
	static SourceFileMessageControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
