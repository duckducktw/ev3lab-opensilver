using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandDock;
using Divelements.SandDock.Primitives;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.Shell.Restricted;

public class DocumentNameEditorAdorner : Adorner
{
	private const int MaxFileNameLength = 31;

	private const string FileNameAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-";

	private const string FileNameRegexPattern = "[^0-9a-zA-Z _-]";

	private DocumentNameEditorVisual _visual;

	private VisualCollection _visualCollection;

	private DocumentRootWindow _documentWindow;

	private Binding _previousTitleBinding;

	private string _fileFilter;

	private StoragePathValidationResult _storageError;

	private List<string> _documentNames;

	private bool _cancelled;

	private bool _reactivateEditor = true;

	private bool _posHasBeenSet;

	private bool _doSaveOnRename;

	private bool _alreadyClosed;

	private bool _alreadyCommitted;

	private Point _pos;

	private AdornerLayer _adornerLayer;

	private static readonly List<Key> _keysToEat = new List<Key>
	{
		Key.Up,
		Key.Down,
		Key.Left,
		Key.Right,
		Key.PageDown,
		Key.PageUp,
		(Key)13,
		(Key)12,
		(Key)2
	};

	private UIElement _restoreFocus;

	private string FileFilter
	{
		get
		{
			if (!DocumentStillValid)
			{
				return _fileFilter;
			}
			if (_fileFilter == null)
			{
				IDocumentTypeInfo documentTypeInfo = ((_documentWindow.Document.Envoy.OverridingModelDefinitionType == null) ? _documentWindow.Document.DocumentManager.GetDocumentTypeInfo(_documentWindow.Document.Envoy.DocumentTypeIdentifier) : _documentWindow.Document.DocumentManager.GetDocumentTypeInfo(_documentWindow.Document.Envoy.OverridingModelDefinitionType));
				_fileFilter = documentTypeInfo.Name.MakeFilenameFilter(documentTypeInfo.FileExtension);
			}
			return _fileFilter;
		}
	}

	private StoragePathValidationResult FilePathErrors
	{
		get
		{
			return _storageError;
		}
		set
		{
			_storageError = value;
		}
	}

	private bool DocumentStillValid
	{
		get
		{
			if (_documentWindow.Document != null && _documentWindow.Editor != null && _documentWindow.Document.Envoy != null && _documentWindow.Document.DocumentManager != null)
			{
				return _documentWindow.Document.DocumentManager.ActiveProject != null;
			}
			return false;
		}
	}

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

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	public DocumentNameEditorAdorner(FrameworkElement documentTabToAdorn, bool doSaveOnRename, AdornerLayer adornerLayer)
		: base((UIElement)(object)VisualTreeWalker.FindVisualChild<TextBlock>((DependencyObject)(object)documentTabToAdorn))
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected Obj, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected Obj, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		_adornerLayer = adornerLayer;
		_doSaveOnRename = doSaveOnRename;
		WindowTab windowTab = documentTabToAdorn as WindowTab;
		object focusedElement = KeyboardHelpers.FocusedElement;
		_restoreFocus = (UIElement)((focusedElement is UIElement) ? focusedElement : null);
		_documentWindow = windowTab.Window as DocumentRootWindow;
		_previousTitleBinding = ((FrameworkElement)_documentWindow).GetBindingExpression(ToolWindow.TitleProperty).ParentBinding;
		_documentNames = new List<string>();
		if (DocumentStillValid)
		{
			foreach (IReferencedFileProjectItem item in _documentWindow.Document.DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>())
			{
				if (item.Persistent && item.Name != _documentWindow.Document.DocumentName)
				{
					_documentNames.Add(item.Name);
				}
			}
		}
		string path = string.Empty;
		if (DocumentStillValid)
		{
			path = _documentWindow.Document.DocumentName;
		}
		UIElement adornedElement = AdornedElement;
		_visual = new DocumentNameEditorVisual((TextBlock)(object)((adornedElement is TextBlock) ? adornedElement : null), Path.GetFileNameWithoutExtension(path));
		((Panel)_visual).Background = (Brush)(object)Brushes.Transparent;
		((UIElement)_visual.ThinTextBox).KeyDown += HandleKeyDown;
		((UIElement)_visual.ThinTextBox).KeyUp += HandleKeyUp;
		((UIElement)_visual.ThinTextBox).TextInput += HandleTextInput;
		((UIElement)_visual.ThinTextBox).TextInputUpdate += HandleTextInput;
		((UIElement)_visual.ThinTextBox).TextInputStart += HandleTextInput;
		_visualCollection = new VisualCollection((UIElement)(object)this);
		_visualCollection.Add((UIElement)(object)_visual);
		((FrameworkElement)this).Loaded += DocumentNameEditorAdorner_Loaded;
		((UIElement)this).LostFocus += DocumentNameEditorAdorner_LostFocus;
		((DependencyObject)_documentWindow).ClearValue(ToolWindow.TitleProperty);
		Binding val = new Binding("Text");
		val.Source = _visual.ThinTextBox;
		((FrameworkElement)_documentWindow).SetBinding(ToolWindow.TitleProperty, val);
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

