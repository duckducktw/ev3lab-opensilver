using System.Linq;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

internal class AxesPropertyEditorInteractor
{
	private AxesPropertyEditor _editor;

	private AxisObjectCollection _xAxes;

	private AxisObjectCollection _yAxes;

	internal AxisObjectCollection XAxes => _xAxes;

	internal AxisObjectCollection YAxes => _yAxes;

	public AxesPropertyEditorInteractor(AxesPropertyEditor editor)
	{
		_editor = editor;
	}

	public void AddXAxis()
	{
		AxisCollection axisCollection = CreateCollectionForEditing();
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Orientation = (Orientation)1;
		axisCollection.Add(doubleAxis);
		_editor.Axes = axisCollection;
	}

	public void AddYAxis()
	{
		AxisCollection axisCollection = CreateCollectionForEditing();
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Orientation = (Orientation)0;
		axisCollection.Add(doubleAxis);
		_editor.Axes = axisCollection;
	}

	public void DeleteAxis(AxisObject element)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis axis = element.Axis;
		if (((int)axis.Orientation == 1 && Enumerable.Count(_editor.Axes, (ICartesianAxis t) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)t.Orientation == 1;
		}) > 1) || ((int)axis.Orientation == 0 && Enumerable.Count(_editor.Axes, (ICartesianAxis t) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)t.Orientation == 0;
		}) > 1))
		{
			AxisCollection axisCollection = CreateCollectionForEditing();
			axisCollection.Remove(axis);
			_editor.Axes = axisCollection;
		}
	}

	public void RefreshAxesCollections()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_xAxes = new AxisObjectCollection();
		_yAxes = new AxisObjectCollection();
		foreach (ICartesianAxis axis in _editor.Axes)
		{
			if ((int)axis.Orientation == 0)
			{
				_yAxes.Add(new AxisObject((DoubleAxis)axis));
			}
			else
			{
				_xAxes.Add(new AxisObject((DoubleAxis)axis));
			}
		}
	}

	private AxisCollection CreateCollectionForEditing()
	{
		AxisCollection axisCollection = new AxisCollection();
		if (_editor.Axes != null)
		{
			foreach (DoubleAxis axis in _editor.Axes)
			{
				axisCollection.Add(axis);
			}
		}
		return axisCollection;
	}
}
