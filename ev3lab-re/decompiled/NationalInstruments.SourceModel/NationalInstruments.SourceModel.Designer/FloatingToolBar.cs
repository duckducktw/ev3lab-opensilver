using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace NationalInstruments.SourceModel.Designer;

[ContentProperty("ToolBar")]
public class FloatingToolBar : UserControl
{
	public static readonly DependencyProperty ToolBarProperty = DependencyProperty.Register("ToolBar", typeof(UIElement), typeof(FloatingToolBar), new PropertyMetadata((PropertyChangedCallback)OnToolBarPropertyChanged));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(FloatingToolBar), new PropertyMetadata((PropertyChangedCallback)OnOrientationPropertyChanged));

	private readonly FloatingToolBarContent _contentControl;

	public UIElement ToolBar
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (UIElement)((DependencyObject)this).GetValue(ToolBarProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ToolBarProperty, (object)value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
			_contentControl.ContentPanel.Orientation = value;
			if ((int)_contentControl.ContentPanel.Orientation == 0)
			{
				((FrameworkElement)_contentControl.ContentPanel).Margin = new Thickness(0.0, 8.0, 0.0, 8.0);
			}
			else
			{
				((FrameworkElement)_contentControl.ContentPanel).Margin = new Thickness(8.0, 0.0, 8.0, 0.0);
			}
		}
	}

	public FloatingToolBar()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		_contentControl = new FloatingToolBarContent();
		((UserControl)this).Content = (UIElement)new Grid();
		UIElement content = ((UserControl)this).Content;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)((content is Grid) ? content : null)).Children).Add((UIElement)(object)_contentControl);
	}

	private static void OnToolBarPropertyChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FloatingToolBar floatingToolBar = (FloatingToolBar)(object)source;
		floatingToolBar.ToolBarPropertyChanged(e);
	}

	private void ToolBarPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_contentControl.ContentPanel).Children).Clear();
		UIElementCollection children = ((Panel)_contentControl.ContentPanel).Children;
		object newValue = e.NewValue;
		((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)((newValue is UIElement) ? newValue : null));
	}

	private static void OnOrientationPropertyChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FloatingToolBar floatingToolBar = (FloatingToolBar)(object)source;
		floatingToolBar.OrientationPropertyChanged(e);
	}

	private void OrientationPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		_contentControl.ContentPanel.Orientation = (Orientation)e.NewValue;
		_ = _contentControl.ContentPanel.Orientation;
	}

	static FloatingToolBar()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
