using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

[Export]
public class CreateRunSelectedVI : X3SelectionAnalyzer
{
	[Import]
	public CurrentProjectSupport ProjectSupport { get; set; }

	public bool Create()
	{
		if (!VerifySelectionIsNonEmpty())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.RunSelectedNotOnDiagramError);
			return false;
		}
		if (!VerifySelectionTree())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.RunSelectedInvalidSelectionError1);
			return false;
		}
		BlockDiagram blockDiagram = (ProjectSupport.RunSelected as VIDocument).VirtualInstrument.BlockDiagram;
		using (IActiveTransaction activeTransaction = blockDiagram.TransactionManager.BeginTransaction("clear run selected vi", TransactionPurpose.NonUser))
		{
			blockDiagram.Nodes.ToList().ForEach((Node n) =>
			{
				n.Delete();
			});
			activeTransaction.Commit();
		}
		CreateRunSelectedVIUserInteraction userInteraction = Host.CreateInstance<CreateRunSelectedVIUserInteraction>();
		CreateRunSelectedVIFromSelection createRunSelectedVIFromSelection = new CreateRunSelectedVIFromSelection(Host, userInteraction, ProjectSupport.RunSelected);
		createRunSelectedVIFromSelection.Execute();
		SelectionTool.EnsureSelectionSanity(notify: true, force: true, queueSelection: false);
		using (IActiveTransaction activeTransaction2 = blockDiagram.TransactionManager.BeginTransaction("update data accessors", TransactionPurpose.NonUser))
		{
			foreach (ConfigurableMethodCall item in blockDiagram.Nodes.OfType<ConfigurableMethodCall>().ToList())
			{
				foreach (Terminal inputTerminal in item.InputTerminals)
				{
					if (inputTerminal.Connected && inputTerminal.DataType != X3SequenceWireDataType.DataType)
					{
						Element parent = (inputTerminal.ConnectedTerminal.Parent as Wire).SourceTerminal.ConnectedTerminal.Parent;
						if (parent is DataAccessor)
						{
							parent.Delete();
						}
					}
					else if (!inputTerminal.Connected && inputTerminal.DataType == X3SequenceWireDataType.DataType)
					{
						DataAccessor dataAccessor = DataAccessor.CreateFromTerminal(inputTerminal as WireableTerminal, createReadDataAccessor: true);
						dataAccessor.Diagram.WireWithin(dataAccessor.OutputTerminals[0] as WireableTerminal, inputTerminal as WireableTerminal);
					}
				}
			}
			activeTransaction2.Commit();
		}
		return true;
	}
}
