using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalTextBoxCore : UserControl
{
	public TextBox InternalTextBox => (TextBox)(object)TextBox;

	private float _minValue = float.NegativeInfinity;

	private float _maxValue = float.PositiveInfinity;

	private bool _minValueSet;

	private bool _maxValueSet;

	private bool _hasFocus;



	public IDataType DataType { get; private set; }

	public bool FocusAtEndOnLoad { get; set; }


	public IPopupControl<string> IPopupParent { get; set; }

	public TerminalTextBoxCore()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += TerminalTextBoxCore_Loaded;
	}

	public void SetInfoForPopup(Point point, ICreatePopup<string> createPopup)
	{
		if (createPopup is ICreateTerminalPopup<string>)
		{
			ICreateTerminalPopup<string> createTerminalPopup = (ICreateTerminalPopup<string>)createPopup;
			DataType = createTerminalPopup.BlockTerminalViewModel.DataType;
			if (createTerminalPopup.BlockTerminalViewModel != null && createTerminalPopup.BlockTerminalViewModel.Attributes != null)
			{
				if (createTerminalPopup.BlockTerminalViewModel.Attributes.ContainsKey("MaxValue") && X3Serialization.TryParseSingle(createTerminalPopup.BlockTerminalViewModel.Attributes["MaxValue"], out var result))
				{
					_maxValue = result;
					_maxValueSet = true;
				}
				if (createTerminalPopup.BlockTerminalViewModel.Attributes.ContainsKey("MinValue") && X3Serialization.TryParseSingle(createTerminalPopup.BlockTerminalViewModel.Attributes["MinValue"], out var result2))
				{
					_minValue = result2;
					_minValueSet = true;
				}
			}
		}
		else
		{
			DataType = BuiltinDataType.String;
		}
	}

	private void TerminalTextBoxCore_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TerminalTextBoxCore_Loaded;
		IPopupParent.PropertyChanged += IPopupParent_PropertyChanged;
		UpdateTextBoxValue();
		((Control)this).Focus();
	}

	private void IPopupParent_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ControlValue")
		{
			UpdateTextBoxValue();
		}
	}

	private void UpdateTextBoxValue()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		if (!_hasFocus)
		{
			((TextBox)TextBox).TextChanged -= TextBox_TextChanged;
			string text = ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString(IPopupParent.ControlValue, DataType);
			if (text == null || text == "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF")
			{
				text = string.Empty;
			}
			((TextBox)TextBox).Text = text;
			((TextBox)TextBox).TextChanged += TextBox_TextChanged;
		}
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		string text = ((TextBox)TextBox).Text;
		string text2 = ConfiguredValueUtilities.GetSerializedValueStringFromUserValueString(text, DataType);
		BlockTerminalViewModel viewModel = ((!(IPopupParent is IAcceptTerminalPopupCreationInfo<string> acceptTerminalPopupCreationInfo)) ? null : acceptTerminalPopupCreationInfo.BlockTerminalViewModel);
		if (TerminalTextboxValidationHelper.ValidateText(TextBox, viewModel, text, text2, DataType))
		{
			return;
		}
		if (text2 != null && (_maxValueSet || _minValueSet))
		{
			if (X3Serialization.TryParseSingle(text2, out var result))
			{
				result = Math.Min(Math.Max(result, _minValue), _maxValue);
				text2 = X3Serialization.Serialize(result);
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, "Unexpected failure to parse");
				text2 = null;
			}
		}
		if (text2 != null)
		{
			IPopupParent.ControlValue = text2;
		}
	}

	private void TextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		_hasFocus = true;
		ScrollViewer scrollViewer = VisualTreeWalker.FindVisualChildren<ScrollViewer>((DependencyObject)(object)TextBox).FirstOrDefault();
		if (FocusAtEndOnLoad)
		{
			((TextBox)TextBox).Select(((TextBox)TextBox).Text.Length, 0);
		}
		else
		{
			((TextBox)TextBox).SelectAll();
		}
		// OpenSilver/WASM port: avoid new Thread() on browser; defer scroll via Dispatcher
		if (OperatingSystem.IsBrowser())
		{
			if (scrollViewer != null)
			{
				((DependencyObject)scrollViewer).Dispatcher.BeginInvoke((Action)(() =>
				{
					scrollViewer.ScrollToLeft();
					scrollViewer.ScrollToTop();
				}));
			}
			return;
		}
		Thread thread = new Thread(() =>
		{
			Thread.Sleep(10);
			((DependencyObject)scrollViewer).Dispatcher.BeginInvoke((Action)(() =>
			{
				scrollViewer.ScrollToLeft();
				scrollViewer.ScrollToTop();
			}));
		});
		thread.Name = "HackTexBox_GotFocus";
		thread.Start();
	}

	private void TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		_hasFocus = false;
		UpdateTextBoxValue();
	}

	private void TextBox_KeyDown(object sender, KeyEventArgs e)
	{
		// OpenSilver port: Silverlight (Key)3 is Key.Enter
		if (e.Key == Key.Enter)
		{
			UpdateTextBoxValue();
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

}
