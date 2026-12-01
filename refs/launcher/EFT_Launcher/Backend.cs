using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using ComponentAce.Compression.Libs.zlib;

namespace EFT_Launcher;

public class Backend
{
	private static Backend _backend;

	private string baseUrl = "http://dev-prod-01.escapefromtarkov.com";

	public static Backend Instance => _backend ?? (_backend = new Backend());

	public string loginUrl => baseUrl + "/launcher/login";

	public string keepAliveUrl => baseUrl + "/client/game/keepalive";

	private Backend()
	{
	}

	public void Login(string login, string password, bool toggle, Action<string, string> onFinished)
	{
		if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(loginUrl))
		{
			return;
		}
		WebClient webClient = new WebClient();
		try
		{
			webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
			webClient.Headers[HttpRequestHeader.KeepAlive] = "true";
			webClient.Headers["X-Scheme"] = "default";
			LoginRequestData graph = new LoginRequestData
			{
				email = login,
				pass = password
			};
			Login graph2 = new Login
			{
				email = login,
				password = password,
				toggle = toggle
			};
			using MemoryStream memoryStream = new MemoryStream();
			using StreamReader streamReader = new StreamReader(memoryStream);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(LoginRequestData));
			dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)graph);
			memoryStream.Position = 0L;
			string s = streamReader.ReadToEnd();
			long length = memoryStream.Length;
			dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Login));
			dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)graph2);
			memoryStream.Position = length;
			string s2 = streamReader.ReadToEnd();
			string encrypted = Convert.ToBase64String(Encoding.UTF8.GetBytes(s2));
			webClient.UploadDataCompleted += delegate(object obj, UploadDataCompletedEventArgs e)
			{
				string s3 = SimpleZlib.Decompress(e.Result, (Encoding)null);
				byte[] bytes = Encoding.UTF8.GetBytes(s3);
				using (MemoryStream stream = new MemoryStream(bytes))
				{
					DataContractJsonSerializer dataContractJsonSerializer2 = new DataContractJsonSerializer(typeof(JsonResponse));
					JsonResponse jsonResponse = dataContractJsonSerializer2.ReadObject((Stream)stream) as JsonResponse;
					if (jsonResponse.err != 0)
					{
						App.Logger.Info("[Login] ErrorId: " + jsonResponse.err + ", Error: " + jsonResponse.errmsg + ", data: " + jsonResponse.data);
					}
				}
				onFinished(webClient.ResponseHeaders["Set-Cookie"], encrypted);
			};
			webClient.UploadDataAsync(new Uri(loginUrl), "POST", Encoding.UTF8.GetBytes(s));
		}
		finally
		{
			if (webClient != null)
			{
				((IDisposable)webClient).Dispose();
			}
		}
	}

	public string CreateLoginAppData(string login, string password, bool toggle)
	{
		string result = string.Empty;
		Login graph = new Login
		{
			email = login,
			password = password,
			toggle = toggle
		};
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using StreamReader streamReader = new StreamReader(memoryStream);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Login));
			dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)graph);
			memoryStream.Position = 0L;
			string s = streamReader.ReadToEnd();
			string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
			result = text;
		}
		return result;
	}

	public string CreateLoginData(string login, string password)
	{
		string result = string.Empty;
		LoginRequestData graph = new LoginRequestData
		{
			email = login,
			pass = password
		};
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using StreamReader streamReader = new StreamReader(memoryStream);
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(LoginRequestData));
			dataContractJsonSerializer.WriteObject((Stream)memoryStream, (object)graph);
			memoryStream.Position = 0L;
			result = streamReader.ReadToEnd();
		}
		return result;
	}

	internal LoginRequestData ExtractLoginData(string loginData)
	{
		App.Logger.Info("Exctracting login data.");
		byte[] bytes = Encoding.UTF8.GetBytes(loginData);
		LoginRequestData result;
		using (MemoryStream stream = new MemoryStream(bytes))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(LoginRequestData));
			result = (LoginRequestData)dataContractJsonSerializer.ReadObject((Stream)stream);
		}
		App.Logger.Info("Exctracting login data complete.");
		return result;
	}

	public void Login(string loginData, Action<JsonResponse, string> onFinished)
	{
		App.Logger.Info("Trying login.");
		WebClient webClient = new WebClient();
		try
		{
			webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
			webClient.Headers[HttpRequestHeader.KeepAlive] = "true";
			webClient.Headers["X-Scheme"] = "default";
			webClient.UploadDataCompleted += delegate(object s, UploadDataCompletedEventArgs e)
			{
				try
				{
					string text = SimpleZlib.Decompress(e.Result, (Encoding)null);
					App.Logger.Info("Login response result: {0}.", text);
					byte[] bytes2 = Encoding.UTF8.GetBytes(text);
					using MemoryStream stream = new MemoryStream(bytes2);
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(JsonResponse));
					JsonResponse arg = dataContractJsonSerializer.ReadObject((Stream)stream) as JsonResponse;
					onFinished?.Invoke(arg, webClient.ResponseHeaders["Set-Cookie"]);
					App.Logger.Info("Login finished.");
				}
				catch (Exception ex)
				{
					onFinished?.Invoke(null, null);
					App.Logger.Info("Login error: {0}.", ex.Message);
				}
			};
			byte[] bytes = Encoding.UTF8.GetBytes(loginData);
			webClient.UploadDataAsync(new Uri(loginUrl), "POST", bytes);
		}
		finally
		{
			if (webClient != null)
			{
				((IDisposable)webClient).Dispose();
			}
		}
	}

	public static bool CheckBackendConnection()
	{
		try
		{
			using WebClient webClient = new WebClient();
			webClient.DownloadString(Instance.loginUrl);
			webClient.DownloadString(Instance.keepAliveUrl);
		}
		catch (WebException)
		{
			return false;
		}
		return true;
	}

	public static bool CheckDiffServerConnection()
	{
		try
		{
			using WebClient webClient = new WebClient();
			webClient.DownloadString(LauncherHelpers.DefaultConfig.DefaultDiffServerHostLink);
		}
		catch (WebException)
		{
			return false;
		}
		return true;
	}
}
