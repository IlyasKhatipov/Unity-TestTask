using System;
using System.Collections.Generic;

[Serializable]
public class DogFactsResponse
{
    public List<DogFactData> data;
}

[Serializable]
public class DogFactData
{
    public DogFactAttributes attributes;
}

[Serializable]
public class DogFactAttributes
{
    public string body;
}