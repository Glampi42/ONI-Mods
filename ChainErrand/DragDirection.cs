using System;

namespace ChainErrand {
   public enum DragDirection {
      None,
      Up,
      Right,
      Down,
      Left
   }

   /// <summary>
   /// Tracks the first axis of a box drag: the axis along which the selection first grew from the starting cell.
   /// Chain numbers increase along this axis, starting from the side where the drag started.
   /// </summary>
   public class DragDirectionTracker {
      private int originX;
      private int originY;

      public DragDirection Direction { get; private set; }

      public bool IsHorizontal => Direction == DragDirection.Right || Direction == DragDirection.Left;

      public void Start(int x, int y) {
         originX = x;
         originY = y;
         Direction = DragDirection.None;
      }

      /// <summary>
      /// Updates the direction with the cell the cursor is currently in.
      /// </summary>
      /// <param name="x">The x coordinate of the cell</param>
      /// <param name="y">The y coordinate of the cell</param>
      /// <param name="straightLine">True while the selection is restricted to a straight line, which then dictates the axis</param>
      public void Update(int x, int y, bool straightLine = false) {
         int dx = Math.Sign(x - originX);
         int dy = Math.Sign(y - originY);

         if(dx == 0 && dy == 0)
         {
            Direction = DragDirection.None;// back on the starting cell: the axis can be chosen again
            return;
         }

         bool horizontal;
         if(straightLine && (dx == 0 || dy == 0))
         {
            horizontal = dy == 0;
         }
         else if(Direction != DragDirection.None)
         {
            horizontal = IsHorizontal;
         }
         else if(dx != 0 && dy != 0)
         {
            // both axes changed at once; priority is up > right > down > left
            horizontal = dy < 0 && dx > 0;
         }
         else
         {
            horizontal = dx != 0;
         }

         if(horizontal)
         {
            // on the starting column the previous direction is kept
            if(dx != 0)
               Direction = dx > 0 ? DragDirection.Right : DragDirection.Left;
         }
         else if(dy != 0)
         {
            Direction = dy > 0 ? DragDirection.Up : DragDirection.Down;
         }
      }

      /// <summary>
      /// The position of the cell's column or row in the drag direction: 0 is the one the drag started in.
      /// </summary>
      public int LineIndex(int x, int y) {
         switch(Direction)
         {
            case DragDirection.Right:
               return x - originX;
            case DragDirection.Left:
               return originX - x;
            case DragDirection.Up:
               return y - originY;
            case DragDirection.Down:
               return originY - y;
            default:
               return 0;
         }
      }
   }
}
