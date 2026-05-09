using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Vision {
    public class VisionCheckShowModel {

        private static string _sn;

        public static List<VisionCheckShowModel> VisionInfos = new List<VisionCheckShowModel>();
        public string ProductSn {
            set {
                
                if (_sn != value) {
                    _sn = value;
                    VisionInfos.Clear();
                }
            }
            get => _sn;
        }
        public string ImageFilePath;
        public string CheckDesc;

        public VisionCheckShowModel(string Sn = "",string Path = "",string Desc = " ") {

            if (!string.IsNullOrEmpty(Sn) && !string.IsNullOrEmpty(Path) && !string.IsNullOrEmpty(Desc)) {
                this.ProductSn = Sn;
                this.ImageFilePath = Path;
                this.CheckDesc = Desc;
            }
        }

    }
}
