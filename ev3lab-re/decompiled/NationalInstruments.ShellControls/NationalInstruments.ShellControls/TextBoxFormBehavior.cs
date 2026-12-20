using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace NationalInstruments.ShellControls;

public class TextBoxFormBehavior : Behavior<TextBox>
{
	private string _oldText;

	protected override void OnAttached()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		base.OnAttached();
		((UIElement)AssociatedObject).GotFocus += OnAssociatedObjectGotFocus;
		((UIElement)AssociatedObject).KeyDown += OnAssociatedObjectKeyDown;
	}

	private void OnAssociatedObjectKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3 && !AssociatedObject.AcceptsReturn)
		{
			BindingExpression bindingExpression = ((FrameworkElement)AssociatedObject).GetBindingExpression(TextBox.TextProperty);
			if (bindingExpression != null)
			{
				_oldText = AssociatedObject.Text;
				bindingExpression.UpdateSource();
			}
		}
		else if ((int)e.Key == 8)
		{
			AssociatedObject.Text = _oldText;
		}
	}

	private void OnAssociatedObjectGotFocus(object sender, RoutedEventArgs e)
	{
		_oldText = AssociatedObject.Text;
	}
}
