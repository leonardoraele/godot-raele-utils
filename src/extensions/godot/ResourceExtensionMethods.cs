using Godot;

namespace Raele.GodotUtils.Extensions;

public static class ResourceExtensionMethods
{
	extension (Resource self)
	{
		public long GetUid()
			=> ResourceUid.TextToId(self.GetUidString());

		public string GetUidString()
			=> ResourceUid.PathToUid(self.ResourcePath);
	}
}
