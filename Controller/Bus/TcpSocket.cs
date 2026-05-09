using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {
    public class TcpSocket : EthernetPlcClient {

        private int ResponseHeadLength = 1;
        LogMgr Log = new LogMgr(LogType.RpcLog);
        
        public byte UnitCode { set; get; }
        protected override bool Available => Socket?.Available > ResponseHeadLength;

        public TcpSocket(string resource, int timeout = 1500) {
            
            ParserResource(resource);
            this.Timeout = timeout;
        }

        private void ParserResource(string resource) {
            
            var args = resource.Split(':');
            if (args.Length < 1) {
                throw new ArgumentException($"resource is not valid(ex => 127.0.0.1[:502][:1])");
            }

            this.Ip = args[0];
            this.Port = args.Length > 1 ? int.Parse(args[1]) : 502;
            this.UnitCode = args.Length > 2 ? byte.Parse(args[2]) : (byte)1;
        }

        protected override IRpcRequest DoRead(IPlcChannel channel) {

            var request = new TcpIpRequest(channel.Value);
            var data = string.Join(" ", request.Bytes.Select(t => t.ToString("X2")));
            Log.LogInfo($"发送读取数据：{channel.Value} ===》{data}");
            var response = SendRequest(request);

            channel.Value = Encoding.UTF8.GetString(response.Bytes);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            return request;
        }
        protected override IRpcRequest DoWrite(IPlcChannel channel) {
            var request = new TcpIpRequest(channel.Value);
            var data = string.Join(" ", request.Bytes.Select(t => t.ToString("X2")));
            Log.LogInfo($"发送写入数据：{channel.Value} ===》{data}");
            SendRequest(request);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            return request;
        }
        protected override IRpcResponse ReadResponse(IRpcRequest plcRequest) {
            TcpIpRequest response = (TcpIpRequest)plcRequest;
            var ResponseLength = 1024;
            byte[] header = new byte[ResponseLength];
            var readSize = Socket.Receive(header);
      
            response.Bytes = header;
            response.Response = header;
            Log.LogInfo($"读取数据({readSize}) ===》{Encoding.UTF8.GetString(header)}");

            if (readSize < ResponseHeadLength) {
                response.Message = $"response Header read fail, expected {ResponseHeadLength}, actual {readSize}";
                throw new Exception(response.Message);
            }
            response.Success = true;

            return response;
        }
        protected override IRpcRequest DoRead(IPlcChannel[] channels) {
            throw new NotImplementedException();
        }
        protected override IRpcRequest DoWrite(IPlcChannel[] channels) {
            throw new NotImplementedException();
        }
    }
}
