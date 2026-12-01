using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GUIController : MonoBehaviour
{
	public int controlWindowWidth = 250;

	public float sceneFadeLength = 0.5f;

	private bool m__E000 = true;

	private string m__E001 = string.Empty;

	private float m__E002;

	private int m__E003;

	private Color m__E004;

	private Trigger[] m__E005;

	private void Start()
	{
		StartCoroutine(_E000());
		this.m__E005 = Object.FindObjectsOfType(typeof(Trigger)) as Trigger[];
		StartCoroutine(_E004());
	}

	private IEnumerator _E000()
	{
		GameObject gameObject = new GameObject(_E914._E000(91618));
		GUITexture gUITexture = gameObject.AddComponent<GUITexture>();
		gUITexture.pixelInset = gUITexture.GetScreenRect(Camera.main);
		Texture2D texture2D = (Texture2D)(gUITexture.texture = new Texture2D(1, 1));
		texture2D.SetPixel(0, 0, Color.black);
		float num = sceneFadeLength;
		while ((double)num > 0.0)
		{
			gUITexture.color = new Color(0f, 0f, 0f, num / sceneFadeLength);
			GUI.color = new Color(1f, 1f, 1f, num / sceneFadeLength);
			num -= Time.deltaTime;
			yield return null;
		}
		Object.Destroy(gameObject);
	}

	private void Update()
	{
		this.m__E002 += Time.timeScale / Time.deltaTime;
		this.m__E003++;
		if (Input.GetKeyDown(KeyCode.F1))
		{
			this.m__E000 = !this.m__E000;
		}
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			Camera.main.SendMessage(_E914._E000(91506));
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	private void OnGUI()
	{
		GUI.color = new Color(this.m__E004.r, this.m__E004.g, this.m__E004.b, GUI.color.a);
		GUI.Window(1, new Rect(10f, 10f, 75f, 50f), _E005, _E914._E000(92532));
		GUI.color = new Color(1f, 1f, 1f, GUI.color.a);
		GUILayout.Window(2, new Rect(Screen.width - controlWindowWidth - 10, 10f, controlWindowWidth, 10f), _E001, _E914._E000(91519), GUILayout.Width(controlWindowWidth));
	}

	private void _E001(int _E000)
	{
		_E006(ref this.m__E000, _E914._E000(91494));
		if (this.m__E000)
		{
			GUILayout.Space(15f);
			GUILayout.BeginVertical(_E914._E000(91306));
			GUILayout.Label(_E914._E000(91497));
			GUILayout.Label(_E914._E000(91456));
			GUILayout.EndVertical();
			GUILayout.Space(15f);
			GUILayout.BeginVertical(_E914._E000(91306));
			GUILayout.Label(_E914._E000(91436) + ShardPool.ShardsUsed);
			GUILayout.EndVertical();
			GUILayout.Space(15f);
			GUI.backgroundColor = new Color(1f, 1f, 1f, GUI.color.a);
			if (GUILayout.Button(_E914._E000(91418), GUILayout.Width(controlWindowWidth - 20)))
			{
				StartCoroutine(_E002());
			}
			GUI.backgroundColor = new Color(1f, 0f, 0f, GUI.color.a);
			if (GUILayout.Button(_E914._E000(91406), GUILayout.Width(controlWindowWidth - 20)))
			{
				StartCoroutine(_E003());
			}
			GUILayout.Space(15f);
			GUI.backgroundColor = new Color(0f, 1f, 0f, GUI.color.a);
			if (GUILayout.Button(_E914._E000(91638), GUILayout.Width(controlWindowWidth - 20)))
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			}
			GUI.backgroundColor = new Color(1f, 1f, 1f, GUI.color.a);
		}
	}

	private IEnumerator _E002()
	{
		int num = 0;
		Trigger[] array = this.m__E005;
		foreach (Trigger trigger in array)
		{
			if (!(trigger == null))
			{
				if ((double)trigger.transform.localPosition.y < -7.0)
				{
					trigger.GetComponent<Rigidbody>().AddForce(Vector3.up * 10000000f);
					trigger._E000(trigger.transform.position, Random.value);
				}
				num++;
				if (num % 2 == 0)
				{
					yield return null;
				}
			}
		}
	}

	private IEnumerator _E003()
	{
		int num = 0;
		Trigger[] array = this.m__E005;
		foreach (Trigger trigger in array)
		{
			if (!(trigger == null))
			{
				trigger._E000(trigger.transform.position, Random.value);
				num++;
				if (num % 2 == 0)
				{
					yield return null;
				}
			}
		}
	}

	private IEnumerator _E004()
	{
		while (base.enabled)
		{
			float num = this.m__E002 / (float)this.m__E003;
			this.m__E001 = num.ToString(_E914._E000(91620));
			this.m__E004 = ((!((double)num >= 10.0)) ? Color.red : ((!((double)num >= 25.0)) ? Color.yellow : Color.green));
			this.m__E002 = 0f;
			this.m__E003 = 0;
			yield return new WaitForSeconds(0.5f);
		}
	}

	private void _E005(int _E000)
	{
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label(this.m__E001);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}

	public static void _E006(ref bool _E000, string _E001)
	{
		GUILayout.BeginHorizontal(_E914._E000(91306));
		GUILayout.Label(_E001 + _E914._E000(29370));
		_E000 = GUILayout.Toggle(_E000, string.Empty);
		GUILayout.EndHorizontal();
	}
}
