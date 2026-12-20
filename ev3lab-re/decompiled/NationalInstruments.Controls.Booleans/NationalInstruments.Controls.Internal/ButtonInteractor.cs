using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace NationalInstruments.Controls.Internal;

internal class ButtonInteractor
{
	private BooleanButton _button;

	private bool? _startState;

	public ButtonInteractor(BooleanButton button)
	{
		_button = button;
	}

	public void HandleMouseLeftButtonDown()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		((UIElement)_button).CaptureMouse();
		_startState = _button.Value;
		UpdateButtonPressedState(pressed: true);
		if (_button.IsMomentary || (int)((ButtonBase)_button).ClickMode == 1)
		{
			_button.ToggleValue();
		}
	}

	public void HandleMouseLeftButtonUp(bool ancestor)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_button).ReleaseMouseCapture();
		UpdateButtonPressedState(pressed: false);
		if (_startState.HasValue)
		{
			if (ancestor && (_button.IsMomentary || (int)((ButtonBase)_button).ClickMode == 0))
			{
				_button.ToggleValue();
			}
			_startState = null;
		}
	}

	public void HandleMouseEnter()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((ButtonBase)_button).ClickMode == 2 && !_startState.HasValue)
		{
			_startState = _button.Value;
			_button.ToggleValue();
		}
		else if (_startState.HasValue && _button.IsMomentary && _startState != _button.Value)
		{
			_button.ToggleValue();
		}
	}

	public void HandleMouseLeave()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (_startState.HasValue && (_button.IsMomentary || (int)((ButtonBase)_button).ClickMode == 2))
		{
			_button.ToggleValue();
			if (!_button.IsPressed)
			{
				_startState = null;
			}
			else
			{
				_startState = !_button.Value;
			}
		}
	}

	public void HandleKeyUp(Key key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((int)key == 9 && _startState.HasValue)
		{
			if (_button.IsMomentary || (int)((ButtonBase)_button).ClickMode == 0)
			{
				_button.ToggleValue();
			}
			_startState = null;
		}
	}

	public void HandleKeyDown(Key key)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (_button.IsReadOnly)
		{
			return;
		}
		if ((int)key == 9)
		{
			_startState = _button.Value;
			UpdateButtonPressedState(pressed: true);
			if (_button.IsMomentary || (int)((ButtonBase)_button).ClickMode == 1)
			{
				_button.ToggleValue();
			}
		}
		else if ((int)key == 8)
		{
			if (_button.IsMomentary && _button.IsPressed && _startState.HasValue)
			{
				UpdateButtonPressedState(pressed: false);
				((UIElement)_button).ReleaseMouseCapture();
				_button.ToggleValue();
			}
			_startState = null;
		}
	}

	private void UpdateButtonPressedState(bool pressed)
	{
		_button.IsPressed = pressed;
	}
}
