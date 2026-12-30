using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Levels;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Game.Tests.Battle
{
    public sealed class CardPoolTests
    {
        private static CardDefinition CreateCard(string id)
        {
            return new CardDefinition
            {
                Id = id,
                DisplayName = id
            };
        }

        private static CardPool CreatePool(params string[] ids)
        {
            var cards = ids.Select(CreateCard).ToList();
            return new CardPool(cards);
        }

        // 测试：抽三张卡时返回三张，数量正确、ID 互不重复，并且都来自原卡池。
        [Test]
        public void Draw_ThreeCards_ReturnsThreeDistinctCardsFromPool()
        {
            CardPool pool = CreatePool(
                "CARD_A", "CARD_B", "CARD_C", "CARD_D", "CARD_E");

            List<CardDefinition> drawn = pool.Draw(3, new Random(42));

            Assert.That(drawn.Count, Is.EqualTo(3));
            Assert.That(drawn.Select(card => card.Id).Distinct().Count(), Is.EqualTo(3));

            var allowedIds = new HashSet<string>(pool.Cards.Select(card => card.Id));
            Assert.That(drawn.All(card => allowedIds.Contains(card.Id)), Is.True);
        }

        // 测试：外部在构造后修改原始列表，不会影响 CardPool 内部的卡牌集合。
        [Test]
        public void Constructor_CopiesInputList_ExternalChangesDoNotAffectPool()
        {
            var source = new List<CardDefinition>
            {
                CreateCard("CARD_A"),
                CreateCard("CARD_B"),
                CreateCard("CARD_C")
            };

            var pool = new CardPool(source);
            source.Clear();

            Assert.That(pool.Cards.Count, Is.EqualTo(3));
            Assert.That(pool.Cards.Select(card => card.Id).ToArray(),
                Is.EqualTo(new[] { "CARD_A", "CARD_B", "CARD_C" }));
        }

        // 测试：请求数量超过卡池大小时抛出 ArgumentOutOfRangeException。
        [Test]
        public void Draw_MoreCardsThanPoolContains_ThrowsArgumentOutOfRangeException()
        {
            CardPool pool = CreatePool("CARD_A", "CARD_B", "CARD_C");

            Assert.Throws<ArgumentOutOfRangeException>(
                () => pool.Draw(4, new Random(1)));
        }

        // 测试：使用真实关卡和真实 CardDatabase 能把 LEVEL_001 的 8 张卡全部解析出来，ID 与关卡池顺序一致且无重复。
        [Test]
        public void BuildCardPool_Level001_ResolvesEightUniqueConfiguredCards()
        {
            LevelRepository repository = LevelRepository.LoadFormalFromResources();

            MachineSquadDatabase squadDb =
                Resources.Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            MachineBeastDatabase beastDb =
                Resources.Load<MachineBeastDatabase>("Config/MachineBeastDatabase");
            CardDatabase cardDb =
                Resources.Load<CardDatabase>("Config/CardDatabase");

            Assert.That(squadDb, Is.Not.Null);
            Assert.That(beastDb, Is.Not.Null);
            Assert.That(cardDb, Is.Not.Null);

            Assert.That(repository.TryGetContent("LEVEL_001", out LevelContent content), Is.True);

            var builder = new BattleSetupBuilder(squadDb, beastDb, cardDb);
            CardPool pool = builder.BuildCardPool(content);

            Assert.That(pool.Cards.Count, Is.EqualTo(8));
            Assert.That(
                pool.Cards.Select(card => card.Id).ToArray(),
                Is.EqualTo(content.CardPool.ToArray()));
            Assert.That(
                pool.Cards.Select(card => card.Id).Distinct().Count(),
                Is.EqualTo(8));
        }
    }
}