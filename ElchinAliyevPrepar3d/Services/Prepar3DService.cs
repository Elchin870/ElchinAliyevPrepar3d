
using System;
using System.Runtime.InteropServices;
using LockheedMartin.Prepar3D.SimConnect;
using ElchinAliyevPrepar3d.Models;

namespace ElchinAliyevPrepar3d.Services
{
    public class Prepar3DService : IDisposable
    {
        private SimConnect _simConnect;

        public const int WM_USER_SIMCONNECT = 0x0402;

        private enum Definitions
        {
            AircraftData
        }

        private enum Requests
        {
            AircraftData
        }

        public event Action<AircraftTelemetry> OnTelemetryReceived;
        public event Action<string> OnStatusChanged;

        public bool IsConnected
        {
            get { return _simConnect != null; }
        }

        public void Connect(IntPtr windowHandle)
        {
            if (_simConnect != null)
                return;

            try
            {
                _simConnect = new SimConnect(
                    "Flight Telemetry Monitor",
                    windowHandle,
                    WM_USER_SIMCONNECT,
                    null,
                    0
                );

                _simConnect.OnRecvOpen += SimConnect_OnRecvOpen;
                _simConnect.OnRecvQuit += SimConnect_OnRecvQuit;
                _simConnect.OnRecvException += SimConnect_OnRecvException;

                _simConnect.OnRecvSimobjectData +=
                    SimConnect_OnRecvSimobjectData;

                OnStatusChanged?.Invoke("Connecting...");
            }
            catch (Exception ex)
            {
                _simConnect = null;

                OnStatusChanged?.Invoke(
                    "Connection failed: " + ex.Message
                );
            }
        }

        private void SimConnect_OnRecvOpen(
            SimConnect sender,
            SIMCONNECT_RECV_OPEN data)
        {
            try
            {
                AddDefinitions();

                OnStatusChanged?.Invoke(
                    "Connected to Prepar3D"
                );
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke(
                    "Definition error: " + ex.Message
                );
            }
        }

        private void AddDefinitions()
        {
            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE ALTITUDE",
                "feet",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "AIRSPEED INDICATED",
                "knots",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE HEADING DEGREES MAGNETIC",
                "degrees",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "VERTICAL SPEED",
                "feet per minute",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE PITCH DEGREES",
                "degrees",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE BANK DEGREES",
                "degrees",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE LATITUDE",
                "degrees",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.AddToDataDefinition(
                Definitions.AircraftData,
                "PLANE LONGITUDE",
                "degrees",
                SIMCONNECT_DATATYPE.FLOAT64,
                0,
                SimConnect.SIMCONNECT_UNUSED
            );

            _simConnect.RegisterDataDefineStruct<AircraftTelemetry>(
                Definitions.AircraftData
            );

            _simConnect.RequestDataOnSimObject(
                Requests.AircraftData,
                Definitions.AircraftData,
                SimConnect.SIMCONNECT_OBJECT_ID_USER,
                SIMCONNECT_PERIOD.SIM_FRAME,
                SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT,
                0,
                0,
                0
            );
        }

        private void SimConnect_OnRecvSimobjectData(
            SimConnect sender,
            SIMCONNECT_RECV_SIMOBJECT_DATA data)
        {
            if (data.dwRequestID != (uint)Requests.AircraftData)
                return;

            AircraftTelemetry telemetry =
                (AircraftTelemetry)data.dwData[0];

            OnTelemetryReceived?.Invoke(telemetry);
        }

        private void SimConnect_OnRecvQuit(
            SimConnect sender,
            SIMCONNECT_RECV data)
        {
            OnStatusChanged?.Invoke(
                "Simulator disconnected"
            );

            Dispose();
        }

        private void SimConnect_OnRecvException(
            SimConnect sender,
            SIMCONNECT_RECV_EXCEPTION data)
        {
            OnStatusChanged?.Invoke(
                "SimConnect exception: " + data.dwException
            );
        }

        public void ProcessMessages()
        {
            if (_simConnect != null)
            {
                _simConnect.ReceiveMessage();
            }
        }

        public void Dispose()
        {
            if (_simConnect != null)
            {
                _simConnect.Dispose();
                _simConnect = null;
            }
        }
    }
}
