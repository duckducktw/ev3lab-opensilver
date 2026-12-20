using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class ForLoopEditor : LoopEditor
{
	public ForLoop ForLoop => (ForLoop)Element;

	public ForLoopEditor(ForLoop loop)
		: base(loop)
	{
	}

	public ForLoopEditor(IEnumerable<ForLoop> loops)
		: base(loops.Cast<Loop>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ForReplaceWithWhileLoopCommand, HandleReplaceWithWhileLoop));
	}

	public void ReplaceWithWhileLoop()
	{
		ICompositionHost host = ForLoop.File.Host;
		List<Element> list = new List<Element>();
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Replace with While Loop", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(Loop.ReplaceTag));
			list.Add(ForLoop.ReplaceWithWhileLoop());
			activeTransaction.Commit();
		}
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
		if (activeDesigner != null)
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)activeDesigner)?.SelectItems(list);
		}
	}

	private void HandleReplaceWithWhileLoop(object sender, ExecutedRoutedEventArgs e)
	{
		ReplaceWithWhileLoop();
	}
}
