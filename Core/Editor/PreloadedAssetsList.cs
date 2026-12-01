using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Core.Editor
{
    /// <summary>
    /// The list logic behind Player Settings > Preloaded Assets, shared by every module that keeps one settings asset there.
    /// It only builds the new list; the caller reads and writes Player Settings.
    /// </summary>
    public static class PreloadedAssetsList
    {
        /// <summary>
        /// The list without empty entries and without any other asset of type <typeparamref name="TAsset"/>,
        /// with <paramref name="assetToKeep"/> in it once (added at the end when it was missing). Pure.
        /// </summary>
        public static Object[] WithOneAssetOfType<TAsset>(Object[] preloaded, TAsset assetToKeep) where TAsset : Object
        {
            List<Object> kept = new List<Object>();
            if (preloaded != null)
            {
                foreach (Object item in preloaded)
                {
                    bool isEmpty = item == null;
                    bool isOtherAssetOfType = item is TAsset && item != assetToKeep;
                    bool isRepeat = item == assetToKeep && kept.Contains(item);
                    if (isEmpty || isOtherAssetOfType || isRepeat)
                    {
                        continue;
                    }
                    kept.Add(item);
                }
            }
            if (assetToKeep != null && !kept.Contains(assetToKeep))
            {
                kept.Add(assetToKeep);
            }
            return kept.ToArray();
        }

        /// <summary>True when both lists hold the same objects in the same order.</summary>
        public static bool HaveSameAssetsInSameOrder(Object[] first, Object[] second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }
            for (int index = 0; index < first.Length; index++)
            {
                if (first[index] != second[index])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
