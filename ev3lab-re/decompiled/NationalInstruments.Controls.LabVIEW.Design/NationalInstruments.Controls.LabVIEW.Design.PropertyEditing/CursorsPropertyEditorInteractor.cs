using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class CursorsPropertyEditorInteractor : IAsyncTransactionCreator
{
	private CursorsPropertyEditor _editor;

	private RadialGradientBrush _defaultFill;

	private Brush _defaultStroke;

	private ITransactionManager _manager;

	private EditCursorDialog _dialog;

	public ITransactionManager TransactionManager
	{
		get
		{
			if (_manager != null)
			{
				return _manager;
			}
			if (_editor.GraphModel != null)
			{
				return _editor.GraphModel.TransactionManager;
			}
			return null;
		}
		set
		{
			_manager = value;
		}
	}

	public CursorsPropertyEditorInteractor(CursorsPropertyEditor editor)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		_editor = editor;
		_defaultFill = new RadialGradientBrush();
		GradientStopCollection val = new GradientStopCollection();
		GradientStop val2 = new GradientStop();
		val2.Color = Colors.Yellow;
		val2.Offset = 0.0;
		GradientStop val3 = new GradientStop();
		val3.Color = Colors.DarkGray;
		val3.Offset = 1.0;
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val3);
		((GradientBrush)_defaultFill).GradientStops = val;
		_defaultStroke = (Brush)new SolidColorBrush(Colors.DarkGray);
	}

	public void AddCursor()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		_ = _editor.Cursors.Count;
		string text = "Cursor";
		if (_editor.Cursors != null && _editor.Cursors.Count > 0)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < _editor.Cursors.Count; i++)
				{
					if (_editor.Cursors[i].Label == text + num)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					num++;
				}
			}
		}
		Cursor cursor = new Cursor();
		((DependencyObject)cursor).SetValue(LayeredGraph.PositionProperty, (object)GraphLayerPosition.AbovePlots);
		cursor.SnapToData = false;
		cursor.AllowablePlots = PlotsToSearch.Any;
		cursor.TargetBrush = (Brush)(object)_defaultFill;
		cursor.CrosshairBrush = _defaultStroke;
		cursor.TargetSize = new Size(9.0, 9.0);
		cursor.Label = text + num;
		CursorCollection cursorCollection = new CursorCollection();
		cursorCollection.AddRange(_editor.Cursors);
		cursorCollection.Add(cursor);
		_editor.Cursors = cursorCollection;
	}

	public void LaunchDialog(XamlElement cursorModel)
	{
		if (cursorModel != null && cursorModel.TransactionManager != null)
		{
			cursorModel.TransactionManager.BeginAsyncTransaction("Change cursor properties", this);
			_dialog = new EditCursorDialog(cursorModel);
			_dialog.ShowModal((DependencyObject)(object)_editor, CursorsDialogCloseHandler, null);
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

	private void CursorsDialogCloseHandler(BaseWindow who, object userState)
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

	public void DeleteCursor(Cursor cursor)
	{
		CursorCollection cursorCollection = new CursorCollection();
		cursorCollection.AddRange(_editor.Cursors);
		cursorCollection.Remove(cursor);
		_editor.Cursors = cursorCollection;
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
