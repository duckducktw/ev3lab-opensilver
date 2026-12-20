using System;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogGraphChild : Content
{
	public const string IsWindowCollapsedPropertyName = "IsWindowCollapsed";

	public const string TitlePropertyName = "Title";

	public const string WindowTopRelativePropertyName = "WindowTopRelative";

	public const string WindowLeftRelativePropertyName = "WindowLeftRelative";

	public const string WindowWidthPropertyName = "WindowWidth";

	public const string WindowHeightPropertyName = "WindowHeight";

	private double _windowTop;

	private double _windowLeft;

	private double _windowWidth;

	private double _windowHeight;

	private bool _isWindowCollapsed;

	private string _title;

	public DatalogGraphChildType GraphChildType { get; set; }

	public string ID { get; set; }

	public bool IsNew { get; set; }

	public bool IsNewWindowPosition { get; set; }

	public bool IsWindowCollapsed
	{
		get
		{
			return _isWindowCollapsed;
		}
		set
		{
			if (value != _isWindowCollapsed)
			{
				bool isWindowCollapsed = _isWindowCollapsed;
				_isWindowCollapsed = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsWindowCollapsed", isWindowCollapsed, _isWindowCollapsed, (bool d, TransactionItemCallbackReason _) =>
				{
					_isWindowCollapsed = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			if (value != _title)
			{
				string title = _title;
				_title = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Title", title, _title, (string d, TransactionItemCallbackReason _) =>
				{
					_title = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double WindowTopRelative
	{
		get
		{
			return _windowTop;
		}
		set
		{
			if (value != _windowTop)
			{
				double windowTop = _windowTop;
				_windowTop = value;
				TransactionRecruiter.EnlistPropertyItem(this, "WindowTopRelative", windowTop, _windowTop, (double d, TransactionItemCallbackReason _) =>
				{
					_windowTop = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double WindowLeftRelative
	{
		get
		{
			return _windowLeft;
		}
		set
		{
			if (value != _windowLeft)
			{
				double windowLeft = _windowLeft;
				_windowLeft = value;
				TransactionRecruiter.EnlistPropertyItem(this, "WindowLeftRelative", windowLeft, _windowLeft, (double d, TransactionItemCallbackReason _) =>
				{
					_windowLeft = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double WindowWidth
	{
		get
		{
			return _windowWidth;
		}
		set
		{
			if (value != _windowWidth)
			{
				double windowWidth = _windowWidth;
				_windowWidth = value;
				TransactionRecruiter.EnlistPropertyItem(this, "WindowWidth", windowWidth, _windowWidth, (double d, TransactionItemCallbackReason _) =>
				{
					_windowWidth = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public double WindowHeight
	{
		get
		{
			return _windowHeight;
		}
		set
		{
			if (value != _windowHeight)
			{
				double windowHeight = _windowHeight;
				_windowHeight = value;
				TransactionRecruiter.EnlistPropertyItem(this, "WindowHeight", windowHeight, _windowHeight, (double d, TransactionItemCallbackReason _) =>
				{
					_windowHeight = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DatalogGraphChild(double windowTop, double windowLeft)
	{
		GraphChildType = DatalogGraphChildType.None;
		ID = Guid.NewGuid().ToString();
		IsNew = true;
		IsNewWindowPosition = true;
		_windowTop = windowTop;
		_windowLeft = windowLeft;
		_isWindowCollapsed = false;
	}

	public void SetWindowLeftTop(double left, double top)
	{
		if (!double.IsNaN(left) && !double.IsNaN(top))
		{
			WindowLeftRelative = left;
			WindowTopRelative = top;
			IsNewWindowPosition = false;
		}
	}

	public void InitializeModel(double left, double top, double width, double height)
	{
		if (!double.IsNaN(left) && !double.IsNaN(top))
		{
			_windowLeft = left;
			_windowTop = top;
			_windowWidth = width;
			_windowHeight = height;
			IsNewWindowPosition = false;
		}
	}
}
