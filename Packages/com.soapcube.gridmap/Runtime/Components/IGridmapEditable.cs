/*****************************************************************************
// File Name : IGridmapEditable.cs
// Author : Arcadia Koederitz
// Creation Date : 4/8/2025
// Last Modified : 4/8/2025
//
// Brief Description : Interface for objects that can be edited like a gridmap.
*****************************************************************************/
using UnityEngine;

namespace Gridmap
{
    public interface IGridmapEditable
    {
        void SetTile(GridTileBase tile, Vector3Int cellPos);
        GridTileBase GetTile(Vector3Int cellPos);
        void Bake();
        Vector3 GridToCenteredPosition(Vector3Int gridPos);
        Grid.CellSwizzle Swizzle { get; }
    }
}
