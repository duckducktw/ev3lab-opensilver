using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class CursorViewModelCollection : XamlElementViewModelCollection
{
	private List<CursorViewModel> _activeViews = new List<CursorViewModel>();

	private static PropertyIdentifier _targetSizePropIdentifier = new PropertyIdentifier("TargetSize");

	private static PropertyIdentifier _snapToDataPropIdentifier = new PropertyIdentifier("SnapToData");

	private static PropertyIdentifier _horizontalCrosshairLengthPropIdentifier = new PropertyIdentifier("HorizontalCrosshairLength");

	private static PropertyIdentifier _verticalCrosshairLengthPropIdentifier = new PropertyIdentifier("VerticalCrosshairLength");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	private static PropertyIdentifier _targetBrushPropIdentifier = new PropertyIdentifier("TargetBrush");

	private static PropertyIdentifier _targetShapePropIdentifier = new PropertyIdentifier("TargetShape");

	private static PropertyIdentifier _crosshairBrushPropIdentifier = new PropertyIdentifier("CrosshairBrush");

	private static PropertyIdentifier _crosshairThicknessPropIdentifier = new PropertyIdentifier("CrosshairThickness");

	private static PropertyIdentifier _allowablePlotsPropIdentifier = new PropertyIdentifier("AllowablePlots");

	public CursorViewModelCollection(GraphCursorsViewModel owner, ListModelElement model)
		: base(owner)
	{
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		CursorViewModel cursorViewModel = new CursorViewModel(this, element);
		_activeViews.Add(cursorViewModel);
		return cursorViewModel;
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Cursor cursor = (Cursor)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(Cursor), new object[0]);
		xamlElement.SetValueProperty(_snapToDataPropIdentifier, cursor.SnapToData);
		xamlElement.SetValueProperty(_allowablePlotsPropIdentifier, cursor.AllowablePlots);
		xamlElement.SetValueProperty(_labelPropIdentifier, cursor.Label);
		xamlElement.SetValueProperty(_targetSizePropIdentifier, cursor.TargetSize);
		xamlElement.SetValueProperty(_targetBrushPropIdentifier, cursor.TargetBrush);
		xamlElement.SetValueProperty(_targetShapePropIdentifier, cursor.TargetShape);
		xamlElement.SetValueProperty(_crosshairBrushPropIdentifier, cursor.CrosshairBrush);
		xamlElement.SetValueProperty(_crosshairThicknessPropIdentifier, cursor.CrosshairThickness);
		xamlElement.SetValueProperty(_horizontalCrosshairLengthPropIdentifier, cursor.HorizontalCrosshairLength);
		xamlElement.SetValueProperty(_verticalCrosshairLengthPropIdentifier, cursor.VerticalCrosshairLength);
		return xamlElement;
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
		_activeViews.Remove((CursorViewModel)model);
	}
}
