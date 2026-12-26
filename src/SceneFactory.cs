using System;
using System.Threading.Tasks;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils;

public static class SceneFactory
{
	public static async Task<SceneFactory<NodeType, ParamType>> Load<NodeType, LoadDataType, ParamType>()
		where NodeType : Node, ISceneRoot<LoadDataType, ParamType>
	{
		string path = ResourceUid.UidToPath(NodeType.SceneUid);
		(PackedScene scene, LoadDataType data) = await Task.WhenAll((
			ResourceLoader.LoadAsync<PackedScene>(path),
			NodeType.Load()
		));
		return new((ParamType arg) =>
		{
			NodeType instance = scene.Instantiate<NodeType>();
			instance.Initialize(data, arg);
			return instance;
		});
	}
}

public class SceneFactory<NodeType, ParamType>(Func<ParamType, NodeType> creator)
{
	public NodeType Instantiate(ParamType arg) => creator.Invoke(arg);
}

public interface ISceneRoot<LoadDataType, in ParamType>
{
	abstract static string SceneUid { get; }
	abstract static Task<LoadDataType> Load();
	void Initialize(LoadDataType data, ParamType param);
}

// public static class SceneFactoryExtensionMethods
// {
// 	extension(ResourceLoader)
// 	{
// 		public static Task<SceneFactory<NodeType>> LoadFactory<NodeType>()
// 			where NodeType : Node, ISceneRoot<NodeType>
// 		{
// 			return SceneFactory<NodeType>.Load();
// 		}

// 		public static Task<SceneFactory<NodeType, ParamType>> LoadFactory<NodeType, ParamType>()
// 			where NodeType : Node, ISceneRoot<NodeType, ParamType>
// 		{
// 			return SceneFactory<NodeType, ParamType>.Load();
// 		}
// 	}
// }
