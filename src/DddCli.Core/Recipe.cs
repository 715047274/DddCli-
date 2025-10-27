using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace DddCli.Core
{
    public class Recipe
    {
        public string Name { get; set; } = "";
        public Dictionary<string, string> Frameworks { get; set; }
        public Dictionary<string, List<ProjectDefinition>> Projects { get; set; }
        public Dictionary<string, List<string>> Dependencies { get; set; } 
        
        public static Recipe Load(string recipeFile)
        {
            if (!File.Exists(recipeFile))
                throw new FileNotFoundException($"Recipe file not found: {recipeFile}");

            var json = File.ReadAllText(recipeFile);
            /*
            var recipe = JsonSerializer.Deserialize<Recipe>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            
            if (recipe == null)
                throw new Exception("Failed to parse recipe file.");
            */
            //return recipe;
        }
    }
}