using System.Windows;

namespace NationalInstruments.Core.Platform.Restricted;

public sealed class DragEventArgs : RoutedEventArgs
{
	private UIPosition _mousePosition;

	private object _originalSource;

	public bool Handled { get; set; }

	public object Source => _originalSource;

	public DragDropEffects Effects { get; set; }

	public DragDropEffects AllowedEffects { get; private set; }

	public IDataObject Data { get; private set; }

	public DragEventArgs(IDataObject dragDropData, UIPosition mousePosition, object originalSource, DragDropEffects allowedEffects)
	{
		Handled = false;
		Data = dragDropData;
		_mousePosition = mousePosition;
		_originalSource = originalSource;
		AllowedEffects = allowedEffects;
	}

	public Point GetPosition(UIElement relativeTo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return _mousePosition.GetPosition(relativeTo);
	}
}
