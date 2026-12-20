using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Shell;

public interface IPushRibbonContent
{
	CommandBindingCollection CommandBindings { get; }

	InputBindingCollection InputBindings { get; }

	IEnumerable<Control> CreateProjectRibbonContent();

	IEnumerable<Control> CreateViewRibbonContent();

	IEnumerable<Control> CreateRibbonContentForDocument(Document document);

	IEnumerable<Control> CreateRibbonContentForElement(FrameworkElement element);

	IEnumerable<Control> CreateRibbonContentForSelection(IEnumerable<IDesignerItem> selection);

	IEnumerable<Control> CreateRibbonContentForToolWindow(Guid toolWindowType, Control toolWindow);
}
