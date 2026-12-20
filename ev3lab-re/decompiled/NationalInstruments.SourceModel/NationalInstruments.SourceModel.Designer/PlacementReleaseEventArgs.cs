using System.Collections.Generic;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public class PlacementReleaseEventArgs : NewItemAddedEventArgs
{
	private bool _isPaste;

	private readonly ICompletedTransaction _lastTransaction;

	private readonly PlacementStatus _status;

	public bool IsPaste
	{
		get
		{
			return _isPaste;
		}
		internal set
		{
			_isPaste = value;
		}
	}

	public ICompletedTransaction LastCompletedTransaction => _lastTransaction;

	public PlacementStatus Status => _status;

	public PlacementReleaseEventArgs(DependencyObject source, IEnumerable<FrameworkElement> newVisuals, PlacementStatus status, ICompletedTransaction transaction)
		: base(source, newVisuals)
	{
		_status = status;
		_lastTransaction = transaction;
	}
}
