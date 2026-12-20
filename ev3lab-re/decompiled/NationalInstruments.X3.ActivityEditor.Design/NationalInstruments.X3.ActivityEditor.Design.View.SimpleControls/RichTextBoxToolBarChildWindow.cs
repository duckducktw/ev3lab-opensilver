using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public sealed partial class RichTextBoxToolBarChildWindow : X3ChildWindow, IWeakEventListener
{
	private bool _visible;

	private bool _editMode;

	private SimpleRichTextControl _parent;

	private DispatcherTimer _updateToolBarTimer;

	private RichTextBox _richTextBox;

	private bool _canReOpen = true;

	private InlineUIContainer _currentlyEditingButtonInlineUIContainer;

	private Hyperlink _currentlyEditingHyperlink;


























	[Import]
	public InternalGuidedHelpAPI ActivityAPI { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public X3LanguageProvider X3LanguageProvider { get; private set; }

	private RichTextBox RichTextBox
	{
		get
		{
			return _richTextBox;
		}
		set
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			if (_richTextBox != value)
			{
				if (_richTextBox != null)
				{
					_richTextBox.SelectionChanged -= _richTextBox_SelectionChanged;
				}
				_richTextBox = value;
				if (_richTextBox != null)
				{
					_richTextBox.SelectionChanged += _richTextBox_SelectionChanged;
				}
			}
		}
	}

	public override ModalityState ModalityState => ModalityState.None;

	private void _richTextBox_SelectionChanged(object sender, RoutedEventArgs e)
	{
		if (_updateToolBarTimer != null && !_updateToolBarTimer.IsEnabled)
		{
			_updateToolBarTimer.Start();
		}
	}

	public RichTextBoxToolBarChildWindow()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		((Control)this).IsTabStop = false;
		InitializeComponent();
		Title = NationalInstruments.X3.Localization.ActivityEditor.RTBToolbarTitle;
		_rtbButtonAddingControl.NewButtonCreatedEvent += _richTextButtonAddingControl_NewButtonCreatedEvent;
		((FrameworkElement)this).Loaded += RichTextBoxToolBarChildWindow_FirstLoaded;
		((UIElement)this).GotFocus += RichTextBoxToolBarChildWindow_GotFocus;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((Control)CloseButton).IsTabStop = false;
	}

	private void RichTextBoxToolBarChildWindow_GotFocus(object sender, RoutedEventArgs e)
	{
		object focusedElement = FocusManager.GetFocusedElement();
		FrameworkElement val = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
		if ((val == null || (from a in VisualTreeWalker.GetVisualAncestors(val)
			where a is RichTextButtonAddingControl
			select a).FirstOrDefault() == null) && (val == null || (from a in VisualTreeWalker.GetVisualAncestors(val)
			where a is ComboBox
			select a).FirstOrDefault() == null || (from a in VisualTreeWalker.GetVisualAncestors(val)
			where (object)a == this
			select a).FirstOrDefault() == null))
		{
			((Control)_richTextBox).Focus();
		}
	}

	private void RichTextBoxToolBarChildWindow_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RichTextBoxToolBarChildWindow_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			DispatcherTimer val = new DispatcherTimer();
			val.Interval = new TimeSpan(0, 0, 0, 0, 150);
			_updateToolBarTimer = val;
			_updateToolBarTimer.Tick += _updateToolBarTimer_Tick;
			PropertyChangedEventManager.AddListener(DocumentManager, this, "ActiveProject");
		}
	}

	private void _updateToolBarTimer_Tick(object sender, EventArgs e)
	{
		_updateToolBarTimer.Stop();
		if (RichTextBox != null)
		{
			UpdateToolBar();
		}
	}

	public void ShowAndInitWindow(SimpleRichTextControl parent, RichTextBox rtb, bool editMode, X3LanguageProvider x3LanguageProvider)
	{
		if (_canReOpen)
		{
			X3LanguageProvider = x3LanguageProvider;
			_editMode = editMode;
			if (rtb != null && !_visible)
			{
				_visible = true;
				HideToolBars();
				GoToState(editMode);
				_parent = parent;
				RichTextBox = rtb;
				UpdateToolBar();
				Show();
				((Control)RichTextBox).Focus();
			}
		}
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	private void UpdateToolBar()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_00dd: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Invalid comparison between Unknown and I4
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Invalid comparison between Unknown and I4
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Invalid comparison between Unknown and I4
		FontState fontState = null;
		TextAlignment? val = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		if (RichTextBox.Selection == null || string.IsNullOrEmpty(RichTextBox.Xaml))
		{
			fontState = FontState.CreateFontState(X3LanguageProvider, RichTextBox);
		}
		else
		{
			TextSelection selection = RichTextBox.Selection;
			TextPointer start = selection.Start;
			TextPointer end = selection.End;
			if (start.Parent == end.Parent && (start.Parent is Run || start.Parent is Hyperlink))
			{
				Inline val2 = (Inline)start.Parent;
				Run inline = ((val2 is Run) ? ((Run)val2) : ((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)(Hyperlink)val2).Inlines)[0]));
				fontState = FontState.CreateFontState(X3LanguageProvider, (Inline)(object)inline);
				foreach (Paragraph item in (PresentationFrameworkCollection<Block>)(object)RichTextBox.Blocks)
				{
					Paragraph val3 = item;
					if (start.CompareTo(((TextElement)val3).ContentStart) >= 0 && end.CompareTo(((TextElement)val3).ContentEnd) <= 0)
					{
						val = ((Block)val3).TextAlignment;
						break;
					}
				}
			}
			else
			{
				foreach (Paragraph item2 in (PresentationFrameworkCollection<Block>)(object)RichTextBox.Blocks)
				{
					Paragraph val4 = item2;
					if (start.CompareTo(((TextElement)val4).ContentEnd) > 0)
					{
						continue;
					}
					if (end.CompareTo(((TextElement)val4).ContentStart) < 0)
					{
						break;
					}
					if ((start.CompareTo(((TextElement)val4).ContentStart) >= 0 && start.CompareTo(((TextElement)val4).ContentEnd) <= 0) || (end.CompareTo(((TextElement)val4).ContentStart) >= 0 && end.CompareTo(((TextElement)val4).ContentEnd) <= 0) || (start.CompareTo(((TextElement)val4).ContentStart) < 0 && end.CompareTo(((TextElement)val4).ContentEnd) > 0))
					{
						if (!val.HasValue)
						{
							val = ((Block)val4).TextAlignment;
						}
						if (val != (TextAlignment?)((Block)val4).TextAlignment)
						{
							flag = true;
						}
					}
					foreach (Inline item3 in (PresentationFrameworkCollection<Inline>)(object)val4.Inlines)
					{
						if (!(item3 is Run) && !(item3 is Hyperlink))
						{
							continue;
						}
						Run inline2 = ((item3 is Run) ? ((Run)item3) : ((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)(Hyperlink)item3).Inlines)[0]));
						if ((((TextElement)item3).ContentStart.CompareTo(start) >= 0 && ((TextElement)item3).ContentEnd.CompareTo(end) <= 0) || (object)start.Parent == item3 || (object)end.Parent == item3)
						{
							FontState fontState2 = FontState.CreateFontState(X3LanguageProvider, (Inline)(object)inline2);
							if (fontState == null)
							{
								fontState = fontState2;
							}
							else if (fontState != fontState2)
							{
								flag2 = flag2 || fontState.FontSize != fontState2.FontSize;
								flag3 = flag3 || X3LanguageProvider.GetPrimaryFontFamilyString(fontState.FontFamilySource) != X3LanguageProvider.GetPrimaryFontFamilyString(fontState2.FontFamilySource);
								flag4 = flag4 || fontState.Foreground != fontState2.Foreground;
								flag5 = flag5 || fontState.Bold != fontState2.Bold;
								flag6 = flag6 || fontState.Italic != fontState2.Italic;
								flag7 = flag7 || fontState.Underline != fontState2.Underline;
							}
						}
						if ((object)end.Parent == item3)
						{
							break;
						}
					}
				}
			}
		}
		if (!(fontState != null))
		{
			return;
		}
		string primaryFontFamilyString = X3LanguageProvider.GetPrimaryFontFamilyString(fontState.FontFamilySource);
		SetComboBox(_fontSizeComboBoxEdit, fontState.FontSize.ToString(CultureInfo.InvariantCulture), flag2);
		SetComboBox(_fontSizeComboBoxView, fontState.FontSize.ToString(CultureInfo.InvariantCulture), flag2);
		SetComboBox(_fontFamilyComboBoxEdit, primaryFontFamilyString, flag3);
		SetComboBox(_fontFamilyComboBoxView, primaryFontFamilyString, flag3);
		SetComboBox(_fontColorComboBoxEdit, fontState.Foreground, flag4);
		SetComboBox(_fontColorComboBoxView, fontState.Foreground, flag4);
		if (!flag5 && fontState.Bold)
		{
			((ToggleButton)_toggleButtonBoldEdit).IsChecked = true;
			((ToggleButton)_toggleButtonBoldView).IsChecked = true;
		}
		else
		{
			((ToggleButton)_toggleButtonBoldEdit).IsChecked = false;
			((ToggleButton)_toggleButtonBoldView).IsChecked = false;
		}
		if (!flag6 && fontState.Italic)
		{
			((ToggleButton)_toggleButtonItalicEdit).IsChecked = true;
			((ToggleButton)_toggleButtonItalicView).IsChecked = true;
		}
		else
		{
			((ToggleButton)_toggleButtonItalicEdit).IsChecked = false;
			((ToggleButton)_toggleButtonItalicView).IsChecked = false;
		}
		if (!flag7 && fontState.Underline)
		{
			((ToggleButton)_toggleButtonUnderlineEdit).IsChecked = true;
			((ToggleButton)_toggleButtonUnderlineView).IsChecked = true;
		}
		else
		{
			((ToggleButton)_toggleButtonUnderlineEdit).IsChecked = false;
			((ToggleButton)_toggleButtonUnderlineView).IsChecked = false;
		}
		UncheckAllAlignmentButtons();
		if (flag)
		{
			return;
		}
		if ((int?)val == 1)
		{
			((ToggleButton)_buttonAlignLeftEdit).IsChecked = true;
			((ToggleButton)_buttonAlignLeftView).IsChecked = true;
			return;
		}
		TextAlignment? val5 = val;
		if ((int)val5.GetValueOrDefault() == 0 && val5.HasValue)
		{
			((ToggleButton)_buttonAlignCenterEdit).IsChecked = true;
			((ToggleButton)_buttonAlignCenterView).IsChecked = true;
		}
		else if ((int?)val == 2)
		{
			((ToggleButton)_buttonAlignRightEdit).IsChecked = true;
			((ToggleButton)_buttonAlignRightView).IsChecked = true;
		}
		else if ((int?)val == 3)
		{
			((ToggleButton)_buttonAlignJustifyEdit).IsChecked = true;
			((ToggleButton)_buttonAlignJustifyView).IsChecked = true;
		}
	}

	private void UncheckAllAlignmentButtons()
	{
		((ToggleButton)_buttonAlignLeftEdit).IsChecked = false;
		((ToggleButton)_buttonAlignLeftView).IsChecked = false;
		((ToggleButton)_buttonAlignCenterEdit).IsChecked = false;
		((ToggleButton)_buttonAlignCenterView).IsChecked = false;
		((ToggleButton)_buttonAlignRightEdit).IsChecked = false;
		((ToggleButton)_buttonAlignRightView).IsChecked = false;
		((ToggleButton)_buttonAlignJustifyEdit).IsChecked = false;
		((ToggleButton)_buttonAlignJustifyView).IsChecked = false;
	}

	private void SetComboBox(ComboBox comboBox, string itemToSelect, bool multipleSelected)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		if (multipleSelected)
		{
			((Selector)comboBox).SelectedItem = null;
			return;
		}
		foreach (ComboBoxItem item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)comboBox).Items)
		{
			ComboBoxItem val = item;
			if (itemToSelect == (string)((FrameworkElement)val).Tag)
			{
				((Selector)comboBox).SelectedItem = val;
			}
		}
	}

	private void GoToState(bool editMode)
	{
		HideToolBars();
		if (editMode)
		{
			((UIElement)_editToolBar).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_viewToolBar).Visibility = (Visibility)0;
		}
	}

	protected override void OnReallyClosed()
	{
		_visible = false;
		ShowToolBar();
		CloseAllAddingControls();
		base.OnReallyClosed();
	}

	private void Fonts_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		if (RichTextBox != null && ((Selector)(ComboBox)sender).SelectedItem != null)
		{
			object selectedItem = ((Selector)(ComboBox)sender).SelectedItem;
			string primaryFontFamilyString = ((FrameworkElement)((selectedItem is ComboBoxItem) ? selectedItem : null)).Tag.ToString();
			RichTextBox.Selection.ApplyPropertyValue(Inline.FontFamilyProperty, (object)new FontFamily(X3LanguageProvider.GetFontFamilyStringWithFallbacks(primaryFontFamilyString)));
		}
		ReturnFocus();
	}

	private void FontSizes_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (RichTextBox != null && ((Selector)(ComboBox)sender).SelectedItem != null)
		{
			TextSelection selection = RichTextBox.Selection;
			DependencyProperty fontSizeProperty = Inline.FontSizeProperty;
			object selectedItem = ((Selector)(ComboBox)sender).SelectedItem;
			selection.ApplyPropertyValue(fontSizeProperty, (object)double.Parse(((FrameworkElement)((selectedItem is ComboBoxItem) ? selectedItem : null)).Tag.ToString(), CultureInfo.InvariantCulture));
		}
		ReturnFocus();
	}

	private void FontColors_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (RichTextBox != null && ((Selector)(ComboBox)sender).SelectedItem != null)
		{
			object selectedItem = ((Selector)(ComboBox)sender).SelectedItem;
			string hexColor = ((FrameworkElement)((selectedItem is ComboBoxItem) ? selectedItem : null)).Tag.ToString();
			SolidColorBrush val = ColorHelper.ConvertHexStringToSolidColorBrush(hexColor);
			RichTextBox.Selection.ApplyPropertyValue(Inline.ForegroundProperty, (object)val);
		}
		ReturnFocus();
	}

	private void ButtonBold_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ToggleButton val = (ToggleButton)sender;
		if (val.IsChecked.Value)
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.FontWeightProperty, (object)FontWeights.Bold);
		}
		else
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.FontWeightProperty, (object)FontWeights.Normal);
		}
		ReturnFocus();
	}

	private void ButtonItalic_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ToggleButton val = (ToggleButton)sender;
		if (val.IsChecked.Value)
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.FontStyleProperty, (object)FontStyles.Italic);
		}
		else
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.FontStyleProperty, (object)FontStyles.Normal);
		}
		ReturnFocus();
	}

	private void ButtonUnderline_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ToggleButton val = (ToggleButton)sender;
		if (val.IsChecked.Value)
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, (object)null);
		}
		else
		{
			RichTextBox.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, (object)null);
		}
		ReturnFocus();
	}

	private void ButtonAlignLeft_Click(object sender, RoutedEventArgs e)
	{
		UncheckAllAlignmentButtons();
		((ToggleButton)_buttonAlignLeftEdit).IsChecked = true;
		((ToggleButton)_buttonAlignLeftView).IsChecked = true;
		RichTextBox.Selection.ApplyPropertyValue(Block.TextAlignmentProperty, (object)(TextAlignment)1);
		ReturnFocus();
	}

	private void ButtonAlignCenter_Click(object sender, RoutedEventArgs e)
	{
		UncheckAllAlignmentButtons();
		((ToggleButton)_buttonAlignCenterEdit).IsChecked = true;
		((ToggleButton)_buttonAlignCenterView).IsChecked = true;
		RichTextBox.Selection.ApplyPropertyValue(Block.TextAlignmentProperty, (object)(TextAlignment)0);
		ReturnFocus();
	}

	private void ButtonAlignRight_Click(object sender, RoutedEventArgs e)
	{
		UncheckAllAlignmentButtons();
		((ToggleButton)_buttonAlignRightEdit).IsChecked = true;
		((ToggleButton)_buttonAlignRightView).IsChecked = true;
		RichTextBox.Selection.ApplyPropertyValue(Block.TextAlignmentProperty, (object)(TextAlignment)2);
		ReturnFocus();
	}

	private void ButtonJustify_Click(object sender, RoutedEventArgs e)
	{
		UncheckAllAlignmentButtons();
		((ToggleButton)_buttonAlignJustifyEdit).IsChecked = true;
		((ToggleButton)_buttonAlignJustifyView).IsChecked = true;
		RichTextBox.Selection.ApplyPropertyValue(Block.TextAlignmentProperty, (object)(TextAlignment)3);
		ReturnFocus();
	}

	private void ShowToolBar()
	{
		GoToState(_editMode);
	}

	private void HideToolBars()
	{
		((UIElement)_editToolBar).Visibility = (Visibility)1;
		((UIElement)_viewToolBar).Visibility = (Visibility)1;
	}

	private void CloseAllAddingControls()
	{
		((UIElement)_rtbButtonAddingControl).Visibility = (Visibility)1;
		_currentlyEditingButtonInlineUIContainer = null;
		_currentlyEditingHyperlink = null;
	}

	private void AddActionButton_Click(object sender, RoutedEventArgs e)
	{
		HideToolBars();
		CloseAllAddingControls();
		_rtbButtonAddingControl.ShowAndInit(_parent);
	}

	private void _richTextButtonAddingControl_NewButtonCreatedEvent(object sender, NewButtonCreatedEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected Obj, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected Obj, but got Unknown
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
		if (!e.Canceled)
		{
			if (_currentlyEditingButtonInlineUIContainer != null)
			{
				Button val = (Button)((AdornerParent)(object)_currentlyEditingButtonInlineUIContainer.Child).AdornedElement;
				if (e.RTBButtonType == RTBButtonType.Hyperlink)
				{
					RichTextBox.Selection.Select(((TextElement)_currentlyEditingButtonInlineUIContainer).ElementStart, ((TextElement)_currentlyEditingButtonInlineUIContainer).ElementEnd);
					CreateAndAddHyperlink(e.Text, e.Action);
				}
				else if (e.RTBButtonType == RTBButtonType.TextButton && !(((ContentControl)val).Content is string))
				{
					RichTextBox.Selection.Select(((TextElement)_currentlyEditingButtonInlineUIContainer).ElementStart, ((TextElement)_currentlyEditingButtonInlineUIContainer).ElementEnd);
					CreateAndAddInlineUIButton(e.Text, e.FontSize, e.Action);
				}
				else if (e.RTBButtonType == RTBButtonType.ImageButton && ((ContentControl)val).Content is string)
				{
					RichTextBox.Selection.Select(((TextElement)_currentlyEditingButtonInlineUIContainer).ElementStart, ((TextElement)_currentlyEditingButtonInlineUIContainer).ElementEnd);
					CreateAndAddInlineUIButtonImage(e.ImageFileName, e.ScrollOverImageFileName, e.Action);
				}
				else if (e.RTBButtonType == RTBButtonType.TextButton)
				{
					((ContentControl)val).Content = e.Text;
					((Control)val).FontSize = e.FontSize;
					((FrameworkElement)val).Tag = e.Action;
				}
				else if (e.RTBButtonType == RTBButtonType.ImageButton)
				{
					Image val2;
					if (e.ImageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(e.ImageFileName))
					{
						byte[] fileData = mediaDictionary.GetFileData(e.ImageFileName);
						if (fileData == null)
						{
							val2 = ImageHelper.MakeImageNotFoundImage();
						}
						else
						{
							val2 = new Image();
							BitmapImage val3 = (BitmapImage)(object)(val2.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData));
							((FrameworkElement)val2).Width = ((BitmapSource)val3).PixelWidth;
							((FrameworkElement)val2).Height = ((BitmapSource)val3).PixelHeight;
							((FrameworkElement)val2).Tag = e.ImageFileName;
						}
					}
					else
					{
						val2 = ImageHelper.MakeImageNotFoundImage();
					}
					((FrameworkElement)val).Width = ((FrameworkElement)val2).Width + 6.0;
					((FrameworkElement)val).Height = ((FrameworkElement)val2).Height + 6.0;
					Image val5 = null;
					if (e.ScrollOverImageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(e.ScrollOverImageFileName))
					{
						byte[] fileData2 = mediaDictionary.GetFileData(e.ScrollOverImageFileName);
						if (fileData2 != null)
						{
							BitmapImage val6 = ImageHelper.BitmapImageFromByteArray(fileData2);
							val5 = new Image();
							val5.Source = (ImageSource)(object)val6;
							((FrameworkElement)val5).Width = ((BitmapSource)val6).PixelWidth;
							((FrameworkElement)val5).Height = ((BitmapSource)val6).PixelHeight;
							((FrameworkElement)val5).Tag = e.ScrollOverImageFileName;
						}
					}
					ScrollOverControl content = new ScrollOverControl((FrameworkElement)(object)val2, (FrameworkElement)(object)val5);
					((ContentControl)val).Content = content;
					((FrameworkElement)val).Tag = e.Action;
				}
			}
			else if (_currentlyEditingHyperlink != null)
			{
				if (e.RTBButtonType == RTBButtonType.Hyperlink)
				{
					_currentlyEditingHyperlink.CommandParameter = e.Action;
					Run val7 = (Run)((PresentationFrameworkCollection<Inline>)(object)((Span)_currentlyEditingHyperlink).Inlines)[0];
					val7.Text = e.Text;
				}
				else if (e.RTBButtonType == RTBButtonType.TextButton)
				{
					RichTextBox.Selection.Select(((TextElement)_currentlyEditingHyperlink).ElementStart, ((TextElement)_currentlyEditingHyperlink).ElementEnd);
					CreateAndAddInlineUIButton(e.Text, e.FontSize, e.Action);
				}
				else if (e.RTBButtonType == RTBButtonType.ImageButton)
				{
					RichTextBox.Selection.Select(((TextElement)_currentlyEditingHyperlink).ElementStart, ((TextElement)_currentlyEditingHyperlink).ElementEnd);
					CreateAndAddInlineUIButtonImage(e.ImageFileName, e.ScrollOverImageFileName, e.Action);
				}
			}
			else if (e.RTBButtonType == RTBButtonType.Hyperlink)
			{
				CreateAndAddHyperlink(e.Text, e.Action);
			}
			else if (e.RTBButtonType == RTBButtonType.TextButton)
			{
				CreateAndAddInlineUIButton(e.Text, e.FontSize, e.Action);
			}
			else if (e.RTBButtonType == RTBButtonType.ImageButton)
			{
				CreateAndAddInlineUIButtonImage(e.ImageFileName, e.ScrollOverImageFileName, e.Action);
			}
			GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)_richTextBox);
		}
		ShowToolBar();
		CloseAllAddingControls();
		ReturnFocus();
	}

	internal void EditButton(InlineUIContainer buttonInlineUIContainer)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		HideToolBars();
		CloseAllAddingControls();
		_rtbButtonAddingControl.Initialize(_parent);
		_currentlyEditingButtonInlineUIContainer = buttonInlineUIContainer;
		_rtbButtonAddingControl.SetupInputs((object)(Button)((AdornerParent)(object)buttonInlineUIContainer.Child).AdornedElement);
		_rtbButtonAddingControl.Show();
	}

	internal void EditHyperlink(Hyperlink hyperlink)
	{
		HideToolBars();
		CloseAllAddingControls();
		_rtbButtonAddingControl.Initialize(_parent);
		_currentlyEditingHyperlink = hyperlink;
		_rtbButtonAddingControl.SetupInputs(hyperlink);
		_rtbButtonAddingControl.Show();
	}

	private void CreateAndAddInlineUIButtonImage(string imageFileName, string scrollOverImageFileName, string buttonCommand)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
		Button val = new Button();
		((FrameworkElement)val).Tag = buttonCommand;
		Button val2 = val;
		Image val3;
		if (imageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(imageFileName))
		{
			val3 = new Image();
			byte[] fileData = mediaDictionary.GetFileData(imageFileName);
			if (fileData == null)
			{
				val3 = ImageHelper.MakeImageNotFoundImage();
			}
			else
			{
				BitmapImage val4 = (BitmapImage)(object)(val3.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData));
				((FrameworkElement)val3).Tag = imageFileName;
				if ((int)RichTextBox.TextWrapping == 2)
				{
					Size val6 = ImageHelper.EnsureMaxSize(((BitmapSource)val4).PixelWidth, ((BitmapSource)val4).PixelHeight, ((FrameworkElement)RichTextBox).ActualWidth - 24.0 - 6.0, double.PositiveInfinity);
					((FrameworkElement)val3).Width = val6.Width;
					((FrameworkElement)val3).Height = val6.Height;
				}
				else
				{
					((FrameworkElement)val3).Width = ((BitmapSource)val4).PixelWidth;
					((FrameworkElement)val3).Height = ((BitmapSource)val4).PixelHeight;
				}
			}
		}
		else
		{
			val3 = ImageHelper.MakeImageNotFoundImage();
		}
		Image val7 = null;
		if (scrollOverImageFileName != null)
		{
			if (mediaDictionary.FileKeyDictionary.ContainsKey(scrollOverImageFileName))
			{
				byte[] fileData2 = mediaDictionary.GetFileData(scrollOverImageFileName);
				if (fileData2 != null)
				{
					BitmapImage val8 = ImageHelper.BitmapImageFromByteArray(fileData2);
					if (val8 != null)
					{
						val7 = new Image();
						val7.Source = (ImageSource)(object)val8;
						((FrameworkElement)val7).Tag = scrollOverImageFileName;
						Size val9 = ImageHelper.StretchToFitRetainRatio(((BitmapSource)val8).PixelWidth, ((BitmapSource)val8).PixelHeight, ((FrameworkElement)val3).Width, ((FrameworkElement)val3).Height);
						((FrameworkElement)val7).Width = val9.Width;
						((FrameworkElement)val7).Height = val9.Height;
					}
					else
					{
						val3 = ImageHelper.MakeImageNotFoundImage();
					}
				}
				else
				{
					val3 = ImageHelper.MakeImageNotFoundImage();
				}
			}
			else
			{
				val3 = ImageHelper.MakeImageNotFoundImage();
			}
		}
		((FrameworkElement)val2).Width = ((FrameworkElement)val3).Width + 6.0;
		((FrameworkElement)val2).Height = ((FrameworkElement)val3).Height + 6.0;
		((ContentControl)val2).Content = new ScrollOverControl((FrameworkElement)(object)val3, (FrameworkElement)(object)val7);
		((ButtonBase)val2).Click += _parent.RichTextBoxInlineButton_Click;
		InlineUIContainer element = RichTextBoxHelper.MakeInlineUIContainerAdorner((FrameworkElement)(object)val2);
		RichTextBox.Selection.X3Insert((TextElement)(object)element);
		ReturnFocus();
		ShowToolBar();
		CloseAllAddingControls();
	}

	private void CreateAndAddInlineUIButton(string buttonText, int fontSize, string buttonCommand)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		Button val = new Button();
		((ContentControl)val).Content = buttonText;
		((Control)val).FontSize = fontSize;
		((FrameworkElement)val).Tag = buttonCommand;
		Button val2 = val;
		((ButtonBase)val2).Click += _parent.RichTextBoxInlineButton_Click;
		InlineUIContainer element = RichTextBoxHelper.MakeInlineUIContainerAdorner((FrameworkElement)(object)val2);
		RichTextBox.Selection.X3Insert((TextElement)(object)element);
		ReturnFocus();
		ShowToolBar();
		CloseAllAddingControls();
	}

	private void CreateAndAddHyperlink(string text, string command)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(command))
		{
			Hyperlink val = new Hyperlink();
			Run val2 = new Run();
			val2.Text = text;
			((PresentationFrameworkCollection<Inline>)(object)((Span)val).Inlines).Add((Inline)(object)val2);
			val.CommandParameter = command;
			DependencyObject parent = RichTextBox.Selection.Start.Parent;
			Run val3 = (Run)(object)((parent is Run) ? parent : null);
			if (val3 != null && RichTextBox.Selection.Start.Parent == RichTextBox.Selection.End.Parent && ((TextElement)val3).ElementStart.Parent is Hyperlink)
			{
				Hyperlink val4 = (Hyperlink)((TextElement)val3).ElementStart.Parent;
				Hyperlink val5 = val4.MakeCopy();
				_ = RichTextBox.Selection.Start;
				TextPointer end = RichTextBox.Selection.End;
				RichTextBox.Selection.Select(((TextElement)val3).ContentStart, end);
				string text2 = RichTextBox.Selection.Text;
				RichTextBox.Selection.Select(end, ((TextElement)val3).ContentEnd);
				string text3 = RichTextBox.Selection.Text;
				((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val4).Inlines)[0]).Text = text2;
				((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val5).Inlines)[0]).Text = text3;
				RichTextBox.Selection.Select(((TextElement)val4).ElementEnd, ((TextElement)val4).ElementEnd);
				RichTextBox.Selection.X3Insert((TextElement)(object)val5);
				RichTextBox.Selection.Select(((TextElement)val4).ElementEnd, ((TextElement)val5).ElementStart);
			}
			RichTextBox.Selection.X3Insert((TextElement)(object)val);
		}
	}

	public void AddImageButton_Click(object sender, RoutedEventArgs e)
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Image, (string[] array) =>
			{
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Invalid comparison between Unknown and I4
				if (array.Length > 0)
				{
					string text = array[0];
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
					string imageFileName = mediaDictionary.AddPath(Path.GetFileName(text), text);
					InlineUIContainer element = RichTextBoxHelper.CreateImageUIContainer(imageFileName, mediaDictionary, (int)RichTextBox.TextWrapping == 1, ((FrameworkElement)RichTextBox).ActualWidth);
					RichTextBox.Selection.X3Insert((TextElement)(object)element);
					GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)_richTextBox);
				}
				ReturnFocus();
			});
			diskFileChildWindow.Show();
			return;
		}
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.Image;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (!result)
				{
					return;
				}
				using FileStream fileStream = ofd.File.OpenRead();
				using MemoryStream memoryStream = new MemoryStream();
				fileStream.CopyTo(memoryStream);
				byte[] data = memoryStream.ToArray();
				VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
				{
					MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
					ReturnFocus();
				}, (byte[] newData) =>
				{
					//IL_003b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0041: Invalid comparison between Unknown and I4
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
					string imageFileName = mediaDictionary.AddFile(ofd.File.Name, newData);
					InlineUIContainer element = RichTextBoxHelper.CreateImageUIContainer(imageFileName, mediaDictionary, (int)RichTextBox.TextWrapping == 1, ((FrameworkElement)RichTextBox).ActualWidth);
					RichTextBox.Selection.X3Insert((TextElement)(object)element);
					GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)_richTextBox);
					ReturnFocus();
				});
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Image File in the Activity Editor > SimpleImageControl" + ex);
			}
			ReturnFocus();
		});
	}

	public void AddBulletsButton_Click(object sender, RoutedEventArgs e)
	{
		RichTextBoxBulleting.AddOrRemoveBullets(RichTextBox, BulletType.SmallFilledCircle, X3LanguageProvider);
	}

	public void AddNumberingButton_Click(object sender, RoutedEventArgs e)
	{
		RichTextBoxBulleting.AddOrRemoveBullets(RichTextBox, BulletType.Numbers, X3LanguageProvider);
	}

	private void ReturnFocus()
	{
		if (RichTextBox != null)
		{
			((Control)RichTextBox).Focus();
		}
	}

	private void _comboBox_DropDownClosed(object sender, EventArgs e)
	{
		ReturnFocus();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && ((PropertyChangedEventArgs)e).PropertyName == "ActiveProject")
		{
			_canReOpen = false;
			Close();
		}
		return true;
	}

}
