using System;

[Serializable]
public class WeatherResponse
{
    public Properties properties;
}

[Serializable]
public class Properties
{
    public Period[] periods;
}

[Serializable]
public class Period
{
    public int temperature;
    public string temperatureUnit;
    public string icon;
}