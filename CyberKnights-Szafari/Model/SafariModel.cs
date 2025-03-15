using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System.Windows.Threading;
using CyberKnights_Szafari.Entities.Jeep;
using CyberKnights_Szafari.Entities.Landmarks;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// The whole safari simulation model
    /// </summary>
    public class SafariModel
    {

        #region Fields

        /// <summary>
        /// The roads of the safari park ground.
        /// </summary>
        private List<Road.Road> _roads;

        /// <summary>
        /// The jeeps of the safari.
        /// </summary>
        private List<Jeep> _jeeps = new List<Jeep>();

        /// <summary>
        /// The width of the park ground.
        /// </summary>
        private double _parkWidth;

        /// <summary>
        /// The height of the park ground.
        /// </summary>
        private double _parkHeight;

        /// <summary>
        /// A pályaelemek mérete.
        /// </summary>
        private const double _groundItemHeightAndWidth = 50;

        #endregion

        #region Properties

        /// <summary>
        /// Actual money of the safari. "tőke" property
        /// </summary>
        public int Money { private set; get; }

        /// <summary>
        /// Represents in-game time
        /// </summary>
        public TimeSpan Time { private set; get; }

        /// <summary>
        /// List of all things in the Safari
        /// </summary>
        public List<Entity> Entities { private set; get; }

        /// <summary>
        /// List of Plants in the Safari
        /// </summary>
        public List<Plant> Plants { private set; get; }

        /// <summary>
        /// List of animals in the Safari
        /// </summary>
        public List<Animal> Animals { private set; get; }

        /// <summary>
        /// Safe way to get the roads of the safari park ground.
        /// </summary>
        public List<Road.Road> Roads { get { return new List<Road.Road>(_roads); } }

        public List<Jeep> Jeeps { get { return new List<Jeep>(_jeeps); } }

        /// <summary>
        /// The width of the park ground.
        /// </summary>
        public double ParkWidth { get { return _parkWidth; } }

        /// <summary>
        /// The height of the park ground.
        /// </summary>
        public double ParkHeight { get { return _parkHeight; } }

        /// <summary>
        /// A modell timerje, amely a játék időzítésére szolgál.
        /// </summary>
        private DispatcherTimer _modelTimer = new DispatcherTimer();

        /// <summary>
        /// Az időzítési intervallum.
        /// </summary>
        private const double _timeInterval = (1000.0/60);

        /// <summary>
        /// Megadja a gyorsítás mértékét.
        /// </summary>
        public double GameSpeed { get; private set; } = 1;



        #endregion

        #region Constructors

        public SafariModel(double parkWidth, double parkHeight, int money)
        {
            _roads = new List<Road.Road>();
            _parkWidth = parkWidth;
            _parkHeight = parkHeight;

            Money = money;
            Time = new(0);
            Entities = [];
            Plants = [];
            Animals = [];

            _modelTimer.Interval = TimeSpan.FromMilliseconds(_timeInterval);
            _modelTimer.Tick += ModelTimer_Tick!;
            _modelTimer.Start();
        }

        #endregion

        #region Events

        public event EventHandler? ModelUpdatedEvent;
        public event EventHandler? GameWonEvent;
        public event EventHandler? GameLostEvent;
        public event EventHandler<EntityEventArgs>? EntityCreated;

        #endregion

        #region Private methods

        private void ModelTimer_Tick(object sender, EventArgs e)
        {

            Time += TimeSpan.FromMilliseconds(_timeInterval * GameSpeed );

            //Random time to start jeeps
            if (Time.Seconds % 1 == 0 && _roads.Count>0)
            {
                //Keresünk egy jeepet, amelyik még nem indult el
                foreach (Jeep jeep in Jeeps)
                {
                    if (jeep.State == JeepState.Waiting)
                    {
                        //Beállítjuk az útját random
                        Random random = new Random();
                        jeep.SetRoad(Roads[random.Next(0, Roads.Count)]);
                        break;
                    }
                }
            }
            {
                foreach (Jeep jeep in _jeeps)
                {
                    jeep.StepJeep();
                }
            }
            //Move jeeps
            foreach (Jeep jeep in Jeeps)
            {
                jeep.StepJeep();
            }
            OnModelUpdated();
        }

        public void OnEntityCreated(Entity e)
        {
            EntityCreated?.Invoke(this, new EntityEventArgs(e));
        }

        private void OnModelUpdated()
        {
            ModelUpdatedEvent?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Megnézi, hogy a lehelyezés valid-e.
        /// </summary>
        private bool IsValidPlantPlacement(Double x, Double y, Entity e)
        {
            int r = e.Radius;

            foreach (Plant plant in Plants)
            {
                int r1 = plant.Radius;

                if (Math.Sqrt((plant.X - x) * (plant.X - x) + (plant.Y - y) * (plant.Y - y)) <= r + r1)
                {
                    return false;
                }
            }
            foreach (Road.Road road in Roads)
            {
                foreach (Point point in road.Points)
                {
                    if (Math.Sqrt((point.X - x) * (point.X - x) + (point.Y - y) * (point.Y - y)) <= r)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Megnézi, hogy a vásárlásra van e elég pénzünk.
        /// </summary>
        private bool IsEnoughMoney(Entity e)
        {
            if (e.Price > Money) return false;
            Money -= e.Price; 
            return true;
        }

        #endregion

        #region Public methods



        /// <summary>
        /// Létrehoz egy új entitást a megadott típus alapján.
        /// </summary>
        public void CreateEntity(String? type, Double x, Double y)
        {
            if (type == null) return;
            
            Entity? e = null;
            switch (type)
            {
                case "grass":
                    e = new Grass(x, y); break;
                case "flower":
                    e = new Flower(x, y); break;
                case "bush":
                    e = new Bush(x, y); break;
                case "water":
                    e = new Water(x, y, 100); break;
                case "tree":
                    e = new Tree(x, y); break;
                case "gazelle":
                    e = new Gazelle(x, y); break;
                case "lion":
                    e = new Lion(x, y); break;
                default:
                    Debug.WriteLine("Entity Not Found!: " + type);
                    break;
            }
            if (e == null) return;
            if (!IsValidPlantPlacement(x, y, e)) return;
            if (!IsEnoughMoney(e)) return;
            switch (e)
            {
                case Animal a:
                    Animals.Add(a); break;
                case Plant p:
                    Plants.Add(p); break;
                default: break;
            }
            if (e != null)
            {
                Entities.Add(e);
                OnEntityCreated(e);
            }
        }

        /// <summary>
        /// A model szerint ellenőrzni, hogy az adott út valid -e.
        /// </summary>
        /// <param name="road">A validálni kívánt út</param>
        public bool IsTheRoadValid(Road.Road road)
        {
            //Meg kell nézni, hogy elég hosszú-e egyáltalán
            if(road.Points.Count < 2)
            {
                return false;
            }
            //A kezdete legyen a bejárat közelében, ami a (0,0) pont
            double threshold = _parkHeight / 10;
            if (Math.Sqrt(Math.Pow(road.Points[0].X, 2) + Math.Pow(road.Points[0].Y, 2)) > threshold)
            {
                return false;
            }
            //Az út vége legyen a jobb alsóban
            if(Math.Sqrt(Math.Pow(road.Points[road.Points.Count - 1].X - _parkWidth, 2) + Math.Pow(road.Points[road.Points.Count - 1].Y - _parkHeight, 2)) > threshold)
            {
                return false;
            }
            //Nem metszhet össze semmilyen ground itemmel
            for(int i = 0; i < Entities.Count; i++)
            {
                //Végigmegyünk az út pontjain, és megnézzük, hogy metszik-e az adott park elemet (négyzetesen TODO)
                for (int j = 0; j < road.Points.Count; j++)
                {
                    if (Entities[i].X<= road.Points[j].X && road.Points[j].X <= Entities[i].X + _groundItemHeightAndWidth &&
                        Entities[i].Y <= road.Points[j].Y && road.Points[j].Y <= Entities[i].Y + _groundItemHeightAndWidth)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// Út hozzáadása a parkhoz.
        /// </summary>
        /// <param name="road">A hozzáadni kívánt út.</param>
        public void AddRoad(Road.Road road)
        {
            if (IsTheRoadValid(road))
            {
                List<Point> points = new List<Point>();
                points.Add(new Point(0, 0));
                for(int i = 0; i < road.Points.Count; i++)
                {
                    points.Add(road.Points[i]);
                }
                points.Add(new Point((int)_parkWidth, (int)_parkHeight));
                _roads.Add(new Road.Road(points));
            }
            else
            {
                throw new ArgumentException("The road is not valid.");
            }
            OnModelUpdated();
        }

        public void AddJeep(Jeep jeep)
        {
            _jeeps.Add(jeep);
        }

        #endregion
    }
}
