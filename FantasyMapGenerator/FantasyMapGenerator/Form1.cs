using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing.Imaging;
using System.Text;
using Tedd.FastNoise;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FantasyMapGenerator
{
    public partial class Form1 : Form
    {
        Point mapTopLeft = new Point(171, 64);
        Bitmap terrainBitmap;
        float[] vals;
        const float LAPSE_STRENGHT = 0.01f;

        public enum BiomeType
        {
            Ocean, ShallowWater, Beach, Desert, Grassland, Forest,
            Rainforest, Savanna, Tundra, Snow, Mountain, SnowMountain
        }

        public Form1()
        {
            InitializeComponent();
            Init();
            this.DoubleBuffered = true;
            GenerateTerrain(0, 256, 256, NoiseType.OpenSimplex2, FractalType.FBm, 5, 0.005f, 2f);
        }

        void Init()
        {
            comboBox1.DataSource = Enum.GetValues(typeof(NoiseType));
            comboBox1.SelectedItem = NoiseType.OpenSimplex2;
            comboBox2.DataSource = Enum.GetValues(typeof(FractalType));
            comboBox2.SelectedItem = FractalType.FBm;
        }

        uint StringToSeed(string str) //uses FNV-1a
        {
            uint hash = 2166136261;

            foreach (char c in str)
            {
                hash ^= c;
                hash *= 16777619;
            }

            return hash;
        }

        void GenerateTerrain(uint seed, int width, int height, NoiseType noisetype, FractalType fractaltype, int octaves, float freq, float lacu)
        {
            //used for all
            var region = new GridRegion2D(
                0, 0,
                width, height,
                Step: 1f
            );
            //temperature and humidity maps, separated from the heightmap but they're practically the same thing.
            //----
            float[] temperatureRaw = new float[width * height];
            float[] moistureRaw = new float[width * height];
            uint temperatureSeed = seed ^ 0x12345678; //arbitrary constant, the second thing
            uint moistureSeed = seed ^ 0x9E3779B9;
            var temperatureNoise = new NoiseGenerator((int)temperatureSeed)
            {
                NoiseType = noisetype,
                FractalType = fractaltype,
                Octaves = octaves,
                Frequency = freq,
                Lacunarity = lacu
            };
            var moistureNoise = new NoiseGenerator((int)moistureSeed)
            {
                NoiseType = noisetype,
                FractalType = fractaltype,
                Octaves = octaves,
                Frequency = freq,
                Lacunarity = lacu
            };
            temperatureNoise.Fill(temperatureRaw, region);
            moistureNoise.Fill(moistureRaw, region);
            temperatureRaw = Normalize(width, height, temperatureRaw);
            moistureRaw = Normalize(width, height, moistureRaw);
            //----
            var noise = new NoiseGenerator((int)seed)
            {
                NoiseType = noisetype,
                FractalType = fractaltype,
                Octaves = octaves, //increase does better terrain but more computation, diminishing returns after 9
                Frequency = freq, //
                Lacunarity = lacu //determines frequency increase between octaves, for example:lanc=2 means freq goes from 10 to 20 then to 40 etc
            };

            float[] values = new float[width * height];

            noise.Fill(values, region);

            values = Normalize(width, height, values);

            temperatureRaw = TempLapse(width, height, temperatureRaw, values);

            vals = values;
            GenerateBitmap(width, height, vals, temperatureRaw, moistureRaw);
        }

        float[] Normalize(int width, int height, float[] values)
        {
            float[] elevation = new float[width * height];
            float min = values.Min();
            float max = values.Max();
            for (int i = 0; i < values.Length; i++)
            {
                elevation[i] = (values[i] - min) / (max - min);
            }
            return elevation;
        }

        void GenerateBitmap(int width, int height,
                    float[] elevation,
                    float[] temperature,
                    float[] moisture)
        {
            terrainBitmap?.Dispose();
            terrainBitmap = new Bitmap(width, height);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int i = x + width * y;

                    BiomeType biome = GetBiome(
                        elevation[i],
                        temperature[i],
                        moisture[i]
                    );

                    terrainBitmap.SetPixel(x, y, GetBiomeColor(biome));
                }
            }
        }

        BiomeType GetBiome(float elev, float temp, float moist)
        {
            if (elev < 0.35f) return BiomeType.Ocean;
            if (elev < 0.40f) return BiomeType.ShallowWater;
            if (elev < 0.44f) return BiomeType.Beach;
            if (elev > 0.85f) return BiomeType.SnowMountain;
            if (elev > 0.75f) return BiomeType.Mountain;
            if (temp < 0.20f) return BiomeType.Snow;
            if (temp < 0.35f) return BiomeType.Tundra;
            if (temp < 0.70f)
            {
                if (moist < 0.30f) return BiomeType.Grassland;
                if (moist < 0.65f) return BiomeType.Forest;

                return BiomeType.Rainforest;
            }
            if (moist < 0.25f) return BiomeType.Desert;
            if (moist < 0.55f) return BiomeType.Savanna;
            return BiomeType.Rainforest;
        }

        Color GetBiomeColor(BiomeType biome)
        {
            return biome switch
            {
                BiomeType.Ocean => Color.DarkBlue,
                BiomeType.ShallowWater => Color.Blue,
                BiomeType.Beach => Color.Khaki,
                BiomeType.Desert => Color.SandyBrown,
                BiomeType.Grassland => Color.LightGreen,
                BiomeType.Forest => Color.ForestGreen,
                BiomeType.Rainforest => Color.DarkGreen,
                BiomeType.Savanna => Color.Goldenrod,
                BiomeType.Tundra => Color.DarkKhaki,
                BiomeType.Snow => Color.GhostWhite,
                BiomeType.Mountain => Color.Gray,
                BiomeType.SnowMountain => Color.White,
                _ => Color.Magenta
            };
        }

        float[] TempLapse(int width, int height, float[] values, float[] elev)
        {
            float[] refinedTemp = new float[width * height];

            for (int i = 0; i < values.Length; i++)
            {
                refinedTemp[i] = Math.Clamp(
                    values[i] - (elev[i] * LAPSE_STRENGHT),
                    0f,
                    1f
                );
            }

            return refinedTemp;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Paint_1(object sender, PaintEventArgs e)
        {
            if (terrainBitmap == null) return;

            e.Graphics.InterpolationMode =
                System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;

            e.Graphics.DrawImage(terrainBitmap, mapTopLeft.X, mapTopLeft.Y);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            uint seed = StringToSeed(seedTextBox.Text);
            label2.Text = "Hash: " + seed.ToString();
            if (int.TryParse((octavesTextBox.Text), out int octaves)) { }
            ;
            if (float.TryParse((freqTextBox.Text), out float freq)) { }
            ;
            if (float.TryParse((lacuTextBox.Text), out float lacu)) { }
            ;
            if (int.TryParse((widthBox.Text), out int width)) { }
            ;
            if (int.TryParse((heightBox.Text), out int height)) { }
            ;
            GenerateTerrain(seed, width, height, (NoiseType)comboBox1.SelectedItem, (FractalType)comboBox2.SelectedItem, octaves, freq, lacu);
            Refresh();

            Debug.WriteLine(seed.ToString());
            Debug.WriteLine(vals.Min());
            Debug.WriteLine(vals.Max());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Save fantasy map";
            saveFileDialog.Filter = "PNG Image|*.png";
            saveFileDialog.ShowDialog();
            if (saveFileDialog.FileName != "")
            {
                terrainBitmap.Save($"{saveFileDialog.FileName}", ImageFormat.Png);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}

