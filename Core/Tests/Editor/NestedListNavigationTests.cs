using System.Collections.Generic;
using AbstractPixel.Core.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Core.Tests
{
    /// <summary>
    /// A menu with free spatial navigation that holds a scrolling list (a vertical ScrollRect) longer than its view.
    /// The spatial search picks by screen position, and Rows hidden by the scroll mask sit on top of other buttons,
    /// so Down used to skip Rows and jump out of the list. The list must keep its own Row to Row order.
    /// </summary>
    public class NestedListNavigationTests
    {
        private const int ROW_COUNT = 12;
        private const float ROW_HEIGHT = 50.0f;

        private GameObject canvasObject;
        private AutoSpatialNavigation menu;
        private ScrollRect scrollRect;
        private RectTransform viewportRect;
        private Button leftTab;
        private Button selectedTab;
        private Button backButton;
        private readonly List<Button> rows = new List<Button>();

        [SetUp]
        public void BuildMenu()
        {
            canvasObject = new GameObject("Canvas", typeof(Canvas));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(1280.0f, 800.0f);

            GameObject content = NewRect("Content", canvasRect, new Vector2(0.0f, 0.0f), new Vector2(1280.0f, 800.0f));
            menu = content.AddComponent<AutoSpatialNavigation>();

            leftTab = NewButton("Tab Audio", content.transform, new Vector2(-200.0f, 300.0f), new Vector2(150.0f, 50.0f));
            selectedTab = NewButton("Tab Graphics", content.transform, new Vector2(200.0f, 300.0f), new Vector2(150.0f, 50.0f));
            backButton = NewButton("Back", content.transform, new Vector2(-500.0f, -350.0f), new Vector2(150.0f, 50.0f));

            // The view shows about 8 Rows; the list holds 12, so the last 4 sit below the view, over Back's height.
            GameObject viewport = NewRect("Viewport", content.transform, new Vector2(0.0f, 50.0f), new Vector2(600.0f, 400.0f));
            viewport.AddComponent<RectMask2D>();
            viewportRect = viewport.GetComponent<RectTransform>();
            GameObject panel = NewRect("Panel", viewport.transform, Vector2.zero, new Vector2(600.0f, ROW_COUNT * ROW_HEIGHT));
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchoredPosition = new Vector2(0.0f, 200.0f - (ROW_COUNT * ROW_HEIGHT * 0.5f));
            for (int index = 0; index < ROW_COUNT; ++index)
            {
                float y = (ROW_COUNT * ROW_HEIGHT * 0.5f) - (ROW_HEIGHT * 0.5f) - (index * ROW_HEIGHT);
                // Rows sit a little left and right in turn, like a slider Row next to a toggle Row.
                float x = index % 2 == 0 ? -40.0f : 60.0f;
                rows.Add(NewButton("Row " + index, panel.transform, new Vector2(x, y), new Vector2(300.0f, 40.0f)));
            }
            scrollRect = viewport.AddComponent<ScrollRect>();
            scrollRect.viewport = viewportRect;
            scrollRect.content = panelRect;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
        }

        [TearDown]
        public void DestroyMenu()
        {
            Object.DestroyImmediate(canvasObject);
            rows.Clear();
        }

        [Test]
        public void DownWalksEveryRowInOrder()
        {
            menu.BuildNavigation();

            for (int index = 0; index < ROW_COUNT - 1; ++index)
            {
                Assert.AreSame(rows[index + 1], rows[index].navigation.selectOnDown, $"Down from Row {index}");
                Assert.AreSame(rows[index], rows[index + 1].navigation.selectOnUp, $"Up from Row {index + 1}");
            }
        }

        [Test]
        public void ExitsAboveAndBelowTheView()
        {
            menu.BuildNavigation();

            Selectable upExit = rows[0].navigation.selectOnUp;
            Assert.IsTrue(upExit == leftTab || upExit == selectedTab, "Up from the first Row goes to a tab button.");
            Assert.AreSame(backButton, rows[ROW_COUNT - 1].navigation.selectOnDown);
        }

        [Test]
        public void SideMovesStayInsideTheList()
        {
            menu.BuildNavigation();

            Assert.IsNull(rows[3].navigation.selectOnLeft, "A Row's Left is free for its own value.");
            Assert.IsNull(rows[3].navigation.selectOnRight, "A Row's Right is free for its own value.");
        }

        [Test]
        public void SelectingAHiddenRowScrollsItIntoView()
        {
            menu.BuildNavigation();
            Assert.IsFalse(IsInsideView(rows[ROW_COUNT - 1]), "The last Row starts below the view.");

            menu.RevealInScrollList(rows[ROW_COUNT - 1].gameObject);
            Assert.IsTrue(IsInsideView(rows[ROW_COUNT - 1]), "Down to the last Row scrolls it into view.");

            menu.RevealInScrollList(rows[0].gameObject);
            Assert.IsTrue(IsInsideView(rows[0]), "Up to the first Row scrolls back.");
        }

        [Test]
        public void ButtonsOutsideTheListDoNotScroll()
        {
            Vector2 before = scrollRect.content.anchoredPosition;

            menu.RevealInScrollList(backButton.gameObject);

            Assert.AreEqual(before, scrollRect.content.anchoredPosition);
        }

        private bool IsInsideView(Button _row)
        {
            Bounds rowInView = RectTransformUtility.CalculateRelativeRectTransformBounds(viewportRect, _row.transform);
            Rect view = viewportRect.rect;
            return rowInView.max.y <= view.yMax + 0.01f && rowInView.min.y >= view.yMin - 0.01f;
        }

        [Test]
        public void EntersAtListEnds()
        {
            menu.BuildNavigation();

            Assert.AreSame(rows[0], leftTab.navigation.selectOnDown);
            Assert.AreSame(rows[0], selectedTab.navigation.selectOnDown);
            Assert.AreSame(rows[ROW_COUNT - 1], backButton.navigation.selectOnUp);
        }

        private static GameObject NewRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return gameObject;
        }

        private static Button NewButton(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject gameObject = NewRect(name, parent, position, size);
            gameObject.AddComponent<Image>();
            return gameObject.AddComponent<Button>();
        }
    }
}
