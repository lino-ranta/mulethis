/* Plugin created by lino 2010 */

using System;
using System.IO;
using System.Xml.Serialization;

namespace MuleThis
{
    public partial class PluginCore
    {
        public PluginSettings pluginSettings;

        private void loadSettings()
        {
            pluginSettings = PluginSettings.load(settingsFile, errorLogFile);
            initSettings();
        }

        private void saveSettings()
        {
            pluginSettings.save(settingsFile, errorLogFile);
        }

        private void initSettings()
        {
            /* INITIALISE THE STATE OF VIEW ELEMENTS HERE */
            fromMainOnlyChk.Checked = pluginSettings.fromMainOnlyChk;
            weaponUntinkedOnlyChk.Checked = pluginSettings.weaponUntinkedOnlyChk;
            armorUntinkedOnlyChk.Checked = pluginSettings.armorUntinkedOnlyChk;
            accsUntinkedOnlyChk.Checked = pluginSettings.accsUntinkedOnlyChk;
        }
    }

    public class PluginSettings
    {
        /* ADD PUBLIC PROPERTIES FOR PERSISTABLE SETTINGS HERE */
        public bool fromMainOnlyChk;
        public bool weaponUntinkedOnlyChk;
        public bool armorUntinkedOnlyChk;
        public bool accsUntinkedOnlyChk;

        public bool moveItemsInscribedBySelf = false;

        public PluginSettings()
        {
            fromMainOnlyChk = true;
            weaponUntinkedOnlyChk = true;
            armorUntinkedOnlyChk = true;
            accsUntinkedOnlyChk = true;

            moveItemsInscribedBySelf = false;
        }

        public static PluginSettings load(string file, string errorLogFile)
        {
            try
            {
                if (File.Exists(file))
                {
                    using (FileStream myFileStream = new FileStream(file, FileMode.Open))
                    {
                        XmlSerializer mySerializer = new XmlSerializer(typeof(PluginSettings));
                        PluginSettings mySettings = (PluginSettings)mySerializer.Deserialize(myFileStream);
                        myFileStream.Close();
                        return mySettings;
                    }

                }

            }
            catch (Exception ex)
            {
                ErrorLogging.LogError(errorLogFile, ex);
            }
            return new PluginSettings();
        }

        public void save(string file, string errorLogFile)
        {
            try
            {
                using (StreamWriter myWriter = new StreamWriter(file))
                {
                    XmlSerializer mySerializer = new XmlSerializer(typeof(PluginSettings));
                    myWriter.AutoFlush = true;
                    mySerializer.Serialize(myWriter, this);
                    myWriter.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLogging.LogError(errorLogFile, ex);
            }
        }
    }
}