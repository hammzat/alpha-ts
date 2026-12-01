using System;

[Serializable]
public class TOD_Parameters
{
	public TOD_CycleParameters Cycle;

	public TOD_WorldParameters World;

	public TOD_AtmosphereParameters Atmosphere;

	public TOD_DayParameters Day;

	public TOD_NightParameters Night;

	public TOD_SunParameters Sun;

	public TOD_MoonParameters Moon;

	public TOD_LightParameters Light;

	public TOD_StarParameters Stars;

	public TOD_CloudParameters Clouds;

	public TOD_FogParameters Fog;

	public TOD_AmbientParameters Ambient;

	public TOD_ReflectionParameters Reflection;

	public TOD_Parameters()
	{
	}

	public TOD_Parameters(TOD_Sky _E000)
	{
		Cycle = _E000.Cycle;
		World = _E000.World;
		Atmosphere = _E000.Atmosphere;
		Day = _E000.Day;
		Night = _E000.Night;
		Sun = _E000.Sun;
		Moon = _E000.Moon;
		Light = _E000.Light;
		Stars = _E000.Stars;
		Clouds = _E000.Clouds;
		Fog = _E000.Fog;
		Ambient = _E000.Ambient;
		Reflection = _E000.Reflection;
	}

	public void _E000(TOD_Sky _E000)
	{
		_E000.Cycle = Cycle;
		_E000.World = World;
		_E000.Atmosphere = Atmosphere;
		_E000.Day = Day;
		_E000.Night = Night;
		_E000.Sun = Sun;
		_E000.Moon = Moon;
		_E000.Light = Light;
		_E000.Stars = Stars;
		_E000.Clouds = Clouds;
		_E000.Fog = Fog;
		_E000.Ambient = Ambient;
		_E000.Reflection = Reflection;
	}
}
