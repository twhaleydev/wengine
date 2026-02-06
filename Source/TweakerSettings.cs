using System.Text.Json;

namespace WEngine_SDL.Source
{
    /// <summary>
    /// Stores runtime tweaker values for persistence.
    /// </summary>
    public class TweakerSettings
    {
        public double Gravity { get; set; }
        public int MovementSpeed { get; set; }
        public int JumpSpeed { get; set; }

        /// <summary>
        /// Saves the settings to a JSON file.
        /// </summary>
        public void SaveToFile(string filePath)
        {
            try
            {
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                
                // Ensure the directory exists
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save tweaker settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads the settings from a JSON file. Returns null if file doesn't exist or loading fails.
        /// </summary>
        public static TweakerSettings? LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<TweakerSettings>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load tweaker settings: {ex.Message}");
                return null;
            }
        }
    }
}
