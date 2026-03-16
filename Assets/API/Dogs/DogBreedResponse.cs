using System;
using System.Collections.Generic;

[System.Serializable]
public class DogBreedsResponse
{
    public DogBreedData[] data;
}

[System.Serializable]
public class DogBreedData
{
    public string id;
    public string type;
    public DogBreedAttributes attributes;
}

[System.Serializable]
public class DogBreedAttributes
{
    public string name;
    public string description;
}

[System.Serializable]
public class DogBreedSingleResponse
{
    public DogBreedData data;
}