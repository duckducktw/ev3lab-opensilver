using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public class ElementViewModel : INotifyPropertyChanged, IElementViewModel, IWeakEventListener
{
	private ITransactionManager _transactionManager;

	private List<Element> _elements = new List<Element>();

	private bool _needUserModificationComplete;

	private bool _notifyTransactionComplete;

	private FrameworkElement _view;

	private DesignerEditControl _editControl;

	private TransformGroup _visualTransforms;

	private bool _isAnimatingPropertyChanges;

	public static readonly DependencyProperty ViewModelProperty = DependencyProperty.RegisterAttached("ViewModel", typeof(IElementViewModel), typeof(ElementViewModel), new PropertyMetadata((PropertyChangedCallback)null));

	public IEnumerable<Element> Elements => _elements;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiView", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	public bool IsMultiViewModel => _elements.Count > 1;

	public bool IsSingleViewModel => _elements.Count == 1;

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ElementViewModel", Justification = "TODO")]
	public ITransactionManager TransactionManager
	{
		get
		{
			return _transactionManager;
		}
		private set
		{
			if (_transactionManager != value)
			{
				if (_transactionManager != null)
				{
					throw new InvalidOperationException("ElementViewModel can only watch element's inside a single transaction manager.");
				}
				_transactionManager = value;
				if (_transactionManager != null)
				{
					WeakEventManagerBase<ITransactionManager, AtomicActionCompleteEventManager>.AddListener(TransactionManager, this);
					WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.AddListener(TransactionManager, this);
				}
			}
		}
	}

	public TransformGroup VisualTransforms
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected Obj, but got Unknown
			if (_visualTransforms == null)
			{
				_visualTransforms = new TransformGroup();
			}
			return _visualTransforms;
		}
	}

	public IViewElement ViewElement => Element as IViewElement;

	public FrameworkElement Visual => _view;

	public DesignerEditControl EditControl
	{
		get
		{
			if (_editControl == null && _view != null)
			{
				_editControl = DesignerEditControl.GetDesigner((DependencyObject)(object)_view);
			}
			return _editControl;
		}
	}

	public DocumentEditControl DocumentEditor
	{
		get
		{
			if (EditControl != null)
			{
				return EditControl.DocumentEditor;
			}
			return null;
		}
	}

	public Style Style
	{
		get
		{
			Style val = null;
			if (ViewElement != null && _view != null)
			{
				string text = ViewElement.Template;
				if (string.IsNullOrEmpty(text))
				{
					text = "default";
				}
				if (!string.IsNullOrEmpty(Element.Facade))
				{
					object obj = _view.TryFindResource(text + ";" + Element.Facade);
					val = (Style)((obj is Style) ? obj : null);
				}
				if (val == null)
				{
					Type type = Element.GetType();
					while (val == null && (object)type != null)
					{
						object obj2 = _view.TryFindResource(text + ";" + type.FullName);
						val = (Style)((obj2 is Style) ? obj2 : null);
						type = type.BaseType;
					}
				}
			}
			return val;
		}
	}

	public Element Element => _elements.First();

	public virtual bool CanCopy
	{
		get
		{
			if (ViewElement != null)
			{
				return ViewElement.Reparentable;
			}
			return false;
		}
	}

	protected bool InUserModification => TransactionManager.InAtomicAction;

	protected virtual bool AnimatePropertyChanges
	{
		get
		{
			if (DocumentEditor != null)
			{
				return DocumentEditor.ShouldAnimatePropertyChange(this, string.Empty);
			}
			return false;
		}
	}

	protected bool IsAnimatingPropertyChanges => _isAnimatingPropertyChanges;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event NotifyCollectionChangedEventHandler ChildrenCollectionChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ElementViewModel(Element element)
	{
		AddElement(element);
	}

	public ElementViewModel(IEnumerable<Element> elements)
	{
		if (!elements.Any())
		{
			throw new ArgumentException("Must have > 0 elements for ElementBindingHelper.", "elements");
		}
		elements.ForEach((Element element) =>
		{
			AddElement(element);
		});
	}

	public bool ModelsAreValid()
	{
		return Elements.OfType<Content>().All((Content model) => model.State == ContentState.Attached);
	}

	public virtual void AddCommandBindings(UIElement element)
	{
	}

	public virtual void BindToView(FrameworkElement view)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (_visualTransforms == null)
		{
			_visualTransforms = new TransformGroup();
		}
		if (view != _view)
		{
			if (_view != null && (object)((UIElement)_view).RenderTransform == _visualTransforms)
			{
				((UIElement)_view).RenderTransform = null;
			}
			_view = view;
			((UIElement)_view).RenderTransform = (Transform)(object)_visualTransforms;
		}
	}

	public virtual void InitializeView(FrameworkElement view)
	{
		NotifyPropertyChanged("Style");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static IElementViewModel GetViewModel(DependencyObject d)
	{
		return d.GetValue(ViewModelProperty) as IElementViewModel;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetViewModel(DependencyObject d, IElementViewModel viewModel)
	{
		d.SetValue(ViewModelProperty, (object)viewModel);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ElementViewModel", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "multi", Justification = "TODO")]
	public void Rebind(Element modelElement)
	{
		if (modelElement != Element)
		{
			if (IsMultiViewModel)
			{
				throw new InvalidOperationException("ElementViewModel being used as both a single and multi element view model. This is not supported.");
			}
			Element element = Element;
			RemoveElement(element);
			AddElement(modelElement);
			Rebind(element, modelElement);
			NotifyPropertyChanged("Element");
		}
	}

	public virtual bool AnimateDelete(bool multiDelete)
	{
		AnimateDeleteWithFade();
		return true;
	}

	protected void AnimateDeleteWithFade()
	{
		Timeline animation = DocumentEditor.CreateDoubleAnimation(this, (DependencyObject)(object)Visual, "Opacity", 1.0, 0.0);
		AddToAtomicAnimation(animation);
	}

	protected void NeedUserModificationComplete()
	{
		_needUserModificationComplete = true;
		_notifyTransactionComplete = true;
	}

	protected virtual void AddToAtomicAnimation(Timeline animation)
	{
		EditControl.AddToAtomicAnimation(animation);
		if (!_isAnimatingPropertyChanges)
		{
			_isAnimatingPropertyChanges = true;
			EditControl.AtomicAnimationComplete += AtomicAnimationComplete;
		}
	}

	protected virtual void AtomicAnimationComplete(object sender, EventArgs e)
	{
		_isAnimatingPropertyChanges = false;
		EditControl.AtomicAnimationComplete -= AtomicAnimationComplete;
	}

	protected virtual void Rebind(Element oldElement, Element newElement)
	{
	}

	protected virtual void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (ChildrenCollectionChanged != null)
		{
			ChildrenCollectionChanged(sender, e);
		}
	}

	protected virtual void ViewElementPropertyChanged(object sender, string propertyName)
	{
		if (propertyName == "Template")
		{
			NotifyPropertyChanged("Style");
		}
	}

	protected virtual void UserModificationComplete()
	{
	}

	protected virtual void OutermostTransactionComplete()
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	public bool ConvertToDefault(bool? val)
	{
		if (val.HasValue)
		{
			return val.Value;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	public double ConvertToDefault(double? val)
	{
		if (!val.HasValue)
		{
			return 0.0;
		}
		return val.Value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "f", Justification = "TODO")]
	protected object GetProperty<T>(Func<T, object> f)
	{
		IEnumerable<T> source = _elements.OfType<T>();
		return source.Skip(1).Aggregate(f(source.First()), (object r, T item) => (r == null || !r.Equals(f(item))) ? null : r);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "f", Justification = "TODO")]
	protected void Execute<T>(Action<T> f)
	{
		IEnumerable<T> items = _elements.OfType<T>();
		items.ForEach((T val) =>
		{
			f(val);
		});
	}

	protected virtual void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public virtual bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			HandleViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			HandleViewModelCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
		}
		else if ((object)managerType == typeof(AtomicActionCompleteEventManager))
		{
			if (e is AtomicActionCompleteEventArgs { Pass: 0 } e2)
			{
				HandleUserModificationComplete(sender, e2);
			}
		}
		else if ((object)managerType == typeof(TransactionStateChangedEventManager))
		{
			HandleStateChanged(sender, (TransactionEventArgs)e);
		}
		return true;
	}

	private void AddElement(Element element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		TransactionManager = element.TransactionManager;
		PropertyChangedEventManager.AddListener(element, this, string.Empty);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(element.Children, this);
		_elements.Add(element);
	}

	private void RemoveElement(Element element)
	{
		PropertyChangedEventManager.RemoveListener(element, this, string.Empty);
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(element.Children, this);
		_elements.Remove(element);
	}

	private void HandleViewModelCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		ViewElementCollectionChanged(sender, e);
	}

	private void HandleViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		ViewElementPropertyChanged(sender, e.PropertyName);
	}

	private void HandleUserModificationComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		if (_needUserModificationComplete)
		{
			_needUserModificationComplete = false;
			UserModificationComplete();
		}
	}

	private void HandleStateChanged(object sender, TransactionEventArgs e)
	{
		if (_needUserModificationComplete)
		{
			_needUserModificationComplete = false;
			UserModificationComplete();
		}
		if (_notifyTransactionComplete)
		{
			_notifyTransactionComplete = false;
			OutermostTransactionComplete();
		}
	}

	static ElementViewModel()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
