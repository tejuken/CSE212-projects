 #nullable enable

public class FeatureCollection
{
    public List<Feature> Features { get; set; } = new List<Feature>(); 
}

// Create a single feature in the collection
public class Feature
{
    // Createhe geometry of the feature, which can be a point, line, or polygon
    public Properties Properties { get; set; } = new Properties();
}

// Create the properties of the feature, which can include any additional information about the feature
public class Properties
{
    // Create the name and description of the feature
    public double? Mag { get; set; }
    
    // Create the description of the feature
    public string? Place { get; set; }
}