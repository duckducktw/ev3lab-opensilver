using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;

public partial class AboutControl : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;












	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public VersionProvider VersionProvider { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public AboutControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += AboutControl_FirstLoaded;
	}

	private void AboutControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected Obj, but got Unknown
		//IL_0170: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= AboutControl_FirstLoaded;
		if (!RootEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			RootEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			string text = string.Format(MessagesWarningsErrors.AboutVersionText, VersionProvider.Version.ToString(3) + " (" + Helpers.GetBuildFileVersionDateRevisionInformation() + ")");
			_versionTextBlock.Text = text;
			if (ConfigTokens.EducationVersion)
			{
				_backgroundImage.Source = (ImageSource)new BitmapImage(new Uri("resources/about-bg-edu.png", UriKind.Relative));
				Image seperator = _seperator1;
				Image seperator2 = _seperator2;
				Image seperator3 = _seperator3;
				BitmapImage val = new BitmapImage(new Uri("resources/separator-edu.png", UriKind.Relative));
				ImageSource val2 = (ImageSource)val;
				seperator3.Source = (ImageSource)val;
				ImageSource source = (seperator2.Source = val2);
				seperator.Source = source;
				_labviewLogo.Source = (ImageSource)new BitmapImage(new Uri("resources/ni-logo-edu.png", UriKind.Relative));
				((Control)_aboutLEGOTextBlock).Foreground = (Brush)(object)Brushes.Black;
				((Control)_aboutNITextBlock).Foreground = (Brush)(object)Brushes.Black;
				_versionTextBlock.Foreground = (Brush)(object)Brushes.Black;
				_aboutLEGOTextBlock.Text = MessagesWarningsErrors.AboutLEGOTextEdu;
			}
			else
			{
				_backgroundImage.Source = (ImageSource)new BitmapImage(new Uri("resources/about-bg-retail.png", UriKind.Relative));
				Image seperator4 = _seperator1;
				Image seperator5 = _seperator2;
				Image seperator6 = _seperator3;
				BitmapImage val4 = new BitmapImage(new Uri("resources/separator-retail.png", UriKind.Relative));
				ImageSource val5 = (ImageSource)val4;
				seperator6.Source = (ImageSource)val4;
				ImageSource source2 = (seperator5.Source = val5);
				seperator4.Source = source2;
				_labviewLogo.Source = (ImageSource)new BitmapImage(new Uri("resources/ni-logo-retail.png", UriKind.Relative));
				((Control)_aboutLEGOTextBlock).Foreground = (Brush)(object)Brushes.White;
				((Control)_aboutNITextBlock).Foreground = (Brush)(object)Brushes.White;
				_versionTextBlock.Foreground = (Brush)(object)Brushes.White;
				_aboutLEGOTextBlock.Text = MessagesWarningsErrors.AboutLEGOTextRetail;
			}
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = GeneralDialogs.AboutTitle;
	}

	private void Patent_Click(object sender, RoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		PatentControl content = new PatentControl();
		toolChildWindow.ShowAndInitWindow(content);
	}

}
