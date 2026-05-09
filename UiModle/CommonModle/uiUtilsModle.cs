using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.CommonModle
{
    public class LableName
    {
        public string chinese;
        public string English;
        public string Thai;

        public LableName(string ch, string en, string thai){

            this.chinese = ch;
            this.English = en;
            this.Thai = thai;
        }
    }

}
