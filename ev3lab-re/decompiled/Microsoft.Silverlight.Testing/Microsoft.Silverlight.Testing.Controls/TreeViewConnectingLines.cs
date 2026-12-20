using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Shapes;

namespace Microsoft.Silverlight.Testing.Controls;

public static class TreeViewConnectingLines
{
	internal static readonly DependencyProperty ConnectingLineInfoProperty = DependencyProperty.RegisterAttached("ConnectingLineInfo", typeof(TreeViewItemConnectingLineInfo), typeof(TreeViewConnectingLines), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty IsVerticalConnectingLineOfProperty = DependencyProperty.RegisterAttached("IsVerticalConnectingLineOf", typeof(TreeViewItem), typeof(TreeViewConnectingLines), new PropertyMetadata((object)null, (PropertyChangedCallback)OnIsVerticalConnectingLineOfPropertyChanged));

	public static readonly DependencyProperty IsHorizontalConnectingLineOfProperty = DependencyProperty.RegisterAttached("IsHorizontalConnectingLineOf", typeof(TreeViewItem), typeof(TreeViewConnectingLines), new PropertyMetadata((object)null, (PropertyChangedCallback)OnIsHorizontalConnectingLineOfPropertyChanged));

	public static readonly DependencyProperty IsExpanderButtonOfProperty = DependencyProperty.RegisterAttached("IsExpanderButtonOf", typeof(TreeViewItem), typeof(TreeViewConnectingLines), new PropertyMetadata((object)null, (PropertyChangedCallback)OnIsExpanderButtonOfPropertyChanged));

	public static readonly DependencyProperty IsHeaderOfProperty = DependencyProperty.RegisterAttached("IsHeaderOf", typeof(TreeViewItem), typeof(TreeViewConnectingLines), new PropertyMetadata((object)null, (PropertyChangedCallback)OnIsHeaderOfPropertyChanged));

	internal static TreeViewItemConnectingLineInfo GetConnectingLineInfo(TreeViewItem element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		TreeViewItemConnectingLineInfo treeViewItemConnectingLineInfo = ((DependencyObject)element).GetValue(ConnectingLineInfoProperty) as TreeViewItemConnectingLineInfo;
		if (treeViewItemConnectingLineInfo == null)
		{
			treeViewItemConnectingLineInfo = new TreeViewItemConnectingLineInfo(element);
			((DependencyObject)element).SetValue(ConnectingLineInfoProperty, (object)treeViewItemConnectingLineInfo);
		}
		return treeViewItemConnectingLineInfo;
	}

	public static TreeViewItem GetIsVerticalConnectingLineOf(Line element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(IsVerticalConnectingLineOfProperty) as TreeViewItem;
	}

	public static void SetIsVerticalConnectingLineOf(Line element, TreeViewItem value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(IsVerticalConnectingLineOfProperty, (object)value);
	}

	private static void OnIsVerticalConnectingLineOfPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Line verticalConnectingLine = (Line)(object)((d is Line) ? d : null);
		if (e.NewValue is TreeViewItem element)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo = GetConnectingLineInfo(element);
			connectingLineInfo.VerticalConnectingLine = verticalConnectingLine;
		}
		else if (e.OldValue is TreeViewItem element2)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo2 = GetConnectingLineInfo(element2);
			connectingLineInfo2.VerticalConnectingLine = null;
		}
	}

	public static TreeViewItem GetIsHorizontalConnectingLineOf(Line element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(IsHorizontalConnectingLineOfProperty) as TreeViewItem;
	}

	public static void SetIsHorizontalConnectingLineOf(Line element, TreeViewItem value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(IsHorizontalConnectingLineOfProperty, (object)value);
	}

	private static void OnIsHorizontalConnectingLineOfPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Line horizontalConnectingLine = (Line)(object)((d is Line) ? d : null);
		if (e.NewValue is TreeViewItem element)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo = GetConnectingLineInfo(element);
			connectingLineInfo.HorizontalConnectingLine = horizontalConnectingLine;
		}
		else if (e.OldValue is TreeViewItem element2)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo2 = GetConnectingLineInfo(element2);
			connectingLineInfo2.HorizontalConnectingLine = null;
		}
	}

	public static TreeViewItem GetIsExpanderButtonOf(ToggleButton element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(IsExpanderButtonOfProperty) as TreeViewItem;
	}

	public static void SetIsExpanderButtonOf(ToggleButton element, TreeViewItem value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(IsExpanderButtonOfProperty, (object)value);
	}

	private static void OnIsExpanderButtonOfPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ToggleButton expanderButton = (ToggleButton)(object)((d is ToggleButton) ? d : null);
		if (e.NewValue is TreeViewItem element)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo = GetConnectingLineInfo(element);
			connectingLineInfo.ExpanderButton = expanderButton;
		}
		else if (e.OldValue is TreeViewItem element2)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo2 = GetConnectingLineInfo(element2);
			connectingLineInfo2.ExpanderButton = null;
		}
	}

	public static TreeViewItem GetIsHeaderOf(FrameworkElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return ((DependencyObject)element).GetValue(IsHeaderOfProperty) as TreeViewItem;
	}

	public static void SetIsHeaderOf(FrameworkElement element, TreeViewItem value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(IsHeaderOfProperty, (object)value);
	}

	private static void OnIsHeaderOfPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameworkElement header = (FrameworkElement)(object)((d is FrameworkElement) ? d : null);
		if (e.NewValue is TreeViewItem element)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo = GetConnectingLineInfo(element);
			connectingLineInfo.Header = header;
		}
		else if (e.OldValue is TreeViewItem element2)
		{
			TreeViewItemConnectingLineInfo connectingLineInfo2 = GetConnectingLineInfo(element2);
			connectingLineInfo2.Header = null;
		}
	}

	static TreeViewConnectingLines()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
	}
}
