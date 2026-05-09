using EvtApp.Controller;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.TaskProcess {
    public class ProjectProcessModle {

        /// <summary>
        /// 主界面图片
        /// </summary>
        public string MainPicturePath { set; get; }
        /// <summary>
        /// 当前任务进度
        /// </summary>
        public int NowTask { set; get; }
        /// <summary>
        /// 总任务数量
        /// </summary>
        public int TotalTask { set; get; }

        public int Xposition { set; get; }
        public int Yposition { set; get; }

        /// <summary>
        /// 步骤刷新
        /// </summary>
        public bool StepRefresh {
            set {

                var mainCore = new MainCore();
                var hook = mainCore.CallBack("WorkStepRefresh");
                if (hook != null) {
                    hook.call(JsonConvert.SerializeObject(this));
                }
            }
        }

        public bool PlaceGuideRefresh {
            set {

                var mainCore = new MainCore();
                var hook = mainCore.CallBack("PlaceGuideRefresh");
                if (hook != null) {
                    hook.call(JsonConvert.SerializeObject(this));
                }
            }
        }
    }
}
