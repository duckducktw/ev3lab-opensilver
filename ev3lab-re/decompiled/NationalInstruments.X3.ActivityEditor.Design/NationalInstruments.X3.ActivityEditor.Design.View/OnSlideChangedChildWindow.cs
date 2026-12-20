using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public sealed partial class OnSlideChangedChildWindow : X3ChildWindow
{
	private List<IOnSlideChange> _onSlideChangeCommands;

	private bool _dialogActive;















	[Import]
	public ContextHelpFramework ContextHelpFramework { get; set; }

	public override ModalityState ModalityState => ModalityState.SuperModal;

	public event EventHandler<OnSlideChangeChangedEventArgs> OnSlideChangeChangedEvent;

	public OnSlideChangedChildWindow(List<IOnSlideChange> onSlideChangeCommands)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected Obj, but got Unknown
		InitializeComponent();
		Title = NationalInstruments.X3.Localization.ActivityEditor.SlideActionChildWindowTitle;
		((FrameworkElement)this).Loaded += OnSlideChangedChildWindow_FirstLoaded;
		_onSlideChangeCommands = onSlideChangeCommands.Where((IOnSlideChange a) => a.BaseTag == null).Concat(onSlideChangeCommands.Where((IOnSlideChange a) => a.BaseTag != null)).ToList();
		((ItemsControl)_buttonTypesComboBox).ItemsSource = _onSlideChangeCommands;
		if (_onSlideChangeCommands.Count > 0)
		{
			((Selector)_buttonTypesComboBox).SelectedIndex = 0;
		}
		((UIElement)_textBoxArg1).KeyDown += _textBox_KeyDown;
		((UIElement)_textBoxArg2).KeyDown += _textBox_KeyDown;
		_textBoxArg1.TextChanged += _textBox_TextChanged;
		_textBoxArg2.TextChanged += _textBox_TextChanged;
		((Selector)_comboBoxArg1).SelectionChanged += _comboBoxArg1_SelectionChanged;
	}

	private void OnSlideChangedChildWindow_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= OnSlideChangedChildWindow_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	protected override void OnReallyShow()
	{
		base.OnReallyShow();
		_dialogActive = true;
		CollaspeAll();
		if (_onSlideChangeCommands != null && _onSlideChangeCommands.Count > 0)
		{
			((Selector)_buttonTypesComboBox).SelectedIndex = 0;
		}
		((Selector)_comboBoxArg1).SelectedIndex = -1;
		((Selector)_comboBoxArg2).SelectedIndex = -1;
	}

	public void SetupInputs(string javascriptCommand)
	{
		string[] array = javascriptCommand.SplitWithEscape(':', '\\');
		if (array != null && array.Length > 0)
		{
			for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_buttonTypesComboBox).Items).Count; i++)
			{
				if (((IOnSlideChange)((PresentationFrameworkCollection<object>)(object)((ItemsControl)_buttonTypesComboBox).Items)[i]).BaseTag == array[0])
				{
					((Selector)_buttonTypesComboBox).SelectedIndex = i;
					break;
				}
			}
		}
		if (array != null && array.Length > 1)
		{
			IOnSlideChange onSlideChange = (IOnSlideChange)((Selector)_buttonTypesComboBox).SelectedItem;
			if (onSlideChange is IArgumentChoices)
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
				_textBoxArg1.Text = array[1];
			}
		}
		if (array != null && array.Length > 2)
		{
			_textBoxArg2.Text = array[2];
		}
		UpdateIsDoneEnabled();
	}

	private void _buttonTypesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 1)
		{
			return;
		}
		IOnSlideChange onSlideChange = (IOnSlideChange)e.AddedItems[0];
		_textBoxArg1.Text = string.Empty;
		_textBoxArg2.Text = string.Empty;
		((ItemsControl)_comboBoxArg1).ItemsSource = null;
		((ItemsControl)_comboBoxArg2).ItemsSource = null;
		CollaspeAll();
		if ((onSlideChange.ArgumentNames == null || onSlideChange.ArgumentNames.Count >= 0) && onSlideChange.ArgumentNames != null && onSlideChange.ArgumentNames.Count >= 1)
		{
			_textBoxArg1Label.Text = onSlideChange.ArgumentNames[0];
			((UIElement)_textBoxArg1Label).Visibility = (Visibility)0;
			if (onSlideChange is IArgumentChoices)
			{
				((ItemsControl)_comboBoxArg1).ItemsSource = ((IArgumentChoices)onSlideChange).ArgumentChoices;
				((ItemsControl)_comboBoxArg1).DisplayMemberPath = "DisplayValue";
				((UIElement)_comboBoxArg1).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)_textBoxArg1).Visibility = (Visibility)0;
			}
			if (onSlideChange.ArgumentNames.Count == 2)
			{
				_textBoxArg2Label.Text = onSlideChange.ArgumentNames[1];
				((UIElement)_textBoxArg2Label).Visibility = (Visibility)0;
				((UIElement)_textBoxArg2).Visibility = (Visibility)0;
			}
		}
		_buttonTypesComboBox.IsDropDownOpen = false;
		UpdateIsDoneEnabled();
	}

	private void CollaspeAll()
	{
		((UIElement)_textBoxArg1Label).Visibility = (Visibility)1;
		((UIElement)_textBoxArg1).Visibility = (Visibility)1;
		((UIElement)_comboBoxArg1).Visibility = (Visibility)1;
		((UIElement)_textBoxArg2Label).Visibility = (Visibility)1;
		((UIElement)_textBoxArg2).Visibility = (Visibility)1;
		((UIElement)_comboBoxArg2).Visibility = (Visibility)1;
	}

	private void _comboBoxArg1_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateIsDoneEnabled();
	}

	private void _textBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		UpdateIsDoneEnabled();
	}

	private void _textBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (sender == _textBoxArg1)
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
		IOnSlideChange onSlideChange = (IOnSlideChange)((Selector)_buttonTypesComboBox).SelectedItem;
		if (onSlideChange == null)
		{
			return;
		}
		if (onSlideChange.ArgumentNames != null && onSlideChange.ArgumentNames.Count > 0)
		{
			if (onSlideChange is IArgumentChoices)
			{
				if (((Selector)_comboBoxArg1).SelectedItem == null)
				{
					((Control)_doneButton).IsEnabled = false;
					return;
				}
			}
			else if (string.IsNullOrEmpty(_textBoxArg1.Text))
			{
				((Control)_doneButton).IsEnabled = false;
				return;
			}
			if (onSlideChange.ArgumentNames.Count == 2 && string.IsNullOrEmpty(_textBoxArg2.Text))
			{
				((Control)_doneButton).IsEnabled = false;
				return;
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
		IOnSlideChange onSlideChange = (IOnSlideChange)((Selector)_buttonTypesComboBox).SelectedItem;
		OnSlideChangeChangedEventArgs e = new OnSlideChangeChangedEventArgs();
		e.Action = onSlideChange.BaseTag;
		if (onSlideChange.ArgumentNames != null && onSlideChange.ArgumentNames.Count > 0)
		{
			if (onSlideChange is IArgumentChoices)
			{
				if (((Selector)_comboBoxArg1).SelectedItem == null)
				{
					return;
				}
			}
			else if (string.IsNullOrEmpty(_textBoxArg1.Text))
			{
				return;
			}
			if (onSlideChange.ArgumentNames.Count == 2 && string.IsNullOrEmpty(_textBoxArg2.Text))
			{
				return;
			}
		}
		if (!_dialogActive)
		{
			return;
		}
		_dialogActive = false;
		if (onSlideChange.ArgumentNames != null && onSlideChange.ArgumentNames.Count > 0)
		{
			string text;
			if (onSlideChange is IArgumentChoices)
			{
				ArgumentChoice argumentChoice = ((Selector)_comboBoxArg1).SelectedItem as ArgumentChoice;
				text = argumentChoice.Key;
			}
			else
			{
				text = _textBoxArg1.Text;
			}
			text = ((text == null) ? string.Empty : text);
			e.Action = StringHelpers.ConcatenateToEncodedBase(e.Action, new string[1] { text }, ':', '\\');
			if (onSlideChange.ArgumentNames.Count == 2)
			{
				string text2 = _textBoxArg2.Text;
				e.Action = StringHelpers.ConcatenateToEncodedBase(e.Action, new string[1] { text2 }, ':', '\\');
			}
		}
		RaiseOnSlideChanged(e);
		((Selector)_buttonTypesComboBox).SelectedIndex = -1;
		Close();
	}

	protected override void OnReallyClosed()
	{
		base.OnReallyClosed();
		if (_dialogActive)
		{
			_dialogActive = false;
			OnSlideChangeChangedEventArgs e = new OnSlideChangeChangedEventArgs();
			e.Canceled = true;
			RaiseOnSlideChanged(e);
			((Selector)_buttonTypesComboBox).SelectedIndex = -1;
		}
	}

	private void _cancelButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	public void RaiseOnSlideChanged(OnSlideChangeChangedEventArgs args)
	{
		if (OnSlideChangeChangedEvent != null)
		{
			OnSlideChangeChangedEvent(this, args);
		}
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
