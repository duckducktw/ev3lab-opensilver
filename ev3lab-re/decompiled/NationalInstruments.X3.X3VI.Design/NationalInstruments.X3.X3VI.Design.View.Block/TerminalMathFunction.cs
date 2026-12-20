using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class TerminalMathFunction : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "TerminalMathFunction";

	public const double CustomLeftOffset = 2.0;

	public const double CustomTopOffset = 0.0;

	public const string ControlValueName = "ControlValue";

	private string _controlValue;

	private List<MathFunctionViewModel> _mathFunctions = new List<MathFunctionViewModel>
	{
		new MathFunctionViewModel(Blocks.TerminalMathFunctionAdd, "+"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionSubtract, "-"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionMultiply, "*"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionDivide, "/"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionModulo, "%"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionExponent, "^"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionNegate, "-"),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionFloor, "floor("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionCeil, "ceil("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionRound, "round("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionAbsolute, "abs("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionLog, "log("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionLn, "ln("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionSin, "sin("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionCos, "cos("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionTan, "tan("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionASin, "asin("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionACos, "acos("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionATan, "atan("),
		new MathFunctionViewModel(Blocks.TerminalMathFunctionSquareRoot, "sqrt(")
	};

	private TerminalTextBoxCore _textBox;

	private ListBox _mathListBox;

	private BlockTerminalViewModel _blockTerminalViewModel;




	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public List<MathFunctionViewModel> MathFunctions => _mathFunctions;

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalMathFunction()
	{
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)Adorner).DataContext = this;
		_textBox = VisualTreeWalker.FindVisualChild<TerminalTextBoxCore>((DependencyObject)(object)Adorner.BodyContent);
		_textBox.IPopupParent = this;
		((Control)_textBox.InternalTextBox).FontSize = 12.0;
		_textBox.InternalTextBox.TextAlignment = (TextAlignment)1;
		((Control)_textBox.InternalTextBox).Foreground = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)20, (byte)20, (byte)20));
		((FrameworkElement)_textBox.InternalTextBox).Height = 18.0;
		_textBox.FocusAtEndOnLoad = true;
		_mathListBox = (ListBox)VisualTreeHelper.GetChild((DependencyObject)(object)Adorner.BodyContent, 1);
		((UIElement)this).MouseEnter += TerminalMathFunction_MouseEnter;
	}

	private void TerminalMathFunction_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private void _functionsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (e.AddedItems.Count == 1)
		{
			MathFunctionViewModel mathFunctionViewModel = (MathFunctionViewModel)e.AddedItems[0];
			int num = _textBox.InternalTextBox.SelectionStart + mathFunctionViewModel.FunctionText.Length;
			string text = _textBox.InternalTextBox.Text;
			text = text.Remove(_textBox.InternalTextBox.SelectionStart, _textBox.InternalTextBox.SelectionLength);
			text = text.Insert(_textBox.InternalTextBox.SelectionStart, mathFunctionViewModel.FunctionText);
			ControlValue = text;
			((Selector)(ListBox)sender).SelectedIndex = -1;
			_textBox.InternalTextBox.Select(num, 0);
			((Control)_textBox.InternalTextBox).Focus();
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		_textBox.SetInfoForPopup(point, creator);
	}

}
