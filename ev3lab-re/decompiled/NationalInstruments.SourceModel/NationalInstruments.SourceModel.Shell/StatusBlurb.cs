using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Shell;

public partial class StatusBlurb : UserControl, INotifyPropertyChanged
{
	private ImageSource _currentSource;

	public static readonly DependencyProperty StatusTypeProperty = DependencyProperty.Register("StatusType", typeof(StatusType), typeof(StatusBlurb), new PropertyMetadata((PropertyChangedCallback)OnStatusTypeChanged));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(StatusBlurb), new PropertyMetadata((PropertyChangedCallback)OnMessageChanged));

	public static readonly DependencyProperty HasMoreDetailsProperty = DependencyProperty.Register("HasMoreDetails", typeof(bool), typeof(StatusBlurb), new PropertyMetadata((PropertyChangedCallback)OnHasMoreDetailsChanged));

	public static readonly DependencyProperty MoreDetailsTextProperty = DependencyProperty.Register("MoreDetailsText", typeof(string), typeof(StatusBlurb), new PropertyMetadata((PropertyChangedCallback)OnMoreDetailsTextChanged));

	private RoutedEventHandler m_DetailsLinkClick;





	public ImageSource Icon
	{
		get
		{
			return _currentSource;
		}
		private set
		{
			_currentSource = value;
			NotifyPropertyChanged("Icon");
		}
	}

	public StatusType StatusType
	{
		get
		{
			return (StatusType)((DependencyObject)this).GetValue(StatusTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StatusTypeProperty, (object)value);
		}
	}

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

	public bool HasMoreDetails
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HasMoreDetailsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HasMoreDetailsProperty, (object)value);
		}
	}

	public string MoreDetailsText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MoreDetailsTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MoreDetailsTextProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler DetailsLinkClick
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_DetailsLinkClick;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DetailsLinkClick, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_DetailsLinkClick;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_DetailsLinkClick, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public StatusBlurb()
	{
		InitializeComponent();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		StatusType = StatusType.None;
		HasMoreDetails = false;
		Message = string.Empty;
	}

	private static void OnStatusTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StatusType statusType = (StatusType)e.NewValue;
		StatusBlurb statusBlurb = (StatusBlurb)(object)d;
		object obj = ((FrameworkElement)(object)statusBlurb).FindResource("RotateIcon");
		Storyboard val = (Storyboard)((obj is Storyboard) ? obj : null);
		if (statusType != StatusType.None)
		{
			((UIElement)statusBlurb).Visibility = (Visibility)0;
		}
		if (statusType != StatusType.Wait && val != null)
		{
			val.Stop();
		}
		switch (statusType)
		{
		case StatusType.None:
			((UIElement)statusBlurb).Visibility = (Visibility)1;
			break;
		case StatusType.Error:
			statusBlurb.Icon = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(statusBlurb, "Shell/Images/error_16x16.png");
			break;
		case StatusType.Warning:
			statusBlurb.Icon = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(statusBlurb, "Shell/Images/warning_16x16.png");
			break;
		case StatusType.Notification:
			statusBlurb.Icon = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(statusBlurb, "Shell/Images/info_16x16.png");
			break;
		case StatusType.Success:
			statusBlurb.Icon = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(statusBlurb, "Shell/Images/ok_16x16.png");
			break;
		case StatusType.Wait:
			statusBlurb.Icon = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(statusBlurb, "Shell/Images/progress_16x16.png");
			val.Begin();
			break;
		}
		statusBlurb.NotifyPropertyChanged("StatusType");
	}

	private static void OnMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StatusBlurb statusBlurb = (StatusBlurb)(object)d;
		statusBlurb.NotifyPropertyChanged("Message");
	}

	private static void OnHasMoreDetailsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StatusBlurb statusBlurb = (StatusBlurb)(object)d;
		statusBlurb.NotifyPropertyChanged("HasMoreDetails");
	}

	private static void OnMoreDetailsTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StatusBlurb statusBlurb = (StatusBlurb)(object)d;
		statusBlurb.NotifyPropertyChanged("MoreDetailsText");
	}

	private void OnShowDetails(object sender, RoutedEventArgs e)
	{
		if (this.m_DetailsLinkClick != null)
		{
			this.m_DetailsLinkClick.Invoke((object)this, e);
		}
	}

	public void ShowError(string message)
	{
		StatusType = StatusType.Error;
		Message = message;
	}

	public void ShowWarning(string message)
	{
		StatusType = StatusType.Warning;
		Message = message;
	}

	public void ShowNotification(string message)
	{
		StatusType = StatusType.Notification;
		Message = message;
	}

	public void ShowWait(string message)
	{
		StatusType = StatusType.Wait;
		Message = message;
	}

	public void ShowSuccess(string message)
	{
		StatusType = StatusType.Success;
		Message = message;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[DebuggerNonUserCode]
	static StatusBlurb()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
	}
}
