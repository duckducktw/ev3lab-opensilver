using System;

namespace NationalInstruments.Controls.Primitives;

public interface IScaleObserver : IGraphComponentObserver, IScale, IProxy<IScale>, IEquatable<IScale>
{
}
