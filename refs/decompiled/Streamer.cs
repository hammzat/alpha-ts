using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Streamer : MonoBehaviour
{
	[Serializable]
	public class Scene
	{
		public const float DefaultDistance = 150f;

		public string Name;

		public string Path;

		public Chunk[] Chunks;

		public float Distance = 150f;

		public GameObject[] LODs;

		[HideInInspector]
		public Bounds Bounds;

		[HideInInspector]
		public LoadingState State = LoadingState.NotLoaded;

		[HideInInspector]
		public GameObject[] LODsInstances;

		public Vector2 Distances { get; set; }

		public Scene()
		{
		}

		public Scene(UnityEngine.SceneManagement.Scene _E000, Bounds _E001, float _E002)
		{
			Name = _E000.name;
			Path = _E000.path;
			Bounds = _E001;
			Distance = _E002;
		}
	}

	[Serializable]
	public class Chunk
	{
		public string Name;

		public string Path;

		[HideInInspector]
		public LoadingState State;

		public Chunk()
		{
		}

		public Chunk(UnityEngine.SceneManagement.Scene _E000)
		{
			Name = _E000.name;
			Path = _E000.path;
		}
	}

	public enum LoadingState
	{
		Loading,
		Loaded,
		NotLoaded
	}

	public Transform Player;

	[Range(0f, 0.5f)]
	public float Backlash = 0.3f;

	public int MaxPerformanceRaiting = 8000;

	public Scene[] Scenes;

	private readonly Queue<Scene> m__E000 = new Queue<Scene>();

	private readonly HashSet<Scene> m__E001 = new HashSet<Scene>();

	private bool m__E002;

	private void Awake()
	{
		Scene[] scenes = Scenes;
		foreach (Scene scene in scenes)
		{
			scene.Distances = new Vector2(1f - Backlash, 1f + Backlash) * scene.Distance;
			scene.State = LoadingState.NotLoaded;
			scene.LODsInstances = new GameObject[scene.LODs.Length];
			for (int j = 0; j < scene.LODs.Length; j++)
			{
				scene.LODsInstances[j] = UnityEngine.Object.Instantiate(scene.LODs[j]);
				scene.LODsInstances[j].transform.SetParent(base.transform, worldPositionStays: true);
				scene.LODsInstances[j].SetActive(value: true);
			}
		}
	}

	private void Update()
	{
		_E6C3._E005(Camera.main);
		if (_E6C3.Camera != null)
		{
			Vector3 position = _E6C3.Camera.transform.position;
			Scene[] scenes = Scenes;
			foreach (Scene scene in scenes)
			{
				if (scene.State == LoadingState.Loading)
				{
					continue;
				}
				Bounds bounds = scene.Bounds;
				float val = Math.Abs(bounds.center.x - position.x) - bounds.extents.x;
				float val2 = Math.Abs(bounds.center.z - position.z) - bounds.extents.z;
				float num = Math.Max(val, 0f) + Math.Max(val2, 0f);
				if (scene.State == LoadingState.Loaded)
				{
					if (num > scene.Distances.y)
					{
						_E000(scene);
					}
				}
				else if (num < scene.Distances.x)
				{
					_E001(scene);
				}
			}
		}
		if (this.m__E000.Count > 0 && !this.m__E002)
		{
			Scene scene2 = this.m__E000.Dequeue();
			StartCoroutine(_E002(scene2));
		}
	}

	private void _E000(Scene _E000)
	{
		Debug.Log(_E914._E000(68314) + _E000.Name);
		if (_E000.State == LoadingState.NotLoaded)
		{
			return;
		}
		if (_E000.State == LoadingState.Loading)
		{
			this.m__E001.Add(_E000);
			return;
		}
		Chunk[] chunks = _E000.Chunks;
		foreach (Chunk chunk in chunks)
		{
			SceneManager.UnloadScene(chunk.Name);
		}
		_E000.State = LoadingState.NotLoaded;
		GameObject[] lODsInstances = _E000.LODsInstances;
		foreach (GameObject gameObject in lODsInstances)
		{
			gameObject.SetActive(value: true);
		}
	}

	private void _E001(Scene _E000)
	{
		Debug.Log(_E914._E000(68289) + _E000.Name);
		if (_E000.State == LoadingState.NotLoaded)
		{
			this.m__E000.Enqueue(_E000);
			_E000.State = LoadingState.Loading;
		}
	}

	private IEnumerator _E002(Scene _E000)
	{
		this.m__E002 = true;
		Application.backgroundLoadingPriority = ThreadPriority.Low;
		Chunk[] chunks = _E000.Chunks;
		foreach (Chunk chunk in chunks)
		{
			if (this.m__E001.Contains(_E000))
			{
				Chunk[] chunks2 = _E000.Chunks;
				foreach (Chunk chunk2 in chunks2)
				{
					SceneManager.UnloadScene(chunk2.Name);
				}
				this.m__E001.Remove(_E000);
				this.m__E002 = false;
				_E000.State = LoadingState.NotLoaded;
				GameObject[] lODsInstances = _E000.LODsInstances;
				foreach (GameObject gameObject in lODsInstances)
				{
					gameObject.SetActive(value: true);
				}
				yield break;
			}
			yield return StartCoroutine(_E003(chunk));
		}
		GameObject[] lODsInstances2 = _E000.LODsInstances;
		foreach (GameObject gameObject2 in lODsInstances2)
		{
			gameObject2.SetActive(value: false);
		}
		if (this.m__E001.Contains(_E000))
		{
			Chunk[] chunks3 = _E000.Chunks;
			foreach (Chunk chunk3 in chunks3)
			{
				SceneManager.UnloadScene(chunk3.Name);
			}
			this.m__E001.Remove(_E000);
			_E000.State = LoadingState.NotLoaded;
			GameObject[] lODsInstances3 = _E000.LODsInstances;
			foreach (GameObject gameObject3 in lODsInstances3)
			{
				gameObject3.SetActive(value: true);
			}
		}
		else
		{
			_E000.State = LoadingState.Loaded;
		}
		this.m__E002 = false;
	}

	private IEnumerator _E003(Chunk _E000)
	{
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(_E000.Name, LoadSceneMode.Additive);
		asyncOperation.priority = 0;
		asyncOperation.allowSceneActivation = false;
		while (asyncOperation.progress < 0.9f)
		{
			yield return null;
		}
		yield return null;
		asyncOperation.allowSceneActivation = true;
		yield return asyncOperation;
		Debug.Log(_E914._E000(68278) + _E000.Name);
	}
}
