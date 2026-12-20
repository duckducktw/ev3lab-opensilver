using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class GhostBlock : UserControl
{
	private Node _parentNode;





	public Node ParentNode
	{
		get
		{
			return _parentNode;
		}
		set
		{
			_parentNode = value;
			SetGhost();
		}
	}

	public GhostBlock()
	{
		InitializeComponent();
	}

	private void SetGhost()
	{
		((UIElement)_ghostGrid).Visibility = (Visibility)1;
		((UIElement)_startGhostGrid).Visibility = (Visibility)1;
		((UIElement)_abortGhostGrid).Visibility = (Visibility)1;
		if (_parentNode is StartBlock)
		{
			((UIElement)_startGhostGrid).Visibility = (Visibility)0;
		}
		else if (_parentNode is ConfigurableMethodCall && ((ConfigurableMethodCall)_parentNode).IsStop)
		{
			((UIElement)_abortGhostGrid).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_ghostGrid).Visibility = (Visibility)0;
		}
	}

}
