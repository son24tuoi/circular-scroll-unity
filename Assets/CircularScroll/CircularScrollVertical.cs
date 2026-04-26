using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace One.CircularScroll
{
    public class CircularScrollVertical : CircularScroll
    {
        public bool IsNextPage => contentRT.localPosition.y > originalSize;

        public bool IsPreviousPage => contentRT.localPosition.y < 0;

        private void Update()
        {
            if (isUpdated)
            {
                scrollRect.velocity = oldVelocity;
                isUpdated = false;
            }

            if (IsNextPage)
            {
                NextPage();
            }

            if (IsPreviousPage)
            {
                PreviousPage();
            }
        }

        private void NextPage()
        {
            pageIndex += 1;

            if (pageIndex > maxPageIndex)
            {
                pageIndex = 0;

                SetYPosition(originalSize - remainder * cellSize);
            }
            else
            {
                OffsetY(-originalSize);
            }

            UpdatePage();
        }

        private void PreviousPage()
        {
            pageIndex -= 1;

            if (pageIndex < 0)
            {
                pageIndex = maxPageIndex;

                SetYPosition(remainder * cellSize);
            }
            else
            {
                OffsetY(originalSize);
            }

            UpdatePage();
        }

        private void SetYPosition(float y)
        {
            Vector3 pos = contentRT.localPosition;
            pos.y = y;
            contentRT.localPosition = pos;
        }

        private void OffsetY(float delta)
        {
            contentRT.localPosition += Vector3.up * delta;
        }

        public override void Init(Action onUpdatePage)
        {
            base.Init(onUpdatePage);

            float itemHeight = items[0].rect.height;
            float spacing = (layoutGroup != null) ? layoutGroup.spacing : 0;

            cellSize = itemHeight + spacing;
            originalSize = items.Length * cellSize;

            int itemsToAdd = Mathf.CeilToInt(scrollRect.viewport.rect.height / cellSize);

            for (int i = 0; i < itemsToAdd; i++)
            {
                RectTransform clone = Instantiate(items[i % items.Length], contentRT);
                clone.SetAsLastSibling();
            }

            UpdatePage();

            SetYPosition(originalSize);
        }
    }
}
