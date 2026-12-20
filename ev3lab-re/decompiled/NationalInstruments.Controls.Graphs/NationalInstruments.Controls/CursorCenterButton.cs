using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls;

public class CursorCenterButton : Button
{
	public static readonly DependencyProperty GraphCursorProperty = DependencyProperty.Register("GraphCursor", typeof(Cursor), typeof(CursorCenterButton), (PropertyMetadata)null);

	public Cursor GraphCursor
	{
		get
		{
			return (Cursor)((DependencyObject)this).GetValue(GraphCursorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphCursorProperty, (object)value);
		}
	}

	public CursorCenterButton()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((ButtonBase)this).Click += CursorCenterButton_Click;
	}

	private void CursorCenterButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (GraphCursor != null)
		{
			GraphCursor.SetRelativePosition(new Point(0.5, 0.5));
		}
	}
}
