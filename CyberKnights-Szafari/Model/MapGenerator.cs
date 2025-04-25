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
        private Random _random = new();
        private const float _scale = 0.002F;
        private int _seed;

        public MapGenerator(SafariModel model)
        {
            _model = model;
            _seed = _random.Next(int.MinValue + 10000, int.MaxValue - 10000);

        }

        public void PlaceEntity(int step, double threshold, double chance, float noise, Action<double, double> place)
        {
            for (int i = 100; i < _model.ParkWidth; i += step)
            {
                for (int j = 100; j < _model.ParkHeight; j += step)
                {
                    if (_random.NextDouble() > chance) continue;

                    int displacement = step / 4;
                    float x = i + _random.Next(-displacement, displacement);
                    float y = j + _random.Next(-displacement, displacement);

                    float v = (_perlin.GetValue((x + _seed) * _scale, (y + _seed) * _scale, 0.5F) + 1) / 2 + _random.NextSingle() * noise;

                    if (threshold < v) place(x, y);
                }
            }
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


            PlaceEntity(140, 0.8, 0.6, 0.05F, (x, y) => _model.AddEntity(new Tree(x, y)));
            PlaceEntity(100, 0.75, 0.5, 0.05F, (x, y) => _model.AddEntity(new Bush(x, y)));
            PlaceEntity(85, 0.7, 0.7, 0.07F, (x, y) => _model.AddEntity(new Flower(x, y)));
            PlaceEntity(75, 0.6, 0.7, 0.07F, (x, y) => _model.AddEntity(new Grass(x, y)));
        }
    }
}
