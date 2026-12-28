using Game.Battle;
using Game.Levels;
using Game.Serialization;
using Newtonsoft.Json;        // JsonSerializationException
using Newtonsoft.Json.Linq;   // JObject / JTokenType
using NUnit.Framework;

namespace Game.Tests.Serialization
{
    public class GameJsonTests
    {
        // =====================================================================
        // 1. 枚举序列化成字符串
        //    期望：Category = Boss → "category": "Boss"
        // =====================================================================
        [Test]
        public void Enum_Serializes_AsString()
        {
            var machineBeast = new MachineBeastDefinition { Category = MachineBeastCategory.Boss };

            string json = GameJson.Serialize(machineBeast);
            JObject root = JObject.Parse(json);

            Assert.That(root["category"], Is.Not.Null, "category 字段应存在");
            Assert.That(root["category"]!.Type, Is.EqualTo(JTokenType.String),
                "枚举应写成字符串而不是数字");
            Assert.That(root["category"]!.Value<string>(), Is.EqualTo("Boss"));
        }

        // =====================================================================
        // 2. 可空枚举：有值写字符串，null 写 null
        //    期望：WeaknessElement = Fire → "Fire"；ResistanceElement = null → null
        // =====================================================================
        [Test]
        public void NullableEnum_Value_Serializes_AsString()
        {
            var machineBeast = new MachineBeastDefinition
            {
                WeaknessElement = ElementType.Fire,
                ResistanceElement = null
            };

            string json = GameJson.Serialize(machineBeast);
            JObject root = JObject.Parse(json);

            Assert.That(root["weaknessElement"]!.Type, Is.EqualTo(JTokenType.String));
            Assert.That(root["weaknessElement"]!.Value<string>(), Is.EqualTo("Fire"));

            Assert.That(root["resistanceElement"]!.Type, Is.EqualTo(JTokenType.Null),
                "null 的可空枚举应输出 null");
        }

        // =====================================================================
        // 3. ResourceId == null：JSON 显式包含 "resourceId": null，往返后仍为 null
        // =====================================================================
        [Test]
        public void NullResourceId_Serializes_AsExplicitNull_And_RoundTrips()
        {
            var dropOutCome = new DropOutcome { ResourceId = null };

            string json = GameJson.Serialize(dropOutCome);
            JObject root = JObject.Parse(json);

            // 关键点：字段必须“显式”存在，而不是被省略
            Assert.That(root.ContainsKey("resourceId"), Is.True,
                "resourceId 字段应显式出现在 JSON 里（不是省略）");
            Assert.That(root["resourceId"]!.Type, Is.EqualTo(JTokenType.Null));

            var back = GameJson.Deserialize<DropOutcome>(json);
            Assert.That(back.ResourceId, Is.Null, "往返后 ResourceId 仍应为 null");
        }

        // =====================================================================
        // 4. 未知字段：合法 JSON 多加 "phase": "Early" → 抛 JsonSerializationException
        // =====================================================================
        [Test]
        public void UnknownField_ThrowsJsonSerializationException()
        {
            // 注意：这里 json 里还有合法的 category，但多了未知字段 phase
            // 要确保触发的是 MissingMemberHandling.Error 而不是别的
            const string json = "{\"category\":\"Boss\",\"phase\":\"Early\"}";

            Assert.Throws<JsonSerializationException>(
                () => GameJson.Deserialize<LevelContent>(json),
                "遇到未知字段应抛 JsonSerializationException");
        }

        // =====================================================================
        // 5. 非法枚举：未知字符串 或 数字 → 抛异常
        //    期望："category": "Zombie" 或 "category": 0 → 抛异常
        // =====================================================================
        [TestCase("\"Zombie\"", TestName = "非法枚举值_未知字符串")]
        [TestCase("0", TestName = "非法枚举值_数字")]
        public void InvalidEnum_ThrowsException(string categoryValue)
        {
            string json = $"{{\"category\":{categoryValue}}}";

            Assert.Throws<JsonSerializationException>(
                () => GameJson.Deserialize<LevelContent>(json),
                $"非法 category 值 {categoryValue} 应抛异常");
        }

        // =====================================================================
        // 6. LevelContent 往返：序列化 → 反序列化 → 再序列化，两次字符串相等，字段值正确
        // =====================================================================
        [Test]
        public void LevelContent_RoundTrip_PreservesJsonAndValues()
        {


            var original = new MachineBeastDefinition
            {
                Id = "MachineBeast_01",//随便取的
                DisplayName = "ReconMech",//侦查者
                Category = MachineBeastCategory.Normal,
                MaxHp = 50f,
                MoveSpeed = 3.2f,//数值随便填的，正式的要统一管理、调数值
                DefenseDamage = 1f,
                AttackDelay = 2f,
                AttackInterval = 1f,
                XpReward = 10,
                WeaknessElement = ElementType.Physical,
                ResistanceElement = null,
                TraitId = null,
                DropTable = null
            };

            string json1 = GameJson.Serialize(original);
            var back = GameJson.Deserialize<MachineBeastDefinition>(json1);
            string json2 = GameJson.Serialize(back);

            // ① 两次序列化字符串完全一致 —— 保证字段顺序、null 输出、枚举字符串化都稳定
            Assert.That(json2, Is.EqualTo(json1),
                "往返后再次序列化，JSON 字符串应完全一致");

            // ② 字段值正确
            Assert.That(back.Category, Is.EqualTo(original.Category));
            Assert.That(back.WeaknessElement, Is.EqualTo(original.WeaknessElement));
            Assert.That(back.ResistanceElement, Is.EqualTo(original.ResistanceElement));
            Assert.That(back.TraitId, Is.EqualTo(original.TraitId));
            Assert.That(back.DropTable, Is.EqualTo(original.DropTable));
        }

        // =====================================================================
        // 7. 空 JSON：Deserialize<LevelContent>("null") → 抛 JsonSerializationException
        // =====================================================================
        [Test]
        public void Deserialize_NullJson_ThrowsJsonSerializationException()
        {
            Assert.Throws<JsonSerializationException>(
                () => GameJson.Deserialize<LevelContent>("null"),
                "JSON 为 null 时应抛 JsonSerializationException");
        }
    }
}