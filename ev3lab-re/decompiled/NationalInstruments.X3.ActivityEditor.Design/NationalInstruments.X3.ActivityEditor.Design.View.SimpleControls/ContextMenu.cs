using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public abstract class ContextMenu : UserControl
{
	private bool _isShowing;

	private Popup _popup;

	private Grid _grid;

	private Canvas _canvas;

	private FrameworkElement _content;

	protected ContextMenu()
	{
		ConstructPopup();
	}

	public void Show(Point location)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (_isShowing)
		{
			_content.Margin = new Thickness(location.X, location.Y, 0.0, 0.0);
			return;
		}
		UpdateSize();
		_isShowing = true;
		_content.Margin = new Thickness(location.X, location.Y, 0.0, 0.0);
		_popup.IsOpen = true;
	}

	public void Close()
	{
		_isShowing = false;
		if (_popup != null)
		{
			_popup.IsOpen = false;
		}
	}

	protected abstract FrameworkElement GetContent();

	protected virtual void OnClickOutside()
	{
		Close();
	}

	private void ConstructPopup()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		if (_popup == null)
		{
			_popup = new Popup();
			_grid = new Grid();
			((UIElement)_grid).MouseRightButtonDown += _grid_MouseRightButtonDown;
			_popup.Child = (UIElement)(object)_grid;
			_canvas = new Canvas();
			((UIElement)_canvas).MouseLeftButtonDown += (object sender, MouseButtonEventArgs args) =>
			{
				OnClickOutside();
			};
			((UIElement)_canvas).MouseRightButtonDown += (object sender, MouseButtonEventArgs args) =>
			{
				args.Handled = true;
				OnClickOutside();
			};
			((Panel)_canvas).Background = (Brush)(object)Brushes.Transparent;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_grid).Children).Add((UIElement)(object)_canvas);
			_content = GetContent();
			_content.HorizontalAlignment = (HorizontalAlignment)0;
			_content.VerticalAlignment = (VerticalAlignment)0;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_grid).Children).Add((UIElement)(object)_content);
			UpdateSize();
		}
	}

	private void _grid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void UpdateSize()
	{
		((FrameworkElement)_grid).Width = Application.Current.Host.Content.ActualWidth;
		((FrameworkElement)_grid).Height = Application.Current.Host.Content.ActualHeight;
		if (_canvas != null)
		{
			((FrameworkElement)_canvas).Width = ((FrameworkElement)_grid).Width;
			((FrameworkElement)_canvas).Height = ((FrameworkElement)_grid).Height;
		}
	}
}
