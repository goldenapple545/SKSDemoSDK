using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Services.MetricSystem.Serializer
{
    public class SingleLevelSerializer : ISerializer
    {
        private readonly int _decimalPoint;
        private readonly JsonSerializerSettings _serializerSettings;

        public SingleLevelSerializer(int decimalPoint)
        {
            _decimalPoint = decimalPoint;
            _serializerSettings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                FloatFormatHandling = FloatFormatHandling.String,
                FloatParseHandling = FloatParseHandling.Double,
                Converters = new List<JsonConverter> { new FloatFormatConverter(_decimalPoint) }
            };
        }
        
        public Task<string> SerializeAsync<TData>(TData data)
        {
            var jObject = JObject.FromObject(data);
            var flattened = new Dictionary<string, object>();

            FlattenJObject(jObject, flattened, "");
            
            string json = JsonConvert.SerializeObject(flattened, _serializerSettings);
            Debug.Log("Данные после сериализации в один уровень: " + json);
            return Task.FromResult(json);
        }

        public Task<TData> DeserializeAsync<TData>(string json)
        {
            throw new NotImplementedException("Deserialization to original structure is not supported by SingleLevelSerializer");
        }

        private void FlattenJObject(JObject jObject, Dictionary<string, object> result, string prefix)
        {
            foreach (var property in jObject.Properties())
            {
                string key = property.Name;

                if (property.Name == "Настройки пользователя")
                {
                    if (property.Value is JObject settingsObject)
                    {
                        var valueToken = settingsObject["Value"];
                        if (valueToken is JArray settingsArray)
                        {
                            HandleUserSettings(settingsArray, result);
                        }
                    }
                }
                else if (property.Value is JObject nestedObject && nestedObject["Value"] != null)
                {
                    HandleValueObject(nestedObject, result, key);
                }
                else
                {
                    result[key] = FormatFloatingPoint(property.Value);
                }
            }
        }

        private void HandleUserSettings(JArray settingsArray, Dictionary<string, object> result)
        {
            foreach (var item in settingsArray)
            {
                if (item is JObject setting && 
                    setting["Name"] != null && 
                    setting["Value"] != null)
                {
                    result[$"{setting["Name"]}"] = FormatFloatingPoint(setting["Value"]);
                }
            }
        }

        private void HandleValueObject(JObject valueObject, Dictionary<string, object> result, string prefix)
        {
            var valueToken = valueObject["Value"];
            if (valueToken == null) return;

            if (valueToken is JObject nestedValue)
            {
                foreach (var prop in nestedValue.Properties())
                {
                    result[$"{prop.Name}"] = FormatFloatingPoint(prop.Value);
                }
            }
            else
            {
                result[prefix] = FormatFloatingPoint(valueToken);
            }
        }
        
        private object FormatFloatingPoint(JToken token)
        {
            if (token.Type == JTokenType.Float)
            {
                double value = token.Value<double>();
                return Math.Round(value, _decimalPoint); // Округляем до 2 знаков
            }
            return token;
        }
    }
    
    public class FloatFormatConverter : JsonConverter
    {
        private readonly int _decimalPoint;

        public FloatFormatConverter(int decimalPoint)
        {
            _decimalPoint = decimalPoint;
        }
        
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(float) || objectType == typeof(double);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            return reader.Value;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is float f)
            {
                writer.WriteValue(Math.Round(f, _decimalPoint));
            }
            else if (value is double d)
            {
                writer.WriteValue(Math.Round(d, _decimalPoint));
            }
            else
            {
                writer.WriteValue(value);
            }
        }
    }
}