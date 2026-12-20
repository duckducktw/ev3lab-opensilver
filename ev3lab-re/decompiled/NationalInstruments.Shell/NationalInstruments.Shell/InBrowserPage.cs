using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell;

public partial class InBrowserPage : UserControl, IPartImportsSatisfiedNotification, IApplicationPage
{
	private string _productName;








	public string ProductName => _productName;

	[Import]
	public ICompositionHost Host { get; set; }

	public InBrowserPage(string productName)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		InitializeComponent();
		_productName = productName;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		((UIElement)this).MouseRightButtonDown += HandleMouseRightButton;
		((UIElement)this).MouseRightButtonUp += HandleMouseRightButton;
	}

	private void HandleMouseRightButton(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	public void ShowShell()
	{
		((UIElement)ContentRoot).Visibility = (Visibility)0;
	}

	public void HandleShellInitialized()
	{
		((UIElement)LoadingOverlay).Visibility = (Visibility)1;
	}

	public void HandleUpdateAvailable()
	{
		((UIElement)AppUpdatedPanel).Visibility = (Visibility)0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void AppUpdatedPanel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((UIElement)AppUpdatedPanel).Visibility = (Visibility)1;
	}

	public void OnImportsSatisfied()
	{
		CompositionBatch batch = new CompositionBatch();
		batch.AddPart(_studioWindow);
		Host.CompositionContainer.Compose(batch);
	}

}
