using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Base.View;

public partial class SmartWebBrowser : UserControl
{
	private int _modalWindowOpenedCount;

	public static readonly DependencyProperty ShowWebBrowserProperty = DependencyProperty.Register("ShowWebBrowser", typeof(bool), typeof(SmartWebBrowser), new PropertyMetadata((object)true, (PropertyChangedCallback)OnShowWebBrowserChanged));

	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(Uri), typeof(SmartWebBrowser), new PropertyMetadata((PropertyChangedCallback)OnSourceChanged));






	[Import]
	public IUserInterface UserInterface { get; set; }

	private StudioWindow StudioWindow => (StudioWindow)(object)UserInterface.ActiveRootVisual;

	private bool ModalWindowOpened => _modalWindowOpenedCount != 0;

	public WebBrowser WebBrowser => _webBrowser;


	public bool ShowWebBrowser
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowWebBrowserProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowWebBrowserProperty, (object)value);
		}
	}

	public Uri Source
	{
		get
		{
			return (Uri)((DependencyObject)this).GetValue(SourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceProperty, (object)value);
		}
	}

	public event EventHandler<NotifyEventArgs> ScriptNotify
	{
		add
		{
			WebBrowser.ScriptNotify += value;
		}
		remove
		{
			WebBrowser.ScriptNotify -= value;
		}
	}

	public SmartWebBrowser()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += SmartWebBrowser_Loaded;
		((FrameworkElement)this).Unloaded += SmartWebBrowser_Unloaded;
		InitializeComponent();
		RefreshShowWebBrowser();
	}

	private void SmartWebBrowser_Unloaded(object sender, RoutedEventArgs e)
	{
		StudioWindow.ModalWindowOpenedEvent -= _site_ModalWindowOpenedEvent;
		StudioWindow.ModalWindowClosedEvent -= _site_ModalWindowClosedEvent;
	}

	private void SmartWebBrowser_Loaded(object sender, RoutedEventArgs e)
	{
		if (UserInterface == null)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return;
			}
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
		StudioWindow.ModalWindowOpenedEvent += _site_ModalWindowOpenedEvent;
		StudioWindow.ModalWindowClosedEvent += _site_ModalWindowClosedEvent;
	}

	private void _site_ModalWindowOpenedEvent(object sender, EventArgs e)
	{
		bool flag = _modalWindowOpenedCount == 0;
		_modalWindowOpenedCount++;
		if (flag)
		{
			RefreshShowWebBrowser();
		}
	}

	private void _site_ModalWindowClosedEvent(object sender, EventArgs e)
	{
		if (_modalWindowOpenedCount != 0)
		{
			_modalWindowOpenedCount--;
			if (!ModalWindowOpened)
			{
				RefreshShowWebBrowser();
			}
		}
	}

	private static void OnShowWebBrowserChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SmartWebBrowser smartWebBrowser = (SmartWebBrowser)(object)d;
		smartWebBrowser.RefreshShowWebBrowser();
	}

	private void RefreshShowWebBrowser()
	{
		if (ShowWebBrowser && !ModalWindowOpened)
		{
			((UIElement)_webBrowserBrushRectangle).Visibility = (Visibility)1;
			((UIElement)_webBrowser).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_webBrowser).Visibility = (Visibility)1;
			_webBrowserBrush.Redraw();
			((UIElement)_webBrowserBrushRectangle).Visibility = (Visibility)0;
		}
	}

	private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SmartWebBrowser smartWebBrowser = (SmartWebBrowser)(object)d;
		smartWebBrowser.WebBrowser.Source = smartWebBrowser.Source;
	}

	[DebuggerNonUserCode]
	static SmartWebBrowser()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
	}
}
