using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.ContextHelp.HelpDataSource;

[Export(typeof(HelpDataSourceFactory))]
public class HelpDataSourceFactory
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[ImportMany(typeof(IHelpDataSource))]
	public Collection<Lazy<IHelpDataSource, IHelpDataSourceMetadata>> HelpDataSources { get; set; }

	public IHelpDataSource GetHelpDataSource(HelpSourceInfo sourceInfo)
	{
		IHelpDataSource result = null;
		foreach (Lazy<IHelpDataSource, IHelpDataSourceMetadata> helpDataSource in HelpDataSources)
		{
			if (helpDataSource.Metadata.ContentType.Trim().Equals(sourceInfo.HelpFormat.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				result = helpDataSource.Value;
			}
		}
		return result;
	}
}
