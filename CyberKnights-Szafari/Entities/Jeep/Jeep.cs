using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Road;

namespace CyberKnights_Szafari.Entities.Jeep
{
    public class Jeep : Entity
    {
        #region Fields
        private int roadPointId;
        private Road.Road? _road;
        private int _speed = 2; //Minden hányadik lépésben lépjen a jeep
        private int _stepCounter = 0; //Lépések számlálója
        #endregion

        #region Properties
        public JeepState State { get; private set; } = new JeepState();
        #endregion

        #region Constructor
        public Jeep() : base(50, 50, 25)
        {
            State = JeepState.Waiting;
            roadPointId = 0;
        }
        #endregion

        #region Public methods
        public void SetRoad(Road.Road road)
        {
            _road = road;
            roadPointId = 0;
            State = JeepState.MovingForward;
        }
        public void StepJeep()
        {
            if (_road == null) return;
            if (_stepCounter < _speed)
            {
                _stepCounter++;
                return;
            }
            _stepCounter = 0;

            ///DEGUB
            //Debug.WriteLine("Jeep" + roadPointId + " " + X + " " + Y );

            //Előre megyünk
            if (State == JeepState.MovingForward && roadPointId < _road.Points.Count)
            {
                //Beállítjuk a következő pontot
                X = _road.Points[roadPointId].X;
                Y = _road.Points[roadPointId].Y;
                roadPointId++;
                if(roadPointId == _road.Points.Count-1)
                {
                    State = JeepState.MovingBackward;

                }
            }
            //Visszafelé megyünk
            else if (State == JeepState.MovingBackward && roadPointId > 0)
            {
                //Beállítjuk a következő pontot
                X = _road.Points[roadPointId].X;
                Y = _road.Points[roadPointId].Y;
                roadPointId--;
            }
            else
            {
                State = JeepState.Waiting;
                _road = null;
                roadPointId = 0;
            }
        }
        #endregion
    }
}
