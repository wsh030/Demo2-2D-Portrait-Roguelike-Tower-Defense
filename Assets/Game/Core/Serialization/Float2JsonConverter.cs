
using Game.Battle;
using Newtonsoft.Json;
using System;
using System.Globalization;

namespace Game.Serialization
{
    public sealed class Float2JsonConverter : JsonConverter<Float2>
    {
        //Float2 <===> JSON [x,y]

        public override void WriteJson(JsonWriter writer, Float2 value, JsonSerializer serializer)
        {
            
            writer.WriteStartArray();//[
            writer.WriteValue(value.X);
            writer.WriteValue(value.Y);
            writer.WriteEndArray();//]
            
        }

        public override Float2 ReadJson(JsonReader reader, Type objectType, Float2 existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType != JsonToken.StartArray)
            {
                throw new JsonSerializationException($"Float2 必须是 [x, y] 数组，实际读到 {reader.TokenType}。");
            }
            reader.Read();                         // 从 '[' 移到第 1 个元素
            float x = ReadNumber(reader, "x");

            reader.Read();                         // 从第 1 个元素移到第 2 个
            float y = ReadNumber(reader, "y");

            reader.Read();                         // 从第 2 个元素移到 ']' 或多余元素
            if (reader.TokenType != JsonToken.EndArray)
            {
                throw new JsonSerializationException("Float2 必须且只能包含两个数字。");
            }
            return new Float2(x, y);

        }
        private static float ReadNumber(JsonReader reader, string axis)
        {
            if (reader.TokenType != JsonToken.Integer &&
                reader.TokenType != JsonToken.Float)
            {
                throw new JsonSerializationException(
                    $"Float2 的 {axis} 分量必须是数字，实际读到 {reader.TokenType}。");
            }

            return Convert.ToSingle(reader.Value, CultureInfo.InvariantCulture);
        }

        
    }
}
