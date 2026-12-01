using System;
using UnityEngine;

namespace AbstractPixel.GameManagement.Samples
{
    /// <summary>Sample 01: a tiny health value. It raises Died once when health reaches zero.</summary>
    public class MinimalGameHealth : MonoBehaviour
    {
        [SerializeField] private int health = 3;

        public event Action Died;

        public void TakeHit()
        {
            health--;
            if (health == 0)
            {
                Died?.Invoke();
            }
        }
    }
}
