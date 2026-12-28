using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Levels;
using Game.Validation;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.Levels
{
    public sealed class LevelRepositoryTests
    {
        private LevelRepository _repository;
        private GameRulesConfig _rules;
        private MachineBeastDatabase _beastDb;
        private MachineSquadDatabase _squadDb;
        private CardDatabase _cardDb;
        private ResourceDatabase _resourceDb;

        [SetUp]
        public void SetUp()
        {
            _repository = LevelRepository.LoadFormalFromResources();

            GameRulesConfigAsset rulesAsset = Resources.Load<GameRulesConfigAsset>("Config/GameRulesConfig");
            _beastDb = Resources.Load<MachineBeastDatabase>("Config/MachineBeastDatabase");
            _squadDb = Resources.Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            _cardDb = Resources.Load<CardDatabase>("Config/CardDatabase");
            _resourceDb = Resources.Load<ResourceDatabase>("Config/ResourceDatabase");

            Assert.That(rulesAsset, Is.Not.Null);
            Assert.That(_beastDb, Is.Not.Null);
            Assert.That(_squadDb, Is.Not.Null);
            Assert.That(_cardDb, Is.Not.Null);
            Assert.That(_resourceDb, Is.Not.Null);
            _rules = rulesAsset.Config;
        }

        [Test]
        public void LoadFormalFromResources_LoadsCatalogAndLevel()
        {
            Assert.That(_repository.Catalog.LevelIds, Is.EqualTo(new[] { "LEVEL_001" }));
            Assert.That(_repository.FormalLevelCount, Is.EqualTo(1));
            Assert.That(_repository.TryGetContent("LEVEL_001", out LevelContent content), Is.True);
            Assert.That(content.Id, Is.EqualTo("LEVEL_001"));
            Assert.That(_repository.TryGetRewards("LEVEL_001", out LevelRewardConfig rewards), Is.True);
            Assert.That(rewards.LevelId, Is.EqualTo("LEVEL_001"));
            Assert.That(_repository.TryGetContent("LEVEL_NOT_EXIST", out _), Is.False);
        }

        [Test]
        public void SampleLevel_IsValid()
        {
            foreach (string levelId in _repository.Catalog.LevelIds)
            {
                Assert.That(_repository.TryGetContent(levelId, out LevelContent content), Is.True);
                Assert.That(_repository.TryGetRewards(levelId, out LevelRewardConfig rewards), Is.True);

                IEnumerable<string> otherLevelIds = _repository.Catalog.LevelIds.Where(id => id != levelId);
                LevelValidationContext context = LevelValidationContextFactory.Create(_rules, _beastDb, _squadDb, _cardDb, otherLevelIds);

                ValidationResult contentResult = LevelValidator.Validate(content, context, LevelValidationMode.Formal);
                Assert.That(contentResult.IsValid, Is.True, string.Join("; ", contentResult.Issues.Select(i => i.Code + "@" + i.Path)));

                ValidationResult rewardResult = LevelRewardValidator.Validate(rewards, levelId);
                Assert.That(rewardResult.IsValid, Is.True, string.Join("; ", rewardResult.Issues.Select(i => i.Code + "@" + i.Path)));
            }
        }

        [Test]
        public void ConfiguredEnemyIds_AreUnique()
        {
            List<string> ids = _beastDb.GetMachineBeasts().Select(b => b.Id).ToList();
            List<string> duplicates = ids.GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            Assert.That(duplicates, Is.Empty, "重复的敌人 ID：" + string.Join(", ", duplicates));
        }

        [Test]
        public void ConfiguredEnemyDropTables_AreValid()
        {
            var resourceIds = new HashSet<string>(_resourceDb.Resources.Where(r => r != null).Select(r => r.Id), StringComparer.Ordinal);

            foreach (MachineBeastDefinition beast in _beastDb.GetMachineBeasts())
            {
                ValidationResult result = DropTableValidator.Validate(beast.DropTable, resourceIds, beast.Id + ".dropTable");
                Assert.That(result.IsValid, Is.True,
                    beast.Id + " 掉落表非法：" + string.Join("; ", result.Issues.Select(i => i.Code + "@" + i.Path + " " + i.Message)));
            }
        }
    }
}