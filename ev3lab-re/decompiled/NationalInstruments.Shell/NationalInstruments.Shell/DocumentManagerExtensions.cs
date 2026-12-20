using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public static class DocumentManagerExtensions
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "This is the common implementation for WPF / SL")]
	public static void AddOpenProjectCommands(this IDocumentManager documentManager, RibbonButton button)
	{
		documentManager.AddOpenProjectCommands(((ItemsControl)button.Popup).Items);
	}

	public static void AddOpenProjectCommands(this IDocumentManager documentManager, RibbonDropDownButton button)
	{
		documentManager.AddOpenProjectCommands(button.Items);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "LabVIEW", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "LabVIEW", Justification = "TODO")]
	public static void AddOpenProjectCommands(this IDocumentManager documentManager, ItemCollection items)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		TextBlock val = new TextBlock();
		val.Text = "LabVIEW Project";
		val.FontSize = 11.0;
		val.Foreground = (Brush)(object)Brushes.DarkGray;
		((FrameworkElement)val).Margin = new Thickness(4.0, 2.0, 0.0, 2.0);
		((PresentationFrameworkCollection<object>)(object)items).Add((object)val);
		foreach (RibbonCommand openProjectCommand in documentManager.OpenProjectCommands)
		{
			RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
			ribbonMenuItem.Command = openProjectCommand;
			((PresentationFrameworkCollection<object>)(object)items).Add((object)ribbonMenuItem);
		}
		System.Windows.Controls.Separator separator = new System.Windows.Controls.Separator();
		((PresentationFrameworkCollection<object>)(object)items).Add((object)separator);
		val = new TextBlock();
		val.Text = "LabVIEW Zip Project";
		val.FontSize = 11.0;
		val.Foreground = (Brush)(object)Brushes.DarkGray;
		((FrameworkElement)val).Margin = new Thickness(4.0, 2.0, 0.0, 2.0);
		((PresentationFrameworkCollection<object>)(object)items).Add((object)val);
		RibbonMenuItem ribbonMenuItem2 = new RibbonMenuItem();
		ribbonMenuItem2.Command = ShellCommands.ImportProject;
		ribbonMenuItem2.Text = "This Computer";
		((PresentationFrameworkCollection<object>)(object)items).Add((object)ribbonMenuItem2);
	}
}
