using System;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils;

public static class ResourceLoaderExtensionMethods
{
	extension(ResourceLoader)
	{
		public static async Task<T> LoadSceneAsync<T>(string path, Action<double>? progressCallback = null)
			where T : Node
		{
			return (T) await LoadSceneAsync(path, progressCallback);
		}

		public static async Task<Node> LoadSceneAsync(string path, Action<double>? progressCallback = null)
		{
			return (await LoadAsync<PackedScene>(path, progressCallback)).Instantiate();
		}

		public static async Task<R> LoadAsync<R>(string path, Action<double>? progressCallback = null)
			where R : Resource
		{
			return (R) await LoadAsync(path, progressCallback, typeof(R).Name);
		}

		/// <summary>
		/// Load a resource asynchronously. If the optional parameter progressCallback is provided, it will be invoked
		/// every frame with a number between 0.0 and 1.0 representing the loading progress.
		/// </summary>
		public static async Task<Resource> LoadAsync(string path, Action<double>? progressCallback = null, string typeHint = "")
		{
			SceneTree? tree = Engine.GetMainLoop() as SceneTree;
			if (progressCallback != null && tree == null)
				GD.PushWarning("ResourceLoader.LoadAsync(stirng, Action) progress callback is not supported when the main loop is not a SceneTree.");
			TaskCompletionSource<Resource> source = new();
			Godot.Collections.Array progressArray = new();
			ResourceLoader.LoadThreadedRequest(path, typeHint);
			void OnProcessFrame() {
				ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(path, progressArray);
				double progress = progressArray[0].AsDouble();
				switch (status) {
					case ResourceLoader.ThreadLoadStatus.InProgress:
						progressCallback?.Invoke(progress);
						break;
					case ResourceLoader.ThreadLoadStatus.InvalidResource:
					case ResourceLoader.ThreadLoadStatus.Failed:
						string errorMessage = "Failed to load resource: " + status.ToString();
						source.SetException(new Exception(errorMessage));
						break;
					case ResourceLoader.ThreadLoadStatus.Loaded:
						Resource resource = ResourceLoader.LoadThreadedGet(path);
						source.SetResult(resource);
						break;
				}
			}
			tree?.ProcessFrame += OnProcessFrame;
			try {
				return await source.Task;
			} finally {
				tree?.ProcessFrame -= OnProcessFrame;
			}
		}
	}
}
