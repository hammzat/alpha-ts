namespace JsonType;

public class LocationWeatherTime
{
	[_E065("weather")]
	public _E5DC Weather;

	[_E065("acceleration")]
	public float Acceleration;

	[_E065("date")]
	public string Date;

	[_E065("time")]
	public string Time;

	public LocationWeatherTime(_E5DC node, float acceleration, string date, string time)
	{
		Weather = node;
		Acceleration = acceleration;
		Date = date;
		Time = time;
	}

	public static LocationWeatherTime CreateDefault()
	{
		return new LocationWeatherTime(_E5DC._E000(), 0f, string.Empty, string.Empty);
	}
}
