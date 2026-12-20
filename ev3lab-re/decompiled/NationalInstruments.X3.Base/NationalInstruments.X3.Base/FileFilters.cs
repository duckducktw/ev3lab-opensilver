using System.Collections.Generic;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Base;

public static class FileFilters
{
	public static List<string> ImageExtensions = new List<string> { ".jpg", ".jpeg", ".png" };

	public static List<string> VideoExtensions = new List<string> { ".mp4", ".asf", ".wmv", ".mov" };

	public static List<string> SoundExtensions = new List<string> { ".mp3", ".wma" };

	public static string EV3Project => GeneralEditor.SingleProjectFilter.MakeFilenameFilter(".ev3");

	public static string Image => GeneralEditor.ImageFilesFilter.MakeFilenameFilterMultipleExtensions(ImageExtensions.ToArray()) + "|" + GeneralEditor.AllFilesFilter.MakeFilenameFilterMultipleExtensions(".*");

	public static string Video => GeneralEditor.VideoFilesFilter.MakeFilenameFilterMultipleExtensions(VideoExtensions.ToArray()) + "|" + GeneralEditor.AllFilesFilter.MakeFilenameFilterMultipleExtensions(".*");

	public static string Sound => GeneralEditor.AudioFilesFilter.MakeFilenameFilterMultipleExtensions(SoundExtensions.ToArray()) + "|" + GeneralEditor.AllFilesFilter.MakeFilenameFilterMultipleExtensions(".*");

	public static string DataSetExport => GeneralEditor.DataSetExportLogFilesFilter.MakeFilenameFilterMultipleExtensions(".csv");

	public static string Xml => GeneralEditor.XmlFilesFilter.MakeFilenameFilterMultipleExtensions(".xml");

	public static string ExportedBlock => GeneralEditor.ExportedBlockFilesFilter.MakeFilenameFilterMultipleExtensions(".ev3b");

	public static string DataLog => GeneralEditor.DataLogDataFilesFilter.MakeFilenameFilterMultipleExtensions(".rdf");

	public static string AllBrickFiles => GeneralEditor.AllBrickFilesFilter.MakeFilenameFilterMultipleExtensions(".rbf", ".rgf", ".rsf", ".rdf", ".rtf") + "|" + GeneralEditor.RXEFilesFilter.MakeFilenameFilterMultipleExtensions(".rbf") + "|" + GeneralEditor.BrickImageFilesFilter.MakeFilenameFilterMultipleExtensions(".rgf") + "|" + GeneralEditor.BrickSoundFilesFilter.MakeFilenameFilterMultipleExtensions(".rsf") + "|" + GeneralEditor.DataLogDataFilesFilter.MakeFilenameFilterMultipleExtensions(".rdf") + "|" + GeneralEditor.RTFFilesFilter.MakeFilenameFilterMultipleExtensions(".rtf");

	public static string BrickSoundFile => GeneralEditor.BrickSoundFilesFilter.MakeFilenameFilterMultipleExtensions(".rsf");

	public static string BrickImageFile => GeneralEditor.BrickSoundFilesFilter.MakeFilenameFilterMultipleExtensions(".rgf");

	public static string AllNXTFiles => GeneralEditor.AllBrickFilesFilter.MakeFilenameFilterMultipleExtensions(".rxe", ".ric", ".rso") + "|" + GeneralEditor.RXEFilesFilter.MakeFilenameFilterMultipleExtensions(".rxe") + "|" + GeneralEditor.BrickImageFilesFilter.MakeFilenameFilterMultipleExtensions(".ric") + "|" + GeneralEditor.BrickSoundFilesFilter.MakeFilenameFilterMultipleExtensions(".rso");

	public static string Firmware => FirmwareUpdater.FirmwareFileFilter.MakeFilenameFilterMultipleExtensions(".bin") + "|" + GeneralEditor.AllFilesFilter.MakeFilenameFilterMultipleExtensions(".*");

	public static string ImportableFiles => GeneralEditor.ImportableFilesFilter.MakeFilenameFilterMultipleExtensions(".ev3s", ".rgf", ".rsf");

	public static string ExportableFile => GeneralEditor.SingleSharedFilter.MakeFilenameFilterMultipleExtensions(".ev3s");

	public static string PNGFile => MessagesWarningsErrors.GeneralEditor_PNGFilesFilter.MakeFilenameFilterMultipleExtensions(".png");
}
