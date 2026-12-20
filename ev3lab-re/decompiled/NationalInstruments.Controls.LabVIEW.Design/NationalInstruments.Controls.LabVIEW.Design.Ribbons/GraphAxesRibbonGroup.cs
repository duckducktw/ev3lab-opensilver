using System.Windows;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class GraphAxesRibbonGroup : RibbonGroup, IAsyncTransactionCreator
{
	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	private EditAxisDialog _dlg;

	private XamlElement _axisModel;

	public GraphModelElement GraphModel { get; set; }

	public ITransactionManager TransactionManager => GraphModel.TransactionManager;

	public GraphAxesRibbonGroup()
	{
	}

	public GraphAxesRibbonGroup(GraphModelElement graphModel)
	{
		GraphModel = graphModel;
		_axisModel = GraphModel.SelectedAxis;
	}

	protected void RibbonGroupLaunchDialog(object sender)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (FrameworkElement)sender;
		if (GraphModel != null)
		{
			GraphModel.TransactionManager.BeginAsyncTransaction("Configuring axis options through ribbon", this);
			_axisModel = GraphModel.SelectedAxis;
			_dlg = new EditAxisDialog(_axisModel);
			_dlg.ShowModal((DependencyObject)(object)this, AxesDialogCloseHandler, GraphModel.SelectedAxis);
		}
	}

	private void AxesDialogCloseHandler(BaseWindow who, object userState)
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
