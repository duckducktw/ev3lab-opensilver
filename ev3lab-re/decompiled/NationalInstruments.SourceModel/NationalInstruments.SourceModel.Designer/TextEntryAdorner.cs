using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class TextEntryAdorner : Adorner
{
	private bool _closed;

	private Grid _layoutRoot;

	private TextTool _owningTool;

	private TextBox _textBox;

	private VisualCollection _visualCollection;

	private static readonly List<Key> _keysToEat = new List<Key>
	{
		Key.Up,
		Key.Down,
		Key.Left,
		Key.Right,
		Key.PageDown,
		Key.PageUp,
		(Key)13,
		(Key)12
	};

	public bool Editing { get; private set; }

	public TextEntryEditResult EditResult { get; private set; }

	public FrameworkElement NextAdornedElement { get; private set; }

	public TextEntryStartPosition StartPosition { get; set; }

	public string Text
	{
		get
		{
			return _textBox.Text;
		}
		set
		{
			_textBox.Text = value;
			Editor.CurrentText = value;
		}
	}

	protected TextEditor Editor { get; set; }

	protected double Scale { get; set; }

	private bool ResetFocus { get; set; }

	protected override int VisualChildrenCount
	{
		get
		{
			if (_visualCollection != null)
			{
				return _visualCollection.Count;
			}
			return 0;
		}
	}

	private TextEntryAdorner(FrameworkElement adornedElement, TextEditor editor, TextTool owningTool)
		: base((UIElement)(object)adornedElement)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		((FrameworkElement)this).FlowDirection = adornedElement.FlowDirection;
		StartPosition = TextEntryStartPosition.Selected;
		ResetFocus = true;
		_owningTool = owningTool;
		adornedElement.VerifyArgumentIsNotNull<FrameworkElement>("adornedElement");
		editor.VerifyArgumentIsNotNull("editor");
		Editor = editor;
		Editor.BeginEdit();
		_visualCollection = new VisualCollection((UIElement)(object)this);
		_layoutRoot = new Grid();
		((Panel)_layoutRoot).Background = (Brush)(object)Brushes.Transparent;
		_textBox = (TextBox)(object)new ThinTextBox();
		Editor.CustomizeTextBox(_textBox);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_layoutRoot).Children).Add((UIElement)(object)_textBox);
		((UIElement)_textBox).KeyDown += HandleKeyDown;
		((UIElement)_textBox).KeyUp += HandleKeyUp;
		((UIElement)_textBox).TextInput += HandleTextInput;
		((UIElement)_textBox).TextInputUpdate += HandleTextInput;
		((UIElement)_textBox).TextInputStart += HandleTextInput;
		_visualCollection.Add((UIElement)(object)_layoutRoot);
		((UIElement)this).LostFocus += TextEntryAdorner_LostFocus;
		((FrameworkElement)this).Loaded += TextEntryAdorner_Loaded;
	}

	public void CancelAndClose()
	{
		if (!_closed)
		{
			EditResult = TextEntryEditResult.Cancelled;
			Editor.FinishEdit();
			Close();
		}
	}

	public void CommitTextAndClose()
	{
		if (!_closed)
		{
			Editor.FinishEdit();
			Close();
		}
	}

	public static TextEntryAdorner EditText(ITextEditable textEditable, FrameworkElement source, TextTool owningTool)
	{
		TextEditor textEditor = TextEditor.CreateTextEditor(textEditable, source);
		if (textEditor != null)
		{
			((UIElement)DesignerEditControl.GetDesigner((DependencyObject)(object)source)).UpdateLayout();
			return new TextEntryAdorner(textEditor.AdornedElement, textEditor, owningTool);
		}
		return null;
	}

	internal bool ProcessKeyDown(Key key)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((int)key == 2)
		{
			CommitTextAndClose();
			result = true;
		}
		if (_keysToEat.Contains(key))
		{
			result = true;
		}
		UpdateText();
		return result;
	}

	internal void ProcessKeyUp(Key key, ModifierKeys modifiers)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		FrameworkElement val = null;
		if ((int)key == 8)
		{
			CancelAndClose();
		}
		else if ((((int)modifiers) & 4) != 0 && (int)key == 3)
		{
			val = Editor.EditNewElement(TextEditorNavigation.InsertBelow);
		}
		else if ((((int)modifiers) & 2) != 0)
		{
			if ((int)key == 14)
			{
				val = Editor.EditNewElement(TextEditorNavigation.EditLeft);
			}
			else if ((int)key == 16)
			{
				val = Editor.EditNewElement(TextEditorNavigation.EditRight);
			}
			else if ((int)key == 15)
			{
				val = Editor.EditNewElement(TextEditorNavigation.EditUp);
			}
			else if ((int)key == 17)
			{
				val = Editor.EditNewElement(TextEditorNavigation.EditDown);
			}
			else if ((int)key == 3)
			{
				val = Editor.EditNewElement(TextEditorNavigation.InsertBelow);
			}
		}
		else
		{
			UpdateText();
		}
		if (val != null)
		{
			EditResult = TextEntryEditResult.EditAnother;
			NextAdornedElement = val;
			CommitTextAndClose();
		}
		else if ((int)key == 3 && !_textBox.AcceptsReturn)
		{
			CommitTextAndClose();
		}
	}

	private void Close()
	{
		if (ResetFocus)
		{
			((UIElement)(object)_owningTool).PlatformFocus();
		}
		_closed = true;
		_owningTool.TextEntryFinished(this);
	}

	private void SelectText()
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((UIElement)this).InvalidateArrange();
			if (_textBox != null)
			{
				Editing = ((Control)_textBox).Focus();
				if (StartPosition == TextEntryStartPosition.Selected)
				{
					_textBox.SelectAll();
				}
				else if (StartPosition == TextEntryStartPosition.Last)
				{
					_textBox.SelectionStart = _textBox.Text.Length;
				}
			}
		}));
	}

	private void UpdateText()
	{
		if (!_closed && _textBox.Text != Editor.CurrentText)
		{
			Editor.CurrentText = _textBox.Text;
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
		}
	}

	private void TextEntryAdorner_Loaded(object sender, RoutedEventArgs e)
	{
		SelectText();
	}

	private void TextEntryAdorner_LostFocus(object sender, RoutedEventArgs e)
	{
		ResetFocus = false;
		CommitTextAndClose();
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = ProcessKeyDown(e.Key);
	}

	private void HandleKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = true;
		ProcessKeyUp(e.Key, Keyboard.Modifiers);
	}

	private void HandleTextInput(object sender, TextCompositionEventArgs e)
	{
		UpdateText();
	}

	protected override UIElement GetVisualChild(int index)
	{
		if (_visualCollection != null)
		{
			return _visualCollection[index];
		}
		return null;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (_visualCollection != null)
		{
			UIElement adornedElement = AdornedElement;
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), null);
			Size desiredSize = ((UIElement)_layoutRoot).DesiredSize;
			visualBoundingRect.Width = desiredSize.Width;
			Size desiredSize2 = ((UIElement)_layoutRoot).DesiredSize;
			visualBoundingRect.Height = desiredSize2.Height;
			((UIElement)_layoutRoot).Arrange(visualBoundingRect);
		}
		return finalSize;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_visualCollection != null)
		{
			Transform val = null;
			try
			{
				GeneralTransform val2 = AdornedElement.TransformToVisual((UIElement)(object)this);
				val = (Transform)(object)((val2 is Transform) ? val2 : null);
			}
			catch (ArgumentException)
			{
			}
			if (val != null)
			{
				((UIElement)_layoutRoot).RenderTransform = val;
			}
			if (!(AdornedElement is TextBlock))
			{
				Grid layoutRoot = _layoutRoot;
				Size desiredSize = AdornedElement.DesiredSize;
				((FrameworkElement)layoutRoot).Width = desiredSize.Width;
				Grid layoutRoot2 = _layoutRoot;
				Size desiredSize2 = AdornedElement.DesiredSize;
				((FrameworkElement)layoutRoot2).Height = desiredSize2.Height;
			}
			((UIElement)_layoutRoot).Measure(constraint);
			return ((UIElement)_layoutRoot).DesiredSize;
		}
		return default;
	}
}
