using System;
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

public partial class RevertToEmptyOrMediaControlButton : UserControl
{


	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	public RevertToEmptyOrMediaControlButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += RevertToEmptyOrMediaControlButton_FirstLoaded;
	}

	private void RevertToEmptyOrMediaControlButton_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RevertToEmptyOrMediaControlButton_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		if (MEFAndSerializationHelper != null)
		{
			if (((FrameworkElement)this).DataContext is IMediaSimpleData && ((IMediaSimpleData)((FrameworkElement)this).DataContext).CreatedByMediaControl)
			{
				AbstractSimpleData mEFObject = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>("Media");
				GuidedHelpViewModel.ReplaceSimpleControl((DependencyObject)(object)this, mEFObject);
			}
			else
			{
				AbstractSimpleData mEFObject2 = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>("Empty");
				GuidedHelpViewModel.ReplaceSimpleControl((DependencyObject)(object)this, mEFObject2);
			}
		}
	}

}
