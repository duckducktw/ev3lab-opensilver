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

public class WhileLoopEditor : LoopEditor
{
	public WhileLoop WhileLoop => (WhileLoop)Element;

	public WhileLoopEditor(WhileLoop loop)
		: base(loop)
	{
	}

	public WhileLoopEditor(IEnumerable<WhileLoop> loops)
		: base(loops.Cast<Loop>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.WhileReplaceWithForLoopCommand, HandleReplaceWithForLoop));
	}

	public void ReplaceWithForLoop()
	{
		ICompositionHost host = WhileLoop.File.Host;
		List<Element> list = new List<Element>();
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Replace with For Loop", TransactionPurpose.User))
		{
			activeTransaction.AddTag(new BasicTag(Loop.ReplaceTag));
			list.Add(WhileLoop.ReplaceWithForLoop());
			activeTransaction.Commit();
		}
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(host);
		if (activeDesigner != null)
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)activeDesigner)?.SelectItems(list);
		}
	}

	protected override void NotifyPropertyChanged(string name)
	{
		base.NotifyPropertyChanged(name);
		if (name == "Element")
		{
			NotifyPropertyChanged("WhileLoop");
		}
	}

	private void HandleReplaceWithForLoop(object sender, ExecutedRoutedEventArgs e)
	{
		ReplaceWithForLoop();
	}
}
