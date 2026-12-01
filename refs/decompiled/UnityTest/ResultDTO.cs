using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace UnityTest;

[Serializable]
public class ResultDTO
{
	public enum MessageType : byte
	{
		Ping,
		RunStarted,
		RunFinished,
		TestStarted,
		TestFinished,
		RunInterrupted,
		AllScenesFinished
	}

	public MessageType messageType;

	public int levelCount;

	public int loadedLevel;

	public string loadedLevelName;

	public string testName;

	public float testTimeout;

	public ITestResult testResult;

	private ResultDTO(MessageType _E000)
	{
		messageType = _E000;
		levelCount = SceneManager.sceneCount;
		loadedLevel = SceneManager.GetActiveScene().buildIndex;
		loadedLevelName = SceneManager.GetActiveScene().name;
	}

	public static ResultDTO _E000()
	{
		return new ResultDTO(MessageType.Ping);
	}

	public static ResultDTO _E001()
	{
		return new ResultDTO(MessageType.RunStarted);
	}

	public static ResultDTO _E002(List<TestResult> _E000)
	{
		return new ResultDTO(MessageType.RunFinished);
	}

	public static ResultDTO _E003(TestResult _E000)
	{
		ResultDTO resultDTO = new ResultDTO(MessageType.TestStarted);
		resultDTO.testName = _E000.FullName;
		resultDTO.testTimeout = _E000.TestComponent.timeout;
		return resultDTO;
	}

	public static ResultDTO _E004(TestResult _E000)
	{
		ResultDTO resultDTO = new ResultDTO(MessageType.TestFinished);
		resultDTO.testName = _E000.FullName;
		resultDTO.testResult = _E006(_E000);
		return resultDTO;
	}

	public static ResultDTO _E005()
	{
		return new ResultDTO(MessageType.AllScenesFinished);
	}

	private static ITestResult _E006(TestResult _E000)
	{
		SerializableTestResult serializableTestResult = new SerializableTestResult();
		serializableTestResult.resultState = _E000.ResultState;
		serializableTestResult.message = _E000.messages;
		serializableTestResult.executed = _E000.Executed;
		serializableTestResult.name = _E000.Name;
		serializableTestResult.fullName = _E000.FullName;
		serializableTestResult.id = _E000.id;
		serializableTestResult.isSuccess = _E000.IsSuccess;
		serializableTestResult.duration = _E000.duration;
		serializableTestResult.stackTrace = _E000.stacktrace;
		serializableTestResult.isIgnored = _E000.IsIgnored;
		return serializableTestResult;
	}
}
