using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphCursorsAdvancedRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup, IAsyncTransactionCreator
{
	private Graph _graph;

	private GraphModelElement _graphModel;

	private EditCursorDialog _dlg;



	public ITransactionManager TransactionManager => _graphModel.TransactionManager;

	public GraphCursorsAdvancedRibbonGroup(IEnumerable<FrameworkElement> elements)
	{
		_graph = elements.FirstOrDefault((FrameworkElement element) => element is Graph) as Graph;
		_graphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_graph) as GraphModelElement;
		InitializeComponent();
	}

	private void RibbonButton_Activate(object sender, ActivateEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (FrameworkElement)sender;
		_dlg = new EditCursorDialog(_graphModel.SelectedCursor);
		_dlg.ShowModal((DependencyObject)(object)this, CursorsDialogCloseHandler, null);
	}

	private void CursorsDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dlg.DialogOK)
		{
			CompleteTransaction(cancel: true);
		}
		else
		{
			CompleteTransaction(cancel: false);
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

}
