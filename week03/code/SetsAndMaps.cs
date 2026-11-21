using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.CoreUtilities.Extensions;

public static class SetsAndMaps
{
    /// <summary>
    /// The words parameter contains a list of two character 
    /// words (lower case, no duplicates). Using sets, find an O(n) 
    /// solution for returning all symmetric pairs of words.  
    ///
    /// For example, if words was: [am, at, ma, if, fi], we would return :
    ///
    /// ["am & ma", "if & fi"]
    ///
    /// The order of the array does not matter, nor does the order of the specific words in each string in the array.
    /// at would not be returned because ta is not in the list of words.
    ///
    /// As a special case, if the letters are the same (example: 'aa') then
    /// it would not match anything else (remember the assumption above
    /// that there were no duplicates) and therefore should not be returned.
    /// </summary>
    /// <param name="words">An array of 2-character words (lowercase, no duplicates)</param>
    public static string[] FindPairs(string[] words)
    {
        // Create a set to store all the words for O(1) lookups
        HashSet<string> wordSet = new HashSet<string>(words);
        
        // Create a set to store the symmetric pairs to avoid duplicates
        HashSet<string> symmetricPairs = new HashSet<string>();
        
        // Create a list to store the symmetric pairs
        List<string> pairs = new List<string>();

        // Iterate through each word in the input array
        foreach (string word in words)
        {
            // Skip words that are the same character (e.g., "aa")
            if (word[0] == word[1])
            {
                continue;
            }

            // Skip words that have already been processed as part of a symmetric pair
            if (symmetricPairs.Contains(word))
            {
                continue;
            }

            // Create the reversed word
            string reversedWord = new string(new char[] { word[1], word[0] });

            // Check if the reversed word exists in the set
            if (wordSet.Contains(reversedWord))
            {
                // Add the pair string in a consistent order to the result list
                pairs.Add($"{word} & {reversedWord}");

                // Add the pair to the symmetricPairs set to avoid duplicates
                symmetricPairs.Add(word);
                symmetricPairs.Add(reversedWord);
            }
        }
        // Convert the list of pairs to an array and return it
        return pairs.ToArray();
    }

    /// <summary>
    /// Read a census file and summarize the degrees (education)
    /// earned by those contained in the file.  The summary
    /// should be stored in a dictionary where the key is the
    /// degree earned and the value is the number of people that 
    /// have earned that degree. The degree information is in
    /// the 4th column of the file. There is no header row in the
    /// file.
    /// </summary>
    /// <param name="filename">The name of the file to read</param>
    /// <returns>fixed array of divisors</returns>
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();
        foreach (var line in File.ReadLines(filename))
        {
            // Split the line into fields using comma as the delimiter
            var fields = line.Split(",");
            // Trim whitespace from the degree field
            string degree = fields[3].Trim(); 
            
            // Assuming the degree is in the 4th column
            if (degrees.ContainsKey(degree))
            {
                // Increase the count for this degree
                degrees[degree]++;
            }
            else
            {
                // Initialize the count for this degree to 1
                degrees[degree] = 1;
            }
        }
        // Return the dictionary containing the degree summary
        return degrees;
    }

    /// <summary>
    /// Determine if 'word1' and 'word2' are anagrams.  An anagram
    /// is when the same letters in a word are re-organized into a 
    /// new word.  A dictionary is used to solve the problem.
    /// 
    /// Examples:
    /// is_anagram("CAT","ACT") would return true
    /// is_anagram("DOG","GOOD") would return false because GOOD has 2 O's
    /// 
    /// Important Note: When determining if two words are anagrams, you
    /// should ignore any spaces.  You should also ignore cases.  For 
    /// example, 'Ab' and 'Ba' should be considered anagrams
    /// 
    /// Reminder: You can access a letter by index in a string by 
    /// using the [] notation.
    /// </summary>
    public static bool IsAnagram(string word1, string word2)
    {
        // Create a dictionary to count the occurrences of each letter in word1
        var letterCounts = new Dictionary<char, int>();
        // Iterate through each letter in word1, ignoring whitespace and case
        foreach (char letter in word1)
        {
            // Skip whitespace characters
            if (char.IsWhiteSpace(letter))
            
                // Skip whitespace characters
                continue;
        
            // Normalize the letter to uppercase for consistent counting
            char normalizedLetter = char.ToUpperInvariant(letter);

            // Increase the count for this letter in the dictionary
            if (letterCounts.ContainsKey(normalizedLetter))
            {
                // If the letter is already in the dictionary, increase its count
                letterCounts[normalizedLetter]++;
            }
            else
            {
                // If the letter is not in the dictionary, initialize its count to 1 
                letterCounts[normalizedLetter] = 1;
            }
        }
        
        // Iterate through each letter in word2, ignoring whitespace and case
        foreach (char letter in word2)
        {
            // Skip whitespace characters
            if (char.IsWhiteSpace(letter))

                // If the letter is a whitespace character, skip it and continue to the next iteration
                continue;
            
            // Normalize the letter to uppercase for consistent counting
            char normalizedLetter = char.ToUpperInvariant(letter);

            // Check if the letter exists in the dictionary
            if (!letterCounts.ContainsKey(normalizedLetter))

                // If the letter is not found in the dictionary, return false and not an anagram
                return false;

            // Decrease the count for this letter in the dictionary
            letterCounts[normalizedLetter]--;

            // If the count for this letter becomes negative, return false and not an anagram
            if (letterCounts[normalizedLetter] < 0)
        
                // If the count for this letter is negative, it means word2 has more occurrences 
                // of this letter than word1, so they are not anagrams
                return false;
        }
        
        // After processing all letters in word2, check if all counts in the dictionary are zero
        return letterCounts.Values.All(count => count == 0);
    }

    /// <summary>
    /// This function will read JSON (Javascript Object Notation) data from the 
    /// United States Geological Service (USGS) consisting of earthquake data.
    /// The data will include all earthquakes in the current day.
    /// 
    /// JSON data is organized into a dictionary. After reading the data using
    /// the built-in HTTP client library, this function will return a list of all
    /// earthquake locations ('place' attribute) and magnitudes ('mag' attribute).
    /// Additional information about the format of the JSON data can be found 
    /// at this website:  
    /// 
    /// https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php
    /// 
    /// </summary>
    public static string[] EarthquakeDailySummary()
    {
        const string uri = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";
        using var client = new HttpClient();
        using var getRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
        using var jsonStream = client.Send(getRequestMessage).Content.ReadAsStream();
        using var reader = new StreamReader(jsonStream);
        var json = reader.ReadToEnd();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var featureCollection = JsonSerializer.Deserialize<FeatureCollection>(json, options);

        // 1. Add code in FeatureCollection.cs to describe the JSON using classes and properties
        // on those classes so that the call to Deserialize above works properly
        var summaries = new List<string>();

        // 2. Add code below to create a string out for each place an earthquake happened today and its magnitude
        if (featureCollection?.Features == null)
        {
            return summaries.ToArray();
        }

        foreach (var feature in featureCollection.Features)
        {
            if (feature?.Properties?.Place == null || feature.Properties.Mag == null)
            {
                continue;
            }

            summaries.Add($"{feature.Properties.Place} - Mag {feature.Properties.Mag.Value}");
        }
        
        // 3. Return an array of these string descriptions.
        return summaries.ToArray();
    }
}