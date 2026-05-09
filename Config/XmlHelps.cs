using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace EvtApp.Config
{
    public class XmlHelps
    {
        string xmlPath = "";
        XmlDocument myXmlDoc = new XmlDocument();
        public XmlHelps(string path)
        {
            this.xmlPath = path;
        }
        private void Read()
        {
            myXmlDoc.Load(xmlPath);
        }

        private void Save()
        {
            myXmlDoc.Save(xmlPath);
        }

        private bool CheckIo()
        {
            bool ret = false;
            try
            {
                XmlElement rootElement = myXmlDoc.CreateElement("IOCONFIG");                
                myXmlDoc.AppendChild(rootElement);      
                XmlElement firstLevelElement1 = myXmlDoc.CreateElement("TestIo");
                
                firstLevelElement1.SetAttribute("Board", "Glink");
                firstLevelElement1.SetAttribute("IsInput", "0");
                firstLevelElement1.SetAttribute("Mod", "1");
                firstLevelElement1.SetAttribute("Index", "1");
                rootElement.AppendChild(firstLevelElement1);
            }
            catch (Exception ex)
            {
                ExHandle handle = new ExHandle(
                    ExCode.ConfigurationEx,
                    WarnCode.Init_Error,
                    ex.ToString()
                    );
            }

            return ret;
        }

     

        public void UpdateIo()
        {
            if (File.Exists(xmlPath))
            {
                Read();
            }
        }
    }
}
