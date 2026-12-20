using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class PaletteElementLeafViewModel : INotifyPropertyChanged
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hilighted", Justification = "TODO")]
	public const string HilightedPropertyName = "Hilighted";

	private IClient _client;

	private bool _hilighted;

	public X3PaletteElementLeaf Model { get; set; }

	public string Name => Model.BlockDefinition.PolyGroup.DisplayName;

	public string OverridingImagePath
	{
		get
		{
			if (Model.ImagePath != null)
			{
				return _client.GetUriForFileRead(Model.ImagePath).OriginalString;
			}
			return null;
		}
	}

	public string OverridingImageHilightPath
	{
		get
		{
			if (Model.ImagePath != null)
			{
				string path = BlockImageHelpers.ConstructHilightImagePath(Model.ImagePath);
				if (_client.FileExists(path))
				{
					return _client.GetUriForFileRead(path).OriginalString;
				}
			}
			return OverridingImagePath;
		}
	}

	public string OverridingImageMouseOverPath
	{
		get
		{
			if (Model.ImagePath != null)
			{
				string path = BlockImageHelpers.ConstructMouseOverImagePath(Model.ImagePath);
				if (_client.FileExists(path))
				{
					return _client.GetUriForFileRead(path).OriginalString;
				}
			}
			return OverridingImagePath;
		}
	}

	public Uri ImagePath
	{
		get
		{
			if (BlockDefinition != null)
			{
				return _client.GetUriForFileRead(BlockDefinition.PaletteIcon);
			}
			return null;
		}
	}

	public Uri ImagePathMouseOver
	{
		get
		{
			if (BlockDefinition != null && BlockDefinition.PaletteIcon != null)
			{
				return _client.GetUriForFileRead(BlockImageHelpers.ConstructMouseOverImagePath(BlockDefinition.PaletteIcon));
			}
			return null;
		}
	}

	public Uri ModeImagePath
	{
		get
		{
			if (BlockDefinition != null)
			{
				return _client.GetUriForFileRead(BlockDefinition.PaletteModeIcon);
			}
			return null;
		}
	}

	public BlockFamily BlockFamily
	{
		get
		{
			if (BlockDefinition != null)
			{
				return BlockDefinition.BlockFamily;
			}
			return BlockFamily.Undefined;
		}
	}

	public BlockDefinition BlockDefinition
	{
		get
		{
			if (Model != null)
			{
				return Model.BlockDefinition;
			}
			return null;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hilighted", Justification = "TODO")]
	public bool Hilighted
	{
		get
		{
			return _hilighted;
		}
		set
		{
			if (value != _hilighted)
			{
				_hilighted = value;
				RaisePropertyChanged("Hilighted");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public PaletteElementLeafViewModel(X3PaletteElementLeaf paletteElement, IClient client)
	{
		Model = paletteElement;
		_client = client;
	}

	private void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
