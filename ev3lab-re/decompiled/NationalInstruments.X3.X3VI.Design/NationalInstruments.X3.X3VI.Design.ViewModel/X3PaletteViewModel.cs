using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class X3PaletteViewModel : INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	public const string CurrentPaletteIndexPropertyName = "CurrentPaletteIndex";

	public const string PaletteCategoriesPropertyName = "PaletteCategories";

	private int _currentPaletteIndex;

	private List<PaletteElementCategoryViewModel> _paletteCategories;

	[Import]
	public PaletteModel PaletteModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	public int CurrentPaletteIndex
	{
		get
		{
			return _currentPaletteIndex;
		}
		set
		{
			if (value != _currentPaletteIndex)
			{
				_currentPaletteIndex = value;
				RaisePropertyChanged("CurrentPaletteIndex");
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<PaletteElementCategoryViewModel> PaletteCategories
	{
		get
		{
			return _paletteCategories;
		}
		private set
		{
			if (value != _paletteCategories)
			{
				_paletteCategories = value;
				RaisePropertyChanged("PaletteCategories");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public X3PaletteViewModel(ICompositionHost host)
	{
		host.CompositionContainer.SatisfyImportsOnce(this);
	}

	public void OnImportsSatisfied()
	{
		PaletteModel.PaletteModelUpdated += PaletteModel_PaletteModelUpdated;
		UpdateViewModelPalettes();
	}

	private void PaletteModel_PaletteModelUpdated(object sender, EventArgs e)
	{
		UpdateViewModelPalettes();
	}

	private void UpdateViewModelPalettes()
	{
		int currentPaletteIndex = CurrentPaletteIndex;
		CurrentPaletteIndex = -1;
		List<PaletteElementCategoryViewModel> list = new List<PaletteElementCategoryViewModel>();
		foreach (PaletteElementCategory rootCategory in PaletteModel.RootCategories)
		{
			PaletteElementCategoryViewModel paletteElementCategoryViewModel = new PaletteElementCategoryViewModel(rootCategory);
			foreach (X3PaletteElementLeaf element in rootCategory.Elements)
			{
				paletteElementCategoryViewModel.PaletteElements.Add(new PaletteElementLeafViewModel(element, Client));
			}
			list.Add(paletteElementCategoryViewModel);
		}
		PaletteCategories = list;
		if (currentPaletteIndex >= 0 && currentPaletteIndex < PaletteCategories.Count)
		{
			CurrentPaletteIndex = currentPaletteIndex;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hilight", Justification = "TODO")]
	public bool OpenPaletteWithElementAndHilight(string paletteItemPolyGroupName)
	{
		bool result = false;
		for (int i = 0; i < PaletteCategories.Count; i++)
		{
			foreach (PaletteElementLeafViewModel paletteElement in PaletteCategories[i].PaletteElements)
			{
				paletteElement.Hilighted = false;
				if (paletteElement.BlockDefinition.PolyGroup.Name == paletteItemPolyGroupName)
				{
					CurrentPaletteIndex = i;
					paletteElement.Hilighted = true;
					result = true;
				}
			}
		}
		return result;
	}

	private void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
