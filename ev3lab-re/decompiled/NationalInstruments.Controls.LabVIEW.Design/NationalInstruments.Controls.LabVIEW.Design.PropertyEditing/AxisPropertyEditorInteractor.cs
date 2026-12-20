using System.Windows;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class AxisPropertyEditorInteractor : IAsyncTransactionCreator
{
	private AxisPropertyEditor _editor;

	private EditAxisDialog _dialog;

	private ITransactionManager _manager;

	public ITransactionManager TransactionManager
	{
		get
		{
			if (_manager != null)
			{
				return _manager;
			}
			if (_editor.AxisModel != null)
			{
				return _editor.AxisModel.TransactionManager;
			}
			return null;
		}
		set
		{
			_manager = value;
		}
	}

	public AxisPropertyEditorInteractor(AxisPropertyEditor editor)
	{
		_editor = editor;
	}

	public void LaunchDialog()
	{
		if (_editor.AxisModel != null && _editor.AxisModel.TransactionManager != null)
		{
			TransactionManager.BeginAsyncTransaction("Configuring axis options", this);
			_dialog = new EditAxisDialog(_editor.AxisModel);
			_dialog.ShowModal((DependencyObject)(object)_editor, AxesDialogCloseHandler, _editor.Axis);
		}
	}

	public void CloseDialog(bool cancel)
	{
		if (_dialog != null)
		{
			_dialog.DialogOK = cancel;
			_dialog.Close();
		}
	}

	private void AxesDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dialog.DialogOK)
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
