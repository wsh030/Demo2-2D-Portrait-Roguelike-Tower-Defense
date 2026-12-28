

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Globalization;

namespace Game.Serialization
{
    public static class GameJson 
    {
        private static readonly JsonSerializerSettings Settings = CreateSettings();

        //设置——通过反射完成
        private static JsonSerializerSettings CreateSettings()
        {
            return new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Include,
                MissingMemberHandling = MissingMemberHandling.Error,
                Culture = CultureInfo.InvariantCulture,
                Converters =
                {
                    new StringEnumConverter {AllowIntegerValues = false},
                    new Float2JsonConverter()//“对特定类型插手的转换器”
                }

            };
        }
        /*
         * 
对象
  │  JsonConvert.SerializeObject(value, Settings)
  ▼
JsonSerializer（按 Settings 工作）
  │  反射读取 public 字段/属性 → 特殊类型交给 Converter
  ▼
JsonWriter（逐个写 JSON token）
  ▼
JSON 文本
         */
        public static string Serialize<T>(T value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            return JsonConvert.SerializeObject(value, Settings);
        }

        /*
         *
        JSON 文本
          ▼
        JsonReader（逐个读 token：StartObject、PropertyName、String、Integer、StartArray…）
          ▼
        JsonSerializer（创建对象、按名称找字段、赋值）
          │  遇到 Float2 等特殊类型时交给 Converter
          ▼
        对象
         */
        public static T Deserialize<T>(string json) where T : class
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            T result = JsonConvert.DeserializeObject<T>(json, Settings);
            if (result == null)
            {
                throw new JsonSerializationException($"JSON内容为空，不可反序列化为{typeof(T).Name}。");
            }
            return result;
        }
    }
}
