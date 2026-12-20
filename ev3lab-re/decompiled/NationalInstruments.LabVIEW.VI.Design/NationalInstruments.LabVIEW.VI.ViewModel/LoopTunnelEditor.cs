using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LoopTunnelEditor : ElementBoundsViewModel
{
	public LoopTunnel LoopTunnel => (LoopTunnel)Element;

	public bool AutoIndex
	{
		get
		{
			return ConvertToDefault((bool?)GetProperty((LoopTunnel model) => model.AutoIndex));
		}
		set
		{
			using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Update AutoIndex", TransactionPurpose.User);
			Execute((LoopTunnel model) =>
			{
				model.AutoIndex = value;
			});
			activeTransaction.Commit();
		}
	}

	public bool CanSetAutoIndex => ConvertToDefault((bool?)GetProperty((LoopTunnel model) => model.CanSetAutoIndex));

	public LoopTunnelEditor(LoopTunnel model)
		: base(model)
	{
	}

	public LoopTunnelEditor(IEnumerable<LoopTunnel> models)
		: base(models.Cast<Element>())
	{
	}

	public override void AddCommandBindings(UIElement element)
	{
		base.AddCommandBindings(element);
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LoopTunnelAutoIndex, HandleAutoIndex, HandleCanAutoIndex));
		element.GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.LoopTunnelReplaceWithShiftRegister, HandleReplaceWithShift));
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "AutoIndex")
		{
			NotifyPropertyChanged(propertyName);
		}
	}

	private void HandleAutoIndex(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessAutoIndex();
	}

	internal void ProcessAutoIndex()
	{
		AutoIndex = !AutoIndex;
	}

	private void HandleCanAutoIndex(object sender, CanExecuteRoutedEventArgs e)
	{
		if (e.Parameter is ICheckableCommandParameter checkableCommandParameter)
		{
			checkableCommandParameter.IsChecked = AutoIndex;
		}
		e.CanExecute = CanSetAutoIndex;
	}

	private void HandleReplaceWithShift(object sender, ExecutedRoutedEventArgs e)
	{
		ProcessReplaceWithShift();
	}

	internal void ProcessReplaceWithShift()
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Replace with Shift", TransactionPurpose.User);
		Execute((LoopTunnel model) =>
		{
			model.ConvertToShiftRegister();
		});
		activeTransaction.Commit();
	}
}
