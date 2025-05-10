using CyberKnights_Szafari.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace CyberKnights_Szafari_Model.Persistence
{
    public static class SafariPersistence
    {
        private static readonly JsonSerializerSettings BaseSettings = new()
        {
            TypeNameHandling = TypeNameHandling.All,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects,    // ← ez kell a $id/$ref-nek
            ReferenceLoopHandling = ReferenceLoopHandling.Serialize,      // ← körkörös hivatkozások serializálása
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            Formatting = Formatting.Indented
        };

        public static void Save(string filePath, SafariModel model)
        {
            string json = JsonConvert.SerializeObject(model, BaseSettings);
            File.WriteAllText(filePath, json);
        }

        public static SafariModel Load(string filePath, ISafariTimer timer)
        {
            // 1) a beállítások klónozása, kiegészítve a StreamingContext-tel
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = BaseSettings.TypeNameHandling,
                PreserveReferencesHandling = BaseSettings.PreserveReferencesHandling,
                ConstructorHandling = BaseSettings.ConstructorHandling,
                Formatting = BaseSettings.Formatting,
                ReferenceLoopHandling = BaseSettings.ReferenceLoopHandling,

                // a timer-példányt átadjuk a modellnek a StreamingContextben
                Context = new StreamingContext(StreamingContextStates.Other, timer)
            };

            // 2) JSON → objektumgráf
            var json = File.ReadAllText(filePath);
            var model = JsonConvert.DeserializeObject<SafariModel>(json, settings)!;

            // 3) A SafariModel.OnDeserialized() már gondoskodik
            //    a timer feliratkozásról + a gyerekek ReAttach-éről,
            //    így itt nincs több dolgunk.
            return model;
        }
    }
}
