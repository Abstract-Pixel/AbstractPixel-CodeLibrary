using System;

namespace AbstractPixel.GameManagement
{
    /// <summary>One input map of the state's input asset and whether the state turns it on or off. Stored by map id, so a renamed map is still found.</summary>
    [Serializable]
    public class InputMapRule
    {
        /// <summary>The name or id of the input map the rule works on.</summary>
        public string MapId;
        /// <summary>For display and as a fallback when the id is not found. Never the only way to find the map.</summary>
        public string MapName;
        /// <summary>Whether the rule turns the map on or off.</summary>
        public InputMapSwitch Switch = InputMapSwitch.On;

        public InputMapRule()
        {
        }

        public InputMapRule(string _mapId, string _mapName, InputMapSwitch _switch)
        {
            MapId = _mapId;
            MapName = _mapName;
            Switch = _switch;
        }
    }
}
