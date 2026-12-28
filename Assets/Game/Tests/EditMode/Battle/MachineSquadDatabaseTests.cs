
using Game.Battle;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.Battle
{
    public class MachineSquadDatabaseTests
    {
        private MachineSquadDatabase _database;

        [SetUp]
        public void SetUp()
        {
            _database = Resources.Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            Assert.That(_database, Is.Not.Null, "找不到 MachineSquadDatabase 资产");
        }

        [TestCase("SQUAD_TEST_A")]
        [TestCase("SQUAD_TEST_B")]
        public void TryGetConfig_ExistingId_ReturnsConfig(string squadId)
        {
            bool found = _database.TryGetConfig(squadId, out MachineSquadConfig config);

            Assert.That(found, Is.True);
            Assert.That(config, Is.Not.Null);
            Assert.That(config.SquadId, Is.EqualTo(squadId));
        }

        [Test]
        public void TryGetConfig_UnknownId_ReturnsFalseAndNull()
        {
            bool found = _database.TryGetConfig("SQUAD_NOT_EXIST", out MachineSquadConfig config);

            Assert.That(found, Is.False);
            Assert.That(config, Is.Null);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void TryGetConfig_MissingOrBlankId_ReturnsFalseAndNull(string squadId)
        {
            bool found = _database.TryGetConfig(squadId, out MachineSquadConfig config);

            Assert.That(found, Is.False);
            Assert.That(config, Is.Null);
        }
    }
}
