using System;
using System.Collections.Generic;
using System.Text;

namespace Dynamo
{
    public class Settings
    {
        public string DeadlockDirectory { get; set; }

        public string UserDataDirectory { get; set; }

        public string SelectedProfile { get; set; }

        public bool AutoUpdateGameProfile { get; set; }

        public static Settings DefaultSettings()
        {
            return new Settings()
            {
                DeadlockDirectory = "C:\\Program Files (x86)\\Steam\\steamapps\\common\\Deadlock",
                UserDataDirectory = "C:\\Program Files (x86)\\Steam\\userdata\\<YOUR ACCOUNT ID>",
                SelectedProfile = "",
                AutoUpdateGameProfile = true
            };
        }
    }
}
