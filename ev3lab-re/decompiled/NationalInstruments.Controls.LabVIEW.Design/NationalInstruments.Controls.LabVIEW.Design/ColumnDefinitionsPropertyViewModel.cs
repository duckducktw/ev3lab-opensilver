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

public class ColumnDefinitionsPropertyViewModel : CollectionPropertyViewModel, IWeakEventListener
{
	private const int RoundOff = 2;

	private GridModelElement _model;

	private static readonly PropertyIdentifier _columnDefinitionsIdentifier = new PropertyIdentifier("ColumnDefinitions");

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

	public ColumnDefinitionsPropertyViewModel(GridModelElement element)
		: base(element, _columnDefinitionsIdentifier)
	{
		_model = element;
		PropertyChangedEventManager.AddListener(_model, this, "SelectedColumnDefinition");
	}

	protected override XamlElementViewModelCollection CreateViewModelCollection(ListModelElement source)
	{
		return new ColumnDefintionViewModelCollection(this, source);
	}

	protected override XamlElementViewModel GetSelectedViewModel()
	{
		if (_model.SelectedColumnDefinition == null)
		{
			return null;
		}
		return Collection.FirstOrDefault((XamlElementViewModel vm) => object.ReferenceEquals(vm.Model, _model.SelectedColumnDefinition));
	}

	protected override void SetSelectedViewModel(XamlElementViewModel selectedItem)
	{
		if (selectedItem == null)
		{
			_model.SelectedColumnDefinition = null;
		}
		else
		{
			_model.SelectedColumnDefinition = selectedItem.Model;
		}
	}

