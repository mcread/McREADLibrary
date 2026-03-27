using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    public interface IBiometricDevice 
    {

        void StartDevice();
        void StopDevice();
        void CaptureFingerPrint();
        void CaptureFace();
        void CaptureIris();
        void CaptureSignature();
        void CaptureFingerPrintAndFace();
        void CaptureFingerPrintAndIris();
        void CaptureFingerPrintAndSignature();
        void CaptureFaceAndIris();
        void CaptureFaceAndSignature();
        void CaptureIrisAndSignature();
        void CaptureFingerPrintFaceAndIris();
        void CaptureFingerPrintFaceAndSignature();
        void CaptureFingerPrintIrisAndSignature();
        void CaptureFaceIrisAndSignature();
        void CaptureFingerPrintFaceIrisAndSignature();
        void CaptureFingerPrintAndFaceAndIris();
        void CaptureFingerPrintAndFaceAndSignature();
        void CaptureFingerPrintAndIrisAndSignature();

        #region "Device Control"
        bool ConnectDevice();

        bool DisconnectDevice();




        #endregion "Device Control"

    }

    public interface iBiometric
    {
        object BiometricDevice { get; set; }
        string IP_Address { get; set; }
        int TCPPortNumber { get; set; }

        object DevicePassword { get; set; }
        int DeviceNumber { get; set; }
        bool ConnectDevice();
        bool DisconnectDevice();
        bool EnableDevice();
        bool DisableDevice();
        bool ReadDeviceTime();
        bool SetDeviceTime();
        bool GetTimeLogData();
        bool GetAllTimeLogData();
        bool SetDeviceUserName();
        bool GetDEviceUserName();
        bool EnrollUserToDevice();
        bool GetLastError();
        bool ReadTimeEntries();

        bool RemoteEnrollFace();

        bool RemoteEnrollFingerPrint();

        bool RemoteEnrollPalm();

        bool RemoteEnrollIris();

        bool RemoteEnrollCard();
    }

    public interface IZKTecoDevice
    {
        bool Connect_Net(string ipAddress, int port);
        bool Connect_Com(int comPort, int machineNumber, int baudRate);
        bool Connect_USB(int machineNumber);
        bool Disconnect();
        bool GetDeviceFirmwareVersion(int machineNumber, out string version);
        bool GetDeviceTime(int machineNumber, out DateTime time);
        bool SetDeviceTime(int machineNumber, DateTime time);
    }

    public interface IZKTecoAttendance
    {
        bool ReadGeneralLogData(int machineNumber);
        bool GetGeneralLogData(int machineNumber, out int enrollNumber, out int verifyMode, out int inOutMode, out DateTime timestamp);
        bool ClearGLog(int machineNumber);
    }

    public interface IZKTecoUserManagement
    {
        bool ReadAllUserID(int machineNumber);
        bool GetAllUserInfo(int machineNumber, out int enrollNumber, out string name, out string password, out int privilege, out bool enabled);
        bool SetUserInfo(int machineNumber, int enrollNumber, string name, string password, int privilege, bool enabled);
        bool DeleteUserInfo(int machineNumber, int enrollNumber);
    }

    public interface IZKTecoRealTimeEvents
    {
        bool RegEvent(int machineNumber, int eventMask);
        bool ReadRTLog(int machineNumber);
        bool GetRTLog(int machineNumber);
    }

    public interface IZKTecoFingerprint
    {
        bool GetEnrollData(int machineNumber, int enrollNumber, int fingerIndex, out byte[] templateData);
        bool SetEnrollData(int machineNumber, int enrollNumber, int fingerIndex, byte[] templateData);
        bool DeleteEnrollData(int machineNumber, int enrollNumber, int fingerIndex);
    }

    public interface IZKTecoFaceRecognition
    {
        bool GetUserFace(int machineNumber, int enrollNumber, out byte[] faceTemplate);
        bool SetUserFace(int machineNumber, int enrollNumber, byte[] faceTemplate);
        bool DeleteUserFace(int machineNumber, int enrollNumber);
    }

    public interface IZKTecoAccessControl
    {
        bool GetUserGroup(int machineNumber, int enrollNumber, out int groupNumber);
        bool SetUserGroup(int machineNumber, int enrollNumber, int groupNumber);
        bool GetUnlockGroups(int machineNumber, out int[] groupNumbers);
        bool SetUnlockGroups(int machineNumber, int[] groupNumbers);
    }

    public interface IZKTecoSystemManagement
    {
        bool RestartDevice(int machineNumber);
        bool PowerOffDevice(int machineNumber);
        bool EnableDevice(int machineNumber, bool enable);
        bool GetSerialNumber(int machineNumber, out string serialNumber);
        bool GetSDKVersion(out string sdkVersion);
    }
}
