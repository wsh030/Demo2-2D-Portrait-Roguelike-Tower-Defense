using Game.Battle;
using Game.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Game.Tests.Serialization
{
    public sealed class Float2JsonConverterTests
    {
        public sealed class Float2Holder
        {
            public Float2 Value;
        }

        // 测试：Float2 序列化成 [x, y] 两元素数组，而不是带 x/y 字段的对象；
        // 反序列化后两个坐标能正确还原。
        [Test]
        public void Float2_SerializeAndDeserialize_UsesTwoElementArray()
        {
            var original = new Float2Holder
            {
                Value = new Float2(0.5f, 0.3f)
            };

            string json = GameJson.Serialize(original);
            JObject root = JObject.Parse(json);

            Assert.That(root["value"], Is.Not.Null);
            Assert.That(root["value"]!.Type, Is.EqualTo(JTokenType.Array));

            JArray array = (JArray)root["value"]!;
            Assert.That(array.Count, Is.EqualTo(2));
            Assert.That(array[0].Value<float>(), Is.EqualTo(0.5f));
            Assert.That(array[1].Value<float>(), Is.EqualTo(0.3f));

            Float2Holder back = GameJson.Deserialize<Float2Holder>(json);

            Assert.That(back.Value.X, Is.EqualTo(0.5f));
            Assert.That(back.Value.Y, Is.EqualTo(0.3f));
        }

        // 测试：直接把 Float2 作为序列化根对象时，JSON 根就是 [x, y] 数组，
        // 支持负数、整数和小数。
        [Test]
        public void Float2_SerializeAsRoot_WritesCoordinatesInOrder()
        {
            string json = GameJson.Serialize(new Float2(-1.25f, 3f));
            JArray array = JArray.Parse(json);

            Assert.That(array.Count, Is.EqualTo(2));
            Assert.That(array[0].Value<float>(), Is.EqualTo(-1.25f));
            Assert.That(array[1].Value<float>(), Is.EqualTo(3f));
        }

        // 测试：坐标数组不是恰好两个元素时，反序列化抛出 JsonSerializationException。
        [Test]
        public void Float2_DeserializeWithExtraElement_ThrowsJsonSerializationException()
        {
            const string json = "{\"value\":[1,2,3]}";

            Assert.Throws<JsonSerializationException>(
                () => GameJson.Deserialize<Float2Holder>(json));
        }

        // 测试：给 Float2 字段传入非数组 JSON 时，反序列化抛出 JsonSerializationException。
        [Test]
        public void Float2_DeserializeNonArray_ThrowsJsonSerializationException()
        {
            const string json = "{\"value\":\"not-an-array\"}";

            Assert.Throws<JsonSerializationException>(
                () => GameJson.Deserialize<Float2Holder>(json));
        }
    }
}