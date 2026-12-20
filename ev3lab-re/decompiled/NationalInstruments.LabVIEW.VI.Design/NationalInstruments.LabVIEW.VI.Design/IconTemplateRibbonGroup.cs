using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class IconTemplateRibbonGroup : RibbonGroup
{

	public IconTemplateRibbonGroup(VIIconEditorControl iconEditor)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		InitializeComponent();
		int num = (int)((FrameworkElement)(object)this).FindResource("NumTemplates");
		for (int i = 0; i < num + 1; i++)
		{
			RibbonButton ribbonButton = new RibbonButton();
			DataTemplate val;
			if (i == num)
			{
				object obj = Application.Current.Resources[(object)"DefaultIcon"];
				val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			}
			else
			{
				object obj2 = ((FrameworkElement)(object)this).FindResource("_iconTemplate" + i);
				val = (DataTemplate)((obj2 is DataTemplate) ? obj2 : null);
			}
			DependencyObject val2 = val.LoadContent();
			FrameworkElement val3 = (FrameworkElement)(object)((val2 is FrameworkElement) ? val2 : null);
			val3.Width = 56.0;
			val3.Height = 56.0;
			((ContentControl)ribbonButton).Content = val3;
			ApplyTemplateCommand command = (ApplyTemplateCommand)(ribbonButton.Command = new ApplyTemplateCommand
			{
				Template = val3,
				LabelTitle = string.Empty
			});
			ribbonButton.LargeImage = (ImageSource)new BitmapImage(new Uri("/Designer/Resources/BlankImage.PNG", UriKind.Relative));
			ribbonButton.SmallImage = (ImageSource)new BitmapImage(new Uri("/Designer/Resources/BlankImage.PNG", UriKind.Relative));
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)ribbonButton);
			((UIElement)(object)iconEditor).GetCommandBindings().Add(new CommandBinding(command, iconEditor.ApplyIconTemplate));
		}
	}

}
