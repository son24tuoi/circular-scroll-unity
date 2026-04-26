using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace One.CircularScroll.Sample
{
    public class ItemLoader : MonoBehaviour
    {
        [SerializeField] private CircularScroll circularScroll;

        [SerializeField] private List<Item> items;

        private void Start()
        {
            circularScroll.Init(UpdateView);
            circularScroll.TryGetComponentsInContentChildren(ref items);

            UpdateView();
        }

        private void UpdateView()
        {
            int minIndex = circularScroll.MinIndex;

            int currentIndex;

            for (int i = 0; i < items.Count; i++)
            {
                currentIndex = minIndex + i;
                if (currentIndex >= 0 && currentIndex < circularScroll.TotalItems)
                {
                    items[i].SetNumber(currentIndex);
                }
                else
                {
                    if (currentIndex < 0)
                        items[i].SetNumber(circularScroll.TotalItems + currentIndex);
                    else
                        items[i].SetNumber(currentIndex - circularScroll.TotalItems);
                }
            }
        }
    }
}
