using System;
using System.Collections.Generic;
using System.Text;

namespace Modul4_103022400048
{
    internal class MesinKopi
    {
        private String state;
        public MesinKopi()
        {
            state = "OFF";
        }

        public void ChangeState(String eventName) {
            switch (state) {
                case "OFF":
                    if (eventName == "POWER_ON")
                    {
                        Console.WriteLine("Mesin PFF berubah menjadi STANDBY");
                        state = "STANDBY";
                    }
                    else
                    {
                        Invalid();
                    }
                    break;

                case "STANDBY":
                    if (eventName == "START_BREW")
                    {
                        Console.WriteLine("Mesin STANDBY berubah menjadi BREWING");
                        state = "BREWING";
                    } else if (eventName == "START_MAINTENANCE") {
                        Console.WriteLine("Mesin STANDBY berubah menjadi MAINTENANCE");
                        state = "MAINTENANCE";
                    } else if (eventName == "POWER_OFF") {
                        Console.WriteLine("Mesin STANDBY berubah menjadi OFF");
                        state = "OFF";
                    } else {
                        Invalid();
                    }
                    break;

                case "BREWING":
                    if (eventName == "FINISH_BREW")
                    {
                        Console.WriteLine("Mesin BREWING berubah menjadi STANDBY");
                        state = "STANDBY";
                    }
                    else
                    {
                        Invalid();
                    }
                    break;

                case "MAINTENANCE":
                    if (eventName == "FINISH_MAINTENANCE")
                    {
                        Console.WriteLine("Mesin MAINTENANCE berubah menjadi STANDBY");
                        state = "STANDBY";
                    }
                    else
                    {
                        Invalid();
                    }
                    break;
            }
        }
        private void Invalid() {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }
}