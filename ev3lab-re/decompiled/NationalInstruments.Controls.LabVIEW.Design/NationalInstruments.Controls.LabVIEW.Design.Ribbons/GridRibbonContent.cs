using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(GridModelElement), typeof(Grid))]
public class GridRibbonContent : IProvideRibbonContent
{
	private GridRowsAndColumnsRibbonGroup _rowsAndColumnsGroup;

	private GridColumnDefinitionSizeRibbonGroup _columnSizeGroup;

	private GridRowDefinitionSizeRibbonGroup _rowSizeGroup;

	private GridRowsAndColumnsRibbonGroup RowsAndColumnsGroup
	{
		get
		{
			if (_rowsAndColumnsGroup == null)
			{
				_rowsAndColumnsGroup = new GridRowsAndColumnsRibbonGroup();
			}
			return _rowsAndColumnsGroup;
		}
	}

	private GridColumnDefinitionSizeRibbonGroup ColumnSizeGroup
	{
		get
		{
			if (_columnSizeGroup == null)
			{
				_columnSizeGroup = new GridColumnDefinitionSizeRibbonGroup();
			}
			return _columnSizeGroup;
		}
	}

	private GridRowDefinitionSizeRibbonGroup RowSizeGroup
	{
		get
		{
			if (_rowSizeGroup == null)
			{
				_rowSizeGroup = new GridRowDefinitionSizeRibbonGroup();
			}
			return _rowSizeGroup;
		}
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<Grid> source = elements.Select((IDesignerItem item) => item.View).OfType<Grid>();
		if (source.Count() == 1)
		{
			Grid visualElement = source.First();
			GridModelElement element = (GridModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
			RowDefinitionsPropertyViewModel rowDefinitionsPropertyViewModel = new RowDefinitionsPropertyViewModel(element);
			ColumnDefinitionsPropertyViewModel columnDefinitionsPropertyViewModel = new ColumnDefinitionsPropertyViewModel(element);
			GridViewModelWrapper dataContext = new GridViewModelWrapper(rowDefinitionsPropertyViewModel, columnDefinitionsPropertyViewModel);
			GridRowsAndColumnsRibbonGroup rowsAndColumnsGroup = RowsAndColumnsGroup;
			((FrameworkElement)rowsAndColumnsGroup).DataContext = dataContext;
			GridColumnDefinitionSizeRibbonGroup columnSizeGroup = ColumnSizeGroup;
			((FrameworkElement)columnSizeGroup).DataContext = columnDefinitionsPropertyViewModel;
			GridRowDefinitionSizeRibbonGroup rowSizeGroup = RowSizeGroup;
			((FrameworkElement)rowSizeGroup).DataContext = rowDefinitionsPropertyViewModel;
			return new Control[3]
			{
				(Control)rowsAndColumnsGroup,
				(Control)rowSizeGroup,
				(Control)columnSizeGroup
			};
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
