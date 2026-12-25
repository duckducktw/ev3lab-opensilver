using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public partial class SoundEditor : UserControl, IPluginChildWindowContent
{
	private SoundEditorViewModel vm;

	private bool forceClose;

	public static readonly DependencyProperty IsCloseButtonVisibleProperty = DependencyProperty.Register("IsCloseButtonVisible", typeof(bool), typeof(SoundEditor), new PropertyMetadata((object)true, (PropertyChangedCallback)IsCloseButtonVisiblePropertyChanged));

	public bool IsCloseButtonVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCloseButtonVisibleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCloseButtonVisibleProperty, (object)value);
		}
	}

	public event EventHandler CloseWindow;

	public event EventHandler<ShowCloseButtonEventArgs> ShowCloseButton;

	public SoundEditor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += MainPage_Loaded;
		InitializeComponent();
		vm = new SoundEditorViewModel(((DependencyObject)status).Dispatcher);
		((FrameworkElement)this).DataContext = vm;
		((FrameworkElement)this).SetBinding(IsCloseButtonVisibleProperty, new Binding("CanClose"));
	}

	private void MainPage_Loaded(object sender, RoutedEventArgs e)
	{
		vm.InitAfterLoad((int)((FrameworkElement)waveformImage).Width, (int)((FrameworkElement)waveformImage).Height);
	}

	private void waveformCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SoundEditorViewModel soundEditorViewModel = vm;
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)waveformCanvas);
		soundEditorViewModel.waveformCanvas_MouseLeftButtonDown(position.X);
	}

	private void waveformCanvas_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SoundEditorViewModel soundEditorViewModel = vm;
		Point position = e.GetPosition((UIElement)(object)waveformCanvas);
		soundEditorViewModel.waveformCanvas_MouseMove(position.X);
	}

	private void waveformCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SoundEditorViewModel soundEditorViewModel = vm;
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)waveformCanvas);
		soundEditorViewModel.waveformCanvas_MouseLeftButtonUp(position.X);
	}

	private void waveformCanvas_MouseLeave(object sender, MouseEventArgs e)
	{
		vm.waveformCanvas_MouseLeave();
	}

	private void recordButton_Click(object sender, RoutedEventArgs e)
	{
		vm.RecordButtonPressed();
	}

	private void playButton_Click(object sender, RoutedEventArgs e)
	{
		vm.PlayButtonPressed(mediaPlayer);
	}

	private void minimizeButton_Click(object sender, RoutedEventArgs e)
	{
		vm.ClickZoomOut();
	}

	private void maximizeButton_Click(object sender, RoutedEventArgs e)
	{
		vm.ClickZoomIn();
	}

	private void loadButton_Click(object sender, RoutedEventArgs e)
	{
		vm.loadButton_Click();
	}

	private void saveButton_Click(object sender, RoutedEventArgs e)
	{
		vm.saveButton_Click();
	}

	private void mediaPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
	{
	}

	private void mediaEnded(object sender, RoutedEventArgs e)
	{
		vm.MediaEnded();
	}

	private void closeButton_Click_1(object sender, EventArgs args)
	{
		OnCloseWindow();
	}

	public void OnCloseWindow()
	{
		if (CloseWindow != null)
		{
			CloseWindow(this, new EventArgs());
		}
	}

	public void OnClosing(CancelEventArgs e)
	{
		if (!forceClose)
		{
			vm.OnClosing(ClosingComplete);
			e.Cancel = true;
		}
		if (mediaPlayer != null)
		{
			mediaPlayer.Stop();
		}
	}

	private void ClosingComplete(bool shouldClose)
	{
		if (shouldClose)
		{
			forceClose = true;
			OnCloseWindow();
		}
	}

	private static void IsCloseButtonVisiblePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		SoundEditor soundEditor = (SoundEditor)(object)dependencyObject;
		if (soundEditor.ShowCloseButton != null)
		{
			soundEditor.ShowCloseButton(soundEditor, new ShowCloseButtonEventArgs(soundEditor.IsCloseButtonVisible));
		}
	}

	static SoundEditor()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