	private void DocumentNameEditorAdorner_Loaded(object sender, RoutedEventArgs e)
	{
		SelectText();
	}

	private void DocumentNameEditorAdorner_LostFocus(object sender, RoutedEventArgs e)
	{
		if (FilePathErrors == StoragePathValidationResult.NoError)
		{
			CommitTextAndClose();
		}
		else
		{
			CancelAndClose();
		}
	}

	private bool ProcessKeyDown(Key key)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		bool result = false;
		if (_keysToEat.Contains(key))
		{
			result = true;
		}
		if ((int)key == 4)
		{
			result = true;
		}
		else
		{
			UpdateText();
		}
		return result;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "modifiers", Justification = "TODO")]
	private void ProcessKeyUp(Key key, ModifierKeys modifiers)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)key == 8)
		{
			_reactivateEditor = true;
			CancelAndClose();
		}
		else if ((int)key == 3 && !((TextBox)_visual.ThinTextBox).AcceptsReturn && FilePathErrors == StoragePathValidationResult.NoError)
		{
			CommitTextAndClose();
		}
		else
		{
			UpdateText();
		}
	}

	private void SelectText()
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((UIElement)this).InvalidateArrange();
			if (_visual.ThinTextBox != null)
			{
				((Control)_visual.ThinTextBox).Focus();
				((TextBox)_visual.ThinTextBox).SelectAll();
			}
		}));
	}

	private void UpdateText()
	{
		if (!DocumentStillValid)
		{
			return;
		}
		string text = ((TextBox)_visual.ThinTextBox).Text;
		string text2 = ((TextBox)_visual.ThinTextBox).Text.AddPathExtensionIfNeeded(FileFilter);
		FilePathErrors = _documentWindow.Document.DocumentManager.ActiveProject.StorageManager.ValidateStoragePath(text2);
		if (FilePathErrors == StoragePathValidationResult.NoError && _documentNames.Contains(text2, StringComparer.OrdinalIgnoreCase))
		{
			FilePathErrors = StoragePathValidationResult.InvalidPath;
		}
		_visual.ThinTextBox.HideValidationMessage();
		if (Regex.Match(text, "[^0-9a-zA-Z _-]").Success || text2.Length > 31)
		{
			if (FileFilter.GetFilenameExtension() == ".ev3p")
			{
				_visual.ThinTextBox.ValidationMessage = string.Format(MessagesWarningsErrors.StringValidationProgramName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-");
			}
			else
			{
				_visual.ThinTextBox.ValidationMessage = string.Format(MessagesWarningsErrors.StringValidationExperimentName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-");
			}
			_visual.ThinTextBox.ShowValidationMessage();
			FilePathErrors = StoragePathValidationResult.InvalidPath;
		}
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
	}

	private void CancelAndClose()
	{
		_cancelled = true;
		Close();
	}

	private void CommitTextAndClose()
	{
		if (_alreadyCommitted)
		{
			return;
		}
		if (DocumentStillValid)
		{
			_alreadyCommitted = true;
			if (!_cancelled && FilePathErrors == StoragePathValidationResult.NoError)
			{
				string text = ((TextBox)_visual.ThinTextBox).Text.AddPathExtensionIfNeeded(FileFilter);
				if (text != _documentWindow.Document.DocumentName)
				{
					IReferencedFileProjectItem referencedFileProjectItem = _documentWindow.Document.Envoy as IReferencedFileProjectItem;
					bool flag = !string.IsNullOrEmpty(_documentWindow.Document.DocumentManager.ActiveProject.StoragePath) && !string.IsNullOrEmpty(referencedFileProjectItem.StoragePath);
					using (IActiveTransaction activeTransaction = _documentWindow.Document.DocumentManager.ActiveProject.TransactionManager.BeginTransaction("Rename Document", TransactionPurpose.User))
					{
						if (flag)
						{
							referencedFileProjectItem.StoragePath = text;
						}
						else
						{
							_documentWindow.Document.Envoy.Name = new QualifiedName(text);
						}
						activeTransaction.Commit();
					}
					if (flag && _doSaveOnRename)
					{
						_documentWindow.Document.DocumentManager.SaveDocument(_documentWindow.Document, text, null);
					}
				}
			}
		}
		_reactivateEditor = true;
		Close();
	}

	private void Close()
	{
		if (_alreadyClosed)
		{
			return;
		}
		_alreadyClosed = true;
		((FrameworkElement)_documentWindow).SetBinding(ToolWindow.TitleProperty, _previousTitleBinding);
		_adornerLayer.Remove(this);
		if (_reactivateEditor)
		{
			UIElement restoreFocus = _restoreFocus;
			Control val = (Control)(object)((restoreFocus is Control) ? restoreFocus : null);
			if (val != null)
			{
				val.Focus();
			}
			if (DocumentStillValid)
			{
				_documentWindow.Editor.Activate();
			}
		}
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
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (_visualCollection != null)
		{
			UIElement adornedElement = AdornedElement;
			FrameworkElement element = (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(element, null);
			Size desiredSize = ((UIElement)_visual).DesiredSize;
			visualBoundingRect.Width = desiredSize.Width;
			Size desiredSize2 = ((UIElement)_visual).DesiredSize;
			visualBoundingRect.Height = desiredSize2.Height;
			if (!_posHasBeenSet)
			{
				_posHasBeenSet = true;
				ref Point pos = ref _pos;
				double x = visualBoundingRect.X;
				Thickness margin = ((FrameworkElement)_visual).Margin;
				pos.X = x - margin.Left;
				ref Point pos2 = ref _pos;
				double y = visualBoundingRect.Y;
				Thickness margin2 = ((FrameworkElement)_visual).Margin;
				pos2.Y = y - margin2.Top;
			}
			visualBoundingRect.X = _pos.X;
			visualBoundingRect.Y = _pos.Y;
			((UIElement)_visual).Arrange(visualBoundingRect);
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
				((UIElement)_visual).RenderTransform = val;
			}
			if (!(AdornedElement is TextBlock))
			{
				DocumentNameEditorVisual visual = _visual;
				Size desiredSize = AdornedElement.DesiredSize;
				((FrameworkElement)visual).Width = desiredSize.Width;
				DocumentNameEditorVisual visual2 = _visual;
				Size desiredSize2 = AdornedElement.DesiredSize;
				((FrameworkElement)visual2).Height = desiredSize2.Height;
			}
			((UIElement)_visual).Measure(constraint);
			return ((UIElement)_visual).DesiredSize;
		}
		return default;
	}
}
