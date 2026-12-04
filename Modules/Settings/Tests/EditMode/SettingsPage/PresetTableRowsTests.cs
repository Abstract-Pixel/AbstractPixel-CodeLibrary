using System;
using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    [Serializable]
    public class PresetTableRowsTests
    {
        [Test]
        public void RowsListEachSettingOnce()
        {
            List<List<string>> tiers = new List<List<string>>
            {
                new List<string> { "Shadows", "Fog" },
                new List<string> { "Fog", "Bloom", "" }
            };

            List<string> rows = PresetTableRows.Rows(tiers);

            CollectionAssert.AreEqual(new[] { "Shadows", "Fog", "Bloom" }, rows);
        }

        [Test]
        public void FindMappingGivesPlace()
        {
            List<string> tier = new List<string> { "Shadows", "Fog" };

            Assert.AreEqual(1, PresetTableRows.FindMapping(tier, "Fog"));
            Assert.AreEqual(-1, PresetTableRows.FindMapping(tier, "Bloom"));
        }

        [Test]
        public void ValueFieldMatchesType()
        {
            Assert.AreEqual("IntValue", PresetTableRows.ValueFieldName(3));
            Assert.AreEqual("FloatValue", PresetTableRows.ValueFieldName(0.5f));
            Assert.AreEqual("BoolValue", PresetTableRows.ValueFieldName(true));
            Assert.AreEqual("StringValue", PresetTableRows.ValueFieldName("High"));
        }

        [Test]
        public void MappingValueRoundTrips()
        {
            SettingOverrideMapping mapping = new SettingOverrideMapping();
            mapping.FloatValue = 0.25f;

            Assert.AreEqual(0.25f, mapping.ValueMatching(1f));
        }
    }
}
