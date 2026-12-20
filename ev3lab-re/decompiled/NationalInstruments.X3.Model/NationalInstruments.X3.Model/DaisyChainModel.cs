using System.ComponentModel;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(DaisyChainModel))]
public class DaisyChainModel : INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public bool DaisyChainMode
	{
		get
		{
			return DocumentManager.ActiveProject.ProjectPropertiesModel()?.DaisyChainMode ?? false;
		}
		set
		{
			using IActiveTransaction activeTransaction = DocumentManager.ActiveProject.TransactionManager.BeginTransaction("Daisy Chain Mode Set", TransactionPurpose.User);
			DocumentManager.ActiveProject.EnsureProjectPropertiesModelExists(Host);
			ProjectPropertiesModel projectPropertiesModel = DocumentManager.ActiveProject.ProjectPropertiesModel();
			projectPropertiesModel.DaisyChainMode = value;
			activeTransaction.Commit();
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void OnImportsSatisfied()
	{
		DocumentManager.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "ActiveProject")
			{
				NotifyPropertyChanged(ProjectPropertiesModel.DaisyChainModePropertyName);
			}
		};
	}
}
