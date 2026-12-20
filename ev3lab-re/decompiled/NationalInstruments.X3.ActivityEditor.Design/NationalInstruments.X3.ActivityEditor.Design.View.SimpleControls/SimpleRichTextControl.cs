using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Resources;
using System.Xml.Linq;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleRichTextControl : UserControl, ISimpleControl, IAcceptInitObject, IWeakEventListener
{
	public bool ControlEditMode => _richTextBoxEdit == _richTextBox;

	private X3RichTextBox _richTextBox;

	private RichTextBoxToolBarChildWindow _richTextBoxToolBarChildWindow;

	private RichTextBoxButtonContextMenu _rtbButtonContextMenu;

	private HyperlinkContextMenu _hyperlinkContextMenu;

	private RichTextBoxImageContextMenu _rtbImageContextMenu;

	public static readonly DependencyProperty WideControlChangedProperty = DependencyProperty.Register("WideControl", typeof(object), typeof(SimpleRichTextControl), new PropertyMetadata((PropertyChangedCallback)WideControlChanged));

	private ScrollViewer _editScrollViewer;

	private ScrollViewer _viewScrollViewer;

	private RevertToEmptyOrMediaControlButton _revertButton;

	private bool _saveChangesHandlerSet;

	private InlineUIContainer _currentResizeInlineUIContainer;













	[Import]
	public InternalGuidedHelpAPI ActivityAPI { get; set; }

	[Import]
	public RichTextBoxParser RichTextBoxParser { get; set; }

	[Import]
	public RichTextBoxGenerate RichTextBoxGenerate { get; set; }

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	protected bool IsTitleRichText { get; set; }

	protected bool IsDataTableCell { get; set; }


	private void SimpleRichTextControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			UpdateView();
		}
	}

	public void UpdateDataTableRichText()
	{
		UpdateView();
	}

	private void UpdateView()
	{
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel != null && ((FrameworkElement)this).DataContext is RichTextSimpleData)
		{
			bool editMode = guidedHelpViewModel.EditMode;
			RichTextSimpleData richTextSimpleData = ((FrameworkElement)this).DataContext as RichTextSimpleData;
			bool userEditable = richTextSimpleData.UserEditable;
			if (_richTextBox == null)
			{
				SetMode(editMode);
			}
			if ((!ControlEditMode && !editMode) || (ControlEditMode && editMode) || (ControlEditMode && !editMode && userEditable))
			{
				string text = ((RichTextSimpleData)((FrameworkElement)this).DataContext).Text;
				ReplaceBlocks(text, guidedHelpViewModel);
			}
			((UIElement)this).UpdateLayout();
		}
	}

	private static void WideControlChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		SimpleRichTextControl simpleRichTextControl = (SimpleRichTextControl)sender;
		if (!simpleRichTextControl.IsDataTableCell && !simpleRichTextControl.IsTitleRichText)
		{
			if (e.NewValue == null)
			{
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).TextWrapping = (TextWrapping)2;
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
				((RichTextBox)simpleRichTextControl._richTextBoxView).TextWrapping = (TextWrapping)2;
				((RichTextBox)simpleRichTextControl._richTextBoxView).HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			}
			else if ((bool)e.NewValue)
			{
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).TextWrapping = (TextWrapping)1;
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
				((RichTextBox)simpleRichTextControl._richTextBoxView).TextWrapping = (TextWrapping)1;
				((RichTextBox)simpleRichTextControl._richTextBoxView).HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
			}
			else
			{
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).TextWrapping = (TextWrapping)2;
				((RichTextBox)simpleRichTextControl._richTextBoxEdit).HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
				((RichTextBox)simpleRichTextControl._richTextBoxView).TextWrapping = (TextWrapping)2;
				((RichTextBox)simpleRichTextControl._richTextBoxView).HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			}
		}
	}

	private void ReplaceBlocks(string text, GuidedHelpViewModel viewmodel)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		MediaDictionary mediaDictionary = viewmodel.MediaDictionary;
		List<Block> list;
		if (text == null)
		{
			list = null;
		}
		else
		{
			try
			{
				list = RichTextBoxParser.Parse(text);
			}
			catch (ArgumentNullException)
			{
				list = null;
			}
			catch (ArgumentException)
			{
				list = new List<Block>();
				Paragraph val = new Paragraph();
				InlineCollection inlines = val.Inlines;
				Run val2 = new Run();
				val2.Text = text;
				((PresentationFrameworkCollection<Inline>)(object)inlines).Add((Inline)(object)val2);
				list.Add((Block)(object)val);
			}
		}
		((PresentationFrameworkCollection<Block>)(object)((RichTextBox)_richTextBox).Blocks).Clear();
		if (list == null)
		{
			return;
		}
		foreach (Paragraph item in list)
		{
			Paragraph val3 = item;
			((PresentationFrameworkCollection<Block>)(object)((RichTextBox)_richTextBox).Blocks).Add((Block)(object)val3);
			foreach (Inline item2 in (PresentationFrameworkCollection<Inline>)(object)val3.Inlines)
			{
				RichTextBoxHelper.TrySetupButton(item2, mediaDictionary, RichTextBoxInlineButton_Click);
				RichTextBoxHelper.TrySetupHyperlink(item2, RichTextBoxHyperlink_Click);
				RichTextBoxHelper.TrySetupInlineImageSource(item2, mediaDictionary);
				if (item2 is LineBreak)
				{
					TextPointer start = ((RichTextBox)_richTextBox).Selection.Start;
					TextPointer end = ((RichTextBox)_richTextBox).Selection.End;
					((RichTextBox)_richTextBox).Selection.Select(((TextElement)item2).ElementStart, ((TextElement)item2).ElementEnd);
					((RichTextBox)_richTextBox).Selection.X3Insert((TextElement)new Paragraph());
					((RichTextBox)_richTextBox).Selection.Select(start, end);
				}
			}
		}
	}

	public void Initialize(object initObject)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)initObject;
		IsTitleRichText = num == 1;
		IsDataTableCell = num == 2;
		if (IsTitleRichText)
		{
			((FrameworkElement)this).Margin = new Thickness(0.0, -1.0, 0.0, -1.0);
			((UIElement)_editToolBar).Visibility = (Visibility)1;
			((Control)_richTextBoxEdit).FontSize = 16.0;
			((Control)_richTextBoxEdit).FontWeight = FontWeights.Bold;
			_richTextBoxEdit.AllowNewLines = false;
			_richTextBoxView.AllowNewLines = false;
			((RichTextBox)_richTextBoxEdit).AcceptsReturn = false;
			((RichTextBox)_richTextBoxView).AcceptsReturn = false;
			((RichTextBox)_richTextBoxEdit).VerticalScrollBarVisibility = (ScrollBarVisibility)2;
			((RichTextBox)_richTextBoxView).VerticalScrollBarVisibility = (ScrollBarVisibility)2;
			((Control)_richTextBoxView).Background = (Brush)(object)Brushes.Transparent;
			((RichTextBox)_richTextBoxEdit).LineHeight = 23.0;
			((RichTextBox)_richTextBoxView).LineHeight = 23.0;
			((RichTextBox)_richTextBoxEdit).LineStackingStrategy = (LineStackingStrategy)1;
			((RichTextBox)_richTextBoxView).LineStackingStrategy = (LineStackingStrategy)1;
		}
		if (IsDataTableCell)
		{
			((UIElement)_editToolBar).Visibility = (Visibility)1;
			((RichTextBox)_richTextBoxEdit).VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			((RichTextBox)_richTextBoxView).VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			((Control)_richTextBoxView).Background = (Brush)(object)Brushes.Transparent;
			((Control)_richTextBoxEdit).BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)this).Margin = new Thickness(-1.0);
			((Control)_richTextBoxEdit).Padding = new Thickness(1.0);
			((Control)_richTextBoxView).Padding = new Thickness(1.0);
			if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			}
		}
	}

	public SimpleRichTextControl()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		InitializeComponent();
		_richTextBoxEdit.ButtonClickEventHandler = RichTextBoxInlineButton_Click;
		_richTextBoxEdit.HyperlinkClickEventHandler = RichTextBoxHyperlink_Click;
		_richTextBoxView.ButtonClickEventHandler = RichTextBoxInlineButton_Click;
		_richTextBoxView.HyperlinkClickEventHandler = RichTextBoxHyperlink_Click;
		IsTitleRichText = false;
		_rtbButtonContextMenu = new RichTextBoxButtonContextMenu();
		_hyperlinkContextMenu = new HyperlinkContextMenu();
		_rtbImageContextMenu = new RichTextBoxImageContextMenu();
		_richTextBoxToolBarChildWindow = new RichTextBoxToolBarChildWindow();
		_rtbButtonContextMenu.EditButton += _rtbButtonContextMenu_EditButton;
		_rtbButtonContextMenu.ResizeButton += _rtbButtonContextMenu_ResizeButton;
		_hyperlinkContextMenu.EditHyperlink += _hyperlinkContextMenu_EditHyperlink;
		_rtbImageContextMenu.ResizeImage += _rtbImageContextMenu_ResizeImage;
		((FrameworkElement)this).DataContextChanged += SimpleRichTextControl_DataContextChanged;
		((FrameworkElement)this).SetBinding(WideControlChangedProperty, new Binding("WideControl"));
		((FrameworkElement)_richTextBoxEdit).LayoutUpdated += _richTextBox_LayoutUpdated;
		((FrameworkElement)_richTextBoxView).LayoutUpdated += _richTextBox_LayoutUpdated;
		((FrameworkElement)this).Unloaded += SimpleRichTextControl_Unloaded;
	}

	private void SimpleRichTextControl_Unloaded(object sender, RoutedEventArgs e)
	{
		if (_richTextBoxToolBarChildWindow != null)
		{
			_richTextBoxToolBarChildWindow.Close();
		}
	}

	private void _richTextBox_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (_editScrollViewer == null)
		{
			_editScrollViewer = VisualTreeWalker.FindVisualChild<ScrollViewer>((DependencyObject)(object)_richTextBoxEdit);
		}
		if (_viewScrollViewer == null)
		{
			_viewScrollViewer = VisualTreeWalker.FindVisualChild<ScrollViewer>((DependencyObject)(object)_richTextBoxView);
		}
		if (_revertButton == null)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)
			{
				if (item is RevertToEmptyOrMediaControlButton)
				{
					_revertButton = (RevertToEmptyOrMediaControlButton)(object)item;
					break;
				}
			}
		}
		if (_revertButton == null)
		{
			return;
		}
		ScrollViewer val = ((!ControlEditMode) ? _viewScrollViewer : _editScrollViewer);
		if (val.ScrollableHeight > 0.0)
		{
			Thickness margin = ((FrameworkElement)_revertButton).Margin;
			if (margin.Right != 17.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 17.0, 0.0);
			}
		}
		else
		{
			Thickness margin2 = ((FrameworkElement)_revertButton).Margin;
			if (margin2.Right != 0.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			}
		}
	}

	private void _rtbButtonContextMenu_EditButton(object sender, EditButtonEventArgs e)
	{
		_richTextBoxToolBarChildWindow.ShowAndInitWindow(this, (RichTextBox)(object)_richTextBox, editMode: true, X3LanguageProvider);
		_richTextBoxToolBarChildWindow.EditButton(e.ButtonInlineUIContainer);
	}

	private void _hyperlinkContextMenu_EditHyperlink(object sender, EditHyperlinkEventArgs e)
	{
		_richTextBoxToolBarChildWindow.ShowAndInitWindow(this, (RichTextBox)(object)_richTextBox, editMode: true, X3LanguageProvider);
		_richTextBoxToolBarChildWindow.EditHyperlink(e.Hyperlink);
	}

	public void SetMode(bool editMode)
	{
		if (editMode)
		{
			_richTextBox = _richTextBoxEdit;
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			_richTextBox = _richTextBoxView;
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
	}

	private void UpdateSimpleData()
	{
		if (((FrameworkElement)this).DataContext is RichTextSimpleData)
		{
			string text = RichTextBoxGenerate.Generate(((RichTextBox)_richTextBox).Blocks);
			if (text != ((RichTextSimpleData)((FrameworkElement)this).DataContext).Text)
			{
				((RichTextSimpleData)((FrameworkElement)this).DataContext).Text = text;
			}
		}
	}

	private void _richTextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel == null)
		{
			return;
		}
		bool editMode = guidedHelpViewModel.EditMode;
		if (editMode || ((RichTextSimpleData)((FrameworkElement)this).DataContext).UserEditable)
		{
			_richTextBoxToolBarChildWindow.ShowAndInitWindow(this, (RichTextBox)(object)_richTextBox, editMode, X3LanguageProvider);
			if (!_saveChangesHandlerSet)
			{
				AddSaveChangesHandler();
			}
		}
	}

	private void AddSaveChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		_saveChangesHandlerSet = true;
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveRichText), true);
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.AddListener((IPage)UIHelpers.RootVisual, this);
	}

	private void RemoveSaveChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_saveChangesHandlerSet = false;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveRichText));
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.RemoveListener((IPage)UIHelpers.RootVisual, this);
	}

	private void OnAnyLeftClick_SaveRichText(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget == null || ((DependencyObject)(object)_richTextBox).IsAncestorOf((DependencyObject)(object)visualAboveTarget) || ((DependencyObject)(object)_richTextBoxToolBarChildWindow).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			return;
		}
		UpdateSimpleData();
		_richTextBoxToolBarChildWindow.Close();
		RemoveSaveChangesHandler();
		if (FocusManager.GetFocusedElement() == _richTextBox)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			IHaveActivityControl haveActivityControl = (IHaveActivityControl)editSite.UserInterface.ActiveRootVisual;
			if (!(visualAboveTarget is Control))
			{
				((Control)haveActivityControl.ActivityControl.MagicFocusButton).Focus();
			}
		}
	}

	public bool IsRichTextBoxEmpty()
	{
		TextPointer nextInsertionPosition = ((RichTextBox)_richTextBox).ContentStart.GetNextInsertionPosition((LogicalDirection)1);
		TextPointer nextInsertionPosition2 = ((RichTextBox)_richTextBox).ContentEnd.GetNextInsertionPosition((LogicalDirection)0);
		if (nextInsertionPosition == null || nextInsertionPosition2 == null || nextInsertionPosition.CompareTo(nextInsertionPosition2) == 0)
		{
			return true;
		}
		return false;
	}

	public void RichTextBoxInlineButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Button val = (Button)sender;
		if (((FrameworkElement)val).Tag != null)
		{
			ActivityAPI.JavascriptFunction((string)((FrameworkElement)val).Tag);
		}
	}

	public void RichTextBoxHyperlink_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Hyperlink val = (Hyperlink)sender;
		if (val.CommandParameter is string p)
		{
			ActivityAPI.JavascriptFunction(p);
		}
	}

	private void _richTextBox_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void _richTextBox_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		if (_currentResizeInlineUIContainer != null)
		{
			return;
		}
		X3RichTextBox x3RichTextBox = (X3RichTextBox)sender;
		IEnumerable<InlineUIContainer> enumerable = FindButtons(((RichTextBox)x3RichTextBox).Blocks);
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)x3RichTextBox);
		if (ActivityAPI.CurrentMode == GuidedHelpStateMode.SlideEditMode)
		{
			foreach (InlineUIContainer item in enumerable)
			{
				Rect visualBoundingRect = PlatformSupport.GetVisualBoundingRect(((AdornerParent)(object)item.Child).AdornedElement, (FrameworkElement)(object)x3RichTextBox);
				if (visualBoundingRect.Contains(position))
				{
					_rtbButtonContextMenu.ButtonInlineUIContainer = item;
					_rtbButtonContextMenu.Show(((MouseEventArgs)e).GetPosition(Application.Current.RootVisual));
					return;
				}
			}
		}
		IEnumerable<Hyperlink> enumerable2 = FindHyperlinks(((RichTextBox)x3RichTextBox).Blocks);
		TextPointer positionFromPoint = ((RichTextBox)x3RichTextBox).GetPositionFromPoint(position);
		if (ActivityAPI.CurrentMode == GuidedHelpStateMode.SlideEditMode)
		{
			foreach (Hyperlink item2 in enumerable2)
			{
				if (((TextElement)item2).ContentStart.CompareTo(positionFromPoint) <= 0 && ((TextElement)item2).ContentEnd.CompareTo(positionFromPoint) >= 0)
				{
					_hyperlinkContextMenu.Hyperlink = item2;
					_hyperlinkContextMenu.Show(((MouseEventArgs)e).GetPosition(Application.Current.RootVisual));
					return;
				}
			}
		}
		IEnumerable<InlineUIContainer> enumerable3 = FindImageGrids(((RichTextBox)x3RichTextBox).Blocks);
		bool flag = ((FrameworkElement)this).DataContext is RichTextSimpleData richTextSimpleData && richTextSimpleData.UserEditable;
		if (ActivityAPI.CurrentMode != GuidedHelpStateMode.SlideEditMode && (ActivityAPI.CurrentMode != GuidedHelpStateMode.SlideViewMode || !flag))
		{
			return;
		}
		foreach (InlineUIContainer item3 in enumerable3)
		{
			Rect visualBoundingRect2 = PlatformSupport.GetVisualBoundingRect(((AdornerParent)(object)item3.Child).AdornedElement, (FrameworkElement)(object)x3RichTextBox);
			if (visualBoundingRect2.Contains(position))
			{
				_rtbImageContextMenu.InlineUIContainer = item3;
				_rtbImageContextMenu.Show(((MouseEventArgs)e).GetPosition(Application.Current.RootVisual));
				break;
			}
		}
	}

	private void _rtbImageContextMenu_ResizeImage(object sender, ResizeImageEventArgs e)
	{
		ResizeInlineUIContainer(e.InlineUIContainer);
	}

	private void _rtbButtonContextMenu_ResizeButton(object sender, ResizeButtonEventArgs e)
	{
		ResizeInlineUIContainer(e.ButtonInlineUIContainer);
	}

	private void ResizeInlineUIContainer(InlineUIContainer inlineUIContainer)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		((RichTextBox)_richTextBox).IsReadOnly = true;
		_currentResizeInlineUIContainer = inlineUIContainer;
		((AdornerParent)(object)inlineUIContainer.Child).Adorner.Show();
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ExitResizeMode), true);
	}

	private void OnAnyLeftClick_ExitResizeMode(object sender, MouseButtonEventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (_currentResizeInlineUIContainer != null)
		{
			object originalSource = ((RoutedEventArgs)e).OriginalSource;
			UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
			if (visualAboveTarget != null && !((DependencyObject)(object)(AdornerParent)(object)_currentResizeInlineUIContainer.Child).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
			{
				UpdateSimpleData();
				AdornerParent adornerParent = (AdornerParent)(object)_currentResizeInlineUIContainer.Child;
				adornerParent.Adorner.Hide();
				((RichTextBox)_richTextBox).IsReadOnly = false;
				_currentResizeInlineUIContainer = null;
				UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ExitResizeMode));
				e.Handled = true;
				GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)this);
			}
		}
	}

	private IEnumerable<InlineUIContainer> FindButtons(BlockCollection blockCollection)
	{
		foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)blockCollection)
		{
			Paragraph paragraph = item;
			foreach (Inline inline in (PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines)
			{
				if (inline is InlineUIContainer && ((InlineUIContainer)inline).Child is AdornerParent && ((AdornerParent)(object)((InlineUIContainer)inline).Child).AdornedElement is Button)
				{
					yield return (InlineUIContainer)inline;
				}
			}
		}
	}

	private IEnumerable<Hyperlink> FindHyperlinks(BlockCollection blockCollection)
	{
		foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)blockCollection)
		{
			Paragraph paragraph = item;
			foreach (Inline inline in (PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines)
			{
				if (inline is Hyperlink)
				{
					yield return (Hyperlink)inline;
				}
			}
		}
	}

	private IEnumerable<InlineUIContainer> FindImageGrids(BlockCollection blockCollection)
	{
		foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)blockCollection)
		{
			Paragraph paragraph = item;
			foreach (Inline inline in (PresentationFrameworkCollection<Inline>)(object)paragraph.Inlines)
			{
				if (inline is InlineUIContainer && ((InlineUIContainer)inline).Child is AdornerParent adornerParent && adornerParent.AdornedElement is Image)
				{
					yield return (InlineUIContainer)inline;
				}
			}
		}
	}

	private void _richTextBox_Drop(object sender, System.Windows.DragEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "NotDragOver", true);
		if (e.Data == null)
		{
			ReturnFocus();
			return;
		}
		System.Windows.IDataObject data = e.Data;
		if (data == null)
		{
			ReturnFocus();
			return;
		}
		object data2 = data.GetData(System.Windows.DataFormats.FileDrop);
		if (!(data2 is FileInfo[] array))
		{
			ReturnFocus();
			return;
		}
		FileInfo[] array2 = array;
		foreach (FileInfo fileInfo in array2)
		{
			if (fileInfo != null)
			{
				if (fileInfo.Extension.Equals(".txt"))
				{
					ParseTextFile(fileInfo);
					e.Handled = true;
				}
				else if (fileInfo.Extension.Equals(".docx"))
				{
					ParseDocxFile(fileInfo);
					e.Handled = true;
				}
			}
		}
		ReturnFocus();
	}

	private void ParseTextFile(FileInfo file)
	{
		using Stream stream = file.OpenRead();
		string text;
		using (StreamReader streamReader = new StreamReader(stream))
		{
			text = streamReader.ReadToEnd();
		}
		((RichTextBox)_richTextBox).Selection.Text = text;
	}

	private void ParseDocxFile(FileInfo file)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Expected Obj, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected Obj, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		Stream stream = file.OpenRead();
		StreamResourceInfo val = new StreamResourceInfo(stream, (string)null);
		StreamResourceInfo resourceStream = Application.GetResourceStream(val, new Uri("word/document.xml", UriKind.Relative));
		string text;
		using (StreamReader streamReader = new StreamReader(resourceStream.Stream))
		{
			text = streamReader.ReadToEnd();
		}
		XDocument xDocument = XDocument.Parse(text);
		XNamespace xNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
		IEnumerable<XElement> enumerable = from xp in xDocument.Descendants(xNamespace + "p")
			select (xp);
		Paragraph val2 = null;
		Run val3 = null;
		foreach (XElement item in enumerable)
		{
			val2 = new Paragraph();
			IEnumerable<XElement> enumerable2 = from xr in item.Descendants(xNamespace + "r")
				select (xr);
			foreach (XElement item2 in enumerable2)
			{
				val3 = new Run();
				IEnumerable<XElement> enumerable3 = from xt in item2.Descendants()
					select (xt);
				foreach (XElement item3 in enumerable3)
				{
					if (item3.Name == xNamespace + "t")
					{
						val3.Text = item3.Value.ToString();
					}
					else if (item3.Name == xNamespace + "br")
					{
						((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)new LineBreak());
					}
					else if (item3.Name == xNamespace + "color")
					{
						XAttribute xAttribute = item3.Attribute(xNamespace + "val");
						if (xAttribute != null)
						{
							string value = xAttribute.Value;
							((TextElement)val3).Foreground = (Brush)(object)ColorHelper.ConvertHexStringToSolidColorBrush(value);
						}
					}
					else if (item3.Name == xNamespace + "sz")
					{
						XAttribute xAttribute2 = item3.Attribute(xNamespace + "val");
						if (xAttribute2 != null)
						{
							string value2 = xAttribute2.Value;
							if (double.TryParse(value2, out var result))
							{
								((TextElement)val3).FontSize = result;
							}
						}
					}
					else if (item3.Name == xNamespace + "rFonts")
					{
						XAttribute xAttribute3 = item3.Attribute(xNamespace + "ascii");
						if (xAttribute3 != null)
						{
							string value3 = xAttribute3.Value;
							((TextElement)val3).FontFamily = new FontFamily(X3LanguageProvider.GetFontFamilyStringWithFallbacks(value3));
						}
					}
					else if (item3.Name == xNamespace + "b")
					{
						((TextElement)val3).FontWeight = FontWeights.Bold;
					}
					else if (item3.Name == xNamespace + "i")
					{
						((TextElement)val3).FontStyle = FontStyles.Italic;
					}
					else if (item3.Name == xNamespace + "u")
					{
						((Inline)val3).TextDecorations = null;
					}
				}
				((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)(object)val3);
			}
			((PresentationFrameworkCollection<Inline>)(object)val2.Inlines).Add((Inline)new LineBreak());
			((PresentationFrameworkCollection<Block>)(object)((RichTextBox)_richTextBox).Blocks).Add((Block)(object)val2);
			TextPointer start = ((RichTextBox)_richTextBox).Selection.Start;
			TextPointer end = ((RichTextBox)_richTextBox).Selection.End;
			foreach (Inline item4 in (PresentationFrameworkCollection<Inline>)(object)val2.Inlines)
			{
				if (item4 is LineBreak)
				{
					((RichTextBox)_richTextBox).Selection.Select(((TextElement)item4).ElementStart, ((TextElement)item4).ElementEnd);
					((RichTextBox)_richTextBox).Selection.X3Insert((TextElement)new Paragraph());
				}
			}
			((RichTextBox)_richTextBox).Selection.Select(start, end);
		}
	}

	private void _richTextBox_DragEnter(object sender, System.Windows.DragEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "DoDragOver", true);
	}

	private void _richTextBox_DragLeave(object sender, System.Windows.DragEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "NotDragOver", true);
	}

	private void ReturnFocus()
	{
		if (_richTextBox != null)
		{
			((Control)_richTextBox).Focus();
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if (sender is IPage)
		{
			RootAppLostFocus();
		}
		return true;
	}

	private void RootAppLostFocus()
	{
		UpdateSimpleData();
	}

	private void _richTextBox_ControlSPressed(object sender, EventArgs e)
	{
	}

	[DebuggerNonUserCode]
	static SimpleRichTextControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
