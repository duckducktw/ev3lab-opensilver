using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.Shell;

public class ProjectSaveFormatOption
{
	private static readonly List<ProjectSaveFormatOption> _options;

	public string Description { get; private set; }

	public ProjectSaveFormat SaveFormat { get; private set; }

	public static IEnumerable<ProjectSaveFormatOption> SaveFormats => _options;

	public ProjectSaveFormatOption(string description, ProjectSaveFormat saveFormat)
	{
		Description = description;
		SaveFormat = saveFormat;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static ProjectSaveFormatOption()
	{
		_options = new List<ProjectSaveFormatOption>();
		_options.Add(new ProjectSaveFormatOption("Loose files", ProjectSaveFormat.LooseFiles));
		_options.Add(new ProjectSaveFormatOption("Single-file project (ZIP)", ProjectSaveFormat.SingleFileZip));
	}
}
