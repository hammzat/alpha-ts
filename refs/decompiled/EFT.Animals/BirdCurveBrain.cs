using BezierSplineTools;
using UnityEngine;

namespace EFT.Animals;

[RequireComponent(typeof(Bird))]
public class BirdCurveBrain : MonoBehaviour
{
	[SerializeField]
	protected BezierSpline _spline;

	[SerializeField]
	protected float _baseSpeed = 6f;

	[SerializeField]
	protected float _gForceMult = 0.1f;

	protected Vector3 _gForce = new Vector3(0f, -9.8f, 0f);

	protected Bird _bird;

	protected float _splineLength;

	protected float _currentSpeed;

	protected float _currentDuration;

	protected float _currentSplineTime;

	protected void Awake()
	{
		if (_spline != null)
		{
			_E000(_spline);
		}
	}

	protected void RecalculateSpeed(Vector3 direction)
	{
		Vector3 vector = direction * _baseSpeed;
		_currentSpeed = (vector + _gForce * _gForceMult).magnitude;
		_currentDuration = _splineLength / _currentSpeed;
	}

	protected void Update()
	{
		_currentSplineTime += Time.deltaTime / _currentDuration;
		if (_currentSplineTime > 1f)
		{
			_currentSplineTime = 1f;
		}
		Vector3 position = _spline._E00F(_currentSplineTime);
		Vector3 vector = _spline._E011(_currentSplineTime);
		_bird.transform.position = position;
		_bird._E000(vector, _currentSpeed);
		if (_currentSplineTime >= 1f)
		{
			_currentSplineTime = 0f;
		}
		RecalculateSpeed(vector);
	}

	public void _E000(BezierSpline _E000)
	{
		_spline = _E000;
		_bird = GetComponent<Bird>();
		_spline._E00C(0.1f);
		_splineLength = _spline._E00D();
		RecalculateSpeed(Vector3.forward);
	}
}
