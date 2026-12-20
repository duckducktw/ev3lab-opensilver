using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public class GuidedHelpViewModel : INotifyPropertyChanged, IWeakEventListener, IUpdateThumbnailRequest
{
	public const string EditModePropertyName = "EditMode";

	public const string TeacherVersionPropertyName = "TeacherVersion";

	public const string TeacherModePropertyName = "TeacherMode";

	public const string TeacherStudentButtonDisabledPropertyName = "TeacherStudentButtonDisabled";

	public const string MinimizedPropertyName = "Minimized";

	public const string LoadingPropertyName = "Loading";

	public const string SlideThumbnailDataPropertyName = "SlideThumbnailData";

	public const string CurrentSlideIndexPropertyName = "CurrentSlideIndex";

	public const string CurrentParentStudentSlidePropertyName = "CurrentParentStudentSlide";

	public const string CurrentSlidePropertyName = "CurrentSlide";

	public const string PreviousSlideNextSlideButtonEnabledPropertyName = "PreviousSlideNextSlideButtonEnabled";

	public const string CanNavigateToPreviousSlidePropertyName = "CanNavigateToPreviousSlide";

	public const string CanNavigateToNextSlidePropertyName = "CanNavigateToNextSlide";

	public const string NavigatorSlideIndexPropertyName = "NavigatorSlideIndex";

	public const string NavigatorSlidesInSegmentPropertyName = "NavigatorSlidesInSegment";

	public const string IsFirstSlidePropertyName = "IsFirstSlide";

	public const string IsLastSlidePropertyName = "IsLastSlide";

	private bool _disableUpdateThumbnail;

	private bool _editMode;

	private bool _teacherVersion;

	private bool _teacherMode;

	private bool _printMode;

	private bool _minimized;

	private bool _loading;

	private ObservableCollection<SlideThumbnailData> _slideThumbnailData;

	private int _currentSlideIndex = -1;

	private Slide _currentParentStudentSlide;

	private Slide _currentSlide;

	private bool _previousSlideNextSlideButtonEnabled;

	private bool _canNavigateToPreviousSlide;

	private bool _canNavigateToNextSlide;

	private int _navigatorSlideIndex;

	private int _navigatorSlidesInSegment;

	private bool _isFirstSlide;

	private bool _isLastSlide;

	[Import]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "API", Justification = "TODO")]
	public InternalGuidedHelpAPI GuidedHelpAPI { get; set; }

	public GuidedHelpModel Model { get; set; }

	public MediaDictionary MediaDictionary => Model.MediaDictionary;

	public bool EditMode
	{
		get
		{
			return _editMode;
		}
		set
		{
			if (value != _editMode)
			{
				int currentSlideIndex = _currentSlideIndex;
				CurrentSlideIndex = -1;
				_editMode = value;
				RaisePropertyChanged("EditMode");
				CurrentSlideIndex = currentSlideIndex;
				RaisePropertyChanged("TeacherStudentButtonDisabled");
			}
		}
	}

	public bool TeacherVersion
	{
		get
		{
			return _teacherVersion;
		}
		set
		{
			if (value != _teacherVersion)
			{
				_teacherVersion = value;
				if (!_teacherVersion)
				{
					TeacherModeSetNotBinding(teacherMode: false);
				}
				RaisePropertyChanged("TeacherVersion");
			}
		}
	}

	public bool TeacherMode
	{
		get
		{
			return _teacherMode;
		}
		set
		{
			if (value && (CurrentSlideIndex < 0 || !TeacherVersion))
			{
				RaisePropertyChanged("TeacherMode");
			}
			else
			{
				if (value == _teacherMode)
				{
					return;
				}
				_teacherMode = value;
				if (_teacherMode)
				{
					if (InStudentSlide())
					{
						CurrentParentStudentSlide = Model.Slides[CurrentSlideIndex];
					}
					if (CurrentParentStudentSlide.ChildrenSlides.Count == 0)
					{
						CurrentSlideIndex = -1;
					}
					else
					{
						CurrentSlideIndex = 0;
					}
				}
				else
				{
					int currentSlideIndex = Model.Slides.FindIndex((Slide a) => a == CurrentParentStudentSlide);
					CurrentParentStudentSlide = null;
					CurrentSlideIndex = currentSlideIndex;
				}
				RaisePropertyChanged("TeacherMode");
				RaisePropertyChanged("TeacherStudentButtonDisabled");
			}
		}
	}

	public bool TeacherStudentButtonDisabled
	{
		get
		{
			if (!EditMode)
			{
				return CurrentSlideTeacherSlideEmpty();
			}
			return false;
		}
	}

	public bool PrintMode
	{
		get
		{
			return _printMode;
		}
		set
		{
			_printMode = value;
			RaisePropertyChanged("PrintMode");
			RaisePropertyChanged("CanNavigateToPreviousSlide");
			RaisePropertyChanged("CanNavigateToNextSlide");
		}
	}

	public bool Minimized
	{
		get
		{
			return _minimized;
		}
		set
		{
			if (value != _minimized)
			{
				_minimized = value;
				RaisePropertyChanged("Minimized");
			}
		}
	}

	public bool Loading
	{
		get
		{
			return _loading;
		}
		set
		{
			if (value != _loading)
			{
				_loading = value;
				RaisePropertyChanged("Loading");
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<SlideThumbnailData> SlideThumbnailData
	{
		get
		{
			return _slideThumbnailData;
		}
		set
		{
			if (_slideThumbnailData != value)
			{
				_slideThumbnailData = value;
				RaisePropertyChanged("SlideThumbnailData");
			}
		}
	}

	public int CurrentSlideIndex
	{
		get
		{
			return _currentSlideIndex;
		}
		set
		{
			if (_currentSlideIndex == value)
			{
				return;
			}
			if (InStudentSlide())
			{
				if (_currentSlideIndex >= 0 && _currentSlideIndex < Model.Slides.Count && Model.Slides.Count > 0)
				{
					UpdateThumbnailNoDelay(null, Model.Slides[CurrentSlideIndex]);
				}
			}
			else if (_currentSlideIndex >= 0 && _currentSlideIndex < CurrentParentStudentSlide.ChildrenSlides.Count && CurrentParentStudentSlide.ChildrenSlides.Count > 0)
			{
				UpdateThumbnailNoDelay(CurrentParentStudentSlide, CurrentParentStudentSlide.ChildrenSlides[CurrentSlideIndex]);
			}
			_currentSlideIndex = value;
			if (value >= 0)
			{
				CurrentSlide = Model.CreateSlideCopy(CurrentParentStudentSlide, value);
			}
			else
			{
				CurrentSlide = null;
				HilightThumbnailsUpdateNumbers();
			}
			RaisePropertyChanged("CurrentSlideIndex");
		}
	}

	public Slide CurrentParentStudentSlide
	{
		get
		{
			return _currentParentStudentSlide;
		}
		private set
		{
			if (_currentParentStudentSlide != value)
			{
				CurrentSlideIndex = -1;
				_currentParentStudentSlide = value;
				TeacherModeSetNotBinding(_currentParentStudentSlide != null);
				RaisePropertyChanged("CurrentParentStudentSlide");
			}
		}
	}

	public Slide CurrentSlide
	{
		get
		{
			return _currentSlide;
		}
		private set
		{
			if (_currentSlide == value)
			{
				return;
			}
			if (_currentSlide != null)
			{
				_currentSlide.RemoveViewChangedHandlers();
				_currentSlide.SlideViewChanged -= Slide_SlideViewChanged;
			}
			_currentSlide = value;
			if (_currentSlide != null && _currentSlide.SlideProperties != null && !string.IsNullOrEmpty(_currentSlide.SlideProperties.OnSlideChangedCommand) && !PrintMode)
			{
				GuidedHelpAPI.JavascriptFunction(_currentSlide.SlideProperties.OnSlideChangedCommand);
			}
			if (_currentSlide != null)
			{
				_currentSlide.AddViewChangedHandlers();
				_currentSlide.SlideViewChanged += Slide_SlideViewChanged;
				if (InStudentSlide())
				{
					UpdateThumbnail(null, Model.Slides[CurrentSlideIndex]);
				}
				else
				{
					UpdateThumbnail(CurrentParentStudentSlide, CurrentParentStudentSlide.ChildrenSlides[CurrentSlideIndex]);
				}
				HilightThumbnailsUpdateNumbers();
			}
			UpdateNavigator();
			UpdateSlideProperties();
			RaisePropertyChanged("CurrentSlide");
		}
	}

	public bool PreviousSlideNextSlideButtonEnabled
	{
		get
		{
			return _previousSlideNextSlideButtonEnabled;
		}
		set
		{
			if (CurrentSlideIndex - 1 < 0)
			{
				return;
			}
			ObservableCollection<Slide> observableCollection = Model.Slides;
			if (!InStudentSlide())
			{
				observableCollection = CurrentParentStudentSlide.ChildrenSlides;
			}
			Slide slide = observableCollection[CurrentSlideIndex - 1];
			if (slide.SlideProperties.NextButtonEnabled != value)
			{
				SlideProperties slideProperties = slide.SlideProperties.CreateCopy(Model.MEFAndSerializationHelper.GuidedHelpGenerator, Model.MEFAndSerializationHelper.GuidedHelpParser);
				slideProperties.NextButtonEnabled = value;
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Update Model SlideProperties due to change", TransactionPurpose.User))
				{
					Model.ReplaceSlidePropertiesDataTransaction(slide, slideProperties);
					activeTransaction.Commit();
				}
				_previousSlideNextSlideButtonEnabled = value;
				RaisePropertyChanged("PreviousSlideNextSlideButtonEnabled");
				UpdateNavigator();
			}
		}
	}

	public bool CanNavigateToPreviousSlide
	{
		get
		{
			if (PrintMode)
			{
				return false;
			}
			return _canNavigateToPreviousSlide;
		}
		set
		{
			if (_canNavigateToPreviousSlide != value)
			{
				_canNavigateToPreviousSlide = value;
				RaisePropertyChanged("CanNavigateToPreviousSlide");
			}
		}
	}

	public bool CanNavigateToNextSlide
	{
		get
		{
			if (PrintMode)
			{
				return false;
			}
			return _canNavigateToNextSlide;
		}
		set
		{
			if (_canNavigateToNextSlide != value)
			{
				_canNavigateToNextSlide = value;
				RaisePropertyChanged("CanNavigateToNextSlide");
			}
		}
	}

	private int _navigatorSegmentStartingAbsoluteIndex { get; set; }

	public int NavigatorSlideIndex
	{
		get
		{
			return _navigatorSlideIndex;
		}
		set
		{
			if (_navigatorSlideIndex != value)
			{
				if (value < 0 || value >= NavigatorSlidesInSegment)
				{
					throw new ArgumentException(MessagesWarningsErrors.InvalidSlideNumberValidationError);
				}
				_navigatorSlideIndex = value;
				CurrentSlideIndex = _navigatorSegmentStartingAbsoluteIndex + _navigatorSlideIndex;
				RaisePropertyChanged("NavigatorSlideIndex");
			}
		}
	}

	public int NavigatorSlidesInSegment
	{
		get
		{
			return _navigatorSlidesInSegment;
		}
		set
		{
			if (_navigatorSlidesInSegment != value)
			{
				_navigatorSlidesInSegment = value;
				RaisePropertyChanged("NavigatorSlidesInSegment");
			}
		}
	}

	public bool IsFirstSlide
	{
		get
		{
			return _isFirstSlide;
		}
		set
		{
			if (_isFirstSlide != value)
			{
				_isFirstSlide = value;
				RaisePropertyChanged("IsFirstSlide");
			}
		}
	}

	public bool IsLastSlide
	{
		get
		{
			return _isLastSlide;
		}
		set
		{
			if (_isLastSlide != value)
			{
				_isLastSlide = value;
				RaisePropertyChanged("IsLastSlide");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<UpdateThumbnailRequestEventArgs> UpdateThumbnailRequest;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public void Initialize(GuidedHelpModel model)
	{
		Model = model;
		PropertyChangedEventManager.AddListener(Model, this, string.Empty);
		WeakEventManagerBase<INavigateGuidedHelp, NavigateGuidedHelpEventManager>.AddListener(GuidedHelpAPI, this);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Model.Slides, this);
		foreach (Slide slide in Model.Slides)
		{
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(slide.ChildrenSlides, this);
		}
		WeakEventManagerBase<ISlideModelChanged, SlideModelChangedEventManager>.AddListener(Model, this);
		EditMode = true;
		TeacherVersion = false;
		SetupSlidesThumbnailData();
		PropertyChanged += GuidedHelpViewModel_PropertyChanged;
		GoToSlideAbsolute(0);
	}

	private bool CurrentSlideTeacherSlideEmpty()
	{
		if (CurrentSlide != null && CurrentParentStudentSlide == null)
		{
			foreach (Slide childrenSlide in CurrentSlide.ChildrenSlides)
			{
				foreach (AbstractSimpleData templatePart in childrenSlide.TemplateData.TemplateParts)
				{
					if (!(templatePart is RichTextTitleSimpleData) && !(templatePart is EmptySimpleData) && (!(templatePart is RichTextSimpleData richTextSimpleData) || !string.IsNullOrWhiteSpace(richTextSimpleData.Text)))
					{
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	private void TeacherModeSetNotBinding(bool teacherMode)
	{
		_teacherMode = teacherMode;
		RaisePropertyChanged("TeacherMode");
	}

	public void ClearCurrentSlide()
	{
		CurrentParentStudentSlide = null;
		CurrentSlideIndex = -1;
	}

	private void UpdateSlideProperties()
	{
		if (CurrentSlideIndex - 1 >= 0)
		{
			if (InStudentSlide())
			{
				PreviousSlideNextSlideButtonEnabledSetNoBinding(Model.Slides[CurrentSlideIndex - 1].SlideProperties.NextButtonEnabled);
			}
			else
			{
				PreviousSlideNextSlideButtonEnabledSetNoBinding(CurrentParentStudentSlide.ChildrenSlides[CurrentSlideIndex - 1].SlideProperties.NextButtonEnabled);
			}
		}
	}

	private void PreviousSlideNextSlideButtonEnabledSetNoBinding(bool value)
	{
		_previousSlideNextSlideButtonEnabled = value;
		RaisePropertyChanged("PreviousSlideNextSlideButtonEnabled");
	}

	private void UpdateNavigator()
	{
		if (CurrentSlideIndex == -1)
		{
			NavigatorSlidesInSegment = -1;
			NavigatorSlideIndexSetNoBinding(-1);
			CanNavigateToPreviousSlide = false;
			CanNavigateToNextSlide = false;
			return;
		}
		bool canNavigateToPreviousSlide = false;
		bool canNavigateToNextSlide = false;
		int num = 0;
		int num2 = 1;
		if (InStudentSlide())
		{
			if (CurrentSlideIndex - 1 >= 0 && Model.Slides[CurrentSlideIndex - 1].SlideProperties.NextButtonEnabled)
			{
				canNavigateToPreviousSlide = true;
				int num3 = CurrentSlideIndex - 1;
				while (num3 >= 0 && Model.Slides[num3].SlideProperties.NextButtonEnabled)
				{
					num++;
					num2++;
					num3--;
				}
			}
			if (CurrentSlideIndex + 1 < Model.Slides.Count && Model.Slides[CurrentSlideIndex].SlideProperties.NextButtonEnabled)
			{
				canNavigateToNextSlide = true;
				for (int i = CurrentSlideIndex; i < Model.Slides.Count && Model.Slides[i].SlideProperties.NextButtonEnabled && i + 1 < Model.Slides.Count; i++)
				{
					num2++;
				}
			}
			NavigatorSlidesInSegment = num2;
			NavigatorSlideIndexSetNoBinding(num);
			_navigatorSegmentStartingAbsoluteIndex = CurrentSlideIndex - num;
			CanNavigateToPreviousSlide = canNavigateToPreviousSlide;
			CanNavigateToNextSlide = canNavigateToNextSlide;
			IsFirstSlide = CurrentSlideIndex == 0;
			IsLastSlide = CurrentSlideIndex == Model.Slides.Count - 1;
		}
		else
		{
			if (CurrentSlideIndex == 0)
			{
				int num4 = FindSlideIndexAbsolute(null, CurrentParentStudentSlide);
				int num5 = num4 - 1;
				while (num5 >= 0 && Model.Slides[num5].SlideProperties.NextButtonEnabled)
				{
					if (Model.Slides[num5].ChildrenSlides.Count > 0)
					{
						canNavigateToPreviousSlide = true;
					}
					num5--;
				}
			}
			else
			{
				canNavigateToPreviousSlide = true;
			}
			if (CurrentSlideIndex == CurrentParentStudentSlide.ChildrenSlides.Count - 1)
			{
				int num6 = FindSlideIndexAbsolute(null, CurrentParentStudentSlide);
				for (int j = num6 + 1; j < Model.Slides.Count && Model.Slides[j - 1].SlideProperties.NextButtonEnabled; j++)
				{
					if (Model.Slides[j].ChildrenSlides.Count > 0)
					{
						canNavigateToNextSlide = true;
					}
				}
			}
			else
			{
				canNavigateToNextSlide = true;
			}
			NavigatorSlidesInSegment = CurrentParentStudentSlide.ChildrenSlides.Count;
			NavigatorSlideIndexSetNoBinding(CurrentSlideIndex);
			_navigatorSegmentStartingAbsoluteIndex = 0;
			CanNavigateToPreviousSlide = canNavigateToPreviousSlide;
			CanNavigateToNextSlide = canNavigateToNextSlide;
			IsFirstSlide = false;
			IsLastSlide = false;
		}
		RaisePropertyChanged("TeacherStudentButtonDisabled");
	}

	private void NavigatorSlideIndexSetNoBinding(int value)
	{
		_navigatorSlideIndex = value;
		RaisePropertyChanged("NavigatorSlideIndex");
	}

	private bool InStudentSlide()
	{
		return CurrentParentStudentSlide == null;
	}

	public bool GoToSlideAbsolute(int index)
	{
		if (InStudentSlide())
		{
			if (index >= 0 && index < Model.Slides.Count)
			{
				CurrentSlideIndex = index;
				return true;
			}
		}
		else
		{
			if (index >= 0 && index < CurrentParentStudentSlide.ChildrenSlides.Count)
			{
				CurrentSlideIndex = index;
				return true;
			}
			if (index == -1)
			{
				int num = FindSlideIndexAbsolute(null, CurrentParentStudentSlide);
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (Model.Slides[num2].ChildrenSlides.Count > 0)
					{
						CurrentParentStudentSlide = Model.Slides[num2];
						CurrentSlideIndex = Model.Slides[num2].ChildrenSlides.Count - 1;
						return true;
					}
				}
			}
			else if (index == CurrentParentStudentSlide.ChildrenSlides.Count)
			{
				int num3 = FindSlideIndexAbsolute(null, CurrentParentStudentSlide);
				for (int i = num3 + 1; i < Model.Slides.Count; i++)
				{
					if (Model.Slides[i].ChildrenSlides.Count > 0)
					{
						CurrentParentStudentSlide = Model.Slides[i];
						CurrentSlideIndex = 0;
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool GoToStudentSlideByName(string slideName)
	{
		int num = Model.Slides.FindIndex((Slide a) => a.SlideProperties.SlideName == slideName);
		if (num >= 0)
		{
			CurrentParentStudentSlide = null;
			return GoToSlideAbsolute(num);
		}
		return false;
	}

	public bool GoToSlide(Slide parentStudentSlide, Slide slide)
	{
		int index = FindSlideIndexAbsolute(parentStudentSlide, slide);
		CurrentParentStudentSlide = parentStudentSlide;
		return GoToSlideAbsolute(index);
	}

	private int FindSlideIndexAbsolute(Slide parentStudentSlide, Slide slide)
	{
		return parentStudentSlide?.ChildrenSlides.FindIndex((Slide a) => a == slide) ?? Model.Slides.FindIndex((Slide a) => a == slide);
	}

	public void GoToPreviousSlide()
	{
		GoToSlideAbsolute(CurrentSlideIndex - 1);
	}

	public void GoToNextSlide()
	{
		GoToSlideAbsolute(CurrentSlideIndex + 1);
	}

	public void GoToFirstSlide()
	{
		GoToSlideAbsolute(0);
	}

	public void GoToLastSlide()
	{
		GoToSlideAbsolute(Model.Slides.Count - 1);
	}

	public void GoToPreviousInstruction()
	{
		BuildInstructionsSimpleData buildInstructions = GetBuildInstructions(CurrentSlide);
		if (buildInstructions != null)
		{
			if (buildInstructions.CurrentImageIndex <= 0)
			{
				GoToPreviousSlide();
			}
			else
			{
				buildInstructions.CurrentImageIndex--;
			}
		}
		else
		{
			GoToPreviousSlide();
		}
	}

	public void GoToNextInstruction()
	{
		BuildInstructionsSimpleData buildInstructions = GetBuildInstructions(CurrentSlide);
		if (buildInstructions != null)
		{
			if (buildInstructions.CurrentImageIndex < 0 || buildInstructions.CurrentImageIndex == buildInstructions.ImageFileNames.Count - 1)
			{
				GoToNextSlide();
			}
			else
			{
				buildInstructions.CurrentImageIndex++;
			}
		}
		else
		{
			GoToNextSlide();
		}
	}

	private static BuildInstructionsSimpleData GetBuildInstructions(Slide CurrentSlide)
	{
		if (CurrentSlide == null)
		{
			return null;
		}
		foreach (AbstractSimpleData templatePart in CurrentSlide.TemplateData.TemplateParts)
		{
			if (templatePart is BuildInstructionsSimpleData result)
			{
				return result;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> GetSlideNames()
	{
		List<string> list = new List<string>();
		foreach (Slide slide in Model.Slides)
		{
			if (!string.IsNullOrEmpty(slide.SlideProperties.SlideName.Trim()))
			{
				list.Add(slide.SlideProperties.SlideName);
			}
			if (!TeacherVersion)
			{
				continue;
			}
			foreach (Slide childrenSlide in slide.ChildrenSlides)
			{
				if (!string.IsNullOrEmpty(childrenSlide.SlideProperties.SlideName.Trim()))
				{
					list.Add(childrenSlide.SlideProperties.SlideName);
				}
			}
		}
		return list;
	}

	private void GuidedHelpViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "CurrentSlide" || e.PropertyName == "EditMode")
		{
			GuidedHelpStateChangedEventArgs e2 = new GuidedHelpStateChangedEventArgs();
			e2.Mode = GuidedHelpStateMode.None;
			e2.Size = GuidedHelpSize.Large;
			e2.Section = GuidedHelpSlideSection.None;
			if (EditMode)
			{
				e2.Mode = GuidedHelpStateMode.SlideEditMode;
			}
			else
			{
				e2.Mode = GuidedHelpStateMode.SlideViewMode;
			}
			if (_currentSlide != null && _currentSlide.SlideProperties.GuidedHelpSize == GuidedHelpSize.Large)
			{
				e2.Size = GuidedHelpSize.Large;
			}
			else if (_currentSlide != null && _currentSlide.SlideProperties.GuidedHelpSize == GuidedHelpSize.SmallHorizontal)
			{
				e2.Size = GuidedHelpSize.SmallHorizontal;
			}
			else if (_currentSlide != null && _currentSlide.SlideProperties.GuidedHelpSize == GuidedHelpSize.SmallVertical)
			{
				e2.Size = GuidedHelpSize.SmallVertical;
			}
			else if (_currentSlide != null && _currentSlide.SlideProperties.GuidedHelpSize == GuidedHelpSize.Full)
			{
				e2.Size = GuidedHelpSize.Full;
			}
			GuidedHelpAPI.ChangeGuidedHelpState(e2);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ReplaceSlideSimpleData(Slide slide, int index, AbstractSimpleData newSimpleData)
	{
		if (slide != null && slide.TemplateData != null && index >= 0 && index < slide.TemplateData.TemplateParts.Count)
		{
			slide.TemplateData.TemplateParts[index].SimpleDataChanged -= slide.Slide_SimpleDataChanged;
			newSimpleData.SimpleDataChanged += slide.Slide_SimpleDataChanged;
			slide.TemplateData.TemplateParts[index] = newSimpleData;
			newSimpleData.RaiseSimpleDataChanged();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void ReplaceSimpleControl(DependencyObject d, AbstractSimpleData newSimpleData)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		FrameworkElement frameworkElement = (FrameworkElement)d;
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>(frameworkElement);
		Slide slide = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<Slide>(frameworkElement);
		TemplateData templateData = slide.TemplateData;
		AbstractSimpleData simpleData = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<AbstractSimpleData>(frameworkElement);
		int index = templateData.TemplateParts.FindIndex((AbstractSimpleData a) => a == simpleData);
		guidedHelpViewModel.ReplaceSlideSimpleData(slide, index, newSimpleData);
	}

	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores", Justification = "It's fine.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void Slide_SlideModelChanged(object sender, SlideModelChangedEventArgs e)
	{
		while (e.SlideModelDataChangedType == SlideModelChangedType.ChildSlide)
		{
			e = (SlideModelChangedEventArgs)e.Args;
		}
		ObservableCollection<Slide> observableCollection = ((!InStudentSlide()) ? CurrentParentStudentSlide.ChildrenSlides : Model.Slides);
		if (CurrentSlideIndex < 0 || CurrentSlideIndex >= observableCollection.Count)
		{
			return;
		}
		if (e.SlideModelDataChangedType == SlideModelChangedType.SlideProperties && CurrentSlideIndex - 1 >= 0 && e.Slide == observableCollection[CurrentSlideIndex - 1])
		{
			PreviousSlideNextSlideButtonEnabledSetNoBinding(((SlideProperties)e.Args).NextButtonEnabled);
		}
		else if (e.Slide == observableCollection[CurrentSlideIndex])
		{
			if (e.SlideModelDataChangedType == SlideModelChangedType.SlideProperties)
			{
				CurrentSlide.SlideProperties = ((SlideProperties)e.Args).CreateCopy(Model.MEFAndSerializationHelper.GuidedHelpGenerator, Model.MEFAndSerializationHelper.GuidedHelpParser);
			}
			else if (e.SlideModelDataChangedType == SlideModelChangedType.SimpleData)
			{
				int index = e.Slide.FindSimpleDataIndexesInSlide((AbstractSimpleData)e.Args);
				ObservableCollection<AbstractSimpleData> templateParts = CurrentSlide.TemplateData.TemplateParts;
				templateParts[index].SimpleDataChanged -= CurrentSlide.Slide_SimpleDataChanged;
				templateParts[index] = ((AbstractSimpleData)e.Args).CreateCopy(Model.MEFAndSerializationHelper.XmlSimpleDataSerializerWithMEFTypes);
				templateParts[index].SimpleDataChanged += CurrentSlide.Slide_SimpleDataChanged;
			}
			UpdateThumbnail(CurrentParentStudentSlide, observableCollection[CurrentSlideIndex]);
		}
	}

	private void Slide_SlideViewChanged(object sender, SlideViewChangedEventArgs e)
	{
		ObservableCollection<Slide> observableCollection = ((!InStudentSlide()) ? CurrentParentStudentSlide.ChildrenSlides : Model.Slides);
		Slide modelSlide = observableCollection[CurrentSlideIndex];
		Slide slide = e.Slide;
		if (e.SlideViewChangedType == SlideViewChangedType.SimpleData)
		{
			using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Update Model SimpleData due to change", TransactionPurpose.User))
			{
				int templatePartIndex = slide.FindSimpleDataIndexesInSlide((AbstractSimpleData)e.Args);
				Model.ReplaceSimpleDataTransaction(modelSlide, (AbstractSimpleData)e.Args, CurrentSlideIndex, templatePartIndex);
				if (slide.SlideProperties.IsSigned)
				{
					slide.TurnOffSignatureWithoutUpdate();
					Model.ReplaceSlidePropertiesDataTransaction(modelSlide, slide.SlideProperties);
				}
				activeTransaction.Commit();
			}
			if (InStudentSlide())
			{
				UpdateThumbnail(CurrentParentStudentSlide, Model.Slides[CurrentSlideIndex]);
			}
			else
			{
				UpdateThumbnail(CurrentParentStudentSlide, CurrentParentStudentSlide.ChildrenSlides[CurrentSlideIndex]);
			}
		}
		if (e.SlideViewChangedType != SlideViewChangedType.SlideProperties)
		{
			return;
		}
		SlideProperties slideProperties = (SlideProperties)e.Args;
		using (IActiveTransaction activeTransaction2 = Model.TransactionManager.BeginTransaction("Update Model SlideProperties due to change", TransactionPurpose.User))
		{
			if (slideProperties.IsSigned)
			{
				slide.TurnOffSignatureWithoutUpdate();
			}
			Model.ReplaceSlidePropertiesDataTransaction(modelSlide, slideProperties);
			activeTransaction2.Commit();
		}
		UpdateThumbnail(CurrentParentStudentSlide, observableCollection[CurrentSlideIndex]);
		UpdateNavigator();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "TODO")]
	public void InsertSlide(Slide slide)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Insert Slide", TransactionPurpose.User);
		Model.InsertSlide(CurrentParentStudentSlide, slide, CurrentSlideIndex + 1);
		activeTransaction.Commit();
	}

	public void DeleteCurrentSlide()
	{
		if (CurrentSlideIndex < 0)
		{
			return;
		}
		ObservableCollection<Slide> observableCollection = Model.Slides;
		if (!InStudentSlide())
		{
			observableCollection = CurrentParentStudentSlide.ChildrenSlides;
		}
		if ((InStudentSlide() || observableCollection.Count > 1) && CurrentSlideIndex < observableCollection.Count)
		{
			int currentSlideIndex = CurrentSlideIndex;
			using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Delete Slide", TransactionPurpose.User))
			{
				Model.DeleteSlide(CurrentParentStudentSlide, CurrentSlideIndex);
				activeTransaction.Commit();
			}
			CurrentSlideIndex = -1;
			if (currentSlideIndex >= 0 && currentSlideIndex < observableCollection.Count)
			{
				GoToSlideAbsolute(currentSlideIndex);
			}
			else if (currentSlideIndex - 1 >= 0 && currentSlideIndex - 1 < observableCollection.Count)
			{
				GoToSlideAbsolute(currentSlideIndex - 1);
			}
		}
	}

	public void MoveRootSlide(int oldIndex, int newIndex)
	{
		_disableUpdateThumbnail = true;
		try
		{
			if (oldIndex >= 0 && oldIndex < Model.Slides.Count && newIndex >= 0 && newIndex < Model.Slides.Count)
			{
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Move Slide", TransactionPurpose.User))
				{
					Model.MoveRootSlide(oldIndex, newIndex);
					activeTransaction.Commit();
				}
				ClearCurrentSlide();
				GoToSlideAbsolute(newIndex);
			}
		}
		finally
		{
			_disableUpdateThumbnail = false;
		}
	}

	public void MoveTeacherSlide(Slide parentSlide, int oldIndex, int newIndex)
	{
		_disableUpdateThumbnail = true;
		try
		{
			if (oldIndex < 0 || oldIndex >= parentSlide.ChildrenSlides.Count)
			{
				return;
			}
			Slide slide = parentSlide.ChildrenSlides[oldIndex];
			if (newIndex >= 0 && newIndex < parentSlide.ChildrenSlides.Count)
			{
				using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Move Teacher Slide", TransactionPurpose.User))
				{
					Model.MoveSlide(parentSlide, oldIndex, newIndex);
					activeTransaction.Commit();
				}
				ClearCurrentSlide();
				GoToSlide(parentSlide, slide);
			}
			else if (newIndex == -1)
			{
				int num = Model.Slides.FindIndex((Slide a) => a == parentSlide);
				if (num > 0)
				{
					bool trueBeginningFalseEnd = false;
					Slide slide2 = Model.Slides[num - 1];
					using (IActiveTransaction activeTransaction2 = Model.TransactionManager.BeginTransaction("Move Teacher Slide to Previous Student Slide", TransactionPurpose.User))
					{
						Model.MoveTeacherSlideToNewStudentSlide(parentSlide, slide2, oldIndex, trueBeginningFalseEnd);
						activeTransaction2.Commit();
					}
					ClearCurrentSlide();
					GoToSlide(slide2, slide);
				}
			}
			else
			{
				if (newIndex != parentSlide.ChildrenSlides.Count)
				{
					return;
				}
				int num2 = Model.Slides.FindIndex((Slide a) => a == parentSlide);
				if (num2 < Model.Slides.Count - 1)
				{
					bool trueBeginningFalseEnd2 = true;
					Slide slide3 = Model.Slides[num2 + 1];
					using (IActiveTransaction activeTransaction3 = Model.TransactionManager.BeginTransaction("Move Teacher Slide to Next Student Slide", TransactionPurpose.User))
					{
						Model.MoveTeacherSlideToNewStudentSlide(parentSlide, slide3, oldIndex, trueBeginningFalseEnd2);
						activeTransaction3.Commit();
					}
					ClearCurrentSlide();
					GoToSlide(slide3, slide);
				}
			}
		}
		finally
		{
			_disableUpdateThumbnail = false;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void MoveCurrentSlidePrevious()
	{
		MoveCurrentSlide(next: false);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void MoveCurrentSlideNext()
	{
		MoveCurrentSlide(next: true);
	}

	private void MoveCurrentSlide(bool next)
	{
		Slide currentParentStudentSlide = CurrentParentStudentSlide;
		if (currentParentStudentSlide == null)
		{
			int currentSlideIndex = CurrentSlideIndex;
			int num = (next ? (currentSlideIndex + 1) : (currentSlideIndex - 1));
			if (num >= 0 && currentSlideIndex >= 0 && num < Model.Slides.Count && currentSlideIndex < Model.Slides.Count && num != currentSlideIndex)
			{
				MoveRootSlide(currentSlideIndex, num);
			}
		}
		else
		{
			int currentSlideIndex2 = CurrentSlideIndex;
			int num2 = (next ? (currentSlideIndex2 + 1) : (currentSlideIndex2 - 1));
			if (num2 != currentSlideIndex2)
			{
				MoveTeacherSlide(currentParentStudentSlide, currentSlideIndex2, num2);
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void CurrentSlides_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		ObservableCollection<Slide> list = (ObservableCollection<Slide>)sender;
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			if (list == Model.Slides)
			{
				Slide slide = (Slide)e.NewItems[0];
				SlideThumbnailData.Insert(e.NewStartingIndex, new SlideThumbnailData(null, null, slide));
				WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(slide.ChildrenSlides, this);
			}
			else
			{
				SlideThumbnailData slideThumbnailData = SlideThumbnailData.Find((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				slideThumbnailData.ChildrenThumbnails.Insert(e.NewStartingIndex, new SlideThumbnailData(slideThumbnailData.Slide, slideThumbnailData, (Slide)e.NewItems[0]));
			}
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			if (list == Model.Slides)
			{
				WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(SlideThumbnailData[e.OldStartingIndex].Slide.ChildrenSlides, this);
				SlideThumbnailData.RemoveAt(e.OldStartingIndex);
			}
			else
			{
				SlideThumbnailData slideThumbnailData2 = SlideThumbnailData.Find((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				slideThumbnailData2.ChildrenThumbnails.RemoveAt(e.OldStartingIndex);
			}
		}
		else if (e.Action == NotifyCollectionChangedAction.Replace)
		{
			if (list == Model.Slides)
			{
				Slide slide2 = (Slide)e.NewItems[0];
				SlideThumbnailData[e.NewStartingIndex] = new SlideThumbnailData(null, null, slide2);
				WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(slide2.ChildrenSlides, this);
				WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(((Slide)e.OldItems[0]).ChildrenSlides, this);
			}
			else
			{
				SlideThumbnailData slideThumbnailData3 = SlideThumbnailData.Find((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				slideThumbnailData3.ChildrenThumbnails[e.NewStartingIndex] = new SlideThumbnailData(slideThumbnailData3.Slide, slideThumbnailData3, (Slide)e.NewItems[0]);
			}
		}
		else if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			if (list == Model.Slides)
			{
				foreach (SlideThumbnailData slideThumbnailDatum in SlideThumbnailData)
				{
					WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(slideThumbnailDatum.Slide.ChildrenSlides, this);
				}
				SlideThumbnailData.Clear();
			}
			else
			{
				SlideThumbnailData slideThumbnailData4 = SlideThumbnailData.Find((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				slideThumbnailData4.ChildrenThumbnails.Clear();
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			if (list == Model.Slides)
			{
				CurrentParentStudentSlide = null;
			}
			else
			{
				int index = SlideThumbnailData.FindIndex((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				CurrentParentStudentSlide = Model.Slides[index];
			}
			CurrentSlideIndex = e.NewStartingIndex;
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			bool flag = false;
			if (list == Model.Slides)
			{
				if (InStudentSlide())
				{
					flag = true;
				}
			}
			else if (CurrentParentStudentSlide != null)
			{
				SlideThumbnailData slideThumbnailData5 = SlideThumbnailData.Find((SlideThumbnailData a) => a.Slide.ChildrenSlides == list);
				if (CurrentParentStudentSlide == slideThumbnailData5.Slide)
				{
					flag = true;
				}
			}
			if (flag && CurrentSlideIndex == e.OldStartingIndex)
			{
				if (list.Count == 0)
				{
					CurrentSlideIndex = -1;
				}
				else if (e.OldStartingIndex < list.Count)
				{
					CurrentSlideIndex = e.OldStartingIndex;
				}
				else
				{
					CurrentSlideIndex = list.Count - 1;
				}
			}
		}
		else if (e.Action != NotifyCollectionChangedAction.Replace && e.Action == NotifyCollectionChangedAction.Reset)
		{
			CurrentSlideIndex = -1;
		}
	}

	private void _dataModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName.Equals("Slides"))
		{
			SetupSlidesThumbnailData();
		}
	}

	public void UpdateThumbnailImage(WriteableBitmap wb, bool failedToMakeThumbnail, int parentIndex, int index)
	{
		if (parentIndex >= 0)
		{
			if (parentIndex < SlideThumbnailData.Count && (!failedToMakeThumbnail || SlideThumbnailData[parentIndex].ChildrenThumbnails[index].Thumbnail == null))
			{
				SlideThumbnailData[parentIndex].ChildrenThumbnails[index].Thumbnail = wb;
			}
		}
		else if (index >= 0 && index < SlideThumbnailData.Count && (!failedToMakeThumbnail || SlideThumbnailData[index].Thumbnail == null))
		{
			SlideThumbnailData[index].Thumbnail = wb;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void UpdateThumbnail(DependencyObject d)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement frameworkElement = (FrameworkElement)d;
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>(frameworkElement);
		if (guidedHelpViewModel != null)
		{
			if (guidedHelpViewModel.CurrentParentStudentSlide == null)
			{
				guidedHelpViewModel.UpdateThumbnail(null, guidedHelpViewModel.Model.Slides[guidedHelpViewModel.CurrentSlideIndex]);
			}
			else
			{
				guidedHelpViewModel.UpdateThumbnail(guidedHelpViewModel.CurrentParentStudentSlide, guidedHelpViewModel.CurrentParentStudentSlide.ChildrenSlides[guidedHelpViewModel.CurrentSlideIndex]);
			}
		}
	}

	public void UpdateThumbnailNoDelay(Slide parentSlide, Slide slide)
	{
		UpdateThumbnail(parentSlide, slide, delay: false);
	}

	public void UpdateThumbnail(Slide parentSlide, Slide slide)
	{
		UpdateThumbnail(parentSlide, slide, delay: true);
	}

	public void UpdateThumbnail(Slide parentSlide, Slide slide, bool delay)
	{
		if (_disableUpdateThumbnail)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		if (parentSlide == null)
		{
			_ = SlideThumbnailData;
			num2 = SlideThumbnailData.FindIndex((SlideThumbnailData a) => a.Slide == slide);
		}
		else
		{
			num = SlideThumbnailData.FindIndex((SlideThumbnailData a) => a.Slide == parentSlide);
			if (num >= 0)
			{
				_ = SlideThumbnailData[num].ChildrenThumbnails;
				num2 = SlideThumbnailData[num].ChildrenThumbnails.FindIndex((SlideThumbnailData a) => a.Slide == slide);
			}
		}
		if (num2 >= 0 && UpdateThumbnailRequest != null)
		{
			UpdateThumbnailRequest(this, new UpdateThumbnailRequestEventArgs(UpdateThumbnailImage, num, num2, delay));
		}
	}

	private void SetupSlidesThumbnailData()
	{
		SlideThumbnailData = new ObservableCollection<SlideThumbnailData>();
		foreach (Slide slide in Model.Slides)
		{
			SlideThumbnailData.Add(new SlideThumbnailData(null, null, slide));
		}
		HilightThumbnailsUpdateNumbers();
	}

	private void HilightThumbnailsUpdateNumbers()
	{
		int num = 0;
		foreach (SlideThumbnailData slideThumbnailDatum in SlideThumbnailData)
		{
			slideThumbnailDatum.SlideNumber = (num + 1).ToString(CultureInfo.InvariantCulture);
			if (CurrentSlideIndex >= 0)
			{
				slideThumbnailDatum.Hilighted = InStudentSlide() && CurrentSlideIndex < Model.Slides.Count && Model.Slides[CurrentSlideIndex] == slideThumbnailDatum.Slide;
			}
			else
			{
				slideThumbnailDatum.Hilighted = false;
			}
			int num2 = 0;
			foreach (SlideThumbnailData childrenThumbnail in slideThumbnailDatum.ChildrenThumbnails)
			{
				childrenThumbnail.SlideNumber = (num2 + 1).ToString(CultureInfo.InvariantCulture);
				if (CurrentSlideIndex >= 0)
				{
					childrenThumbnail.Hilighted = CurrentParentStudentSlide != null && CurrentParentStudentSlide == childrenThumbnail.ParentStudentSlide && CurrentSlideIndex < CurrentParentStudentSlide.ChildrenSlides.Count && CurrentParentStudentSlide.ChildrenSlides[CurrentSlideIndex] == childrenThumbnail.Slide;
				}
				num2++;
			}
			num++;
			slideThumbnailDatum.RaiseIsStudentOrTeacherHilighted();
		}
	}

	public void SignCurrentSlide()
	{
		if (CurrentSlideIndex >= 0)
		{
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Signing Current Slide", TransactionPurpose.User);
			Model.SignSlideTransaction(CurrentSlideIndex);
			activeTransaction.Commit();
		}
		ForceSlideRefresh();
	}

	public void SignAllSlides()
	{
		using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Signing All Slides", TransactionPurpose.User))
		{
			for (int i = 0; i < Model.Slides.Count; i++)
			{
				Model.SignSlideTransaction(i);
			}
			activeTransaction.Commit();
		}
		ForceSlideRefresh();
	}

	public void RemoveCurrentSlideSignature()
	{
		using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Removing Current Slide Signature", TransactionPurpose.User))
		{
			if (CurrentSlideIndex >= 0)
			{
				Model.RemoveSlideSignatureTransaction(CurrentSlideIndex);
			}
			activeTransaction.Commit();
		}
		ForceSlideRefresh();
	}

	public void RemoveAllSlidesSignatures()
	{
		using (IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Removing All Slide Signatures", TransactionPurpose.User))
		{
			for (int i = 0; i < Model.Slides.Count; i++)
			{
				Model.RemoveSlideSignatureTransaction(i);
			}
			activeTransaction.Commit();
		}
		ForceSlideRefresh();
	}

	public void ForceSlideRefresh()
	{
		int currentSlideIndex = _currentSlideIndex;
		CurrentSlideIndex = -1;
		CurrentSlideIndex = currentSlideIndex;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is GuidedHelpModel)
			{
				_dataModel_PropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			CurrentSlides_CollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
		}
		else if ((object)managerType == typeof(SlideModelChangedEventManager))
		{
			Slide_SlideModelChanged(sender, (SlideModelChangedEventArgs)e);
		}
		else if ((object)managerType == typeof(NavigateGuidedHelpEventManager))
		{
			NavigateActivityChanged(sender, (NavigateGuidedHelpEventArgs)e);
		}
		return true;
	}

	private void NavigateActivityChanged(object sender, NavigateGuidedHelpEventArgs e)
	{
		if (e.Action == NavigateGuidedHelpActions.GoToNamedSlide)
		{
			if (e.Args != null && e.Args.Count == 1)
			{
				GoToStudentSlideByName(e.Args[0]);
			}
		}
		else if (e.Action == NavigateGuidedHelpActions.GoToNextSlide)
		{
			GoToNextSlide();
		}
		else if (e.Action == NavigateGuidedHelpActions.GoToPreviousSlide)
		{
			GoToPreviousSlide();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
