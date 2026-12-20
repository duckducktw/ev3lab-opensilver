using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ImageTools;
using ImageTools.Filtering;
using ImageTools.IO;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public partial class ActivityControl : UserControl
{
	public Button MagicFocusButton => _magicFocusButton;
	public GridStretchUniform InternalGrid => _gridStrechUniform;

	private bool _dataContextLoaded;

	private bool _loaded;

	public static readonly DependencyProperty EditModeProperty = DependencyProperty.Register("EditMode", typeof(bool?), typeof(ActivityControl), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateActivityMode));

	public static readonly DependencyProperty MinimizedProperty = DependencyProperty.Register("Minimized", typeof(bool?), typeof(ActivityControl), new PropertyMetadata((object)null, (PropertyChangedCallback)UpdateMinimized));

	private DispatcherTimer _thumbnailTimer;

	private IEnumerator<SlideThumbnailData> _thumbnailEnumerator;













	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public bool? EditMode
	{
		get
		{
			return (bool?)((DependencyObject)this).GetValue(EditModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EditModeProperty, (object)value);
		}
	}

	public bool? Minimized
	{
		get
		{
			return (bool?)((DependencyObject)this).GetValue(MinimizedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimizedProperty, (object)value);
		}
	}

	public GuidedHelpViewModel ViewModel => (GuidedHelpViewModel)((FrameworkElement)this).DataContext;

	public ActivityControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).LayoutUpdated += ActivityControl_LayoutUpdated;
		((FrameworkElement)this).Loaded += ActivityControl_FirstLoaded;
		((FrameworkElement)this).Loaded += ActivityControl_AnyLoaded;
		((FrameworkElement)this).DataContextChanged += ActivityControl_DataContextChanged;
		((UIElement)this).GotFocus += ActivityControl_GotFocus;
		((UIElement)this).LostFocus += ActivityControl_LostFocus;
		((UIElement)this).MouseLeftButtonDown += ActivityControl_MouseLeftButtonDown;
	}

	private void ActivityControl_AnyLoaded(object sender, RoutedEventArgs e)
	{
		SetupThumbnails();
	}

	private void ActivityControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		object focusedElement = FocusManager.GetFocusedElement();
		if (!(focusedElement is FrameworkElement) || !(from a in VisualTreeWalker.GetVisualAncestors((FrameworkElement)focusedElement)
			where (object)a == this
			select a).Any())
		{
			((Control)_magicFocusButton).Focus();
		}
	}

	private void ActivityControl_GotFocus(object sender, RoutedEventArgs e)
	{
		((UIElement)_undoRedoButtonsCanvas).Visibility = (Visibility)0;
	}

	private void ActivityControl_LostFocus(object sender, RoutedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		object focusedElement = FocusManager.GetFocusedElement();
		if (!(focusedElement is FrameworkElement) || !(from a in VisualTreeWalker.GetVisualAncestors((FrameworkElement)focusedElement)
			where (object)a == this
			select a).Any())
		{
			((UIElement)_undoRedoButtonsCanvas).Visibility = (Visibility)1;
		}
	}

	private void ActivityControl_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		GeometryGroup val = new GeometryGroup();
		GeometryCollection children = val.Children;
		RectangleGeometry val2 = new RectangleGeometry();
		val2.Rect = new Rect(0.0, 50.0, 6000.0, 6000.0);
		((PresentationFrameworkCollection<Geometry>)(object)children).Add((Geometry)(object)val2);
		GeometryCollection children2 = val.Children;
		RectangleGeometry val3 = new RectangleGeometry();
		val3.Rect = new Rect(((FrameworkElement)this).ActualWidth - 30.0, 0.0, 6000.0, 50.0);
		((PresentationFrameworkCollection<Geometry>)(object)children2).Add((Geometry)(object)val3);
		((UIElement)_dropShadow).Clip = (Geometry)(object)val;
	}

	public static void UpdateActivityMode(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		ActivityControl activityControl = (ActivityControl)(object)dependencyObject;
		if (e.NewValue is bool)
		{
			bool editMode = (bool)e.NewValue;
			activityControl.SetupThumbnails();
			activityControl.UpdateVisual(editMode);
		}
	}

	public static void UpdateMinimized(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
	{
		ActivityControl activityControl = (ActivityControl)(object)dependencyObject;
		if (e.NewValue is bool)
		{
			activityControl.SetupThumbnails();
		}
	}

	private void UpdateVisual(bool editMode)
	{
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_gridStrechUniform).Children).Count == 2)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_gridStrechUniform).Children).RemoveAt(1);
		}
		if (editMode)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_gridStrechUniform).Children).Add((UIElement)(object)new ActivityEditorContainer());
		}
		else
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_gridStrechUniform).Children).Add((UIElement)(object)new ActivityViewerContainer());
		}
	}

	public void ActivityControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is GuidedHelpViewModel)
		{
			_dataContextLoaded = true;
		}
		SetupThumbnails();
	}

	private void ActivityControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ActivityControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			if (!ActivityHasContent())
			{
				ViewModel.Minimized = true;
			}
			_loaded = true;
			SetupThumbnails();
		}
	}

	private void SetupThumbnails()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		StopAnyOldThumbnailCreation();
		if (EditMode.HasValue && EditMode.Value && Minimized.HasValue && !Minimized.Value && _dataContextLoaded && _loaded)
		{
			ViewModel.Loading = true;
			_thumbnailTimer = new DispatcherTimer();
			_thumbnailTimer.Interval = TimeSpan.FromMilliseconds(50.0);
			_thumbnailEnumerator = GetSlideThumbnailData();
			_thumbnailTimer.Tick += _thumbnailTimer_Tick;
			_thumbnailTimer.Start();
		}
	}

	private void _thumbnailTimer_Tick(object sender, EventArgs e)
	{
		SlideThumbnailData slideThumbnailData = null;
		if (ViewModel != null && !ViewModel.Minimized && ViewModel.EditMode && ViewModel.Model.InOpenFile && _thumbnailEnumerator != null && VisualTreeWalker.FindUltimateAncestor((DependencyObject)(object)this) is IPage)
		{
			while (_thumbnailEnumerator.MoveNext())
			{
				if (_thumbnailEnumerator.Current.Thumbnail == null)
				{
					slideThumbnailData = _thumbnailEnumerator.Current;
					break;
				}
			}
		}
		if (slideThumbnailData != null)
		{
			CreateThumbnail(slideThumbnailData);
		}
		else
		{
			StopAnyOldThumbnailCreation();
		}
	}

	private void StopAnyOldThumbnailCreation()
	{
		if (_thumbnailTimer != null)
		{
			_thumbnailTimer.Stop();
			_thumbnailTimer = null;
			_thumbnailEnumerator = null;
			ViewModel.Loading = false;
		}
	}

	private IEnumerator<SlideThumbnailData> GetSlideThumbnailData()
	{
		foreach (SlideThumbnailData slideThumbnail in ViewModel.SlideThumbnailData)
		{
			yield return slideThumbnail;
			foreach (SlideThumbnailData childrenThumbnail in slideThumbnail.ChildrenThumbnails)
			{
				yield return childrenThumbnail;
			}
		}
	}

	private void CreateThumbnail(SlideThumbnailData slideThumbnail)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		Border val = new Border();
		val.Background = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		((FrameworkElement)val).DataContext = new FakeViewModelForThumbnail
		{
			EditMode = true
		};
		TemplateControl templateControl = new TemplateControl();
		((FrameworkElement)templateControl).DataContext = slideThumbnail.Slide;
		templateControl.TemplateUniqueID = slideThumbnail.Slide.TemplateData.UniqueID;
		if (slideThumbnail.Slide.SlideProperties.GuidedHelpSize == GuidedHelpSize.SmallHorizontal)
		{
			((FrameworkElement)val).Width = ActivitySizingHelper.SmallHorizontalWidth;
			((FrameworkElement)val).Height = ActivitySizingHelper.SmallHorizontalHeight;
		}
		else if (slideThumbnail.Slide.SlideProperties.GuidedHelpSize == GuidedHelpSize.SmallVertical)
		{
			((FrameworkElement)val).Width = ActivitySizingHelper.SmallVerticalWidth;
			((FrameworkElement)val).Height = ActivitySizingHelper.SmallVerticalHeight;
		}
		else
		{
			((FrameworkElement)val).Width = ActivitySizingHelper.LargeWidth;
			((FrameworkElement)val).Height = ActivitySizingHelper.LargeHeight;
		}
		val.Child = (UIElement)(object)templateControl;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)TrashGrid).Children).Add((UIElement)(object)val);
		((UIElement)TrashGrid).UpdateLayout();
		try
		{
			BitmapSource val2 = ThumbnailHelper.CreateThumbnail((FrameworkElement)(object)val, 80, 47);
			WriteableBitmap val3 = (WriteableBitmap)(object)((val2 is WriteableBitmap) ? val2 : null);
			if (val3 != null)
			{
				slideThumbnail.Thumbnail = val3;
			}
			if (slideThumbnail.Thumbnail == null)
			{
				WriteableBitmap val4 = new WriteableBitmap(80, 47);
				val4.Invalidate();
				slideThumbnail.Thumbnail = val4;
			}
		}
		finally
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)TrashGrid).Children).Remove((UIElement)(object)val);
		}
	}

	public List<int> ParseSpecificPages(string pages)
	{
		Regex regex = new Regex("[^0-9,-]");
		if (regex.IsMatch(pages))
		{
			return null;
		}
		List<int> list = new List<int>();
		if (!string.IsNullOrWhiteSpace(pages))
		{
			pages = regex.Replace(pages, (Match a) => string.Empty);
			string[] array = pages.Split(new char[1] { ',' });
			string[] array2 = array;
			foreach (string text in array2)
			{
				int result3;
				if (Enumerable.Contains(text, '-'))
				{
					string[] array3 = text.Split(new char[1] { '-' });
					if (array3.Length != 2 || !int.TryParse(array3[0], out var result) || !int.TryParse(array3[1], out var result2))
					{
						continue;
					}
					result--;
					result2--;
					if (result >= 0 && result < ViewModel.Model.Slides.Count && result2 >= 0 && result2 < ViewModel.Model.Slides.Count)
					{
						for (int num2 = result; num2 <= result2; num2++)
						{
							list.Add(num2);
						}
					}
				}
				else if (int.TryParse(text, out result3))
				{
					result3--;
					if (result3 >= 0 && result3 < ViewModel.Model.Slides.Count)
					{
						list.Add(result3);
					}
				}
			}
		}
		return list;
	}

	public void GoToSlideForPrinting(int slideIndex, int? teacherSlideIndex, bool forPreview, int? buildInstructionIndex)
	{
		ViewModel.PrintMode = true;
		Slide slide = ViewModel.Model.Slides[slideIndex];
		if ((teacherSlideIndex.HasValue && (teacherSlideIndex.Value < 0 || teacherSlideIndex.Value >= slide.ChildrenSlides.Count)) || slideIndex < 0 || slideIndex >= ViewModel.Model.Slides.Count)
		{
			return;
		}
		ViewModel.Minimized = false;
		ViewModel.EditMode = false;
		if (ViewModel.CurrentParentStudentSlide == null && ViewModel.Model.Slides[ViewModel.CurrentSlideIndex] == slide)
		{
			ViewModel.ClearCurrentSlide();
		}
		if (!teacherSlideIndex.HasValue)
		{
			ViewModel.GoToSlide(null, slide);
		}
		else
		{
			Slide slide2 = slide.ChildrenSlides[teacherSlideIndex.Value];
			ViewModel.GoToSlide(slide, slide2);
		}
		if (buildInstructionIndex.HasValue)
		{
			Slide currentSlide = ViewModel.CurrentSlide;
			BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)currentSlide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").First();
			buildInstructionsSimpleData.CurrentImageIndex = buildInstructionIndex.Value;
		}
		((UIElement)this).UpdateLayout();
	}

	public WriteableBitmap CreatePrintImage()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		WriteableBitmap val2;
		try
		{
			ActivityViewerContainer activityViewerContainer = (ActivityViewerContainer)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)InternalGrid).Children)[1];
			Grid slideContentGrid = activityViewerContainer.ActivityViewerSlideView.SlideContentGrid;
			TransformGroup val = new TransformGroup();
			val2 = new WriteableBitmap((int)((FrameworkElement)slideContentGrid).ActualWidth, (int)((FrameworkElement)slideContentGrid).ActualHeight);
			val2.Render((UIElement)(object)slideContentGrid, (Transform)(object)val);
			val2.Invalidate();
		}
		catch
		{
			val2 = new WriteableBitmap(1, 1);
			val2.Invalidate();
		}
		finally
		{
			ViewModel.PrintMode = false;
		}
		return val2;
	}

	public string PrintCurrentPage(PrintOptions options, string currentPageTempFolder)
	{
		InternalPrintCurrentPage(options, currentPageTempFolder, 0, earlyCurrentPagePrint: true);
		try
		{
			return Directory.EnumerateFiles(currentPageTempFolder).First();
		}
		catch
		{
			return null;
		}
	}

	private void InternalPrintCurrentPage(PrintOptions options, string activityImagesFolder, int maxImages, bool earlyCurrentPagePrint)
	{
		int currentSlideIndex = ViewModel.CurrentSlideIndex;
		if (ViewModel.CurrentParentStudentSlide == null)
		{
			Slide slide = ViewModel.Model.Slides[currentSlideIndex];
			CreateSlideImage(options, activityImagesFolder, 0, currentSlideIndex, null, slide, currentSlide: true, maxImages, (int a, int b) =>
			{
			}, 0, null, earlyCurrentPagePrint);
			return;
		}
		int num = ViewModel.Model.Slides.IndexOf(ViewModel.CurrentParentStudentSlide);
		Slide slide2 = ViewModel.Model.Slides[num];
		Slide slide3 = slide2.ChildrenSlides[currentSlideIndex];
		CreateSlideImage(options, activityImagesFolder, 0, num, currentSlideIndex, slide3, currentSlide: true, maxImages, (int a, int b) =>
		{
		}, 0, null, earlyCurrentPagePrint);
	}

	public void PrintActivityImages(PrintOptions options, string activityImagesFolder, List<int> specificPages, int maxImages, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide)
	{
		bool flag = maxImages > 0;
		AutoResetEvent are = null;
		GuidedHelpModel model = null;
		if (!flag)
		{
			are = new AutoResetEvent(initialState: false);
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				model = ViewModel.Model;
				are.Set();
			}));
			are.WaitOne();
		}
		else
		{
			model = ViewModel.Model;
		}
		List<int> list = new List<int>();
		int pageCounter = 0;
		if (!currentSlideWithBuildInstructions)
		{
			if (options[PrintOption.AllPages])
			{
				for (int num = 0; num < model.Slides.Count; num++)
				{
					list.Add(num);
				}
			}
			else if (options[PrintOption.SpecificPages])
			{
				list.AddRange(specificPages);
			}
			if (maxImages > 0 && maxImages < list.Count)
			{
				list = list.GetRange(0, maxImages).ToList();
			}
			list = list.Distinct().ToList();
		}
		int slideCountTotal = 0;
		if (!flag)
		{
			if (currentSlideWithBuildInstructions)
			{
				int num2 = ((!currentSlide.ParentIndex.HasValue) ? currentSlide.Index : currentSlide.ParentIndex.Value);
				int? teacherIndex = ((!currentSlide.ParentIndex.HasValue) ? ((int?)null) : new int?(currentSlide.Index));
				Slide slide = ((!teacherIndex.HasValue) ? model.Slides[num2] : model.Slides[num2].ChildrenSlides[teacherIndex.Value]);
				slideCountTotal = FindSlideCount(options, pageCounter, num2, teacherIndex, slide);
			}
			else
			{
				slideCountTotal = CountPrintTotal(model, options, activityImagesFolder, list, slideCountTotal);
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				updateUIActionValueMax(1, slideCountTotal);
			}));
		}
		if (currentSlideWithBuildInstructions)
		{
			int num3 = ((!currentSlide.ParentIndex.HasValue) ? currentSlide.Index : currentSlide.ParentIndex.Value);
			int? teacherIndex2 = ((!currentSlide.ParentIndex.HasValue) ? ((int?)null) : new int?(currentSlide.Index));
			Slide slide2 = ((!teacherIndex2.HasValue) ? model.Slides[num3] : model.Slides[num3].ChildrenSlides[teacherIndex2.Value]);
			pageCounter = CreateSlideImage(options, activityImagesFolder, pageCounter, num3, teacherIndex2, slide2, currentSlide: true, maxImages, updateUIActionValueMax, slideCountTotal, are, earlyCurrentPagePrint: false);
			return;
		}
		foreach (int item in list)
		{
			Slide slide3 = model.Slides[item];
			pageCounter = CreateSlideImage(options, activityImagesFolder, pageCounter, item, null, slide3, currentSlide: false, maxImages, updateUIActionValueMax, slideCountTotal, are, earlyCurrentPagePrint: false);
			if (ConfigTokens.TeacherVersion && options[PrintOption.StudentAndTeacher])
			{
				for (int num4 = 0; num4 < slide3.ChildrenSlides.Count; num4++)
				{
					Slide slide4 = slide3.ChildrenSlides[num4];
					pageCounter = CreateSlideImage(options, activityImagesFolder, pageCounter, item, num4, slide4, currentSlide: false, maxImages, updateUIActionValueMax, slideCountTotal, are, earlyCurrentPagePrint: false);
				}
			}
		}
	}

	private int CountPrintTotal(GuidedHelpModel model, PrintOptions options, string activityImagesFolder, List<int> indexList, int slideCountTotal)
	{
		foreach (int index in indexList)
		{
			Slide slide = model.Slides[index];
			slideCountTotal = FindSlideCount(options, slideCountTotal, index, null, slide);
			if (ConfigTokens.TeacherVersion && options[PrintOption.StudentAndTeacher])
			{
				for (int i = 0; i < slide.ChildrenSlides.Count; i++)
				{
					_ = slide.ChildrenSlides[i];
					slideCountTotal = FindSlideCount(options, slideCountTotal, index, null, slide);
				}
			}
		}
		return slideCountTotal;
	}

	private int FindSlideCount(PrintOptions options, int pageCounter, int studentIndex, int? teacherIndex, Slide slide)
	{
		ObservableCollection<AbstractSimpleData> templateParts = slide.TemplateData.TemplateParts;
		int num = templateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").Count();
		if (options[PrintOption.BuildingInstructionsOn] && num == 1)
		{
			BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)slide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").First();
			for (int num2 = 0; num2 < buildInstructionsSimpleData.ImageFileNames.Count; num2++)
			{
				pageCounter++;
			}
		}
		else
		{
			pageCounter++;
		}
		return pageCounter;
	}

	private int CreateSlideImage(PrintOptions options, string tempFolderPath, int pageCounter, int studentIndex, int? teacherIndex, Slide slide, bool currentSlide, int maxImages, Action<int, int> updateUIActionValue, int slideCount, AutoResetEvent are, bool earlyCurrentPagePrint)
	{
		bool flag = maxImages > 0;
		if (flag && pageCounter >= maxImages)
		{
			return pageCounter;
		}
		ObservableCollection<AbstractSimpleData> templateParts = slide.TemplateData.TemplateParts;
		int num = templateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").Count();
		if (!earlyCurrentPagePrint && options[PrintOption.BuildingInstructionsOn] && num == 1)
		{
			BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)slide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").First();
			for (int num2 = 0; num2 < buildInstructionsSimpleData.ImageFileNames.Count; num2++)
			{
				if (maxImages > 0 && pageCounter >= maxImages)
				{
					break;
				}
				if (are == null)
				{
					try
					{
						if (flag)
						{
							GoToSlideForPrinting(studentIndex, teacherIndex, forPreview: false, num2);
						}
						else
						{
							ViewModel.Minimized = false;
							ViewModel.EditMode = false;
						}
						WriteableBitmap wb = CreatePrintImage();
						WriteJpg(tempFolderPath, pageCounter.ToString("000000"), wb);
					}
					finally
					{
						ViewModel.PrintMode = false;
					}
				}
				else
				{
					AsyncCreateAndWriteImage(tempFolderPath, pageCounter, studentIndex, teacherIndex, updateUIActionValue, slideCount, are, num2);
				}
				pageCounter++;
			}
		}
		else
		{
			if (are == null)
			{
				try
				{
					if (flag)
					{
						GoToSlideForPrinting(studentIndex, teacherIndex, forPreview: false, null);
					}
					else
					{
						ViewModel.Minimized = false;
						ViewModel.EditMode = false;
					}
					WriteableBitmap wb2 = CreatePrintImage();
					WriteJpg(tempFolderPath, pageCounter.ToString("000000"), wb2);
				}
				finally
				{
					ViewModel.PrintMode = false;
				}
			}
			else
			{
				AsyncCreateAndWriteImage(tempFolderPath, pageCounter, studentIndex, teacherIndex, updateUIActionValue, slideCount, are, null);
			}
			pageCounter++;
		}
		return pageCounter;
	}

	private void AsyncCreateAndWriteImage(string tempFolderPath, int pageCounter, int studentIndex, int? teacherIndex, Action<int, int> updateUIActionValue, int slideCount, AutoResetEvent are, int? i)
	{
		try
		{
			bool longWait = false;
			int printSlideTimeMS = 0;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				printSlideTimeMS = ConfigTokens.PrintSlideTimeMS;
				longWait = ShouldWaitLonger(studentIndex, teacherIndex);
				GoToSlideForPrinting(studentIndex, teacherIndex, forPreview: false, i);
				are.Set();
			}));
			are.WaitOne();
			if (printSlideTimeMS > 0)
			{
				printSlideTimeMS = Math.Max(printSlideTimeMS, 2000);
				printSlideTimeMS = Math.Min(printSlideTimeMS, 20000);
				Thread.Sleep(printSlideTimeMS);
			}
			else
			{
				Thread.Sleep(longWait ? 2000 : 300);
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				WriteableBitmap wb = CreatePrintImage();
				WriteJpg(tempFolderPath, pageCounter.ToString("000000"), wb);
				updateUIActionValue(pageCounter + 1, slideCount);
				are.Set();
			}));
			are.WaitOne();
		}
		finally
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				ViewModel.PrintMode = false;
				are.Set();
			}));
			are.WaitOne();
		}
	}

	private bool ShouldWaitLonger(int slideIndex, int? teacherSlideIndex)
	{
		Slide slide = ViewModel.Model.Slides[slideIndex];
		if (teacherSlideIndex.HasValue && (teacherSlideIndex.Value < 0 || teacherSlideIndex.Value >= slide.ChildrenSlides.Count))
		{
			return false;
		}
		Slide slide2 = ((!teacherSlideIndex.HasValue) ? slide : slide.ChildrenSlides[teacherSlideIndex.Value]);
		return slide2.TemplateData.TemplateParts.Where((AbstractSimpleData a) => !HasShortUniqueID(a.UniqueID)).Any();
	}

	private bool HasShortUniqueID(string uniqueID)
	{
		switch (uniqueID)
		{
		default:
			return uniqueID == "RichTextTitle";
		case "BuildInstructions":
		case "Empty":
		case "Image":
		case "Media":
		case "RichText":
			return true;
		}
	}

	private static void WriteJpg(string tempFolderPath, string fileName, WriteableBitmap wb)
	{
		ExtendedImage image = wb.ToImage();
		string path = Path.Combine(tempFolderPath, fileName + ".jpg");
		using FileStream stream = new FileStream(path, FileMode.Create);
		ReadOnlyCollection<IImageEncoder> availableEncoders = Encoders.GetAvailableEncoders();
		IImageEncoder imageEncoder = availableEncoders.FirstOrDefault((IImageEncoder enc) => enc.IsSupportedFileExtension("JPG"));
		if (imageEncoder != null)
		{
			try
			{
				image = Resize(image, 1920, 1080);
				imageEncoder.Encode(image, stream);
				return;
			}
			catch
			{
				X3Log.DebugLog.Assert(condition: false, "print activity jpg encoder failing");
				return;
			}
		}
	}

	public static ExtendedImage Resize(ExtendedImage image, int maxWidth, int maxHeight)
	{
		if (image.PixelWidth <= maxWidth && image.PixelHeight <= maxHeight)
		{
			return image;
		}
		double num = Math.Min((double)maxWidth / (double)image.PixelWidth, (double)maxHeight / (double)image.PixelHeight);
		return ExtendedImage.Resize(image, (int)((double)image.PixelWidth * num), (int)((double)image.PixelHeight * num), new BilinearResizer());
	}

	private void UndoButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentCommands.Undo.Execute(null, null);
	}

	private void RedoButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentCommands.Redo.Execute(null, null);
	}

	public bool ActivityHasSlides()
	{
		if (ViewModel != null)
		{
			return ViewModel.Model.Slides.Count > 0;
		}
		return false;
	}

	public bool HasBuildingInstructionSlides()
	{
		if (ViewModel != null)
		{
			if (ViewModel.CurrentSlide != null)
			{
				return ViewModel.CurrentSlide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").Any();
			}
			return false;
		}
		return false;
	}

	private bool ActivityHasContent()
	{
		if (ViewModel.Model.Slides.Count == 1 && string.IsNullOrEmpty(ViewModel.CurrentSlide.SlideProperties.SlideName) && !HasBuildingInstructionSlides())
		{
			return false;
		}
		return true;
	}

	public SavedSlidePosition GetCurrentSlideIndex()
	{
		if (ViewModel.CurrentSlide == null)
		{
			return null;
		}
		BuildInstructionsSimpleData buildInstructionsSimpleData = ViewModel.CurrentSlide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").FirstOrDefault() as BuildInstructionsSimpleData;
		int? buildingInstructionIndex = null;
		if (buildInstructionsSimpleData != null)
		{
			buildingInstructionIndex = buildInstructionsSimpleData.CurrentImageIndex;
		}
		if (ViewModel.CurrentParentStudentSlide == null)
		{
			return new SavedSlidePosition(null, ViewModel.CurrentSlideIndex, buildingInstructionIndex);
		}
		int value = ViewModel.Model.Slides.FindIndex((Slide a) => a == ViewModel.CurrentParentStudentSlide);
		return new SavedSlidePosition(value, ViewModel.CurrentSlideIndex, buildingInstructionIndex);
	}

	public void SetCurrentSlideIndex(SavedSlidePosition savedSlidePosition)
	{
		if (savedSlidePosition != null)
		{
			ViewModel.ClearCurrentSlide();
			if (!savedSlidePosition.ParentIndex.HasValue)
			{
				ViewModel.GoToSlide(null, ViewModel.Model.Slides[savedSlidePosition.Index]);
			}
			else
			{
				Slide slide = ViewModel.Model.Slides[savedSlidePosition.ParentIndex.Value];
				ViewModel.GoToSlide(slide, slide.ChildrenSlides[savedSlidePosition.Index]);
			}
			if (ViewModel.CurrentSlide != null && savedSlidePosition.BuildingInstructionIndex.HasValue && ViewModel.CurrentSlide.TemplateData.TemplateParts.Where((AbstractSimpleData a) => a.UniqueID == "BuildInstructions").FirstOrDefault() is BuildInstructionsSimpleData buildInstructionsSimpleData)
			{
				buildInstructionsSimpleData.CurrentImageIndex = savedSlidePosition.BuildingInstructionIndex.Value;
			}
		}
	}

	[DebuggerNonUserCode]
	static ActivityControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
