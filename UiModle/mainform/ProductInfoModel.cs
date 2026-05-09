using EvtApp.Controller;
using EvtApp.modle.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle
{

    public class ProductInfoModel : MainCore
    {
        private static string sn = "";
        private static string mo = "";
        private static string ty = "";
        private static string mty = "";
        private static string seqname = "";
        private static string step = "";
        private static bool keyseq = false;
        private static Image logon = null;
        StationInfoModle modle = new StationInfoModle();

        private void updateproductinfo1()
        {
            var hook = CallBack("UpdateProductInfo1");
            if (hook != null)
            {
                hook.call(this);
            }
        }
        private void updateproductinfo2()
        {
            var hook = CallBack("UpdateProductInfo2");
            if (hook != null)
            {
                hook.call(this);
            }
        }

        public string Sn
        {
            
            set
            {
                sn = value;
                modle.ProductSn = value;
                updateproductinfo1();
            }
            get
            {
                return sn;
            }
        }
        public string Mo
        {
            set
            {
                mo = value;
                updateproductinfo1();
            }
            get
            {
                return mo;
            }
        }
        public string Type
        {
            set
            {
                ty = value;
                updateproductinfo1();
            }
            get
            {
                return ty;
            }
        }
        public string MainType
        {
            set
            {
                mty = value;
                updateproductinfo1();
            }
            get
            {
                return mty;
            }
        }
        public string SequenceName
        {
            set
            {
                seqname = value;
                updateproductinfo2();
            }
            get
            {
                return seqname;
            }
        }
        public bool KeySequence
        {
            set
            {
                keyseq = value;
                updateproductinfo2();
            }
            get
            {
                return keyseq;
            }
        }
        public Image Logoimage
        {
            set
            {
                logon = value;
                updateproductinfo2();
            }
            get
            {
                return logon;
            }
        }
        public string Step {
            set {
                step = value;
                updateproductinfo2();
            }
            get {
                return step;
            }
        }
    }
}
