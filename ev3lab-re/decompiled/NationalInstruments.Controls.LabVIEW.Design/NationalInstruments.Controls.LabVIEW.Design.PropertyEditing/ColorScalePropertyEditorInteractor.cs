using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class ColorScalePropertyEditorInteractor : IAsyncTransactionCreator
{
	private ColorScalePropertyEditor _editor;

	private ITransactionManager _manager;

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

	public ColorScalePropertyEditorInteractor(ColorScalePropertyEditor editor)
	{
		_editor = editor;
	}

	public void AddMarker()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		ColorScaleMarkerCollection colorScaleMarkerCollection = CreateCollectionForEditing();
		double num = 0.0;
		double value = 0.0;
		if (_editor.ColorScale != null && _editor.ColorScale.Markers != null && _editor.ColorScale.Markers.Count > 0)
		{
			if (_editor.ColorScale.Markers.Count >= 2)
			{
				num = _editor.ColorScale.Markers[1].Value - _editor.ColorScale.Markers[0].Value;
			}
			value = _editor.ColorScale.Markers[_editor.ColorScale.Markers.Count - 1].Value + num;
		}
		ColorScaleMarker item = new ColorScaleMarker(value, Colors.White);
		colorScaleMarkerCollection.Add(item);
		_editor.ColorScale = CopyColorScale(colorScaleMarkerCollection);
	}

	public void DeleteMarker(ColorScaleMarker marker)
	{
		if (_editor.ColorScale.Markers.Count > 2)
		{
			ColorScaleMarkerCollection colorScaleMarkerCollection = CreateCollectionForEditing();
			colorScaleMarkerCollection.Remove(marker);
			_editor.ColorScale = CopyColorScale(colorScaleMarkerCollection);
		}
	}

	internal ColorDataScale CopyColorScale()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		ColorDataScale colorDataScale = new ColorDataScale();
		colorDataScale.Adjuster = _editor.ColorScale.Adjuster;
		colorDataScale.Range = _editor.ColorScale.Range;
		colorDataScale.HighColor = _editor.ColorScale.HighColor;
		colorDataScale.LowColor = _editor.ColorScale.LowColor;
		return colorDataScale;
	}

	internal ColorDataScale CopyColorScale(ColorScaleMarkerCollection markers)
	{
		ColorDataScale colorDataScale = CopyColorScale();
		colorDataScale.Markers.AddRange(markers);
		return colorDataScale;
	}

	internal ColorScaleMarkerCollection CreateCollectionForEditing()
	{
		ColorScaleMarkerCollection colorScaleMarkerCollection = new ColorScaleMarkerCollection();
		if (_editor.ColorScale != null)
		{
			foreach (ColorScaleMarker marker in _editor.ColorScale.Markers)
			{
				colorScaleMarkerCollection.Add(marker);
			}
		}
		return colorScaleMarkerCollection;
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
