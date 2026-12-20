using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.App;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class DisplayAdorner : UserControl, IWeakEventListener, IPartImportsSatisfiedNotification
{
	public const int NXTScreenWidth = 100;

	public const int NXTScreenHeight = 64;

	public const int PBrickScreenWidth = 178;

	public const int PBrickScreenHeight = 128;

	private WriteableBitmap _writeableBitmap;

	private int _screenWidth;

	private int _screenHeight;

	private X3VIDocument _doc;

	private string _imageNameCache;

	private byte[] _imageCache;




	private bool IsEV3 => ((X3ApplicationFeatureSet)ApplicationFeatureSet).TargetType == "PBR";

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public GlobalBrickAssetsCache GlobalBrickAssetsCache { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	private BlockNodeViewModel ViewModel => ((FrameworkElement)this).DataContext as BlockNodeViewModel;

	private bool Expanded
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)((UIElement)this).Visibility == 0;
		}
	}

	public DisplayAdorner()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		((UIElement)this).Visibility = (Visibility)1;
		InitializeComponent();
		((FrameworkElement)this).SizeChanged += DisplayAdorner_SizeChanged;
		((FrameworkElement)this).Loaded += DisplayAdorner_OneTimeLoaded;
		((FrameworkElement)this).Loaded += DisplayAdorner_Loaded;
		((FrameworkElement)this).Unloaded += DisplayAdorner_Unloaded;
	}

	public void OnImportsSatisfied()
	{
		PropertyChangedEventManager.AddListener((X3ApplicationFeatureSet)ApplicationFeatureSet, this, string.Empty);
	}

	private void DisplayAdorner_OneTimeLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= DisplayAdorner_OneTimeLoaded;
		RefreshDisplay();
	}

	private void RefreshDisplay()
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
		UpdateImage();
	}

	private void DisplayAdorner_Loaded(object sender, RoutedEventArgs e)
	{
		if (_doc == null)
		{
			X3VIDiagramControl x3VIDiagramControl = VisualTreeWalker.FindAncestorOfType<X3VIDiagramControl>((DependencyObject)(object)this);
			_doc = x3VIDiagramControl.X3VIDocument;
		}
		if (Expanded)
		{
			IncrementDisplayAdornerCountForGraphProgramming();
		}
	}

	private void DisplayAdorner_Unloaded(object sender, RoutedEventArgs e)
	{
		if (Expanded)
		{
			DecrementDisplayAdornerCountForGraphProgramming();
		}
	}

	private void IncrementDisplayAdornerCountForGraphProgramming()
	{
		if (_doc != null)
		{
			_doc.IncrementDisplayAdornersExpandedCount();
		}
	}

	private void DecrementDisplayAdornerCountForGraphProgramming()
	{
		if (_doc != null)
		{
			_doc.DecrementDisplayAdornersExpandedCount();
		}
	}

	private void DisplayAdorner_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		((DependencyObject)this).SetValue(Canvas.TopProperty, (object)(0.0 - ((FrameworkElement)this).ActualHeight + 2.0));
		((DependencyObject)this).SetValue(Canvas.LeftProperty, (object)(-3.0));
	}

	public void Show()
	{
		((UIElement)this).Visibility = (Visibility)0;
		PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
		_imageCache = null;
		_imageNameCache = null;
		IncrementDisplayAdornerCountForGraphProgramming();
		if (ApplicationFeatureSet != null)
		{
			RefreshDisplay();
		}
	}

	public void Hide()
	{
		((UIElement)this).Visibility = (Visibility)1;
		PropertyChangedEventManager.RemoveListener(ViewModel, this, string.Empty);
		DecrementDisplayAdornerCountForGraphProgramming();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is BlockNodeViewModel)
			{
				BlockNodeViewModel_PropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is X3ApplicationFeatureSet && ((PropertyChangedEventArgs)e).PropertyName == "TargetType")
			{
				RefreshDisplay();
			}
		}
		return true;
	}

	private void BlockNodeViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "AllTerminalsConfiguredValue")
		{
			UpdateImage();
		}
		else if (e.PropertyName == "BlockDefinition")
		{
			Hide();
		}
	}

	public void UpdateImage()
	{
		bool colored = true;
		bool drawGrid = false;
		DisplayScreen displayScreen = new DisplayScreen(_screenWidth, _screenHeight, IsEV3);
		DrawBits(displayScreen, ref colored, ref drawGrid);
		displayScreen.DrawScreenToWriteableBitmap(ref _writeableBitmap, colored, drawGrid);
		_displayImage.Source = (ImageSource)(object)_writeableBitmap;
	}

	private void DrawBits(DisplayScreen displayScreen, ref bool colored, ref bool drawGrid)
	{
		switch (ViewModel.BlockFileNameWithoutExtension)
		{
		case "DisplayRect":
			DrawRect(displayScreen, ref colored);
			break;
		case "DisplayCircle":
			DrawCircle(displayScreen, ref colored);
			break;
		case "DisplayLine":
			DrawLine(displayScreen, ref colored);
			break;
		case "DisplayPoint":
			DrawPoint(displayScreen, ref colored);
			break;
		case "DisplayFile":
			DrawFile(displayScreen);
			break;
		case "DisplayString":
			DrawText(displayScreen, grid: false);
			break;
		case "DisplayStringGrid":
			DrawText(displayScreen, grid: true);
			drawGrid = true;
			break;
		}
	}

	private void DrawRect(DisplayScreen displayScreen, ref bool colored)
	{
		int x = 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool result = false;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X":
			{
				X3Serialization.TryParseDouble(item.Value, out var result6);
				x = (int)result6;
				break;
			}
			case "Y":
			{
				X3Serialization.TryParseDouble(item.Value, out var result5);
				num = (int)result5;
				break;
			}
			case "WIDTH":
			{
				X3Serialization.TryParseDouble(item.Value, out var result4);
				num2 = (int)result4;
				break;
			}
			case "HEIGHT":
			{
				X3Serialization.TryParseDouble(item.Value, out var result3);
				num3 = (int)result3;
				break;
			}
			case "FILL":
				X3Serialization.TryParseBoolean(item.Value, out result);
				break;
			case "INVERT COLOR":
			{
				X3Serialization.TryParseBoolean(item.Value, out var result2);
				colored = !result2;
				break;
			}
			}
		}
		if (result)
		{
			try
			{
				if (IsEV3)
				{
					displayScreen.DLcdFillRect(x, num, num2, num3);
				}
				else
				{
					displayScreen.DLcdRect(x, 63 - num - num3, num2 + 1, num3 + 1);
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		try
		{
			if (IsEV3)
			{
				displayScreen.DLcdRect(x, num, num2, num3);
			}
			else
			{
				displayScreen.DLcdRect(x, 63 - num - num3, num2 + 1, num3 + 1);
			}
		}
		catch (Exception)
		{
		}
	}

	private void DrawCircle(DisplayScreen displayScreen, ref bool colored)
	{
		int x = 0;
		int num = 0;
		int r = 0;
		bool result = false;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X":
			{
				X3Serialization.TryParseDouble(item.Value, out var result5);
				x = (int)result5;
				break;
			}
			case "Y":
			{
				X3Serialization.TryParseDouble(item.Value, out var result4);
				num = (int)result4;
				break;
			}
			case "RADIUS":
			{
				X3Serialization.TryParseDouble(item.Value, out var result3);
				r = (int)result3;
				break;
			}
			case "FILL":
				X3Serialization.TryParseBoolean(item.Value, out result);
				break;
			case "INVERT COLOR":
			{
				X3Serialization.TryParseBoolean(item.Value, out var result2);
				colored = !result2;
				break;
			}
			}
		}
		if (result)
		{
			try
			{
				if (IsEV3)
				{
					displayScreen.DLcdFillCircle(x, num, r);
				}
				else
				{
					displayScreen.DLcdDrawCircle(x, 64 - num - 1, r);
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		try
		{
			if (IsEV3)
			{
				displayScreen.DLcdDrawCircle(x, num, r);
			}
			else
			{
				displayScreen.DLcdDrawCircle(x, 64 - num - 1, r);
			}
		}
		catch (Exception)
		{
		}
	}

	private void DrawLine(DisplayScreen displayScreen, ref bool colored)
	{
		int x = 0;
		int num = 0;
		int x2 = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X1":
			{
				X3Serialization.TryParseDouble(item.Value, out var result5);
				x = (int)result5;
				break;
			}
			case "Y1":
			{
				X3Serialization.TryParseDouble(item.Value, out var result4);
				num = (int)result4;
				break;
			}
			case "X2":
			{
				X3Serialization.TryParseDouble(item.Value, out var result3);
				x2 = (int)result3;
				break;
			}
			case "Y2":
			{
				X3Serialization.TryParseDouble(item.Value, out var result2);
				num2 = (int)result2;
				break;
			}
			case "INVERT COLOR":
			{
				X3Serialization.TryParseBoolean(item.Value, out var result);
				colored = !result;
				break;
			}
			}
		}
		try
		{
			if (IsEV3)
			{
				displayScreen.DLcdDrawLine(x, num, x2, num2);
			}
			else
			{
				displayScreen.DLcdDrawLine(x, 64 - num - 1, x2, 64 - num2 - 1);
			}
		}
		catch (Exception)
		{
		}
	}

	private void DrawPoint(DisplayScreen displayScreen, ref bool colored)
	{
		int x = 0;
		int num = 0;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X":
			{
				X3Serialization.TryParseDouble(item.Value, out var result3);
				x = (int)result3;
				break;
			}
			case "Y":
			{
				X3Serialization.TryParseDouble(item.Value, out var result2);
				num = (int)result2;
				break;
			}
			case "INVERT COLOR":
			{
				X3Serialization.TryParseBoolean(item.Value, out var result);
				colored = !result;
				break;
			}
			}
		}
		try
		{
			if (IsEV3)
			{
				displayScreen.DLcdDrawPixel(x, num);
			}
			else
			{
				displayScreen.DLcdDrawPixel(x, 64 - num - 1);
			}
		}
		catch (Exception)
		{
		}
	}

	private void DrawFile(DisplayScreen displayScreen)
	{
		int x = 0;
		int y = 0;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X":
			{
				X3Serialization.TryParseDouble(item.Value, out var result2);
				x = (int)result2;
				break;
			}
			case "Y":
			{
				X3Serialization.TryParseDouble(item.Value, out var result);
				y = ((!IsEV3) ? ((int)(result * -1.0)) : ((int)result));
				break;
			}
			case "FILENAME":
				try
				{
					string text = X3Serialization.ParseString(item.Value);
					if (string.IsNullOrWhiteSpace(text))
					{
						break;
					}
					string text2 = null;
					string text3 = null;
					if (text.StartsWith("{B3080DD5-0047-4879-B185-F1131D09BDBE}", StringComparison.Ordinal))
					{
						text3 = text.Substring("{B3080DD5-0047-4879-B185-F1131D09BDBE}".Length);
					}
					else
					{
						text2 = text + ".rgf";
					}
					if (text3 != null && _imageNameCache != text3)
					{
						using MemoryStream memoryStream = new MemoryStream();
						using FileStream fileStream = File.OpenRead(text3);
						using (new BinaryReader(fileStream))
						{
							fileStream.CopyTo(memoryStream);
							if (memoryStream != null)
							{
								_imageNameCache = text3;
								_imageCache = memoryStream.ToArray();
							}
						}
						fileStream.Close();
					}
					if (text2 == null || !(_imageNameCache != text2) || !ArbitraryFileHelper.DoesFileExistInProject(text2))
					{
						break;
					}
					using MemoryStream memoryStream2 = ArbitraryFileHelper.ReadFileFromProject(text2);
					if (memoryStream2 != null)
					{
						_imageNameCache = text + ".rgf";
						_imageCache = memoryStream2.ToArray();
					}
				}
				catch (Exception)
				{
				}
				break;
			}
		}
		try
		{
			displayScreen.DLcdDrawBitmap(x, y, _imageCache);
		}
		catch (Exception)
		{
		}
	}

	private void DrawText(DisplayScreen displayScreen, bool grid)
	{
		int x = 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string text = null;
		bool result = false;
		DisplayFont font = DisplayFont.Normal;
		foreach (KeyValuePair<string, string> item in ViewModel.AllTerminalsConfiguredValue)
		{
			switch (item.Key.ToUpperInvariant())
			{
			case "X":
			{
				X3Serialization.TryParseDouble(item.Value, out var result5);
				x = (int)result5;
				break;
			}
			case "Y":
			{
				X3Serialization.TryParseDouble(item.Value, out var result6);
				num = (int)result6;
				break;
			}
			case "TEXT":
				text = X3Serialization.ParseString(item.Value);
				break;
			case "INVERT COLOR":
				X3Serialization.TryParseBoolean(item.Value, out result);
				break;
			case "SIZE":
			{
				if (X3Serialization.TryParseDouble(item.Value, out var result4))
				{
					switch ((int)result4)
					{
					case 0:
						font = DisplayFont.Normal;
						break;
					case 1:
						font = DisplayFont.Small;
						break;
					case 2:
						font = DisplayFont.Large;
						break;
					}
				}
				break;
			}
			case "COLUMN":
			{
				X3Serialization.TryParseDouble(item.Value, out var result3);
				num2 = (int)result3;
				break;
			}
			case "ROW":
			{
				X3Serialization.TryParseDouble(item.Value, out var result2);
				num3 = (int)result2;
				break;
			}
			}
		}
		if (grid)
		{
			try
			{
				if (IsEV3)
				{
					displayScreen.DLcdDrawText(result, num2 * 8, num3 * 10, font, text);
				}
				else
				{
					displayScreen.DLcdDrawText(result, num2 * 8, 64 - num3 * 8 - 10, font, text);
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		try
		{
			if (IsEV3)
			{
				displayScreen.DLcdDrawText(result, x, num, font, text);
			}
			else
			{
				displayScreen.DLcdDrawText(result, x, 64 - num - 10, font, text);
			}
		}
		catch (Exception)
		{
		}
	}

}