	public new bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = base.ReceiveWeakEvent(managerType, sender, e);
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedColumnDefinition")
			{
				OnSelectedItemChanged();
			}
			result = true;
		}
		return result;
	}

	protected override void SetSelectedIndex(int selectedIndex)
	{
		ListModelElement listModelElement = (ListModelElement)_model.GetReferenceProperty(_columnDefinitionsIdentifier);
		if (selectedIndex >= 0 && selectedIndex < listModelElement.Count)
		{
			_model.SelectedColumnDefinition = listModelElement[selectedIndex];
		}
	}

	private void SplitDefaultDefinition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinition val = new ColumnDefinition();
		val.Width = new GridLength(0.5, (GridUnitType)2);
		ColumnDefinition val2 = new ColumnDefinition();
		val2.Width = new GridLength(0.5, (GridUnitType)2);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.Add(val);
		Collection.Add(val2);
		SelectedIndex = 0;
		activeTransaction.Commit();
	}

	private void MergePixelColumns(int index, ColumnDefinitionViewModel a, ColumnDefinitionViewModel b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinition val = new ColumnDefinition();
		val.Width = new GridLength(a.ActualWidth + b.ActualWidth);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.Remove(a);
		Collection.Remove(b);
		Collection.Insert(index, val);
		SelectedIndex = index;
		activeTransaction.Commit();
	}

	private void MergeStarColumns(int index, ColumnDefinitionViewModel selected, ColumnDefinitionViewModel next)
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
		IEnumerable<ColumnDefinitionViewModel> enumerable = Collection.Where((XamlElementViewModel column) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength width3 = ((ColumnDefinitionViewModel)column).Width;
			return width3.IsStar;
		}).Cast<ColumnDefinitionViewModel>();
		ColumnDefinition val = new ColumnDefinition();
		Dictionary<ColumnDefinitionViewModel, ColumnDefinition> dictionary = new Dictionary<ColumnDefinitionViewModel, ColumnDefinition>();
		double num = GetStarWidth();
		GridLength width = next.Width;
		if ((int)width.GridUnitType == 2)
		{
			GridLength width2 = selected.Width;
			if ((int)width2.GridUnitType != 2)
			{
				num += selected.ActualWidth;
			}
			double num2 = SafeDivide(selected.ActualWidth + next.ActualWidth, num, 2);
			val.Width = new GridLength(num2, (GridUnitType)2);
		}
		else
		{
			val.Width = new GridLength(selected.ActualWidth + next.ActualWidth);
			num -= selected.ActualWidth;
		}
		foreach (ColumnDefinitionViewModel item in enumerable)
		{
			if (!object.ReferenceEquals(item, selected) && !object.ReferenceEquals(item, next))
			{
				ColumnDefinition val2 = new ColumnDefinition();
				val2.MaxWidth = item.MaxWidth;
				val2.MinWidth = item.MinWidth;
				double num3 = SafeDivide(item.ActualWidth, num, 2);
				val2.Width = new GridLength(num3, (GridUnitType)2);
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

	private double GetStarWidth()
	{
		IEnumerable<ColumnDefinitionViewModel> source = Collection.Where((XamlElementViewModel column) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength width = ((ColumnDefinitionViewModel)column).Width;
			return width.IsStar;
		}).Cast<ColumnDefinitionViewModel>();
		return source.Sum((ColumnDefinitionViewModel column) => column.ActualWidth);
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
		ColumnDefinitionViewModel columnDefinitionViewModel = (ColumnDefinitionViewModel)SelectedItem;
		ColumnDefinitionViewModel columnDefinitionViewModel2 = (ColumnDefinitionViewModel)Collection[num];
		((ColumnDefintionViewModelCollection)Collection).InvalidateActualWidths();
		GridLength width = columnDefinitionViewModel.Width;
		if ((int)width.GridUnitType != 2)
		{
			GridLength width2 = columnDefinitionViewModel2.Width;
			if ((int)width2.GridUnitType != 2)
			{
				MergePixelColumns(Math.Min(num, selectedIndex), columnDefinitionViewModel, columnDefinitionViewModel2);
				return;
			}
		}
		MergeStarColumns(Math.Min(num, selectedIndex), columnDefinitionViewModel, columnDefinitionViewModel2);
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
		SplitColumn(selectedIndex, before: true);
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
		SplitColumn(selectedIndex, before: false);
	}

	private void UpdateOtherStars(Dictionary<ColumnDefinitionViewModel, ColumnDefinition> specs)
	{
		foreach (KeyValuePair<ColumnDefinitionViewModel, ColumnDefinition> spec in specs)
		{
			Collection.Replace(spec.Key, spec.Value);
		}
	}

	private void SplitColumn(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		ColumnDefinitionViewModel columnDefinitionViewModel = (ColumnDefinitionViewModel)Collection[index];
		GridLength width = columnDefinitionViewModel.Width;
		if ((int)width.GridUnitType == 2)
		{
			SplitStarColumn(index, before);
		}
		else
		{
			SplitPixelColumn(index, before);
		}
	}

	private void SplitStarColumn(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinitionViewModel columnDefinitionViewModel = (ColumnDefinitionViewModel)Collection[index];
		_ = columnDefinitionViewModel.Width;
		_ = columnDefinitionViewModel.MinWidth;
		_ = columnDefinitionViewModel.MaxWidth;
		((ColumnDefintionViewModelCollection)Collection).InvalidateActualWidths();
		IEnumerable<ColumnDefinitionViewModel> enumerable = Collection.Where((XamlElementViewModel column) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GridLength width = ((ColumnDefinitionViewModel)column).Width;
			return width.IsStar;
		}).Cast<ColumnDefinitionViewModel>();
		double starWidth = GetStarWidth();
		Dictionary<ColumnDefinitionViewModel, ColumnDefinition> dictionary = new Dictionary<ColumnDefinitionViewModel, ColumnDefinition>();
		foreach (ColumnDefinitionViewModel item in enumerable)
		{
			if (!object.ReferenceEquals(item, columnDefinitionViewModel))
			{
				ColumnDefinition val = new ColumnDefinition();
				val.MaxWidth = item.MaxWidth;
				val.MinWidth = item.MinWidth;
				val.Width = new GridLength(SafeDivide(item.ActualWidth, starWidth, 2), (GridUnitType)2);
				dictionary.Add(item, val);
			}
		}
		SplitStarColumnHelper(columnDefinitionViewModel, starWidth, before, out var left, out var right);
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("split", TransactionPurpose.User);
		UpdateOtherStars(dictionary);
		SimpleSplitCore(index, left, right, before);
		activeTransaction.Commit();
	}

	private void SplitStarColumnHelper(ColumnDefinitionViewModel column, double starSum, bool before, out ColumnDefinition left, out ColumnDefinition right)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = column.ActualWidth;
		double maxWidth = column.MaxWidth;
		double dividend = actualWidth * 0.5;
		double num = SafeDivide(dividend, starSum, 2);
		right = new ColumnDefinition();
		left = new ColumnDefinition();
		right.Width = new GridLength(num, (GridUnitType)2);
		left.Width = new GridLength(num, (GridUnitType)2);
		ColumnDefinition val = (before ? right : left);
		val.MaxWidth = maxWidth;
	}

	private double SafeDivide(double dividend, double divisor, int roundOff)
	{
		if (divisor == 0.0)
		{
			return 0.0;
		}
		return Math.Round(dividend / divisor, roundOff);
	}

	private void SplitPixelColumn(int index, bool before)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinitionViewModel columnDefinitionViewModel = (ColumnDefinitionViewModel)Collection[index];
		_ = columnDefinitionViewModel.Width;
		_ = columnDefinitionViewModel.MinWidth;
		double maxWidth = columnDefinitionViewModel.MaxWidth;
		columnDefinitionViewModel.InvalidateActualWidth();
		double actualWidth = columnDefinitionViewModel.ActualWidth;
		ColumnDefinition val = new ColumnDefinition();
		ColumnDefinition val2 = new ColumnDefinition();
		double num = Math.Round(actualWidth / 2.0, 2);
		double num2 = actualWidth - num;
		val.Width = new GridLength(num);
		val2.Width = new GridLength(num2);
		ColumnDefinition val3 = (before ? val : val2);
		val3.MaxWidth = maxWidth;
		SimpleSplitCore(index, val2, val, before);
	}

	private void SimpleSplitCore(int index, ColumnDefinition left, ColumnDefinition right, bool before)
	{
		using IActiveTransaction activeTransaction = _model.TransactionManager.BeginTransaction("inserting", TransactionPurpose.User);
		Collection.RemoveAt(index);
		Collection.Insert(index, right);
		Collection.Insert(index, left);
		SelectedIndex = (before ? index : (index + 1));
		activeTransaction.Commit();
	}
}
