using System;
using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public partial class TextTool : UserControl, IDesignerTool, IAsyncTransactionCreator
{
	private TextEntryAdorner _adorner;

	private FrameworkElement _displayTextFor;

	private Rect _displayTextForBounds;

	public static readonly DependencyProperty TextToolProperty = DependencyProperty.RegisterAttached("TextTool", typeof(TextTool), typeof(TextTool), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));



	public FrameworkElement CurrentlyEditingElement
	{
		get
		{
			if (_adorner != null)
			{
				UIElement adornedElement = _adorner.AdornedElement;
				return (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
			}
			return null;
		}
	}

	public bool IsEditing => _adorner != null;

	public string Text
	{
		get
		{
			if (_adorner != null)
			{
				return _adorner.Text;
			}
			return string.Empty;
		}
		set
		{
			if (_adorner != null)
			{
				_adorner.Text = value;
			}
		}
	}

	internal TextEntryAdorner TextAdorner => _adorner;

	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ITransactionManager TransactionManager => DesignerEditControl.GetDesigner((DependencyObject)(object)this)?.SourceFile.TransactionManager;

	public TextTool()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddTextInput((DependencyObject)(object)this, HandleTextInput);
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, OnPreviewMouseLeftButtonDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, OnPreviewMouseLeftButtonUp);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ITextEditable", Justification = "TODO")]
	public void EditText(FrameworkElement source)
	{
		FrameworkElement editableTextElement = DesignerNodeHelpers.GetEditableTextElement(source);
		if (editableTextElement == null)
		{
			throw new InvalidOperationException("Could not determine an ITextEditable interface from source.");
		}
		CreateTextAdorner(editableTextElement, source, select: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ITextEditable", Justification = "TODO")]
	public void EditText(FrameworkElement source, string initialText)
	{
		FrameworkElement editableTextElement = DesignerNodeHelpers.GetEditableTextElement(source);
		if (editableTextElement == null)
		{
			throw new InvalidOperationException("Could not determine an ITextEditable interface from source.");
		}
		CreateTextAdorner(editableTextElement, source, select: false, initialText);
	}

	public static TextTool GetTextTool(DependencyObject source)
	{
		return source.GetInheritedValue(TextToolProperty) as TextTool;
	}

	public void CommitEdit()
	{
		if (_adorner != null)
		{
			_adorner.CommitTextAndClose();
		}
		EndTransaction(cancel: false);
	}

	public void CancelEdit()
	{
		if (_adorner != null)
		{
			_adorner.CancelAndClose();
		}
		EndTransaction(cancel: true);
	}

	internal void TextEntryFinished(TextEntryAdorner textEntryAdorner)
	{
		if (_adorner == textEntryAdorner)
		{
			EndTransaction(_adorner.EditResult == TextEntryEditResult.Cancelled);
		}
	}

	internal void ProcessPreviewMouseLeftButtonDown(UIPosition position)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		CommitEdit();
		_ = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)this).IsTrackingUser)
		{
			return;
		}
		_displayTextFor = null;
		_displayTextForBounds = default;
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
		FrameworkElement editableTextElement = DesignerNodeHelpers.GetEditableTextElement(frameworkElementAtPosition);
		if (editableTextElement != null)
		{
			DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)editableTextElement);
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)editableTextElement);
			if (selectionTool == null || selectionTool.IsItemSelected((DependencyObject)(object)editableTextElement))
			{
				_displayTextFor = editableTextElement;
				_displayTextForBounds = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)editableTextElement);
			}
		}
	}

	internal bool ProcessPreviewMouseLeftButtonUp(UIPosition position)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		_ = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager;
		if (!DesignerEditControl.GetDesigner((DependencyObject)(object)this).IsTrackingUser)
		{
			FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
			FrameworkElement editableTextElement = DesignerNodeHelpers.GetEditableTextElement(frameworkElementAtPosition);
			if (editableTextElement != null && editableTextElement == _displayTextFor && _displayTextForBounds == DesignerNodeHelpers.GetUIElementRect((UIElement)(object)editableTextElement))
			{
				CreateTextAdorner(editableTextElement, frameworkElementAtPosition, select: true);
				result = true;
			}
		}
		return result;
	}

	internal bool ProcessTextInput(string keyString)
	{
		bool result = false;
		if (!IsEditing && StartTextEdit(keyString))
		{
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
			if (selectionTool != null && selectionTool.SelectedItems.Count() == 1)
			{
				FrameworkElement view = selectionTool.SelectedItems.First().View;
				ITextEditable nonInheritedITextEditable = DesignerNodeHelpers.GetNonInheritedITextEditable((DependencyObject)(object)view);
				if (nonInheritedITextEditable != null)
				{
					CreateTextAdorner(view, view, select: false, keyString);
					result = true;
				}
			}
		}
		return result;
	}

	private void CreateTextAdorner(FrameworkElement forWho, FrameworkElement source, bool select)
	{
		CreateTextAdorner(forWho, source, select, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "CreateTextAdorner", Justification = "TODO")]
	private void CreateTextAdorner(FrameworkElement forWho, FrameworkElement source, bool select, string setString)
	{
		ITextEditable textEditable = DesignerNodeHelpers.GetNonInheritedITextEditable((DependencyObject)(object)forWho);
		if (textEditable == null)
		{
			throw new InvalidOperationException("CreateTextAdorner should only be called on FW element that is editable text.");
		}
		CommitEdit();
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)forWho);
		if (select && selectionTool != null && (selectionTool.SelectedItems.Count() != 1 || selectionTool.SelectedItems.First().View != DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)forWho)))
		{
			selectionTool.SelectItem(forWho, deselectOthers: true);
		}
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager == null)
		{
			return;
		}
		transactionManager.BeginAsyncTransaction("Edit Text", this);
		source = ((setString == null) ? textEditable.EditText(source) : textEditable.EditText(source, TextEditorNavigation.StartEditFromKey));
		if (source != null)
		{
			ITextEditable iTextEditable = DesignerNodeHelpers.GetITextEditable((DependencyObject)(object)source);
			if (iTextEditable != null)
			{
				textEditable = iTextEditable;
			}
			_adorner = TextEntryAdorner.EditText(textEditable, source, this);
		}
		if (_adorner != null)
		{
			if (setString != null)
			{
				_adorner.StartPosition = TextEntryStartPosition.Last;
				_adorner.Text = setString;
			}
			AdornerManager adornerManager = AdornerManager.GetAdornerManager((DependencyObject)(object)this);
			UIElement adornedElement = _adorner.AdornedElement;
			adornerManager.AddActiveAdorner(this, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), _adorner);
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).HideAllAdorners(this, _adorner);
		}
		else
		{
			transactionManager.EndAsyncTransaction(this, cancel: true);
		}
	}

	private void EndTransaction(bool cancel)
	{
		if (_adorner != null)
		{
			TransactionManager?.EndAsyncTransaction(this, cancel);
			TextEntryEditResult editResult = _adorner.EditResult;
			FrameworkElement nextAdornedElement = _adorner.NextAdornedElement;
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).RestoreHiddenAdorners(this);
			AdornerManager adornerManager = AdornerManager.GetAdornerManager((DependencyObject)(object)this);
			UIElement adornedElement = _adorner.AdornedElement;
			adornerManager.RemoveAdorner(this, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), _adorner);
			_adorner = null;
			if (editResult == TextEntryEditResult.EditAnother)
			{
				FrameworkElement editableTextElement = DesignerNodeHelpers.GetEditableTextElement(nextAdornedElement);
				CreateTextAdorner(editableTextElement, nextAdornedElement, select: false);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool StartTextEdit(string text)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (Mouse.LeftButton == MouseButtonState.Pressed)
		{
			return false;
		}
		if ((int)Keyboard.Modifiers != 0 && (int)Keyboard.Modifiers != 4)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (text.Length == 0)
		{
			return false;
		}
		char c = text[0];
		if (!char.IsLetterOrDigit(c) && !char.IsPunctuation(c))
		{
			return char.IsSymbol(c);
		}
		return true;
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(TextToolProperty, (object)this);
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		CommitEdit();
	}

	public void CancelPendingOperations()
	{
	}

	private void HandleTextInput(object sender, TextCompositionEventArgs e)
	{
		string text = e.Text;
		e.Handled = ProcessTextInput(text);
	}

	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessPreviewMouseLeftButtonDown(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		e.Handled = ProcessPreviewMouseLeftButtonUp(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	public void CompleteTransaction(bool cancel)
	{
		if (cancel)
		{
			CancelEdit();
		}
		else
		{
			CommitEdit();
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

}
