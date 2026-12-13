using HarmonyLib;
using Rendering;
using System.Collections.Generic;
using static Rendering.BlockTileRenderer;

namespace ErrandNotifier {
   /// <summary>
   /// This class is responsible for making tiles appear normal color when the NotifierOverlay is on.<br></br>
   /// It works by creating custom RenderInfo for each type of tile which renders them on the masked layer.
   /// </summary>
   public static class OverlayTileRenderer {
      public static Dictionary<KeyValuePair<BuildingDef, RenderInfoLayer>, RenderInfo> overlayRenderInfos = new();

      // NotifierOverlay already tracks visible errands. Count cells so multiple errands in
      // the same chunk share a single draw, even when one of them leaves the view.
      private static readonly Dictionary<(RenderInfo info, int x, int y), int> chunkCounts = new();

      public static void RenderTile(int cell, BuildingDef tileDef, bool isReplacement, SimHashes element) {
         KeyValuePair<BuildingDef, RenderInfoLayer> key = new KeyValuePair<BuildingDef, RenderInfoLayer>(tileDef, GetRenderInfoLayer(isReplacement, element));

         if(!overlayRenderInfos.TryGetValue(key, out RenderInfo renderInfo))
         {
            renderInfo = new RenderInfo(World.Instance.blockTileRenderer, isReplacement ? (int)tileDef.ReplacementLayer : (int)tileDef.TileLayer,
               Main.notifierOverlay.targetLayer, tileDef, element, false);
            overlayRenderInfos.Add(key, renderInfo);
         }
         if(!renderInfo.occupiedCells.ContainsKey(cell))
         {
            renderInfo.AddCell(cell);
            var chunk = GetChunkIdx(cell);
            var chunkKey = (renderInfo, chunk.x, chunk.y);
            chunkCounts.TryGetValue(chunkKey, out int count);
            chunkCounts[chunkKey] = count + 1;
         }
      }

      public static void UnrenderTile(int cell, BuildingDef tileDef, bool isReplacement, SimHashes element) {
         if(!overlayRenderInfos.TryGetValue(new KeyValuePair<BuildingDef, RenderInfoLayer>(tileDef, GetRenderInfoLayer(isReplacement, element)), out RenderInfo renderInfo))
            return;

         if(!renderInfo.occupiedCells.ContainsKey(cell))
            return;

         renderInfo.RemoveCell(cell);
         var chunk = GetChunkIdx(cell);
         var key = (renderInfo, chunk.x, chunk.y);
         if(chunkCounts[key] == 1)
            chunkCounts.Remove(key);
         else
            chunkCounts[key]--;
      }


      public static void FreeResources() {
         chunkCounts.Clear();
         foreach(var renderInfo in overlayRenderInfos.Values)
         {
            if(renderInfo != null)
               renderInfo.FreeResources();
         }
         overlayRenderInfos.Clear();
      }

      [HarmonyPatch(typeof(BlockTileRenderer), "Render")]
      public static class BlockTileRenderer_Render_Patch {
         // Draw once after the tile pass, independently of the game's render layers
         // and its choice of camera bounds (including extended views and captures).
         public static void Postfix(BlockTileRenderer __instance, bool __runOriginal) {
            if(!__runOriginal || chunkCounts.Count == 0 || World.Instance.blockTileRenderer != __instance)
               return;

            foreach(var entry in chunkCounts)
            {
               var (info, x, y) = entry.Key;
               info.Rebuild(__instance, x, y, MeshUtil.vertices, MeshUtil.uvs, MeshUtil.indices, MeshUtil.colours);
               info.Render(x, y);
            }
         }
      }

      [HarmonyPatch(typeof(BlockTileRenderer), "Rebuild")]
      public static class BlockTileRenderer_Rebuild_Patch {
         public static void Postfix(ObjectLayer layer, int cell, BlockTileRenderer __instance) {
            if(World.Instance.blockTileRenderer != __instance)
               return;// just for safety

            foreach(var keyValuePair in overlayRenderInfos)
            {
               if(keyValuePair.Key.Key.TileLayer == layer)
                  keyValuePair.Value.MarkDirty(cell);
            }
         }
      }
   }
}
