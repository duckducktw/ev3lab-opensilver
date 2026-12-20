using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class RowDefinitionsPropertyViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private const int RoundOff = 2;

	private GridModelElement _model;

	private static readonly PropertyIdentifier _rowDefinitionsIdentifier = new PropertyIdentifier("RowDefinitions");

	private ICommand _insertBeforeCommand;

	private ICommand _insertAfterCommand;

	public ICommand InsertBeforeCommand
	{
		get
		{
			if (_insertBeforeCommand == null)
			{
				_insertBeforeCommand = new SimpleCommand((object c) =>
				{
					InsertBefore();
				});
			}
			return _insertBeforeCommand;
		}
	}

	public ICommand InsertAfterCommand
	{
		get
		{
			if (_insertAfterCommand == null)
			{
				_insertAfterCommand = new SimpleCommand((object c) =>
				{
					InsertAfter();
				});
			}
			return _insertAfterCommand;
		}
	}

	public RowDefinitionsPropertyViewModel(GridModelElement element)
		: base(element, _rowDefinitionsIdentifier)
	{
		_model = element;
		PropertyChangedEventManager.AddListener(_model, this, "SelectedRowDefinition");
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		return new RowDefintionViewModelCollection(this, source);
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_model.SelectedRowDefinition == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _model.SelectedRowDefinition));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem == null)
		{
			_model.SelectedRowDefinition = null;
		}
		else
		{
			_model.SelectedRowDefinition = selectedItem.Model;
		}
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedRowDefinition")
			{
				OnSelectedItemChanged();
			}
			result = true;
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_model.GetReferenceProperty(_rowDefinitionsIdentifier);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_model.SelectedRowDefinition = listModelElement[selectedIndex];
		}
	}

	protected override void OnDeleteCommand()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Invalid comparison between Unknown and I4
		int selectedIndex = SelectedIndex;
		int num = selectedIndex + 1;
		if (num >= Collection.Count)
		{
			num = selectedIndex - 1;
		}
		if (num < 0)
		{
			base.OnDeleteCommand();
			return;
		}
		RowDefinitionViewModel rowDefinitionViewModel = (RowDefinitionViewModel)SelectedItem;
		RowDefinitionViewModel rowDefinitionViewModel2 = (RowDefinitionViewModel)Collection[num];
		((RowDefintionViewModelCollection)Collection).InvalidateActualHeights();
		GridLength height = rowDefinitionViewModel.Height;
		if ((int)height.GridUnitType != 2)
		{
			GridLength height2 = rowDefinitionViewModel2.Height;
			if ((int)height2.GridUnitType != 2)
			{
				MergePixelRows(Math.Min(num, selectedIndex), rowDefinitionViewModel, rowDefinitionViewModel2);
				return;
			}
		}
		MergeStarRows(Math.Min(num, selectedIndex), rowDefinitionViewModel, rowDefinitionViewModel2);
	}

	private void MergePixelRows(int index, RowDefinitionViewModel a, RowDefinitionViewModel b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RowDefinition val = new RowDefinition();
		val.Height = new GridLength(a.ActualHeight + b.ActualHeight);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.Remove(a);
		Collection.Remove(b);
		Collection.Insert(index, val);
		SelectedIndex = index;
		activeTransaction.Commit();
	}

	private double GetStarHeight()
	{
		IEnumerable<RowDefinitionViewModel> source = Collection.Where((XamlElementViewModel row) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength height = ((RowDefinitionViewModel)row).Height;
			return height.IsStar;
		}).Cast<RowDefinitionViewModel>();
		return source.Sum((RowDefinitionViewModel row) => row.ActualHeight);
	}

	private double SafeDivide(double dividend, double divisor, int roundOff)
	{
		if (divisor == 0.0)
		{
			return 0.0;
		}
		return Math.Round(dividend / divisor, roundOff);
	}

	private void MergeStarRows(int index, RowDefinitionViewModel selected, RowDefinitionViewModel next)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<RowDefinitionViewModel> enumerable = Collection.Where((XamlElementViewModel row) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength height3 = ((RowDefinitionViewModel)row).Height;
			return height3.IsStar;
		}).Cast<RowDefinitionViewModel>();
		RowDefinition val = new RowDefinition();
		Dictionary<RowDefinitionViewModel, RowDefinition> dictionary = new Dictionary<RowDefinitionViewModel, RowDefinition>();
		double num = GetStarHeight();
		GridLength height = next.Height;
		if ((int)height.GridUnitType == 2)
		{
			GridLength height2 = selected.Height;
			if ((int)height2.GridUnitType != 2)
			{
				num += selected.ActualHeight;
			}
			double num2 = SafeDivide(selected.ActualHeight + next.ActualHeight, num, 2);
			val.Height = new GridLength(num2, (GridUnitType)2);
		}
		else
		{
			val.Height = new GridLength(selected.ActualHeight + next.ActualHeight);
			num -= selected.ActualHeight;
		}
		foreach (RowDefinitionViewModel item in enumerable)
		{
			if (!object.ReferenceEquals(item, selected) && !object.ReferenceEquals(item, next))
			{
				RowDefinition val2 = new RowDefinition();
				val2.MaxHeight = item.MaxHeight;
				val2.MinHeight = item.MinHeight;
				double num3 = SafeDivide(item.ActualHeight, num, 2);
				val2.Height = new GridLength(num3, (GridUnitType)2);
				dictionary.Add(item, val2);
			}
		}
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		UpdateOtherStars(dictionary);
		Collection.Remove(selected);
		Collection.Remove(next);
		Collection.Insert(index, val);
		SelectedIndex = index;
		activeTransaction.Commit();
	}

	private void UpdateOtherStars(Dictionary<RowDefinitionViewModel, RowDefinition> specs)
	{
		foreach (KeyValuePair<RowDefinitionViewModel, RowDefinition> spec in specs)
		{
			Collection.Replace(spec.Key, spec.Value);
		}
	}

	private void InsertBefore()
	{
		int selectedIndex = SelectedIndex;
		if (Collection.Count == 0)
		{
			SplitDefaultDefinition();
			return;
		}
		selectedIndex = Math.Max(0, selectedIndex);
		SplitRow(selectedIndex, before: true);
	}

	private void InsertAfter()
	{
		int selectedIndex = SelectedIndex;
		if (Collection.Count == 0)
		{
			SplitDefaultDefinition();
			return;
		}
		selectedIndex = ((selectedIndex == -1) ? (Collection.Count - 1) : selectedIndex);
		SplitRow(selectedIndex, before: false);
	}

	private void SplitDefaultDefinition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RowDefinition val = new RowDefinition();
		val.Height = new GridLength(0.5, (GridUnitType)2);
		RowDefinition val2 = new RowDefinition();
		val2.Height = new GridLength(0.5, (GridUnitType)2);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.Add(val);
		Collection.Add(val2);
		SelectedIndex = 0;
		activeTransaction.Commit();
	}

	private void SplitRow(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		RowDefinitionViewModel rowDefinitionViewModel = (RowDefinitionViewModel)Collection[index];
		GridLength height = rowDefinitionViewModel.Height;
		if ((int)height.GridUnitType == 2)
		{
			SplitStarRow(index, before);
		}
		else
		{
			SplitPixelRow(index, before);
		}
	}

	private void SplitPixelRow(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		RowDefinitionViewModel rowDefinitionViewModel = (RowDefinitionViewModel)Collection[index];
		_ = rowDefinitionViewModel.Height;
		_ = rowDefinitionViewModel.MinHeight;
		double maxHeight = rowDefinitionViewModel.MaxHeight;
		rowDefinitionViewModel.InvalidateActualHeight();
		double actualHeight = rowDefinitionViewModel.ActualHeight;
		RowDefinition val = new RowDefinition();
		RowDefinition val2 = new RowDefinition();
		double num = Math.Round(actualHeight / 2.0, 2);
		double num2 = actualHeight - num;
		val.Height = new GridLength(num);
		val2.Height = new GridLength(num2);
		RowDefinition val3 = (before ? val : val2);
		val3.MaxHeight = maxHeight;
		SimpleSplitCore(index, val2, val, before);
	}

	private void SplitStarRow(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		RowDefinitionViewModel rowDefinitionViewModel = (RowDefinitionViewModel)Collection[index];
		_ = rowDefinitionViewModel.Height;
		_ = rowDefinitionViewModel.MinHeight;
		_ = rowDefinitionViewModel.MaxHeight;
		((RowDefintionViewModelCollection)Collection).InvalidateActualHeights();
		IEnumerable<RowDefinitionViewModel> enumerable = Collection.Where((XamlElementViewModel row) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength height = ((RowDefinitionViewModel)row).Height;
			return height.IsStar;
		}).Cast<RowDefinitionViewModel>();
		double starHeight = GetStarHeight();
		Dictionary<RowDefinitionViewModel, RowDefinition> dictionary = new Dictionary<RowDefinitionViewModel, RowDefinition>();
		foreach (RowDefinitionViewModel item in enumerable)
		{
			if (!object.ReferenceEquals(item, rowDefinitionViewModel))
			{
				RowDefinition val = new RowDefinition();
				val.MaxHeight = item.MaxHeight;
				val.MinHeight = item.MinHeight;
				val.Height = new GridLength(SafeDivide(item.ActualHeight, starHeight, 2), (GridUnitType)2);
				dictionary.Add(item, val);
			}
		}
		SplitStarRowHelper(rowDefinitionViewModel, starHeight, before, out var top, out var bottom);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("split", TransactionPurpose.User);
		UpdateOtherStars(dictionary);
		SimpleSplitCore(index, top, bottom, before);
		activeTransaction.Commit();
	}

	private void SplitStarRowHelper(RowDefinitionViewModel row, double starSum, bool before, out RowDefinition top, out RowDefinition bottom)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		double actualHeight = row.ActualHeight;
		double maxHeight = row.MaxHeight;
		double dividend = actualHeight * 0.5;
		double num = SafeDivide(dividend, starSum, 2);
		bottom = new RowDefinition();
		top = new RowDefinition();
		bottom.Height = new GridLength(num, (GridUnitType)2);
		top.Height = new GridLength(num, (GridUnitType)2);
		RowDefinition val = (before ? bottom : top);
		val.MaxHeight = maxHeight;
	}

	private void SimpleSplitCore(int index, RowDefinition top, RowDefinition bottom, bool before)
	{
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.RemoveAt(index);
		Collection.Insert(index, bottom);
		Collection.Insert(index, top);
		SelectedIndex = (before ? index : (index + 1));
		activeTransaction.Commit();
	}
}
