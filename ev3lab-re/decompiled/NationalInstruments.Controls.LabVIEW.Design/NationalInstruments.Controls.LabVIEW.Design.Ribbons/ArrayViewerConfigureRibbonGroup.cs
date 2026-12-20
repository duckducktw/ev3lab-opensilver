using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class ArrayViewerConfigureRibbonGroup : RibbonGroup
{
	private static readonly PropertyIdentifier _arrayRankIdentifier = new PropertyIdentifier("ArrayRank");

	private ArrayRankDataModel _arrayRankModel;

	private ArrayDimensionDataModel _rowsDataModel;

	private ArrayDimensionDataModel _columnsDataModel;





	public ArrayViewerConfigureRibbonGroup(IEnumerable<ArrayViewerProxy> elements)
	{
		InitializeComponent();
		UpdateFromElements(elements);
	}

	public void UpdateFromElements(IEnumerable<ArrayViewerProxy> models)
	{
		_arrayRankModel = new ArrayRankDataModel(models);
		((FrameworkElement)_arrayRankEditor).DataContext = _arrayRankModel;
		_rowsDataModel = new ArrayDimensionDataModel(models, (Orientation)0);
		((FrameworkElement)_arrayRowsEditor).DataContext = _rowsDataModel;
		_columnsDataModel = new ArrayDimensionDataModel(models, (Orientation)1);
		((FrameworkElement)_arrayColumnsEditor).DataContext = _columnsDataModel;
	}

}
