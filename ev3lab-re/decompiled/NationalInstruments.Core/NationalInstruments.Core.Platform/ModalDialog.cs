using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Core.Platform;

[TemplatePart(Name = "Part_closeButton", Type = typeof(Button))]
public class ModalDialog : Control
{
	private readonly DependencyProperty _windowProperty = DependencyProperty.Register("Window", typeof(BaseWindow), typeof(ModalDialog), new PropertyMetadata((PropertyChangedCallback)null));

	private Button _closeButton;

	public BaseWindow Window
	{
		get
		{
			return (BaseWindow)((DependencyObject)this).GetValue(_windowProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_windowProperty, (object)value);
		}
	}

	public ModalDialog(BaseWindow window)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ModalDialog);
		Window = window;
		((UIElement)this).GotFocus += OnGotFocus;
		((UIElement)this).LostFocus += OnLostFocus;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_closeButton = (Button)base.GetTemplateChild("Part_closeButton");
		((ButtonBase)_closeButton).Click += OnClose;
	}

	private void OnLostFocus(object sender, RoutedEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "Normal", true);
	}

	private void OnGotFocus(object sender, RoutedEventArgs e)
	{
		VisualStateManager.GoToState((Control)(object)this, "Selected", true);
	}

	private void OnClose(object sender, RoutedEventArgs e)
	{
		Window.Close();
	}
}
