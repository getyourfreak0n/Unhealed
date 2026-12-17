using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class TerrainEffects : MonoBehaviour
    {
        [SerializeField] private float _scrollSpeed = 0.1f;

        Terrain _terrain;
        TerrainLayer _layer1;
        TerrainLayer _layer2;
        TerrainLayer _layer3;

        void Awake()
        {
            _terrain = GetComponentInChildren<Terrain>();
            _layer1 = _terrain.terrainData.terrainLayers[0];
            _layer2 = _terrain.terrainData.terrainLayers[1];
            _layer3 = _terrain.terrainData.terrainLayers[2];
        }

        void Update()
        {
            var offset1 = _layer1.tileOffset;
            var offset2 = _layer2.tileOffset;
            var offset3 = _layer3.tileOffset;

            if (offset1.x < 100)
            {
                offset1.x = offset1.x + _scrollSpeed * Time.deltaTime;
            }
            else
            {
                offset1.x = 0;
            }

            if (offset2.y < 100)
            {
                offset2.y = offset2.y + _scrollSpeed * Time.deltaTime;
            }
            else
            {
                offset2.y = 0;
            }

            if (offset3.y < 100)
            {
                offset3.y = offset3.y + _scrollSpeed * Time.deltaTime;
            }
            else
            {
                offset3.y = 0;
            }

            _layer1.tileOffset = offset1;
            _layer2.tileOffset = offset2;
            _layer3.tileOffset = offset3;
        }

        
    }
}
