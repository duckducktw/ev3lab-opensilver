using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityViewerSlideView : UserControl, IPartImportsSatisfiedNotification
{
	public Grid SlideContentGrid => _slideContentGrid;





	[Import]
	public IGetCopyrightYear GetCopyrightYear { get; set; }


	public ActivityViewerSlideView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ActivityViewerSlideView_Loaded;
	}

	private void ActivityViewerSlideView_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ActivityViewerSlideView_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void OnImportsSatisfied()
	{
		_copyrightText.Text = $"©{GetCopyrightYear.CopyrightYear} The LEGO Group.";
	}

}
