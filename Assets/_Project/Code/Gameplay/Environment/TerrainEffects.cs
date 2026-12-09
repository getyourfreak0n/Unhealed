using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class TerrainEffects : MonoBehaviour
    {
        TerrainLayer _layer;
        Terrain _terrain;

        void Awake()
        {
            _terrain = GetComponentInChildren<Terrain>();
            _layer = _terrain.terrainData.terrainLayers[0];
        }

        void Update()
        {
            var offset = _layer.tileOffset;

            if (offset.x < 100)
            {
                offset.x = offset.x + 10f * Time.deltaTime;
            }
            else
            {
                offset.x = 0;
            }

            _layer.tileOffset = offset;
        }

        
    }
}
