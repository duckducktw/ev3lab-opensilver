using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class PlotsPropertyEditorInteractor : IAsyncTransactionCreator
{
	private CartesianPlotsPropertyEditor _editor;

	private EditPlotDialog _dialog;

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

	public PlotsPropertyEditorInteractor(CartesianPlotsPropertyEditor editor)
	{
		_editor = editor;
	}

	public void AddPlot()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		int num = 1;
		int num2 = ((_editor.Plots != null) ? _editor.Plots.Count : 0);
		string text = "Plot";
		if (_editor.Plots != null && _editor.Plots.Count > 0)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < _editor.Plots.Count; i++)
				{
					if ((string)_editor.Plots[i].Label == text + num)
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
		PlotCollection plotCollection = CreateCollectionForEditing();
		Plot plot = new Plot();
		Color red = Colors.Red;
		PlotRendererGroup plotRendererGroup = new PlotRendererGroup();
		LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
		PointPlotRenderer pointPlotRenderer = new PointPlotRenderer();
		AreaPlotRenderer areaPlotRenderer = new AreaPlotRenderer();
		BarPlotRenderer barPlotRenderer = new BarPlotRenderer();
		barPlotRenderer.Stroke = null;
		barPlotRenderer.Fill = null;
		if (num2 > 0)
		{
			PlotRendererGroup plotRendererGroup2 = _editor.Plots[num2 - 1].Renderer as PlotRendererGroup;
			LinePlotRenderer linePlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<LinePlotRenderer>().FirstOrDefault();
			PointPlotRenderer pointPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<PointPlotRenderer>().FirstOrDefault();
			AreaPlotRenderer areaPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<AreaPlotRenderer>().FirstOrDefault();
			BarPlotRenderer barPlotRenderer2 = plotRendererGroup2.PlotRenderers.OfType<BarPlotRenderer>().FirstOrDefault();
			if (linePlotRenderer2 != null)
			{
				if (linePlotRenderer2.Stroke != null)
				{
					linePlotRenderer.Stroke = (Brush)new SolidColorBrush(red);
				}
				linePlotRenderer.StrokeDashArray = linePlotRenderer2.StrokeDashArray;
			}
			if (pointPlotRenderer2 != null)
			{
				if (pointPlotRenderer2.Fill != null)
				{
					pointPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
				}
				if (pointPlotRenderer2.Stroke != null)
				{
					pointPlotRenderer.Stroke = pointPlotRenderer2.Stroke;
				}
				pointPlotRenderer.Size = pointPlotRenderer2.Size;
				pointPlotRenderer.Shape = pointPlotRenderer2.Shape;
			}
			if (areaPlotRenderer2 != null)
			{
				if (areaPlotRenderer2.Fill != null)
				{
					areaPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
				}
				areaPlotRenderer.FillBaseline = areaPlotRenderer2.FillBaseline;
			}
			if (barPlotRenderer2 != null)
			{
				if (barPlotRenderer2.Fill != null)
				{
					barPlotRenderer.Fill = (Brush)new SolidColorBrush(red);
				}
				if (barPlotRenderer2.Stroke != null)
				{
					barPlotRenderer.Stroke = barPlotRenderer2.Stroke;
				}
				barPlotRenderer.BarWidth = barPlotRenderer2.BarWidth;
				barPlotRenderer.FillBaseline = barPlotRenderer2.FillBaseline;
			}
		}
		plotRendererGroup.PlotRenderers.Add(areaPlotRenderer);
		plotRendererGroup.PlotRenderers.Add(barPlotRenderer);
		plotRendererGroup.PlotRenderers.Add(linePlotRenderer);
		plotRendererGroup.PlotRenderers.Add(pointPlotRenderer);
		plot.Renderer = plotRendererGroup;
		plot.Label = text + num;
		plotCollection.Add(plot);
		_editor.Plots = plotCollection;
	}

	public void DeletePlot(Plot plot)
	{
		int num = ((_editor.Plots != null) ? _editor.Plots.Count : 0);
		if (num > 1)
		{
			PlotCollection plotCollection = CreateCollectionForEditing();
			plotCollection.Remove(plot);
			_editor.Plots = plotCollection;
		}
	}

	public void LaunchDialog(IPlot plot)
	{
		int index = _editor.PlotsModel.IndexOfObject(plot);
		XamlElement xamlElement = _editor.PlotsModel[index];
		if (xamlElement != null && xamlElement.TransactionManager != null)
		{
			xamlElement.TransactionManager.BeginAsyncTransaction("Change plot properties", this);
			_dialog = new EditPlotDialog(xamlElement);
			_dialog.ShowModal((DependencyObject)(object)_editor, PlotsDialogCloseHandler, plot);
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

	private void PlotsDialogCloseHandler(BaseWindow who, object userState)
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

	private PlotCollection CreateCollectionForEditing()
	{
		PlotCollection plotCollection = new PlotCollection();
		if (_editor.Plots != null)
		{
			foreach (Plot plot in _editor.Plots)
			{
				plotCollection.Add(plot);
			}
		}
		return plotCollection;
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
