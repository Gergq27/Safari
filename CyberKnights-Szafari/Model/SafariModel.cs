using CyberKnights_Szafari.Model.GroundItem;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// The whole safari simulation model
    /// </summary>
    public class SafariModel
    {

        #region Fields
        /// <summary>
        /// Actual money of the safari. "tőke"
        /// </summary>
        private int _money;
        /// <summary>
        /// The items of the safari park ground.
        /// </summary>
        private List<SafariParkGroundItem> _parkGroundItems;
        /// <summary>
        /// The roads of the safari park ground.
        /// </summary>
        private List<Road.Road> _roads;
        /// <summary>
        /// The width and height of the park ground.
        /// </summary>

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
        public int Money { get { return _money; } }
        /// <summary>
        /// Safe way to get the items of the safari park ground.
        /// </summary>
        public List<SafariParkGroundItem> ParkGroundItems { get { return new List<SafariParkGroundItem>(_parkGroundItems); } }
        /// <summary>
        /// Safe way to get the roads of the safari park ground.
        /// </summary>
        public List<Road.Road> Roads { get { return new List<Road.Road>(_roads); } }
        /// <summary>
        /// The width of the park ground.
        /// </summary>
        public double ParkWidth { get { return _parkWidth; } }
        /// <summary>
        /// The height of the park ground.
        /// </summary>
        public double ParkHeight { get { return _parkHeight; } }
        #endregion

        #region Constructors
        public SafariModel(double parkWidth, double parkHeight, int money)
        {
            _money = money;
            _parkGroundItems = new List<SafariParkGroundItem>();
            _roads = new List<Road.Road>();
            _parkWidth = parkWidth;
            _parkHeight = parkHeight;

            AddBush(200, 200);
            AddFlower1(230, 220);
            AddFlower3(170, 400);
        }
        #endregion

        #region Events
        public event EventHandler? ModelUpdatedEvent;
        public event EventHandler? GameWonEvent;
        public event EventHandler? GameLostEvent;
        #endregion

        #region Private methods
        private void OnModelUpdated()
        {
            ModelUpdatedEvent?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Public methods
        //Methods for adding items to the park ground
        /// <summary>
        /// Add a Bush to the park ground
        /// </summary>
        public void AddBush(double X, double Y)
        {
            _parkGroundItems.Add(new Bush(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add a Flower1 to the park ground
        /// </summary>
        public void AddFlower1(double X, double Y)
        {
            _parkGroundItems.Add(new Flower1(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add a Flower2 to the park ground
        /// </summary>
        public void AddFlower2(double X, double Y)
        {
            _parkGroundItems.Add(new Flower2(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add a Flower3 to the park ground
        /// </summary>
        public void AddFlower3(double X, double Y)
        {
            _parkGroundItems.Add(new Flower3(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add a Grass to the park ground
        /// </summary>
        public void AddGrass(double X, double Y)
        {
            _parkGroundItems.Add(new Grass(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add a Tree to the park ground
        /// </summary>
        public void AddTree(double X, double Y)
        {
            _parkGroundItems.Add(new Tree(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
        }
        /// <summary>
        /// Add Water to the park ground
        /// </summary>
        public void AddWater(double X, double Y)
        {
            _parkGroundItems.Add(new Water(X - _groundItemHeightAndWidth / 2, Y - _groundItemHeightAndWidth / 2, _groundItemHeightAndWidth, _groundItemHeightAndWidth));
            OnModelUpdated();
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
            double threshold = 80;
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
            for(int i = 0; i < _parkGroundItems.Count; i++)
            {
                //Végigmegyünk az út pontjain, és megnézzük, hogy metszik-e az adott park elemet (négyzetesen TODO)
                for (int j = 0; j < road.Points.Count; j++)
                {
                    if (_parkGroundItems[i].X<= road.Points[j].X && road.Points[j].X <= _parkGroundItems[i].X + _groundItemHeightAndWidth &&
                        _parkGroundItems[i].Y <= road.Points[j].Y && road.Points[j].Y <= _parkGroundItems[i].Y + _groundItemHeightAndWidth)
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

        #endregion
    }
}
