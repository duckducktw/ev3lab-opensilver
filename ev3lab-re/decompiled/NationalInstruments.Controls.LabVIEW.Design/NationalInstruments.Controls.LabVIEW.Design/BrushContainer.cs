using System;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class BrushContainer : DependencyObject
{
	private EventHandler _brushChanged;

	public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(BrushContainer), new PropertyMetadata((PropertyChangedCallback)BrushChangedShim));

	public Brush Brush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BrushProperty, (object)value);
		}
	}

	public event EventHandler BrushChanged
	{
		add
		{
			_brushChanged = (EventHandler)Delegate.Combine(_brushChanged, value);
		}
		remove
		{
			_brushChanged = (EventHandler)Delegate.Remove(_brushChanged, value);
		}
	}

	private static void BrushChangedShim(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is BrushContainer brushContainer)
		{
			brushContainer.OnBrushChanged(EventArgs.Empty);
		}
	}

	private void OnBrushChanged(EventArgs e)
	{
		EventHandler brushChanged = _brushChanged;
		if (!object.ReferenceEquals(brushChanged, null))
		{
			brushChanged(this, e);
		}
	}

	static BrushContainer()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
