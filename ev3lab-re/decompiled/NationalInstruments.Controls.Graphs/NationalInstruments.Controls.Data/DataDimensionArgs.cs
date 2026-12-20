using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class DataDimensionArgs
{
	private readonly DependencyObject _privateBackingFieldForProperty_Source;

	private readonly IPlot _privateBackingFieldForProperty_Plot;

	private readonly IQueryableGraph _privateBackingFieldForProperty_Context;

	public DependencyObject Source => _privateBackingFieldForProperty_Source;

	public IPlot Plot => _privateBackingFieldForProperty_Plot;

	public IQueryableGraph Context => _privateBackingFieldForProperty_Context;

	public DataDimensionArgs(DependencyObject source, IPlot plot, IQueryableGraph context)
	{
		source.GuardParam<DependencyObject>("source").NotNull();
		plot.GuardParam("plot").NotNull();
		context.GuardParam("context").NotNull();
		_privateBackingFieldForProperty_Source = source;
		_privateBackingFieldForProperty_Plot = plot;
		_privateBackingFieldForProperty_Context = context;
	}

	public override string ToString()
	{
		return "{0}: Source={1}, Plot={2}, Context={3}".FormatWithCurrentCulture(GetType().Name, Source, Plot, Context);
	}
}
