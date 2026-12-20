using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public delegate int HandleMailboxName(Tuple<string, IDataType> nameAndType);
