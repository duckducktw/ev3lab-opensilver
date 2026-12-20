using System.Collections.Generic;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Base.View;

public class PrintOptions : Dictionary<PrintOption, bool>
{
	public static List<PrintOptionDescription> ForceLandscapeOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(Printing.NormalLandscapeOptionName, Printing.NormalLandscapeOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-normal.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-normal-white.png", PrintOption.ForceLandscape, enabled: false));
			list.Add(new PrintOptionDescription(Printing.ForceLandscapeOptionName, Printing.ForceLandscapeOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-force-landscape.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-force-landscape-white.png", PrintOption.ForceLandscape, enabled: true));
			return list;
		}
	}

	public static List<PrintOptionDescription> DatalogConfigurationPaletteOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(Printing.ShowDatalogConfigurationPaletteOptionName, Printing.ShowDatalogConfigurationPaletteOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-show-configuration-palette.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-show-configuration-palette-white.png", PrintOption.ShowDatalogConfigurationPalette, enabled: true));
			list.Add(new PrintOptionDescription(Printing.HideDatalogConfigurationPaletteOptionName, Printing.HideDatalogConfigurationPaletteOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-hide-configuration-palette.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-hide-configuration-palette-white.png", PrintOption.ShowDatalogConfigurationPalette, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> DatalogLegendOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(Printing.ShowDatalogLegendOptionName, Printing.ShowDatalogLegendOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-show-legend.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-show-legend-white.png", PrintOption.ShowDatalogLegend, enabled: true));
			list.Add(new PrintOptionDescription(Printing.HideDatalogLegendOptionName, Printing.HideDatalogLegendOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-hide-legend.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-hide-legend-white.png", PrintOption.ShowDatalogLegend, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> DiagramContentOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(Printing.ShowEntireDiagramOptionName, Printing.ShowEntireDiagramOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-entire-view.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-entire-view-white.png", PrintOption.ShowEntireDiagram, enabled: true));
			list.Add(new PrintOptionDescription(Printing.ShowDiagramVisibleAreaOptionName, Printing.ShowDiagramVisibleAreaOptionDescription, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-visible-area.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-visible-area-white.png", PrintOption.ShowEntireDiagram, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> PrintProgramOrContentOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(GeneralEditor.DefaultProgrammingDocumentName, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-entire-view.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-program-entire-view-white.png", PrintOption.Program, enabled: true));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingContent, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-activity.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-activity-white.png", PrintOption.Activity, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> PrintDataLogOrContentOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(GeneralEditor.TooltipExperiment, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-normal.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-datalogging-normal-white.png", PrintOption.Datalogger, enabled: true));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingContent, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-activity.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-activity-white.png", PrintOption.Activity, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> PrintAllPagesOrCurrentOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingAllPages, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-all.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-all-white.png", PrintOption.AllPages, new List<PrintOption>
			{
				PrintOption.CurrentPage,
				PrintOption.SpecificPages
			}));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingCurrentPage, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-current.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-current-white.png", PrintOption.CurrentPage, new List<PrintOption>
			{
				PrintOption.AllPages,
				PrintOption.SpecificPages
			}));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingSpecificPage, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-specific.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-specific-white.png", PrintOption.SpecificPages, new List<PrintOption>
			{
				PrintOption.AllPages,
				PrintOption.CurrentPage
			}));
			return list;
		}
	}

	public static List<PrintOptionDescription> PrintBuildingInstructionsOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingBuildingInstructionsOn, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-building-instructions-on.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-building-instructions-on-white.png", PrintOption.BuildingInstructionsOn, enabled: true));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingBuildingInstructionsOff, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-building-instructions-off.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-building-instructions-off-white.png", PrintOption.BuildingInstructionsOn, enabled: false));
			return list;
		}
	}

	public static List<PrintOptionDescription> PrintStudentAndTeacherOptions
	{
		get
		{
			List<PrintOptionDescription> list = new List<PrintOptionDescription>();
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingStudentSlides, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-student.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-student-white.png", PrintOption.StudentAndTeacher, enabled: false));
			list.Add(new PrintOptionDescription(OnePointOneDictionary.PrintingStudentAndTeacherSlides, string.Empty, "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-student-and-teacher.png", "/NationalInstruments.X3.X3VI.Design;component/View/Printing/Resources/print-student-and-teacher-white.png", PrintOption.StudentAndTeacher, enabled: true));
			return list;
		}
	}

	public PrintOptions()
	{
		Add(PrintOption.ForceLandscape, ForceLandscapeOptions[0].Enabled);
		Add(PrintOption.ShowDatalogConfigurationPalette, DatalogConfigurationPaletteOptions[0].Enabled);
		Add(PrintOption.ShowDatalogLegend, DatalogLegendOptions[0].Enabled);
		Add(PrintOption.ShowEntireDiagram, DiagramContentOptions[0].Enabled);
		Add(PrintOption.BuildingInstructionsOn, PrintBuildingInstructionsOptions[0].Enabled);
		Add(PrintOption.StudentAndTeacher, PrintStudentAndTeacherOptions[0].Enabled);
		Add(PrintOption.AllPages, value: true);
		Add(PrintOption.CurrentPage, value: false);
		Add(PrintOption.SpecificPages, value: false);
	}
}
