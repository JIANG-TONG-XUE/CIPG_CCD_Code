using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public class TcpIpRequest: IRpcRequest,IRpcResponse {
        public bool Success { set; get; } = false;
        public string Message { set; get; }
        public byte[] Response { set; get; }
        public byte[] Bytes { set; get; }
        public int ByteCount => Bytes?.Length ?? 0;

        public TcpIpRequest(string msg) {
            Bytes = Encoding.UTF8.GetBytes(msg);
        }
        public TcpIpRequest(byte[] msg) {
            Bytes = msg;
        }
    }
}
