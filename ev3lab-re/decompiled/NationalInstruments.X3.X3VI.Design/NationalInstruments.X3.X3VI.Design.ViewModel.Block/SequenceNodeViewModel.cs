using System;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class SequenceNodeViewModel : ElementBoundsViewModel, IWeakEventListener
{
	public const string SequenceNodePropertyName = "SequenceNode";

	public const string IsDisabledPropertyName = "IsDisabled";

	private ConfigurableCaseStructure _lastCaseStructure;

	private bool _isDisabled;

	public SequenceNode SequenceNode => Element as SequenceNode;

	public bool IsDisabled
	{
		get
		{
			return _isDisabled;
		}
		set
		{
			if (_isDisabled != value)
			{
				_isDisabled = value;
				NotifyPropertyChanged("IsDisabled");
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public SequenceNodeViewModel(Element viewElement)
		: base(viewElement)
	{
		Initialize(null, viewElement);
	}

	private void Initialize(Element oldElement, Element newElement)
	{
		NotifyPropertyChanged("SequenceNode");
		AddRemoveListeners(oldElement, newElement);
		RefreshIsDisabled();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void AddRemoveListeners(Element oldElement, Element newElement)
	{
		if (oldElement != null && _lastCaseStructure != null)
		{
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(_lastCaseStructure.Messages, this);
		}
		if (newElement != null)
		{
			_lastCaseStructure = SequenceNode.ConfigurableCaseStructure;
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_lastCaseStructure.Messages, this);
		}
	}

	public override bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager) && sender == _lastCaseStructure.Messages)
		{
			RefreshIsDisabled();
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}

	private void RefreshIsDisabled()
	{
		IsDisabled = _lastCaseStructure.Messages.Where((Message a) => a.FormattedText == "UnwiredSequence").Any();
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		Initialize(oldElement, newElement);
	}
}
