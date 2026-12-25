using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class ImageEditorViewModel : ViewModelBase<ImageEditorView>, IEditorModel, ICommandManager
{
	private const int PBrickImageWidth = 176;

	private const int PBrickImageHeight = 128;

	private const int maxZooms = 20;

	private const int zoomDecrementPixels = 10;

	private const int zoomIncrementPixels = 20;

	public static string ImageEditorResource = "ImageEditor";

	private WriteableBitmap openedImage;

	private float zoomLevel = 1f;

	private int numZooms;

	private readonly LinkedList<IEditorCommand> undoStack;

	private readonly LinkedList<IEditorCommand> redoStack;

	private IEditorCommand lastSavedCommand;

	public ImageEditorState CurrentState
	{
		get
		{
			return Get((object x) => CurrentState);
		}
		set
		{
			Set((object x) => CurrentState, value, PropertySetOptions.UpdatesCanExecute);
			value.EnterState(this);
		}
	}

	public PenSize CurrentPenSize
	{
		get
		{
			return Get((object x) => CurrentPenSize);
		}
		set
		{
			Set((object x) => CurrentPenSize, value);
		}
	}

	public TextSize CurrentTextSize
	{
		get
		{
			return Get((object x) => CurrentTextSize);
		}
		set
		{
			Set((object x) => CurrentTextSize, value);
		}
	}

	public bool TextPopupOpen
	{
		get
		{
			return Get((object x) => TextPopupOpen);
		}
		set
		{
			Set((object x) => TextPopupOpen, value);
		}
	}

	public string RightPaneMessageText
	{
		get
		{
			return Get((object x) => RightPaneMessageText);
		}
		set
		{
			Set((object x) => RightPaneMessageText, value);
		}
	}

	public Visibility WizardButtonsVisible
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return Get((object x) => WizardButtonsVisible);
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Set((object x) => WizardButtonsVisible, value);
		}
	}

	public Visibility ZoomButtonsVisible
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return Get((object x) => ZoomButtonsVisible);
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Set((object x) => ZoomButtonsVisible, value);
		}
	}

	public Visibility ToolsVisible
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return Get((object x) => ToolsVisible);
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Set((object x) => ToolsVisible, value);
		}
	}

	public Visibility ThresholdVisible
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return Get((object x) => ThresholdVisible);
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Set((object x) => ThresholdVisible, value);
		}
	}

	public double Threshold
	{
		get
		{
			return Get((object x) => Threshold);
		}
		set
		{
			Set((object x) => Threshold, value);
		}
	}

	public IEnumerable<PointInt> Clipboard
	{
		get
		{
			return Get((object x) => Clipboard);
		}
		set
		{
			Set((object x) => Clipboard, value, PropertySetOptions.UpdatesCanExecute);
		}
	}

	public IEnumerable<PointInt> Selection
	{
		get
		{
			return Get((object x) => Selection);
		}
		set
		{
			Set((object x) => Selection, value, PropertySetOptions.UpdatesCanExecute);
		}
	}

	public ColorPixelGrid ImportImage
	{
		get
		{
			return Get((object x) => ImportImage);
		}
		set
		{
			Set((object x) => ImportImage, value);
		}
	}

	public PixelGrid MainGrid
	{
		get
		{
			return Get((object x) => MainGrid);
		}
		set
		{
			if (MainGrid != null)
			{
				MainGrid.Changed -= RedrawPreviewImage;
			}
			Set((object x) => MainGrid, value);
			if (MainGrid != null)
			{
				MainGrid.Changed += RedrawPreviewImage;
				RedrawPreviewImage(MainGrid);
			}
		}
	}

	public PixelGrid PreviewGrid
	{
		get
		{
			return Get((object x) => PreviewGrid);
		}
		set
		{
			Set((object x) => PreviewGrid, value);
		}
	}

	public ITool CurrentTool
	{
		get
		{
			return Get((object x) => CurrentTool);
		}
		set
		{
			Set((object x) => CurrentTool, value);
		}
	}

	public ImageSource PreviewImage
	{
		get
		{
			return Get((object x) => PreviewImage);
		}
		set
		{
			Set((object x) => PreviewImage, value, PropertySetOptions.AlwaysNotifyOnSet);
		}
	}

	public int PanX
	{
		get
		{
			return Get((object x) => PanX);
		}
		set
		{
			Set((object x) => PanX, value);
		}
	}

	public int PanY
	{
		get
		{
			return Get((object x) => PanY);
		}
		set
		{
			Set((object x) => PanY, value);
		}
	}

	public ImageEditorViewModel()
	{
		undoStack = new LinkedList<IEditorCommand>();
		redoStack = new LinkedList<IEditorCommand>();
		CurrentPenSize = PenSize.Small;
		CurrentTextSize = TextSize.Normal;
	}

	public override void OnShown(params object[] args)
	{
		base.OnShown(args);
		MainGrid = new PixelGrid(176, 128);
		PreviewGrid = new PixelGrid(176, 128);
		CurrentTool = new PenTool();
		CurrentState = new DrawingState();
	}

	public void OnOpen()
	{
		ResetPan();
		ResetZoom();
		OnCreateNew();
		IX3OpenFileDialog ofd = PluginHost.Environment.CreateOpenFileDialog();
		ofd.Filter = string.Format("{0} (*.jpg,*.jpeg,*.rgf,*.png)|*.jpg;*.jpeg;*.rgf;*.png", PluginHost.Environment.GetLocalizedString("ImageEditor", "ImageFilesFilter"));
		ofd.Multiselect = false;
		ofd.ShowDialog((Action<bool>)((bool result) =>
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			if (result)
			{
				FileInfo file = ofd.File;
				Stream stream = file.OpenRead();
				if (file.Extension == ".rgf")
				{
					byte[] array = new byte[stream.Length];
					stream.Read(array, 0, array.Length);
					openedImage = RgfConverter.ToBitmap(array);
				}
				else
				{
					try
					{
						openedImage = new WriteableBitmap(176, 128);
						((BitmapSource)openedImage).SetSource(stream);
					}
					catch
					{
						openedImage = new WriteableBitmap(176, 128);
					}
				}
				stream.Close();
				float aspectRatio = (float)((BitmapSource)openedImage).PixelWidth / (float)((BitmapSource)openedImage).PixelHeight;
				ImportImage = new ColorPixelGrid(openedImage, 176, aspectRatio);
				CurrentState = new WizardResizeState();
			}
		}));
	}

	public void OnCreateNew()
	{
		this.Update(new PixelGrid(176, 128), null);
		PreviewGrid.SetAll(PixelState.Off);
	}

	public bool CanCreateNew()
	{
		if (CurrentState != null)
		{
			return (object)CurrentState.GetType() == typeof(DrawingState);
		}
		return false;
	}

	public void OnSave()
	{
		Save((bool param0) =>
		{
		});
	}

	private void Save(Action<bool> onComplete)
	{
		PluginHost.Environment.ShowStringPromptDialog(PluginHost.Environment.GetLocalizedString("ImageEditor", "SaveDialogPrompt"), PluginHost.Environment.GetLocalizedString("ImageEditor", "SaveDialogOk"), PluginHost.Environment.FileNameRegexPattern, string.Format(PluginHost.Environment.GetLocalizedString("ImageEditor", "StringValidationFileName"), PluginHost.Environment.FileNameAllowedCharacters), PluginHost.Environment.MaxFileNameLength - ".rgf".Length, PluginHost.Environment.GetLocalizedString("ImageEditor", "SaveDialogTitle"), string.Empty, (Action<IX3EditorDialogResponse, string>)((IX3EditorDialogResponse response, string inputString) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			if ((int)response != 1)
			{
				onComplete(obj: false);
			}
			else
			{
				string fileName = inputString.Trim() + ".rgf";
				Action finishSave = () =>
				{
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_0026: Expected Obj, but got Unknown
					WriteableBitmap bitmap = (WriteableBitmap)MainGrid.ToPreviewImage(null, Colors.Black, Colors.LightGray);
					byte[] bitmapData = new BitmapEncoder(bitmap).GetBitmapData();
					PluginHost.Environment.ConvertAndAddImageToCurrentProject(fileName, bitmapData, true);
					lastSavedCommand = ((undoStack.Count > 0) ? undoStack.Last.Value : null);
					onComplete(obj: true);
				};
				if (!PluginHost.Environment.IsFileNameForProjectUnique(fileName))
				{
					PluginHost.Environment.ShowWarningDialog(PluginHost.Environment.GetLocalizedString("ImageEditor", "ConfirmFileOverwriteDialogPrompt"), PluginHost.Environment.GetLocalizedString("ImageEditor", "ConfirmFileOverwriteDialogOk"), PluginHost.Environment.GetLocalizedString("ImageEditor", "ConfirmFileOverwriteDialogCancel"), (string)null, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse val) =>
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0002: Invalid comparison between Unknown and I4
						if ((int)val == 1)
						{
							finishSave();
						}
						else
						{
							onComplete(obj: true);
						}
					}));
				}
				else
				{
					finishSave();
				}
			}
		}));
	}

	public bool CanSave()
	{
		if (CurrentState != null)
		{
			return (object)CurrentState.GetType() == typeof(DrawingState);
		}
		return false;
	}

	public void OnCut()
	{
		Clipboard = Selection.ToArray();
		this.UpdateSelection(null);
	}

	public bool CanCut()
	{
		if (Selection != null)
		{
			return Selection.Any();
		}
		return false;
	}

	public void OnDelete()
	{
		this.UpdateSelection(null);
	}

	public bool CanDelete()
	{
		if (Selection != null)
		{
			return Selection.Any();
		}
		return false;
	}

	public void OnCopy()
	{
		Clipboard = Selection.ToArray();
		PixelGrid pixelGrid = MainGrid.Clone();
		using (pixelGrid)
		{
			foreach (PointInt item in Selection)
			{
				pixelGrid[item] = PixelState.On;
			}
		}
		this.Update(pixelGrid, null);
	}

	public bool CanCopy()
	{
		if (Selection != null)
		{
			return Selection.Any();
		}
		return false;
	}

	public void OnPaste()
	{
		RectInt rectInt = RectInt.BoundingBox(Clipboard);
		int dx = MainGrid.Width / 2 - rectInt.Width / 2 - rectInt.Left;
		int dy = MainGrid.Height / 2 - rectInt.Height / 2 - rectInt.Top;
		PointInt[] newSelection = Clipboard.Select((PointInt point) => new PointInt(point.X + dx, point.Y + dy)).ToArray();
		if (Selection != null && Selection.Any())
		{
			Invoke(new BatchCommand(new DropSelectionCommand(), new SelectionCommand(newSelection)));
		}
		else
		{
			this.UpdateSelection(newSelection);
		}
		CurrentTool = new SelectionTool();
	}

	public void OnClosing(Action<bool> onComplete)
	{
		if (undoStack.Count == 0 || Enumerable.Last(undoStack) == lastSavedCommand)
		{
			onComplete(obj: true);
			return;
		}
		string localizedString = PluginHost.Environment.GetLocalizedString("ImageEditor", "SaveWarn");
		string localizedString2 = PluginHost.Environment.GetLocalizedString("ImageEditor", "ButtonSaveWarnSave");
		string localizedString3 = PluginHost.Environment.GetLocalizedString("ImageEditor", "ButtonSaveWarnDontSave");
		string localizedString4 = PluginHost.Environment.GetLocalizedString("ImageEditor", "ButtonSaveWarnCancel");
		PluginHost.Environment.ShowMessageDialog(localizedString, localizedString2, localizedString3, localizedString4, (Action<IX3EditorDialogResponse>)((IX3EditorDialogResponse response) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if ((int)response == 1)
			{
				Save(onComplete);
			}
			else
			{
				bool obj = true;
				if ((int)response == 3 || (int)response == 0)
				{
					obj = false;
				}
				onComplete(obj);
			}
		}));
	}

	public bool CanPaste()
	{
		return Clipboard != null;
	}

	public void OnUndo()
	{
		IEditorCommand editorCommand = Enumerable.Last(undoStack);
		undoStack.RemoveLast();
		editorCommand.Revert(this);
		redoStack.AddLast(editorCommand);
		if (!(CurrentState is DrawingState))
		{
			CurrentState = new DrawingState();
			redoStack.Clear();
		}
		TidyCommandStacks();
	}

	public bool CanUndo()
	{
		return undoStack.Count > 0;
	}

	public void OnRedo()
	{
		IEditorCommand editorCommand = Enumerable.Last(redoStack);
		redoStack.RemoveLast();
		editorCommand.Execute(this);
		undoStack.AddLast(editorCommand);
		TidyCommandStacks();
	}

	public bool CanRedo()
	{
		return redoStack.Count > 0;
	}

	public void OnTextStyle1()
	{
		CurrentTextSize = TextSize.Normal;
		TextPopupOpen = false;
	}

	public void OnTextStyle2()
	{
		CurrentTextSize = TextSize.Large;
		TextPopupOpen = false;
	}

	public void OnZoomIn()
	{
		numZooms++;
		if (numZooms > 20)
		{
			numZooms = 20;
			return;
		}
		float aspectRatio = (float)((BitmapSource)openedImage).PixelWidth / (float)((BitmapSource)openedImage).PixelHeight;
		int num = ((numZooms < 0) ? (176 + 10 * numZooms) : (176 + 20 * numZooms));
		ImportImage = new ColorPixelGrid(openedImage, (num <= 0) ? 1 : num, aspectRatio);
	}

	public void OnZoomOut()
	{
		numZooms--;
		if (numZooms < -17)
		{
			numZooms = -17;
			return;
		}
		float aspectRatio = (float)((BitmapSource)openedImage).PixelWidth / (float)((BitmapSource)openedImage).PixelHeight;
		int num = ((numZooms < 0) ? (176 + 10 * numZooms) : (176 + 20 * numZooms));
		ImportImage = new ColorPixelGrid(openedImage, (num <= 0) ? 1 : num, aspectRatio);
	}

	private void ResetZoom()
	{
		numZooms = 0;
		zoomLevel = 1f;
	}

	private void ResetPan()
	{
		PanX = 0;
		PanY = 0;
	}

	public void OnCancel()
	{
		ResetZoom();
		ResetPan();
		CurrentState.Cancel(this);
		OnUndo();
		redoStack.Clear();
		Commands.UpdateCanExecute();
	}

	public void OnNext()
	{
		CurrentState.Next(this);
	}

	public void Invoke(IEditorCommand command)
	{
		redoStack.Clear();
		undoStack.AddLast(command);
		command.Execute(this);
		TidyCommandStacks();
	}

	private void TidyCommandStacks()
	{
		Commands.UpdateCanExecute();
	}

	private void RedrawPreviewImage(PixelGridBase<PixelState> grid)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		PreviewImage = MainGrid.ToPreviewImage(PreviewImage, Colors.Black, Colors.White);
	}
}
