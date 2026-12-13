using System;
using System.Collections.Generic;
using System.Text;
using static FantasyMapGenerator.Form1;

namespace FantasyMapGenerator
{
    public class WorldData
    {
        public int width, height;
        public float[] elevation;    // normalized 0..1
        public float[] moisture;     // normalized 0..1
        public float[] temperature;  // normalized 0..1 (after lapse rate)
        public BiomeType[] biomes;
        public uint seed;
    }
}
