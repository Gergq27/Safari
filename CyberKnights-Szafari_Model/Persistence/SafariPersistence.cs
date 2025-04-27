using CyberKnights_Szafari.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace CyberKnights_Szafari_Model.Persistence
{
    public static class SafariPersistence
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.All,       // típus-információ mentése
            Formatting = Formatting.Indented,              // embernek olvasható formátum
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };

        public static void Save(string filePath, SafariModel model)
        {
            string json = JsonConvert.SerializeObject(model, Settings);
            File.WriteAllText(filePath, json);
        }

        public static SafariModel Load(string filePath, ISafariTimer timer)
        {
            // Beolvassuk a fájlt
            string json = File.ReadAllText(filePath);

            // Deszerializáljuk a modellt
            var model = JsonConvert.DeserializeObject<SafariModel>(json, Settings)!;

            // Mivel a timer nincs benne a JSON-ban, be kell injektálni
            // (feltételezzük, hogy van egy belső konstruktor vagy property)
            typeof(SafariModel)
                .GetField("_modelTimer", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(model, timer);

            return model;
        }
    }

}
