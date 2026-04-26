using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace One.CircularScroll
{
    public class CircularScrollHorizontal : CircularScroll
    {
        public bool IsNextPage => contentRT.localPosition.x < -originalSize;

        public bool IsPreviousPage => contentRT.localPosition.x > 0;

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

                SetXPosition(remainder * cellSize - originalSize);
            }
            else
            {
                OffsetX(originalSize);
            }

            UpdatePage();
        }

        private void PreviousPage()
        {
            pageIndex -= 1;

            if (pageIndex < 0)
            {
                pageIndex = maxPageIndex;

                SetXPosition(-remainder * cellSize);
            }
            else
            {
                OffsetX(-originalSize);
            }

            UpdatePage();
        }

        private void SetXPosition(float x)
        {
            Vector3 pos = contentRT.localPosition;
            pos.x = x;
            contentRT.localPosition = pos;
        }

        private void OffsetX(float delta)
        {
            contentRT.localPosition += Vector3.right * delta;
        }

        public override void Init(Action onUpdatePage)
        {
            base.Init(onUpdatePage);

            float itemWidth = items[0].rect.width;
            float spacing = (layoutGroup != null) ? layoutGroup.spacing : 0;

            cellSize = itemWidth + spacing;
            originalSize = items.Length * cellSize;

            int itemsToAdd = Mathf.CeilToInt(scrollRect.viewport.rect.width / cellSize);

            for (int i = 0; i < itemsToAdd; i++)
            {
                RectTransform clone = Instantiate(items[i % items.Length], contentRT);
                clone.SetAsLastSibling();
            }

            UpdatePage();

            SetXPosition(-originalSize);
        }
    }
}
