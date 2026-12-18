using UnityEngine;

namespace ChainErrand {
   /// <summary>
   /// The arrow in the middle of the dragged area which shows the direction of the chain numbers.
   /// </summary>
   public class DirectionArrow {
      private readonly GameObject arrow;

      public DirectionArrow(GameObject parent) {
         arrow = new GameObject("ChainToolDirectionArrow");
         arrow.SetActive(false);
         arrow.transform.SetParent(parent.transform);

         // the sprite's pivot is its bottom left corner, so it is offset to rotate around its center
         GameObject image = new GameObject("Image");
         image.transform.SetParent(arrow.transform);
         SpriteRenderer renderer = image.AddComponent<SpriteRenderer>();
         renderer.sprite = MYSPRITES.GetSprite("ce_drag_direction");
         renderer.sortingOrder = 1;// above the area visualizer
         Vector2 size = renderer.sprite.bounds.size;
         image.transform.localScale = new Vector3(Grid.CellSizeInMeters / size.x, Grid.CellSizeInMeters / size.y, 1f);
         image.transform.localPosition = new Vector3(-Grid.HalfCellSizeInMeters, -Grid.HalfCellSizeInMeters, 0f);

         arrow.SetLayerRecursively(LayerMask.NameToLayer("UI"));// same layer as the area visualizer
      }

      /// <param name="from">The cell where the drag started</param>
      /// <param name="to">The cell the cursor is in</param>
      /// <param name="direction">The drag direction; nothing is shown if it isn't determined yet</param>
      /// <param name="belowAreaText">Whether the arrow has to make room for the area size in the middle of the area</param>
      public void Show(Vector2I from, Vector2I to, DragDirection direction, bool belowAreaText) {
         float angle;
         switch(direction)
         {
            case DragDirection.Up:
               angle = 0f;
               break;
            case DragDirection.Right:
               angle = -90f;
               break;
            case DragDirection.Down:
               angle = 180f;
               break;
            case DragDirection.Left:
               angle = 90f;
               break;
            default:
               Hide();
               return;
         }

         Vector3 center = new Vector3((from.x + to.x + 1) * 0.5f, (from.y + to.y + 1) * 0.5f, Grid.GetLayerZ(Grid.SceneLayer.FXFront2));
         if(belowAreaText)
         {
            center.y -= Grid.CellSizeInMeters;
         }
         arrow.transform.SetPosition(center);
         arrow.transform.rotation = Quaternion.Euler(0f, 0f, angle);
         arrow.SetActive(true);
      }

      public void Hide() {
         arrow.SetActive(false);
      }
   }
}
