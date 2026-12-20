using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class RichTextButtonAddingControl : UserControl, IPartImportsSatisfiedNotification
{
	private string _tempImageFileName;

	private string _tempScrollOverImageFileName;

	private object _buttonOrHyperlink;

	private bool _importsSatisfied;

	private bool _loaded;

	private bool _setupInputs;

	private SimpleRichTextControl _parent;





























	[ImportMany]
	public IEnumerable<IRichTextButton> RichTextButtons { get; set; }

	[Import]
	public ContextHelpFramework ContextHelpFramework { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public event EventHandler<NewButtonCreatedEventArgs> NewButtonCreatedEvent;

	public RichTextButtonAddingControl()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		InitializeComponent();
		CollaspeAll();
		((FrameworkElement)this).Loaded += RichTextButtonAddingControl_FirstLoaded;
		((UIElement)_textBoxButtonText).KeyDown += _textBox_KeyDown;
		((UIElement)_textBoxArg1).KeyDown += _textBox_KeyDown;
		((UIElement)_textBoxArg2).KeyDown += _textBox_KeyDown;
		_textBoxButtonText.TextChanged += _textBox_TextChanged;
		((TextBox)_textBoxArg1).TextChanged += _textBox_TextChanged;
		((TextBox)_textBoxArg2).TextChanged += _textBox_TextChanged;
		((Selector)_comboBoxArg1).SelectionChanged += _comboBoxArg1_SelectionChanged;
	}

	public void OnImportsSatisfied()
	{
		_importsSatisfied = true;
		SetupInputs();
	}

	private void RichTextButtonAddingControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RichTextButtonAddingControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((ItemsControl)_buttonTypesComboBox).ItemsSource = RichTextButtons;
			((Selector)_buttonTypesComboBox).SelectedIndex = 0;
			_loaded = true;
			SetupInputs();
		}
	}

	internal void Initialize(SimpleRichTextControl parent)
	{
		_parent = parent;
		((Selector)_buttonTypesComboBox).SelectedIndex = 0;
	}

	internal void ShowAndInit(SimpleRichTextControl parent)
	{
		Initialize(parent);
		((ToggleButton)_textRadioButton).IsChecked = true;
		ShowTextInputs();
		((UIElement)this).Visibility = (Visibility)0;
	}

	internal void Show()
	{
		((UIElement)this).Visibility = (Visibility)0;
	}

	public void SetupInputs(object buttonOrHyperlink)
	{
		_buttonOrHyperlink = buttonOrHyperlink;
		SetupInputs();
	}

	private void SetupInputs()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Expected Obj, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		if (_setupInputs || _buttonOrHyperlink == null || !_importsSatisfied || !_loaded)
		{
			return;
		}
		_setupInputs = true;
		X3Log.DebugLog.Assert(_buttonOrHyperlink is Button || _buttonOrHyperlink is Hyperlink, "Warning: buttonOrHyperlink not a button or hyperlink. " + _buttonOrHyperlink.ToString());
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
		string[] array = null;
		if (_buttonOrHyperlink is Button)
		{
			Button val = (Button)_buttonOrHyperlink;
			array = ((string)((FrameworkElement)val).Tag).SplitWithEscape(':', '\\');
		}
		else
		{
			Hyperlink val2 = (Hyperlink)_buttonOrHyperlink;
			if (val2.CommandParameter is string)
			{
				array = ((string)val2.CommandParameter).SplitWithEscape(':', '\\');
			}
		}
		if (array != null && array.Length > 0)
		{
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_buttonTypesComboBox).Items).Count; i++)
			{
				if (((IRichTextButton)((PresentationFrameworkCollection<object>)(object)((ItemsControl)_buttonTypesComboBox).Items)[i]).BaseTag == array[0])
				{
					((Selector)_buttonTypesComboBox).SelectedIndex = i;
					break;
				}
			}
		}
		if (array != null && array.Length > 1)
		{
			IRichTextButton richTextButton = (IRichTextButton)((Selector)_buttonTypesComboBox).SelectedItem;
			if (richTextButton is IArgumentChoices)
			{
				((Selector)_comboBoxArg1).SelectedIndex = -1;
				foreach (object item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_comboBoxArg1).Items)
				{
					if (((ArgumentChoice)item).Key == array[1])
					{
						((Selector)_comboBoxArg1).SelectedItem = item;
						break;
					}
				}
			}
			else
			{
				((TextBox)_textBoxArg1).Text = array[1];
			}
		}
		if (array != null && array.Length > 2)
		{
			((TextBox)_textBoxArg2).Text = array[2];
		}
		if (_buttonOrHyperlink is Button)
		{
			Button val3 = (Button)_buttonOrHyperlink;
			if (!(((FrameworkElement)val3).Tag is string))
			{
				return;
			}
			if (((ContentControl)val3).Content is string)
			{
				((ToggleButton)_textButtonRadioButton).IsChecked = true;
				ShowTextButtonInputs();
				_textBoxButtonText.Text = (string)((ContentControl)val3).Content;
				foreach (object item2 in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_fontSizeCombo).Items)
				{
					int num = int.Parse((string)((FrameworkElement)(ComboBoxItem)item2).Tag, CultureInfo.InvariantCulture);
					if ((double)num == ((Control)val3).FontSize)
					{
						((Selector)_fontSizeCombo).SelectedItem = item2;
						break;
					}
				}
			}
			else if (((ContentControl)val3).Content is ScrollOverControl)
			{
				((ToggleButton)_imageRadioButton).IsChecked = true;
				ShowImageButtonInputs();
				ScrollOverControl scrollOverControl = (ScrollOverControl)((ContentControl)val3).Content;
				if (scrollOverControl.MainUIElement != null)
				{
					_tempImageFileName = ((FrameworkElement)(Image)scrollOverControl.MainUIElement).Tag as string;
					if (_tempImageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(_tempImageFileName))
					{
						byte[] fileData = mediaDictionary.GetFileData(_tempImageFileName);
						if (fileData != null)
						{
							_imagePreview.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData);
						}
					}
				}
				if (scrollOverControl.ScrollOverUIElement != null)
				{
					_tempScrollOverImageFileName = ((FrameworkElement)(Image)scrollOverControl.ScrollOverUIElement).Tag as string;
					if (_tempScrollOverImageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(_tempScrollOverImageFileName))
					{
						byte[] fileData2 = mediaDictionary.GetFileData(_tempScrollOverImageFileName);
						if (fileData2 != null)
						{
							_imageScrollOverPreview.Source = (ImageSource)(object)ImageHelper.BitmapImageFromByteArray(fileData2);
						}
					}
				}
			}
			array = ((string)((FrameworkElement)val3).Tag).SplitWithEscape(':', '\\');
		}
		else
		{
			Hyperlink val4 = (Hyperlink)_buttonOrHyperlink;
			if (!(val4.CommandParameter is string))
			{
				return;
			}
			if (((Span)val4).Inlines != null && ((PresentationFrameworkCollection<Inline>)(object)((Span)val4).Inlines).Count > 0 && ((PresentationFrameworkCollection<Inline>)(object)((Span)val4).Inlines)[0] is Run)
			{
				((ToggleButton)_textRadioButton).IsChecked = true;
				ShowTextInputs();
				_textBoxButtonText.Text = ((Run)((PresentationFrameworkCollection<Inline>)(object)((Span)val4).Inlines)[0]).Text;
			}
			if (val4.CommandParameter is string)
			{
				array = ((string)val4.CommandParameter).SplitWithEscape(':', '\\');
			}
		}
		_buttonOrHyperlink = null;
		UpdateIsDoneEnabled();
	}

	private void _buttonTypesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 1)
		{
			return;
		}
		IRichTextButton richTextButton = (IRichTextButton)e.AddedItems[0];
		_textBoxButtonText.Text = richTextButton.DefaultText;
		((TextBox)_textBoxArg1).Text = string.Empty;
		((TextBox)_textBoxArg2).Text = string.Empty;
		((ItemsControl)_comboBoxArg1).ItemsSource = null;
		((ItemsControl)_comboBoxArg2).ItemsSource = null;
		CollaspeAll();
		if (((ToggleButton)_textRadioButton).IsChecked.HasValue && ((ToggleButton)_textRadioButton).IsChecked.Value)
		{
			ShowTextInputs();
		}
		if (((ToggleButton)_textButtonRadioButton).IsChecked.HasValue && ((ToggleButton)_textButtonRadioButton).IsChecked.Value)
		{
			ShowTextButtonInputs();
		}
		else if (((ToggleButton)_imageRadioButton).IsChecked.HasValue && ((ToggleButton)_imageRadioButton).IsChecked.Value)
		{
			ShowImageButtonInputs();
		}
		if ((richTextButton.ArgumentNames == null || richTextButton.ArgumentNames.Count >= 0) && richTextButton.ArgumentNames != null && richTextButton.ArgumentNames.Count >= 1)
		{
			_textBoxArg1Label.Text = richTextButton.ArgumentNames[0];
			((UIElement)_textBoxArg1Label).Visibility = (Visibility)0;
			if (richTextButton is IArgumentChoices)
			{
				((ItemsControl)_comboBoxArg1).ItemsSource = ((IArgumentChoices)richTextButton).ArgumentChoices;
				((ItemsControl)_comboBoxArg1).DisplayMemberPath = "DisplayValue";
				((UIElement)_comboBoxArg1).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)_textBoxArg1).Visibility = (Visibility)0;
				if (richTextButton.Watermarks != null && richTextButton.Watermarks.Count > 0 && richTextButton.Watermarks[0] != null)
				{
					_textBoxArg1.WatermarkText = richTextButton.Watermarks[0];
				}
				else
				{
					_textBoxArg1.WatermarkText = null;
				}
			}
			if (richTextButton.ArgumentNames.Count == 2)
			{
				_textBoxArg2Label.Text = richTextButton.ArgumentNames[1];
				((UIElement)_textBoxArg2Label).Visibility = (Visibility)0;
				((UIElement)_textBoxArg2).Visibility = (Visibility)0;
				if (richTextButton.Watermarks != null && richTextButton.Watermarks.Count == 2 && richTextButton.Watermarks[1] != null)
				{
					_textBoxArg2.WatermarkText = richTextButton.Watermarks[1];
				}
				else
				{
					_textBoxArg2.WatermarkText = null;
				}
			}
		}
		_buttonTypesComboBox.IsDropDownOpen = false;
		UpdateIsDoneEnabled();
	}

	private void _selectImageButton_Click(object sender, RoutedEventArgs e)
	{
		SelectImage(_imagePreview, (string imageFileName) =>
		{
			_tempImageFileName = imageFileName;
			UpdateIsDoneEnabled();
		});
	}

	private void _selectImageScrollOverButton_Click(object sender, RoutedEventArgs e)
	{
		SelectImage(_imageScrollOverPreview, (string imageFileName) =>
		{
			_tempScrollOverImageFileName = imageFileName;
			UpdateIsDoneEnabled();
		});
	}

	private void SelectImage(Image imagePreview, Action<string> completionAction)
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Image, (string[] array) =>
			{
				if (array.Length > 0)
				{
					string text = array[0];
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
					string text2 = mediaDictionary.AddPath(System.IO.Path.GetFileName(text), text);
					BitmapImage source = VerifyFileHelper.CreateBitmap(mediaDictionary.GetFileStream(text2), () =>
					{
						completionAction(null);
						MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
					});
					imagePreview.Source = (ImageSource)(object)source;
					completionAction(text2);
				}
				else
				{
					completionAction(null);
				}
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
					completionAction(null);
					return;
				}
				using FileStream fileStream = ofd.File.OpenRead();
				using MemoryStream memoryStream = new MemoryStream();
				fileStream.CopyTo(memoryStream);
				byte[] data = memoryStream.ToArray();
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)_parent).MediaDictionary;
				string fileName;
				BitmapImage source = VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
				{
					completionAction(null);
					MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
				}, (byte[] newData) =>
				{
					fileName = mediaDictionary.AddFile(ofd.File.Name, newData);
					completionAction(fileName);
				});
				imagePreview.Source = (ImageSource)(object)source;
				return;
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Image File in the Activity Editor > SimpleImageControl" + ex);
			}
			completionAction(null);
		});
	}

	private void CollaspeAll()
	{
		((UIElement)_selectImageButton).Visibility = (Visibility)1;
		((UIElement)_imagePreviewBorder).Visibility = (Visibility)1;
		((UIElement)_imageSeperator1).Visibility = (Visibility)1;
		((UIElement)_imageSeperator2).Visibility = (Visibility)1;
		((UIElement)_selectImageScrollOverButton).Visibility = (Visibility)1;
		((UIElement)_imageScrollOverPreviewBorder).Visibility = (Visibility)1;
		((UIElement)_textBoxButtonLabel).Visibility = (Visibility)1;
		((UIElement)_textBoxButtonText).Visibility = (Visibility)1;
		((UIElement)_fontSizeLabel).Visibility = (Visibility)1;
		((UIElement)_fontSizeCombo).Visibility = (Visibility)1;
		((UIElement)_textBoxArg1Label).Visibility = (Visibility)1;
		((UIElement)_textBoxArg1).Visibility = (Visibility)1;
		((UIElement)_comboBoxArg1).Visibility = (Visibility)1;
		((UIElement)_textBoxArg2Label).Visibility = (Visibility)1;
		((UIElement)_textBoxArg2).Visibility = (Visibility)1;
		((UIElement)_comboBoxArg2).Visibility = (Visibility)1;
	}

	private void _comboBoxArg1_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count > 0)
		{
			UpdateIsDoneEnabled();
		}
	}

	private void _textBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateIsDoneEnabled();
	}

	private void _textBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (sender == _textBoxButtonText)
		{
			if ((int)((UIElement)_textBoxArg1).Visibility == 1 && (int)((UIElement)_textBoxArg2).Visibility == 1 && e.Key == System.Windows.Input.Key.Enter)
			{
				Finish();
			}
		}
		else if (sender == _textBoxArg1)
		{
			if ((int)((UIElement)_textBoxArg2).Visibility == 1 && e.Key == System.Windows.Input.Key.Enter)
			{
				Finish();
			}
		}
		else if (sender == _textBoxArg2 && e.Key == System.Windows.Input.Key.Enter)
		{
			Finish();
		}
	}

	private void UpdateIsDoneEnabled()
	{
		IRichTextButton richTextButton = (IRichTextButton)((Selector)_buttonTypesComboBox).SelectedItem;
		if (richTextButton == null)
		{
			return;
		}
		if (((ToggleButton)_textRadioButton).IsChecked.HasValue && ((ToggleButton)_textRadioButton).IsChecked.Value)
		{
			if (string.IsNullOrEmpty(_textBoxButtonText.Text))
			{
				((Control)_doneButton).IsEnabled = false;
				return;
			}
		}
		else if (((ToggleButton)_textButtonRadioButton).IsChecked.HasValue && ((ToggleButton)_textButtonRadioButton).IsChecked.Value)
		{
			if (string.IsNullOrEmpty(_textBoxButtonText.Text))
			{
				((Control)_doneButton).IsEnabled = false;
				return;
			}
		}
		else if (((ToggleButton)_imageRadioButton).IsChecked.HasValue && ((ToggleButton)_imageRadioButton).IsChecked.Value && string.IsNullOrEmpty(_tempImageFileName))
		{
			((Control)_doneButton).IsEnabled = false;
			return;
		}
		if (richTextButton.ArgumentNames != null && richTextButton.ArgumentNames.Count > 0)
		{
			string text;
			if (!(richTextButton is IArgumentChoices))
			{
				text = ((TextBox)_textBoxArg1).Text;
			}
			else
			{
				text = ((!(((Selector)_comboBoxArg1).SelectedItem is ArgumentChoice argumentChoice)) ? string.Empty : argumentChoice.Key);
			}
			if (string.IsNullOrEmpty(text))
			{
				((Control)_doneButton).IsEnabled = false;
				return;
			}
			text = ((text == null) ? string.Empty : text);
			if (richTextButton.ArgumentNames.Count == 2)
			{
				string text2 = ((TextBox)_textBoxArg2).Text;
				if (string.IsNullOrEmpty(text2))
				{
					((Control)_doneButton).IsEnabled = false;
					return;
				}
			}
		}
		((Control)_doneButton).IsEnabled = true;
	}

	private void _doneButton_Click(object sender, RoutedEventArgs e)
	{
		Finish();
	}

	private void Finish()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		IRichTextButton richTextButton = (IRichTextButton)((Selector)_buttonTypesComboBox).SelectedItem;
		NewButtonCreatedEventArgs e = new NewButtonCreatedEventArgs();
		e.Action = richTextButton.BaseTag;
		if (((ToggleButton)_textRadioButton).IsChecked.HasValue && ((ToggleButton)_textRadioButton).IsChecked.Value)
		{
			if (string.IsNullOrEmpty(_textBoxButtonText.Text))
			{
				return;
			}
			e.RTBButtonType = RTBButtonType.Hyperlink;
			e.Text = _textBoxButtonText.Text;
		}
		else if (((ToggleButton)_textButtonRadioButton).IsChecked.HasValue && ((ToggleButton)_textButtonRadioButton).IsChecked.Value)
		{
			if (string.IsNullOrEmpty(_textBoxButtonText.Text))
			{
				return;
			}
			e.RTBButtonType = RTBButtonType.TextButton;
			e.Text = _textBoxButtonText.Text;
			e.FontSize = int.Parse((string)((FrameworkElement)(ComboBoxItem)((Selector)_fontSizeCombo).SelectedItem).Tag, CultureInfo.InvariantCulture);
		}
		else if (((ToggleButton)_imageRadioButton).IsChecked.HasValue && ((ToggleButton)_imageRadioButton).IsChecked.Value)
		{
			if (string.IsNullOrEmpty(_tempImageFileName))
			{
				return;
			}
			e.RTBButtonType = RTBButtonType.ImageButton;
			e.ImageFileName = _tempImageFileName;
			e.ScrollOverImageFileName = _tempScrollOverImageFileName;
		}
		if (richTextButton.ArgumentNames != null && richTextButton.ArgumentNames.Count > 0)
		{
			string text;
			if (!(richTextButton is IArgumentChoices))
			{
				text = ((TextBox)_textBoxArg1).Text;
			}
			else
			{
				text = ((!(((Selector)_comboBoxArg1).SelectedItem is ArgumentChoice argumentChoice)) ? string.Empty : argumentChoice.Key);
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			text = ((text == null) ? string.Empty : text);
			e.Action = StringHelpers.ConcatenateToEncodedBase(e.Action, new string[1] { text }, ':', '\\');
			if (richTextButton.ArgumentNames.Count == 2)
			{
				string text2 = ((TextBox)_textBoxArg2).Text;
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
				e.Action = StringHelpers.ConcatenateToEncodedBase(e.Action, new string[1] { text2 }, ':', '\\');
			}
		}
		if (NewButtonCreatedEvent != null)
		{
			NewButtonCreatedEvent(this, e);
		}
		CollaspeAll();
		_tempImageFileName = null;
		_imagePreview.Source = null;
		_tempScrollOverImageFileName = null;
		_imageScrollOverPreview.Source = null;
		((Selector)_buttonTypesComboBox).SelectedIndex = -1;
		((TextBox)_textBoxArg1).Text = string.Empty;
		((TextBox)_textBoxArg2).Text = string.Empty;
		((ItemsControl)_comboBoxArg1).ItemsSource = null;
		((ItemsControl)_comboBoxArg2).ItemsSource = null;
		_buttonOrHyperlink = null;
		_setupInputs = false;
	}

	private void _cancelButton_Click(object sender, RoutedEventArgs e)
	{
		NewButtonCreatedEventArgs e2 = new NewButtonCreatedEventArgs();
		e2.Canceled = true;
		if (NewButtonCreatedEvent != null)
		{
			NewButtonCreatedEvent(this, e2);
		}
		CollaspeAll();
		_tempImageFileName = null;
		_imagePreview.Source = null;
		_tempScrollOverImageFileName = null;
		_imageScrollOverPreview.Source = null;
		((Selector)_buttonTypesComboBox).SelectedIndex = -1;
		((TextBox)_textBoxArg1).Text = string.Empty;
		((TextBox)_textBoxArg2).Text = string.Empty;
		((ItemsControl)_comboBoxArg1).ItemsSource = null;
		((ItemsControl)_comboBoxArg2).ItemsSource = null;
		_buttonOrHyperlink = null;
		_setupInputs = false;
	}

	private void ShowTextInputs()
	{
		((UIElement)_textBoxButtonLabel).Visibility = (Visibility)0;
		((UIElement)_textBoxButtonText).Visibility = (Visibility)0;
		((UIElement)_fontSizeLabel).Visibility = (Visibility)1;
		((UIElement)_fontSizeCombo).Visibility = (Visibility)1;
		((UIElement)_selectImageButton).Visibility = (Visibility)1;
		((UIElement)_imagePreviewBorder).Visibility = (Visibility)1;
		((UIElement)_imageSeperator1).Visibility = (Visibility)1;
		((UIElement)_imageSeperator2).Visibility = (Visibility)1;
		((UIElement)_selectImageScrollOverButton).Visibility = (Visibility)1;
		((UIElement)_imageScrollOverPreviewBorder).Visibility = (Visibility)1;
	}

	private void ShowTextButtonInputs()
	{
		((UIElement)_textBoxButtonLabel).Visibility = (Visibility)0;
		((UIElement)_textBoxButtonText).Visibility = (Visibility)0;
		((UIElement)_fontSizeLabel).Visibility = (Visibility)0;
		((UIElement)_fontSizeCombo).Visibility = (Visibility)0;
		((UIElement)_selectImageButton).Visibility = (Visibility)1;
		((UIElement)_imagePreviewBorder).Visibility = (Visibility)1;
		((UIElement)_imageSeperator1).Visibility = (Visibility)1;
		((UIElement)_imageSeperator2).Visibility = (Visibility)1;
		((UIElement)_selectImageScrollOverButton).Visibility = (Visibility)1;
		((UIElement)_imageScrollOverPreviewBorder).Visibility = (Visibility)1;
	}

	private void ShowImageButtonInputs()
	{
		((UIElement)_textBoxButtonLabel).Visibility = (Visibility)1;
		((UIElement)_textBoxButtonText).Visibility = (Visibility)1;
		((UIElement)_fontSizeLabel).Visibility = (Visibility)1;
		((UIElement)_fontSizeCombo).Visibility = (Visibility)1;
		((UIElement)_selectImageButton).Visibility = (Visibility)0;
		((UIElement)_imagePreviewBorder).Visibility = (Visibility)0;
		((UIElement)_imageSeperator1).Visibility = (Visibility)0;
		((UIElement)_imageSeperator2).Visibility = (Visibility)0;
		((UIElement)_selectImageScrollOverButton).Visibility = (Visibility)0;
		((UIElement)_imageScrollOverPreviewBorder).Visibility = (Visibility)0;
	}

	private void _textRadioButton_Checked(object sender, RoutedEventArgs e)
	{
		ShowTextInputs();
		UpdateIsDoneEnabled();
	}

	private void _textButtonRadioButton_Checked(object sender, RoutedEventArgs e)
	{
		ShowTextButtonInputs();
		UpdateIsDoneEnabled();
	}

	private void _imageRadioButton_Checked(object sender, RoutedEventArgs e)
	{
		ShowImageButtonInputs();
		UpdateIsDoneEnabled();
	}

	private void _buttonTypesComboBox_DropDownOpened(object sender, EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		Popup val = VisualTreeWalker.FindVisualChild<Popup>((DependencyObject)(object)_buttonTypesComboBox);
		Canvas val2 = (Canvas)val.Child;
		Border val3 = (Border)VisualTreeHelper.GetChild((DependencyObject)(object)val2, 1);
		ScrollViewer overrideVisual = (ScrollViewer)val3.Child;
		ContextHelpFramework.OverrideRootVisual((FrameworkElement)(object)overrideVisual);
	}

	private void _buttonTypesComboBox_DropDownClosed(object sender, EventArgs e)
	{
		ContextHelpFramework.ClearOverrideRootVisual();
	}

}
