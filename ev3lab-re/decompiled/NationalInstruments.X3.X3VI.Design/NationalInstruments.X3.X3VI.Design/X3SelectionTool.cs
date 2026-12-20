using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.Designer;

namespace NationalInstruments.X3.X3VI.Design;

public class X3SelectionTool : SelectionTool
{
	private FrameworkElement _savedImage;

	private bool _inEnsureSelectionSanity;

	private X3DiagramCanvasHelper X3DiagramCanvasHelper => ((Designer != null) ? (Designer.DocumentEditor as X3VIDiagramControl) : null)?.X3DiagramCanvasHelper;

	[Import]
	public IUserInterface UserInterface { get; set; }

	public X3SelectionTool()
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	protected override bool MultipleItemsSelected()
	{
		return HardSeletedItemsThatAreNotISelectableSlaves.Where((DesignerItem t) => t.Model is Node).Skip(1).Any();
	}

	protected override void OnDragLeave(NationalInstruments.Core.Platform.Restricted.DragEventArgs e, UIPosition position)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		X3StudioWindow x3StudioWindow = VisualTreeWalker.FindAncestorOfType<X3StudioWindow>((DependencyObject)(object)this);
		FrameworkElement val = ((x3StudioWindow == null) ? null : DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)x3StudioWindow.Palette, position, null));
		if (val == null)
		{
			RevertCurrentTransaction();
			FinishDrag(position.GetPosition((UIElement)(object)this));
			OnDragLeave(trashSelection: false);
		}
		else
		{
			OnDragLeave(trashSelection: true);
		}
	}

	public void OnDragLeave()
	{
		OnDragLeave(trashSelection: false);
	}

	public void OnDragLeave(bool trashSelection)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		X3DiagramCanvasHelper.HideGhostBlocks();
		if (!trashSelection)
		{
			return;
		}
		ITransactionManager transactionManager = TransactionManager;
		FrameworkElement val = ((SelectedItems.FirstOrDefault() != null) ? SelectedItems.First().View : null);
		if (transactionManager != null && val != null && transactionManager.ActiveTransactionOwner == this)
		{
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(val, (FrameworkElement)(object)this);
			Image val2 = new Image();
			((FrameworkElement)val2).Width = visualBoundingRect.Width;
			((FrameworkElement)val2).Height = visualBoundingRect.Height;
			Image val3 = val2;
			val3.Source = (ImageSource)(object)ThumbnailHelper.CreateThumbnail(val, (int)visualBoundingRect.Width, (int)visualBoundingRect.Height);
			using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("remove from diagram.", TransactionPurpose.NonUser))
			{
				List<FrameworkElement> list = new List<FrameworkElement>();
				List<Wire> list2 = new List<Wire>();
				foreach (IDesignerItem selectedItem in SelectedItems)
				{
					if (selectedItem.Model is Wire)
					{
						continue;
					}
					list.Add(selectedItem.View);
					if (selectedItem.Model is Wireable wireable)
					{
						list2.AddRange(from t in wireable.WireableTerminals
							where t.Connected
							select t.ConnectedWireTerminal.Wire);
					}
				}
				list2 = list2.Distinct().ToList();
				ElementSelection elementSelection = SelectionTool.CreateElementSelection(list, forCopy: false);
				elementSelection.Delete();
				list2.ForEach((Wire t) =>
				{
					X3WireHelper.RemoveDanglingWireEnds(t);
				});
				activeTransaction.Commit();
			}
			DragDropSupport.DragDropVisual = (FrameworkElement)(object)val3;
		}
		else if (_savedImage != null)
		{
			DragDropSupport.DragDropVisual = _savedImage;
			_savedImage = null;
		}
	}

	protected override void OnDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		_savedImage = DragDropSupport.DragDropVisual;
		DragDropSupport.DragDropVisual = null;
		base.OnDragEnter(sender, e);
	}

	public override void DeleteSelectedItems()
	{
		List<WireControl> list = new List<WireControl>();
		foreach (IDesignerItem selectedItem in SelectedItems)
		{
			if (selectedItem.Model is Wire && selectedItem.View != null && selectedItem.View is WireControl item)
			{
				list.Add(item);
			}
		}
		list.ForEach((WireControl w) =>
		{
			w.Deselect();
		});
		base.DeleteSelectedItems();
	}

	protected override bool HardSelectItem(FrameworkElement source, bool notify, bool force, bool queueSelection)
	{
		bool flag = base.HardSelectItem(source, notify, force, queueSelection);
		if (source != null)
		{
			bool flag2 = EnsureSelectionSanity(notify, force, queueSelection);
			X3Log.DebugLog.Assert(flag || !flag2, "base.HardSelectItem returned nothing selected but EnsureSelectionSanity changed selection??");
			flag |= flag2;
			if (source.Name == "CasePickerItemView_UnselectedCover")
			{
				flag = true;
			}
		}
		return flag;
	}

	protected override bool DeselectItem(FrameworkElement child, bool checkSelected, bool notify)
	{
		bool flag = base.DeselectItem(child, checkSelected, notify);
		if (child != null)
		{
			bool flag2 = EnsureSelectionSanity(notify, force: true, queueSelection: false);
			X3Log.DebugLog.Assert(flag || !flag2, "base.DeselectItem returned nothing deselected but EnsureSelectionSanity changed selection??");
			flag |= flag2;
		}
		return flag;
	}

	protected override void FinishDrag(Point mousePosition, bool canceling)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.FinishDrag(mousePosition, canceling);
		EnsureSelectionSanity(notify: true, force: true, queueSelection: false);
	}

	public bool EnsureSelectionSanity(bool notify, bool force, bool queueSelection)
	{
		if (_inEnsureSelectionSanity || DoNotEnsureSelectionSanity)
		{
			return false;
		}
		_inEnsureSelectionSanity = true;
		try
		{
			if (SelectedItems.Count() == 1 && SelectedItems.First().Model is Wire)
			{
				return false;
			}
			List<Wireable> previouslySelectedWireables = (from t in SelectedItems
				where t.Model is Wireable
				select t.Model).Cast<Wireable>().ToList();
			List<Wire> list = (from t in SelectedItems
				where t.Model is Wire
				select t.Model).Cast<Wire>().ToList();
			List<Wire> list2 = (from u in previouslySelectedWireables.SelectMany((Wireable t) => from u in t.WireableTerminals
					where u.Connected
					select u.GetWireIfConnected()).Distinct()
				where AllWireConnectablesSelected(u, previouslySelectedWireables)
				select u).ToList();
			List<Wire> list3 = list2.Except(list).ToList();
			List<Wire> list4 = list.Except(list2).ToList();
			bool flag = false;
			foreach (Wire item in list3)
			{
				FrameworkElement val = Designer.TryGetVisualForModel(item);
				if (val != null)
				{
					flag |= HardSelectItem(val, notify, force, queueSelection);
				}
			}
			foreach (Wire item2 in list4)
			{
				FrameworkElement val2 = Designer.TryGetVisualForModel(item2);
				if (val2 != null)
				{
					flag |= DeselectItem(val2, checkSelected: true, notify);
				}
			}
			return flag;
		}
		finally
		{
			_inEnsureSelectionSanity = false;
		}
	}

	private bool AllWireConnectablesSelected(Wire wire, IEnumerable<Wireable> selectedWireables)
	{
		IEnumerable<Wireable> first = wire.ConnectedWireables.Select((Wireable t) => (!(t is BorderNode)) ? t : (((BorderNode)t).Parent as Wireable));
		return !first.Except(selectedWireables).Any();
	}
}
