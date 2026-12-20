using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericTextBaseInteractor
{
	private readonly INumericTextBaseInteractorTarget _target;

	private TextBox _valueInput;

	private string _committedText;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "ValueInput is owned by target control.")]
	public TextBox ValueInput
	{
		get
		{
			return _valueInput;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			if (value != _valueInput)
			{
				if (_valueInput != null)
				{
					((UIElement)_valueInput).GotFocus -= OnValueInputGotFocus;
					((UIElement)_valueInput).LostFocus -= OnValueInputLostFocus;
				}
				_valueInput = value;
				if (_valueInput != null)
				{
					((UIElement)_valueInput).GotFocus += OnValueInputGotFocus;
					((UIElement)_valueInput).LostFocus += OnValueInputLostFocus;
				}
			}
		}
	}

	public string Text
	{
		get
		{
			return ValueInput.GetValueOrDefault((TextBox v) => v.Text);
		}
		set
		{
			if (ValueInput != null)
			{
				ValueInput.Text = value;
			}
			if (IsEditing)
			{
				_committedText = value;
			}
		}
	}

	public bool IsEditing => _committedText != null;

	public bool CommitRequired
	{
		get
		{
			if (IsEditing)
			{
				return _committedText != Text;
			}
			return false;
		}
	}

	public NumericTextBaseInteractor(INumericTextBaseInteractorTarget target)
	{
		_target = target;
	}

	public void OnValueInputGotFocus(object sender, RoutedEventArgs e)
	{
		_committedText = Text;
	}

	public void OnValueInputLostFocus(object sender, RoutedEventArgs e)
	{
		_target.CommitValueChange();
		_committedText = null;
	}
}
