using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

[Export(typeof(IPushRibbonContent))]
public class DebuggingPushRibbonContentProvider : IPushRibbonContent
{
	public const string ContractName = "NationalInstruments.PlatformFramework.Diagnostics.Debugging.RibbonGroup";

	private CommandBindingCollection _commandBindings;

	private InputBindingCollection _inputBindings;

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[ImportMany("NationalInstruments.PlatformFramework.Diagnostics.Debugging.RibbonGroup")]
	public IEnumerable<RibbonGroup> RibbonContentProviders { get; set; }

	public CommandBindingCollection CommandBindings => _commandBindings;

	public InputBindingCollection InputBindings => _inputBindings;

	public DebuggingPushRibbonContentProvider()
	{
		_commandBindings = new CommandBindingCollection();
		_inputBindings = new InputBindingCollection();
	}

	public IEnumerable<Control> CreateProjectRibbonContent()
	{
		List<Control> list = new List<Control>();
		RibbonTab ribbonTab = new RibbonTab();
		ribbonTab.SetName("Debugging");
		list.Add((Control)(object)ribbonTab);
		foreach (RibbonGroup ribbonContentProvider in RibbonContentProviders)
		{
			ribbonTab.AddGroup(ribbonContentProvider);
		}
		return list;
	}

	public IEnumerable<Control> CreateViewRibbonContent()
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForDocument(Document document)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForElement(FrameworkElement element)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForSelection(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	public IEnumerable<Control> CreateRibbonContentForToolWindow(Guid toolWindowType, Control toolWindow)
	{
		return null;
	}
}
