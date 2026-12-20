using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleMediaControl : UserControl, ISimpleControl, INotifyPropertyChanged
{
	private bool _editMode;







	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public SimpleMediaControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += SimpleMediaControl_FirstLoaded;
		((FrameworkElement)this).LayoutUpdated += SimpleMediaControl_LayoutUpdated;
	}

	private void SimpleMediaControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SimpleMediaControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void SimpleMediaControl_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).Parent != null)
		{
			((FrameworkElement)_wrapPanel).MaxWidth = ((FrameworkElement)((FrameworkElement)this).Parent).ActualWidth;
		}
	}

	private void Text_Click(object sender, RoutedEventArgs e)
	{
		CreateMediaControl("RichText");
	}

	private void Image_Click(object sender, RoutedEventArgs e)
	{
		CreateMediaControl("Image");
	}

	private void Video_Click(object sender, RoutedEventArgs e)
	{
		CreateMediaControl("Video");
	}

	private void Webcam_Click(object sender, RoutedEventArgs e)
	{
		CreateMediaControl("Webcam");
	}

	private void Sound_Click(object sender, RoutedEventArgs e)
	{
		CreateMediaControl("Sound");
	}

	private void CreateMediaControl(string controlName)
	{
		AbstractSimpleData mEFObject = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>(controlName);
		IMediaSimpleData mediaSimpleData = (IMediaSimpleData)mEFObject;
		mediaSimpleData.SetToCreatedByMediaControl();
		if (_editMode)
		{
			mediaSimpleData.UserEditable = false;
		}
		else
		{
			mediaSimpleData.UserEditable = true;
		}
		GuidedHelpViewModel.ReplaceSimpleControl((DependencyObject)(object)this, mEFObject);
	}

	public void SetMode(bool editMode)
	{
		_editMode = editMode;
		if (editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
