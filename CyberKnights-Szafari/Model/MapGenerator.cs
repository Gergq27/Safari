using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibNoise;
using LibNoise.Primitive;
using System.Diagnostics;
using CyberKnights_Szafari.Entities.Landmarks;
using System.Windows.Controls;

namespace CyberKnights_Szafari.Model
{
    public class MapGenerator
    {
        private SafariModel _model;
        private ImprovedPerlin _perlin = new();
        private ImprovedPerlin _perlin2 = new();
        private Random _random = new();
        private const float _scale = 0.002F;
        private const float _scale2 = 0.002F;
        private int _seed;

        public MapGenerator(SafariModel model)
        {
            _model = model;
            _seed = _random.Next(int.MinValue, int.MaxValue);

        }

        public void GenerateMap()
        {
            // Generate water sources
            for (int i = 0; i < 5; i++)
            {
                int x = _random.Next(100, (int)_model.ParkWidth - 100);
                int y = _random.Next(100, (int)_model.ParkWidth - 100);
                int level = _random.Next(25, 100);
                _model.AddEntity(new Water(x, y, level));
            }


            for (int i = 100; i < _model.ParkWidth; i += 50)
            {
                for (int j = 100; j < _model.ParkHeight; j += 50) {


                    float x = i; // + _random.Next(-30, 30);
                    float y = j; // + _random.Next(-30, 30);


                    float v = (_perlin.GetValue((x + _seed) * _scale, (y + _seed) * _scale, 0.5F) + 1) / 2;
                    Debug.WriteLine($"x: {x}, y: {y}, v: {v}");

                    if (0.55 < v && v <= 0.65) Debug.WriteLineIf(!_model.AddEntity(new Grass(x, y)), "Counldn't place bush");
                    else if (0.65 < v && v <= 0.7) Debug.WriteLineIf(!_model.AddEntity(new Flower(x, y)), "Counldn't place bush");
                    else if (0.7 < v && v <= 0.8) Debug.WriteLineIf(!_model.AddEntity(new Bush(x, y)), "Counldn't place bush");
                    else if (0.8 < v) Debug.WriteLineIf(!_model.AddEntity(new Tree(x, y)), "Counldn't place tree");
                }
            }
        }
    }
}
