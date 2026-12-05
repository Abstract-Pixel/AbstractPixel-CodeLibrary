using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    // Put this on a button that AutoSpatialNavigation links (for example a Back button in a corner).
    // Left and Right from it then only reach a button on the same line. Without it, an empty page lets
    // the search jump diagonally to something far away, such as a tab at the top of the menu.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Selectable))]
    public class StayInLineOnLeftRight : MonoBehaviour
    {
    }
}
