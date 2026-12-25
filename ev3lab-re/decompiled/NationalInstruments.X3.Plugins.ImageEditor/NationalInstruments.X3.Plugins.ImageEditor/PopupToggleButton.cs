using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace NationalInstruments.X3.Plugins.ImageEditor;

[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
public class PopupToggleButton : RadioButton
{
	private Popup menuPopup;

	public static readonly DependencyProperty PopupIsOpenProperty = DependencyProperty.Register("PopupIsOpen", typeof(bool), typeof(PopupToggleButton), new PropertyMetadata((object)false));

	public static readonly DependencyProperty Command1Property = DependencyProperty.Register("Command1", typeof(ICommand), typeof(PopupToggleButton), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty Command2Property = DependencyProperty.Register("Command2", typeof(ICommand), typeof(PopupToggleButton), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty Command3Property = DependencyProperty.Register("Command3", typeof(ICommand), typeof(PopupToggleButton), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty Command1TextProperty = DependencyProperty.Register("Command1Text", typeof(string), typeof(PopupToggleButton), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty Command2TextProperty = DependencyProperty.Register("Command2Text", typeof(string), typeof(PopupToggleButton), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty Command3TextProperty = DependencyProperty.Register("Command3Text", typeof(string), typeof(PopupToggleButton), new PropertyMetadata((object)string.Empty));

	public bool PopupIsOpen
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(PopupIsOpenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PopupIsOpenProperty, (object)value);
		}
	}

	public ICommand Command1
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(Command1Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Command1Property, (object)value);
		}
	}

	public ICommand Command2
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(Command2Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Command2Property, (object)value);
		}
	}

	public ICommand Command3
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(Command3Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Command3Property, (object)value);
		}
	}

	public string Command1Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(Command1TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Command1TextProperty, (object)value);
		}
	}

	public string Command2Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(Command2TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Command2TextProperty, (object)value);
		}
	}

	public string Command3Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(Command3TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Command3TextProperty, (object)value);
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		menuPopup = (Popup)base.GetTemplateChild("PART_Popup");
		if (menuPopup?.Child != null)
		{
			menuPopup.Child.MouseLeave += Child_MouseLeave;
		}
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		PopupIsOpen = true;
	}

	private void Child_MouseLeave(object sender, MouseEventArgs e)
	{
		PopupIsOpen = false;
	}

	static PopupToggleButton()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
	}
}
