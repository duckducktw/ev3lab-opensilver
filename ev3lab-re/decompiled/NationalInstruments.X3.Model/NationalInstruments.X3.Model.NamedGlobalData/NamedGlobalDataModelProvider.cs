using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Model.NamedGlobalData;

[Export]
public class NamedGlobalDataModelProvider
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public NamedGlobalDataModel Model
	{
		get
		{
			if (DocumentManager != null)
			{
				ProjectSettings projectSettings = DocumentManager.ActiveProject.Children.OfType<ProjectSettings>().FirstOrDefault();
				if (projectSettings != null)
				{
					return projectSettings.Children.OfType<NamedGlobalDataModel>().FirstOrDefault();
				}
			}
			return null;
		}
	}
}
