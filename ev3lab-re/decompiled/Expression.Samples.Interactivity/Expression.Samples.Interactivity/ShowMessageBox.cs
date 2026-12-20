using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), new object[] { "MouseLeftButtonDown" })]
[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), new object[] { "Click" })]
public class ShowMessageBox : TriggerAction<FrameworkElement>
{
	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(ShowMessageBox), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register("Caption", typeof(string), typeof(ShowMessageBox), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty MessageBoxButtonProperty = DependencyProperty.Register("MessageBoxButton", typeof(MessageBoxButton), typeof(ShowMessageBox), new PropertyMetadata((object)(MessageBoxButton)0));

	public string Message
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MessageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MessageProperty, (object)value);
		}
	}

	public string Caption
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(CaptionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CaptionProperty, (object)value);
		}
	}

	public MessageBoxButton MessageBoxButton
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (MessageBoxButton)((DependencyObject)this).GetValue(MessageBoxButtonProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(MessageBoxButtonProperty, (object)value);
		}
	}

	protected override void Invoke(object parameter)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(Caption))
		{
			MessageBox.Show(Message);
		}
		else
		{
			MessageBox.Show(Message, Caption, MessageBoxButton);
		}
	}

	static ShowMessageBox()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
	}
}
