using System;
using NUnit.Framework;

namespace AbstractPixel.Core.Tests
{
    [Serializable]
    public class ListItemLabelTests
    {
        [TestCase(0, "Low", "[1] Low")]
        [TestCase(3, "Ultra", "[4] Ultra")]
        [TestCase(1, "", "[2]")]
        [TestCase(1, null, "[2]")]
        public void LabelIsNumberAndName(int _index, string _name, string _expected)
        {
            Assert.AreEqual(_expected, ListItemLabel.Text(_index, _name));
        }

        [TestCase("OptionValues.Array.data[2]", 2)]
        [TestCase("tiers.Array.data[0].Mappings.Array.data[11]", 11)]
        [TestCase("Name", -1)]
        public void IndexComesFromPath(string _path, int _expected)
        {
            Assert.AreEqual(_expected, ListItemLabel.IndexFromPath(_path));
        }

        [TestCase("<OptionValues>k__BackingField.Array.data[2]", "<OptionDisplayNames>k__BackingField", "<OptionDisplayNames>k__BackingField")]
        [TestCase("Settings.Array.data[4].OptionValues.Array.data[0]", "OptionDisplayNames", "Settings.Array.data[4].OptionDisplayNames")]
        public void NamesListSitsBesideTheList(string _path, string _namesField, string _expected)
        {
            Assert.AreEqual(_expected, ListItemLabel.NamesPath(_path, _namesField));
        }
    }
}
