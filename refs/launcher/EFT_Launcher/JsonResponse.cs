using System.Runtime.Serialization;

namespace EFT_Launcher;

[DataContract]
public class JsonResponse
{
	[DataMember]
	public int err;

	[DataMember]
	public string errmsg;

	[DataMember]
	public object data;
}
