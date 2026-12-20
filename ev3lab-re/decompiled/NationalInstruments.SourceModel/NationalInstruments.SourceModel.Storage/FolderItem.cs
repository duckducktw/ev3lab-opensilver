using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Storage;

public partial class FolderItem : UserControl
{
	private int _lastClickTime;



	public FolderItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += FolderItem_Loaded;
	}

	private void FolderItem_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((UIElement)FindListBoxItem()).MouseLeftButtonUp += HandleMouseLeftButtonUp;
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if ((double)_lastClickTime != 0.0 && Environment.TickCount - _lastClickTime < 400)
		{
			FolderItemInfo folderItemInfo = (FolderItemInfo)((FrameworkElement)this).DataContext;
			if (folderItemInfo.IsFile)
			{
				FindMainPage().FileDoubleClicked(folderItemInfo.Name);
			}
			else
			{
				FindMainPage().NavigateToFolder(folderItemInfo.Name);
			}
		}
		_lastClickTime = Environment.TickCount;
	}

	private MyDocumentsFileControl FindMainPage()
	{
		MyDocumentsFileControl myDocumentsFileControl = null;
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)this);
		do
		{
			myDocumentsFileControl = parent as MyDocumentsFileControl;
			parent = VisualTreeHelper.GetParent(parent);
		}
		while (parent != null && myDocumentsFileControl == null);
		return myDocumentsFileControl;
	}

	private ListBoxItem FindListBoxItem()
	{
		ListBoxItem val = null;
		DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)this);
		do
		{
			val = (ListBoxItem)(object)((parent is ListBoxItem) ? parent : null);
			parent = VisualTreeHelper.GetParent(parent);
		}
		while (parent != null && val == null);
		return val;
	}

}
