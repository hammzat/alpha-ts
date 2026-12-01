using System;
using System.Collections.Generic;

namespace EFT.NetworkSimulation;

[Serializable]
public class NetworkStreamRecord
{
	public string Id;

	public List<_E4C1> Packets = new List<_E4C1>();
}
