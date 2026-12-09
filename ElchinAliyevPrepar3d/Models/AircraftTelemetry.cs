using System.Runtime.InteropServices;

namespace ElchinAliyevPrepar3d.Models
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AircraftTelemetry
    {
        public double Altitude;
        public double Airspeed;
        public double Heading;
        public double VerticalSpeed;
        public double Pitch;
        public double Bank;
        public double Latitude;
        public double Longitude;
    }
}