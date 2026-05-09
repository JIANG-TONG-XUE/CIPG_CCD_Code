using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(SoptCheckHandle))]
    [StationType(StationType.Common)]
    [ProcessController("SoptCheckHandle", "点检保养逻辑")]
    public class SoptCheckHandle : BaseDriverManager, IProcessController {

        //机台清洁
    }
}
