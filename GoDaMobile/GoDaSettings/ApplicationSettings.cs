using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace GoDaMobile.Settings
{
    public class ApplicationSettings
    {
        private static ApplicationSettings instance = null;

        private Dictionary<string, object> properties;


        /// <summary>
        ///     コンストラクタ
        /// </summary>
        private ApplicationSettings()
        {
            Load();
        }


        public static ApplicationSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ApplicationSettings();
                }
                return instance;
            }
        }



        public void SetValue<T>(T value) where T : class
        {
            properties[typeof(T).FullName] = value as T;
        }


        public T GetValue<T>(T defaultValue = null) where T : class
        {
            if (properties == null)
            {
                return defaultValue;
            }
            if (!properties.ContainsKey(typeof(T).FullName))
            {
                return defaultValue;
            }

            if (properties[typeof(T).FullName] is IDictionary dictionary)
            {
                var obj = Activator.CreateInstance<T>();
                var type = typeof(T);
                foreach (var prop in type.GetProperties())
                {
                    if (dictionary.Contains(prop.Name))
                    {
                        prop.SetValue(obj, dictionary[prop.Name]);
                    }
                }
                return obj as T;
            }

            return properties[typeof(T).FullName] as T;
        }


        public void Clear()
        {
            properties.Clear();
        }


        public void Load()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var file = Path.Combine(path, "settings.json");

            try
            {
                using (var stream = File.Open(file, FileMode.Open))
                {
                    properties = Utf8Json.JsonSerializer.Deserialize<Dictionary<string, object>>(stream);
                    if (properties == null)
                    {
                        properties = new Dictionary<string, object>();
                    }
                }
            }
            catch(Exception)
            {
                properties = new Dictionary<string, object>();
            }
        }

        public void Save()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var file = Path.Combine(path, "settings.json");

            System.Diagnostics.Debug.WriteLine(file);

            using (var stream = File.Create(file))
            {
                Utf8Json.JsonSerializer.Serialize(stream, properties);
            }
        }
    }
}
