using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityEditorSlideView : UserControl, IWeakEventListener, IPartImportsSatisfiedNotification
{
	public const string LEGOCopyrightString = "©{0} The LEGO Group.";

	private DispatcherTimer _screenShotTimer;

	private int _studentSlideIndex;

	private int _index;

	private UpdateThumbnailCallback _updateThumbnailCallback;






	[Import]
	public IGetCopyrightYear GetCopyrightYear { get; set; }

	public ActivityEditorSlideView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ActivityEditorSlideView_Loaded;
		((FrameworkElement)this).DataContextChanged += ActivityEditorSlideView_DataContextChanged;
		DispatcherTimer val = new DispatcherTimer();
		val.Interval = new TimeSpan(0, 0, 0, 0, 200);
		_screenShotTimer = val;
		_screenShotTimer.Tick += _screenShotTimer_Tick;
	}

	private void ActivityEditorSlideView_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ActivityEditorSlideView_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void OnImportsSatisfied()
	{
		_copyrightText.Text = $"©{GetCopyrightYear.CopyrightYear} The LEGO Group.";
	}

	private void ActivityEditorSlideView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)LayoutRoot).DataContext == null)
		{
			_slidePropertyRow.Height = new GridLength(0.0);
		}
		else
		{
			_slidePropertyRow.Height = new GridLength(1.0, (GridUnitType)0);
		}
		if (e.NewValue is GuidedHelpViewModel sender2)
		{
			WeakEventManagerBase<IUpdateThumbnailRequest, UpdateThumbnailRequestEventManager>.AddListener(sender2, this);
		}
	}

	private void _screenShotTimer_Tick(object sender, EventArgs e)
	{
		_screenShotTimer.Stop();
		TakeSnapShot();
	}

	private void TakeSnapShot()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (_updateThumbnailCallback != null)
		{
			bool failedToMakeThumbnail = false;
			BitmapSource val = ThumbnailHelper.CreateThumbnail((FrameworkElement)(object)_templateControl.LayoutRoot, 80, 47);
			WriteableBitmap val2 = (WriteableBitmap)(object)((val is WriteableBitmap) ? val : null);
			if (val2 == null)
			{
				failedToMakeThumbnail = true;
				val2 = new WriteableBitmap(80, 47);
				val2.Invalidate();
			}
			_updateThumbnailCallback(val2, failedToMakeThumbnail, _studentSlideIndex, _index);
			_studentSlideIndex = -1;
			_index = -1;
			_updateThumbnailCallback = null;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(UpdateThumbnailRequestEventManager))
		{
			UpdateThumbnailRequestEventArgs e2 = (UpdateThumbnailRequestEventArgs)e;
			_studentSlideIndex = e2.ParentIndex;
			_index = e2.Index;
			_updateThumbnailCallback = e2.UpdateThumbnailCallback;
			if (e2.Delay)
			{
				if (((DependencyObject)(object)UIHelpers.RootVisual).IsAncestorOf((DependencyObject)(object)_templateControl))
				{
					_screenShotTimer.Start();
				}
			}
			else
			{
				TakeSnapShot();
			}
		}
		return true;
	}

}
