using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityDocumentEditControl : DocumentEditControl
{
	public ActivityControl ActivityControl => _activityControl;





	public override DesignerEditControl Designer => null;

	public ActivityDocumentEditControl()
	{
		InitializeComponent();
	}

	protected override void Initialize()
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			GuidedHelpViewModel guidedHelpViewModel = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CreateInstance<GuidedHelpViewModel>();
			guidedHelpViewModel.Initialize((GuidedHelpModel)((ActivityDocument)EditorInfo.Document).Activity.Children[0]);
			((FrameworkElement)this).DataContext = guidedHelpViewModel;
			base.Initialize();
		}
	}

}
