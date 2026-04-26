#### Quick setup guide

1. Attach the `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` script to *GameObject* containing *ScrollRect* (you can place it elsewhere too 😅).

2. Drag the `ScrollRect` and `ContentRT` variables for `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` onto the Inspector window. Set the maximum number of list items to display in `TotalItems` (or set it via code). Other variables displayed in the Inspector will update automatically.

3. Configure the UI items in the list as child objects of the *Content* game object (make sure there are just enough to fill the viewport)

4. Configure `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` using the `Init()` function with a callback function as a parameter to update data. See the sample script `ItemLoader.cs` and the sample scene *Scene_CircularScroll.*

5. Retrieve the list of UI items in *Content* using the `TryGetComponentsInContentChildren()` function. See the sample script `ItemLoader.cs` and the sample scene *Scene_CircularScroll.*


[Doc](https://luong-tho-thanh-son.notion.site/Circular-Scroll-Infinite-Loop-02fcbf2db373838faabb81ec69e8fe7c)