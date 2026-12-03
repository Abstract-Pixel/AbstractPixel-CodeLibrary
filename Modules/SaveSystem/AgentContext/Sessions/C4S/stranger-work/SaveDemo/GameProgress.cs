using AbstractPixel.SaveSystem;
using UnityEngine;

namespace RollABall
{
    /// <summary>Score and level of the open game profile. Saved in the profile's own file.</summary>
    public class GameProgress : MonoBehaviour
    {
        [Save] private int score;
        [Save] private int level = 1;

        public int Score => score;
        public int Level => level;

        public void AddCoin()
        {
            score++;
        }

        public void CompleteLevel()
        {
            level++;
        }
    }
}
