using Godot;

namespace Raele.GodotUtils.Extensions;

public static class EngineExtensionMethods
{
	extension(Engine)
	{
		public static SceneTree GetSceneTree() => (SceneTree) Engine.GetMainLoop();
	}
}
