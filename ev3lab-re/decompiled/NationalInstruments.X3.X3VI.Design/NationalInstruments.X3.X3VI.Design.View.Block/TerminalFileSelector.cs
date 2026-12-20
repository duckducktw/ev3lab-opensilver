using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Xna.Framework.Audio;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class TerminalFileSelector : UserControl, IPopupControl<string>, INotifyPropertyChanged, IPopupControlInitializer, IPopupControlOnClosing, IPartImportsSatisfiedNotification
{
	public const string FileSelectorLEGOFileGUID = "{B3080DD5-0047-4879-B185-F1131D09BDBE}";

	public const string SoundIdentifier = "SoundFileSelector";

	public const string ImageIdentifier = "ImageFileSelector";

	public const double CustomLeftOffset = 2.0;

	public const double CustomTopOffset = 0.0;

	public const string ControlValueName = "ControlValue";

	private TerminalFileSelectorType _fileSelectorType;

	private FileSelectorFolderViewModel _rootFolderViewModel;

	private Image _displayImage;

	private WriteableBitmap _writeableBitmap;

	private int _screenWidth;

	private int _screenHeight;

	private MediaElement _mediaElement;

	private string _tempFilePath;

	private string _controlValue;

	private static readonly Key[] _secretWord = new Key[9]
	{
		(Key)42,
		(Key)44,
		(Key)44,
		(Key)43,
		(Key)48,
		(Key)37,
		(Key)38,
		(Key)43,
		(Key)34
	};

	private static int _currentSecretPosition = 0;

	private SoundEffectInstance _soundEffect;

	private double _initialLeftCanvas;




	[Import(typeof(ArbitraryFileHelper))]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import(typeof(GlobalBrickAssetsCache))]
	public GlobalBrickAssetsCache GlobalBrickAssetsCache { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	[Import]
	public IClient Client { get; set; }

	private bool IsEV3 => ((X3ApplicationFeatureSet)ApplicationFeatureSet).TargetType == "PBR";

	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public static bool SecretWordEntered { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalFileSelector()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		InitializeComponent();
		_displayImage = VisualTreeWalker.FindVisualChild<Image>((DependencyObject)(object)Adorner.BodyContent);
		((FrameworkElement)this).Loaded += TerminalFileSelector_Loaded;
		((FrameworkElement)this).LayoutUpdated += TerminalFileSelector_LayoutUpdated;
		_mediaElement = VisualTreeWalker.FindVisualChild<MediaElement>((DependencyObject)(object)Adorner.BodyContent);
		((UIElement)this).MouseEnter += TerminalFileSelector_MouseEnter;
	}

	private void NotifySecretStateMachine(Key key)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (SecretWordEntered)
		{
			return;
		}
		if (_currentSecretPosition < _secretWord.Length && (int)key == (int)_secretWord[_currentSecretPosition])
		{
			_currentSecretPosition++;
		}
		else
		{
			_currentSecretPosition = 0;
		}
		if (_currentSecretPosition < _secretWord.Length)
		{
			return;
		}
		SecretWordEntered = true;
		_currentSecretPosition = 0;
		if (!Directory.Exists(GlobalBrickAssetsCache.SecretDirectory))
		{
			Directory.CreateDirectory(GlobalBrickAssetsCache.SecretDirectory);
		}
		List<string> list = Directory.EnumerateFiles(GlobalBrickAssetsCache.SecretDirectory, "*", SearchOption.AllDirectories).ToList();
		foreach (string item in list)
		{
			File.Delete(item);
		}
		ZipSupport.ExtractZipFile(Client.AbsolutizePath(Pseudopaths.SecretImagesFilePath), null, GlobalBrickAssetsCache.SecretDirectory);
		if (_fileSelectorType == TerminalFileSelectorType.Image)
		{
			_rootFolderViewModel.Folders.Add(GlobalBrickAssetsCache.SecretImageFolderViewModel);
			RefreshVisual();
		}
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		base.OnKeyUp(e);
		if (e != null)
		{
			NotifySecretStateMachine(e.Key);
		}
	}

	public void OnImportsSatisfied()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		if (IsEV3)
		{
			_screenWidth = 178;
			_screenHeight = 128;
		}
		else
		{
			_screenWidth = 100;
			_screenHeight = 64;
		}
		((FrameworkElement)_displayImage).Width = _screenWidth;
		((FrameworkElement)_displayImage).Height = _screenHeight;
		_writeableBitmap = new WriteableBitmap(_screenWidth, _screenHeight);
	}

	private void TerminalFileSelector_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private void TerminalFileSelector_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (_initialLeftCanvas == 0.0)
		{
			_initialLeftCanvas = (double)((DependencyObject)this).GetValue(Canvas.LeftProperty);
		}
		if ((int)((UIElement)_displayImage).Visibility == 0)
		{
			((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(_initialLeftCanvas - ((double)_screenWidth + 4.0)));
		}
		else
		{
			((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)_initialLeftCanvas);
		}
	}

	public void Initialize(object initalizeObject)
	{
		_fileSelectorType = (TerminalFileSelectorType)initalizeObject;
	}

	public void OnClosing()
	{
		string text = X3Serialization.ParseString(_tempFilePath);
		if (text != null && text.StartsWith("{B3080DD5-0047-4879-B185-F1131D09BDBE}", StringComparison.OrdinalIgnoreCase))
		{
			string path = text.Substring("{B3080DD5-0047-4879-B185-F1131D09BDBE}".Length);
			ControlValue = string.Empty;
			ControlValue = Path.GetFileNameWithoutExtension(ArbitraryFileHelper.ImportFileIntoProject(path));
		}
		_tempFilePath = null;
	}

	private void TerminalFileSelector_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TerminalFileSelector_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			CreateViewModel();
		}
	}

	private void CreateViewModel()
	{
		FileSelectorFolderViewModel fileSelectorFolderViewModel = new FileSelectorFolderViewModel("ROOT");
		string extension = ((_fileSelectorType == TerminalFileSelectorType.Sound) ? ".rsf" : ".rgf");
		IEnumerable<string> enumerable = from a in ArbitraryFileHelper.GetFileNamesInProject()
			where a.EndsWith(extension)
			select a;
		FileSelectorFileType fileType = ((_fileSelectorType == TerminalFileSelectorType.Sound) ? FileSelectorFileType.Sound : FileSelectorFileType.Image);
		FileSelectorFolderViewModel fileSelectorFolderViewModel2 = ((_fileSelectorType != TerminalFileSelectorType.Image) ? new FileSelectorFolderViewModel(Blocks.ProjectSoundsFolderName) : new FileSelectorFolderViewModel(Blocks.ProjectImagesFolderName));
		fileSelectorFolderViewModel2.IsCollapsed = false;
		fileSelectorFolderViewModel.Folders.Add(fileSelectorFolderViewModel2);
		foreach (string item in enumerable)
		{
			fileSelectorFolderViewModel2.Files.Add(new FileSelectorFileViewModel(item, fileType));
		}
		if (_fileSelectorType == TerminalFileSelectorType.Image)
		{
			fileSelectorFolderViewModel.Folders.Add(GlobalBrickAssetsCache.ImageFolderViewModel);
		}
		else
		{
			fileSelectorFolderViewModel.Folders.Add(GlobalBrickAssetsCache.SoundFolderViewModel);
		}
		if (SecretWordEntered && _fileSelectorType == TerminalFileSelectorType.Image)
		{
			fileSelectorFolderViewModel.Folders.Add(GlobalBrickAssetsCache.SecretImageFolderViewModel);
		}
		_rootFolderViewModel = fileSelectorFolderViewModel;
		RefreshVisual();
	}

	private void RefreshVisual()
	{
		List<FileSelectorLinearViewModel> list = new List<FileSelectorLinearViewModel>();
		list.Add(new FileSelectorLinearViewModel(Blocks.WiredText, FileSelectorFileType.Wired, 0));
		foreach (FileSelectorFolderViewModel folder in _rootFolderViewModel.Folders)
		{
			CreateLinearViewModelRecursively(folder, 0, list);
		}
		((FrameworkElement)Adorner).DataContext = list;
	}

	private void CreateLinearViewModelRecursively(FileSelectorFolderViewModel currentFolder, int currentLevel, List<FileSelectorLinearViewModel> linearVM)
	{
		linearVM.Add(new FileSelectorLinearViewModel(currentFolder, currentLevel));
		if (currentFolder.IsCollapsed)
		{
			return;
		}
		foreach (FileSelectorFolderViewModel folder in currentFolder.Folders)
		{
			CreateLinearViewModelRecursively(folder, currentLevel + 1, linearVM);
		}
		foreach (FileSelectorFileViewModel file in currentFolder.Files)
		{
			linearVM.Add(new FileSelectorLinearViewModel(file, currentLevel + 1));
		}
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		ListBox val = (ListBox)sender;
		if (e.AddedItems.Count != 1)
		{
			return;
		}
		FileSelectorLinearViewModel fileSelectorLinearViewModel = (FileSelectorLinearViewModel)e.AddedItems[0];
		if (fileSelectorLinearViewModel.FileType == FileSelectorFileType.Folder)
		{
			FileSelectorFolderViewModel fileSelectorFolderViewModel = (FileSelectorFolderViewModel)fileSelectorLinearViewModel.Parent;
			fileSelectorFolderViewModel.IsCollapsed = !fileSelectorFolderViewModel.IsCollapsed;
			((Selector)val).SelectedIndex = -1;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				RefreshVisual();
			}));
			return;
		}
		_tempFilePath = null;
		if (fileSelectorLinearViewModel.FileType == FileSelectorFileType.Wired)
		{
			ControlValue = "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF";
			((UIElement)_displayImage).Visibility = (Visibility)1;
			return;
		}
		FileSelectorFileViewModel fileSelectorFileViewModel = (FileSelectorFileViewModel)fileSelectorLinearViewModel.Parent;
		string fileNameWithoutExtension;
		if (fileSelectorFileViewModel.ExternalPath != null)
		{
			_tempFilePath = "{B3080DD5-0047-4879-B185-F1131D09BDBE}" + fileSelectorFileViewModel.ExternalPath;
			fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileSelectorFileViewModel.ExternalPath);
			if (_fileSelectorType == TerminalFileSelectorType.Image)
			{
				SetLEGOImage(fileSelectorFileViewModel.ExternalPath);
			}
			else
			{
				SetLEGOSound(fileSelectorFileViewModel.ExternalPath);
			}
		}
		else
		{
			fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileSelectorLinearViewModel.Name);
			if (_fileSelectorType == TerminalFileSelectorType.Image)
			{
				SetProjectImage(fileSelectorLinearViewModel.Name);
			}
			else
			{
				SetProjectSound(fileSelectorLinearViewModel.Name);
			}
		}
		ControlValue = X3Serialization.Serialize(fileNameWithoutExtension);
	}

	private void SetProjectImage(string filename)
	{
		byte[] image = null;
		if (filename != null && ArbitraryFileHelper.DoesFileExistInProject(filename))
		{
			using MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject(filename);
			if (memoryStream != null)
			{
				image = memoryStream.ToArray();
			}
		}
		UpdateWriteableBitmap(image);
	}

	private void SetProjectSound(string filename)
	{
		byte[] sound = null;
		if (filename != null && ArbitraryFileHelper.DoesFileExistInProject(filename))
		{
			using MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject(filename);
			if (memoryStream != null)
			{
				sound = memoryStream.ToArray();
			}
		}
		PlaySound(sound);
	}

	private void SetLEGOImage(string path)
	{
		byte[] image = null;
		if (path != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using FileStream fileStream = File.OpenRead(path);
			using (new BinaryReader(fileStream))
			{
				fileStream.CopyTo(memoryStream);
				if (memoryStream != null)
				{
					image = memoryStream.ToArray();
				}
			}
			fileStream.Close();
		}
		UpdateWriteableBitmap(image);
	}

	private void SetLEGOSound(string path)
	{
		byte[] sound = null;
		if (path != null)
		{
			sound = File.ReadAllBytes(path);
		}
		PlaySound(sound);
	}

	private void PlaySound(byte[] sound)
	{
		if (sound == null)
		{
			return;
		}
		try
		{
			using MemoryStream memoryStream = ConvertRSFToWav(sound);
			if (_soundEffect != null)
			{
				_soundEffect.Stop();
			}
			_soundEffect = SoundEffect.FromStream((Stream)memoryStream).CreateInstance();
			_soundEffect.Play();
		}
		catch (Exception)
		{
		}
	}

	private MemoryStream ConvertRSFToWav(byte[] sound)
	{
		int num = (sound[4] << 8) + sound[5];
		int num2 = sound.Length - 8 + num;
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8);
		byte[] array = new byte[num2];
		Array.Copy(sound, 8, array, 0, sound.Length - 8);
		binaryWriter.Write(new char[4] { 'R', 'I', 'F', 'F' });
		int value = 36 + num2;
		binaryWriter.Write(value);
		binaryWriter.Write(new char[4] { 'W', 'A', 'V', 'E' });
		binaryWriter.Write(new char[4] { 'f', 'm', 't', ' ' });
		int value2 = 16;
		binaryWriter.Write(value2);
		short value3 = 1;
		binaryWriter.Write(value3);
		short value4 = 1;
		binaryWriter.Write(value4);
		binaryWriter.Write(num);
		int value5 = num;
		binaryWriter.Write(value5);
		short value6 = 1;
		binaryWriter.Write(value6);
		short value7 = 8;
		binaryWriter.Write(value7);
		binaryWriter.Write(new char[4] { 'd', 'a', 't', 'a' });
		int value8 = num2;
		binaryWriter.Write(value8);
		binaryWriter.Write(array);
		memoryStream.Position = 0L;
		return memoryStream;
	}

	private void UpdateWriteableBitmap(byte[] image)
	{
		if (image != null)
		{
			((UIElement)_displayImage).Visibility = (Visibility)0;
			try
			{
				DisplayScreen displayScreen = new DisplayScreen(_screenWidth, _screenHeight, IsEV3);
				displayScreen.DLcdDrawBitmap(0, 0, image);
				displayScreen.DrawScreenToWriteableBitmap(ref _writeableBitmap, colored: true, drawGrid: false);
				_displayImage.Source = (ImageSource)(object)_writeableBitmap;
			}
			catch (Exception)
			{
			}
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
