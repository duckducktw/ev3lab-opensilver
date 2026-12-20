using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public class SaveDocumentItem : INotifyPropertyChanged
{
	private string _storagePath;

	public IReferencedFileProjectItem Document { get; set; }

	public string FileFilter { get; set; }

	public string StoragePath
	{
		get
		{
			return _storagePath;
		}
		set
		{
			if (_storagePath != value)
			{
				if (value != null)
				{
					_storagePath = value.Trim();
				}
				else
				{
					_storagePath = string.Empty;
				}
				NotifyPropertyChanged("StoragePath");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	internal static ObservableCollection<SaveDocumentItem> InitializeItems(IEnumerable<IReferencedFileProjectItem> items, IDocumentManager docManager)
	{
		ObservableCollection<SaveDocumentItem> observableCollection = new ObservableCollection<SaveDocumentItem>();
		foreach (IReferencedFileProjectItem item in items)
		{
			SaveDocumentItem saveDocumentItem = new SaveDocumentItem();
			saveDocumentItem.Document = item;
			Envoy envoy = (Envoy)item;
			saveDocumentItem.FileFilter = docManager.GetDocumentTypeFilenameFilter(envoy.DocumentTypeIdentifier, envoy.OverridingModelDefinitionType);
			saveDocumentItem.StoragePath = item.StoragePath;
			if (string.IsNullOrEmpty(saveDocumentItem.StoragePath))
			{
				saveDocumentItem.StoragePath = item.Name;
			}
			observableCollection.Add(saveDocumentItem);
		}
		return observableCollection;
	}
}
