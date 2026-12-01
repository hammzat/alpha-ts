using System.Runtime.Serialization;

namespace EFT_Launcher;

[DataContract]
internal class Parameters
{
	[DataMember]
	public string path;
}
