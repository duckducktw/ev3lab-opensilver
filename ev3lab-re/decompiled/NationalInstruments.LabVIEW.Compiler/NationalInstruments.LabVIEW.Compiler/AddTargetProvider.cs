using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.Compiler;

[Export(typeof(IPushRibbonContent))]
public class AddTargetProvider : IPushRibbonContent
{
	private CommandBindingCollection _commandBindings;

	private InputBindingCollection _inputBindings;

	public CommandBindingCollection CommandBindings => _commandBindings;

	public InputBindingCollection InputBindings => _inputBindings;

	public AddTargetProvider()
	{
		_commandBindings = new CommandBindingCollection();
		_inputBindings = new InputBindingCollection();
	}

	public IEnumerable<Control> CreateProjectRibbonContent()
	{
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new AddTargetRibbonGroup());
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
