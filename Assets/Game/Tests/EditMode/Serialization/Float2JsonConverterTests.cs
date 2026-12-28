

using Game.Battle;
using Game.Serialization;
using Newtonsoft.Json.Linq;
using NUnit.Framework;


namespace Game.Tests.Serialization
{
    public class Float2JsonConverterTests//转换器测试
    {


        [Test]
        public void Float2_Serialize_WritesArray()
        {
            var layout = new BattleLayoutConfig
            {
                DefenseLinePosition = new Float2(0.5f, 0.3f),
                CannonPosition = new Float2(0.5f, 0.1f)
            };

            string json = GameJson.Serialize(layout);
            JObject root = JObject.Parse(json);//解析成 JObject，JSON根节点

            Assert.That(root["defenseLinePosition"]!.Type, Is.EqualTo(JTokenType.Array));
            var back = GameJson.Deserialize<BattleLayoutConfig>(json);
            Assert.That(back.DefenseLinePosition.X, Is.EqualTo(0.5f));
            Assert.That(back.DefenseLinePosition.Y, Is.EqualTo(0.3f));
        }
    }
}
