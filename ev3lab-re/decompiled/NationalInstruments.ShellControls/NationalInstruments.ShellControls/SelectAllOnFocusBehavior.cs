using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;

namespace NationalInstruments.ShellControls;

public class SelectAllOnFocusBehavior : Behavior<TextBox>
{
	protected override void OnAttached()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnAttached();
		((UIElement)AssociatedObject).GotFocus += OnAssociatedObjectGotFocus;
	}

	private void OnAssociatedObjectGotFocus(object sender, RoutedEventArgs e)
	{
		AssociatedObject.SelectAll();
	}
}
