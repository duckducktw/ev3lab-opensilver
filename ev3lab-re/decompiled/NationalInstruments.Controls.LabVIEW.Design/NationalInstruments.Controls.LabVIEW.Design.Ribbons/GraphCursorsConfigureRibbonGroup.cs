using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphCursorsConfigureRibbonGroup : RibbonGroup, IAsyncTransactionCreator, IWeakEventListener
{
	private EditCursorDialog _dlg;

	private GraphModelElement _graphModel;





	public GraphModelElement GraphModel
	{
		get
		{
			return _graphModel;
		}
		set
		{
			if (_graphModel == value)
			{
				return;
			}
			if (_graphModel != null)
			{
				PropertyChangedEventManager.RemoveListener(_graphModel, this, "SelectedCursor");
			}
			_graphModel = value;
			if (_graphModel != null)
			{
				PropertyChangedEventManager.AddListener(_graphModel, this, "SelectedCursor");
				if (_graphModel.SelectedCursor == null)
				{
					((Control)this).IsEnabled = false;
				}
				else
				{
					((Control)this).IsEnabled = true;
				}
			}
		}
	}

	public ITransactionManager TransactionManager
	{
		get
		{
			if (GraphModel != null)
			{
				return GraphModel.TransactionManager;
			}
			return null;
		}
	}

	public GraphCursorsConfigureRibbonGroup(GraphModelElement graphModel)
	{
		GraphModel = graphModel;
		InitializeComponent();
		((ItemsControl)_snapSelector).ItemsSource = new bool[2] { true, false };
		((ItemsControl)_allowablePlotsSelector).ItemsSource = new PlotsToSearch[2]
		{
			PlotsToSearch.Any,
			PlotsToSearch.Single
		};
		ShowDialogLauncher = GraphModel.SelectedCursor != null;
	}

	private void RibbonGroupLaunchDialog(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (FrameworkElement)sender;
		if (GraphModel != null)
		{
			GraphModel.TransactionManager.BeginAsyncTransaction("Configuring cursor options through ribbon", this);
			_dlg = new EditCursorDialog(GraphModel.SelectedCursor);
			_dlg.ShowModal((DependencyObject)(object)this, CursorDialogCloseHandler, null);
		}
	}

	private void CursorDialogCloseHandler(BaseWindow who, object userState)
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

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedCursor")
			{
				if (GraphModel != null && GraphModel.SelectedCursor != null)
				{
					ShowDialogLauncher = true;
					((Control)this).IsEnabled = true;
				}
				else
				{
					ShowDialogLauncher = false;
					((Control)this).IsEnabled = false;
				}
				result = true;
			}
		}
		return result;
	}

}
