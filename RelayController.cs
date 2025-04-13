using HidLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calls_by_hours
{
    public class RelayController
    {
        private HidDevice _device;

        public RelayController(HidDevice device)
        {
            _device = device;
        }

        public void InitializeRelays(bool open)
        {
            byte[] command = open ? new byte[] { 0x01 } : new byte[] { 0x00 };

            if (_device.IsOpen)
            {
                _device.Write(command);
            }
            else
            {
                _device.OpenDevice();
                _device.Write(command);
            }
        }

        public void OpenRelayForFiveSeconds(int relayIndex)
        {
            if (_device.IsOpen)
            {
                byte[] command = new byte[1];
                command[0] = (byte)(1 << relayIndex); 

                _device.Write(command);

                Thread.Sleep(5000);

                command[0] = 0x00;
                _device.Write(command);
            }
            else
            {
                throw new InvalidOperationException("Устройство не открыто.");
            }
        }

        public void OpenAllRelaysForFiveSeconds()
        {
            if (_device.IsOpen)
            {
                byte[] command = new byte[1];
                command[0] = 0xFF; 

                _device.Write(command);

                Thread.Sleep(5000);

                command[0] = 0x00; 
                _device.Write(command);
            }
            else
            {
                _device.OpenDevice();
                OpenAllRelaysForFiveSeconds(); 
            }
        }
    }
}
