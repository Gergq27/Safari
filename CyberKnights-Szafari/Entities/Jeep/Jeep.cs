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
        public int CarriedVisitorCount { get; private set; } = 0;
        #endregion

        #region Properties
        public JeepState State { get; private set; } = new JeepState();
        #endregion

        #region Constructor
        public Jeep() : base(0, 0, 25)
        {
            State = JeepState.Waiting;
            roadPointId = 0;
            _road = null;
            IsVisible = false;
        }
        #endregion

        #region Public methods
        public void SetRoad(Road.Road road, int visitorCount)
        {
            if (road == null) return;
            _road = road;
            roadPointId = 0;
            State = JeepState.MovingForward;
            CarriedVisitorCount = visitorCount;
        }
        public void StepJeep()
        {
            if (_road == null) return;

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
