using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public interface IPlcClient : IRpcClient {

        /// <summary>
        /// plc device fireware version
        /// </summary>
        string Version { get; }

        /// <summary>
        /// batch channel read
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        IRpcRequest Read(params IPlcChannel[] channel);

        /// <summary>
        /// soi batch channel write
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        IRpcRequest Write(params IPlcChannel[] channel);

    }
    public abstract class EthernetPlcClient : RpcNetClient, IPlcClient {

        public string Version { protected set; get; }

        public IRpcRequest Read(params IPlcChannel[] channels) {
            if (channels.Length == 0)
                throw new ArgumentException("read channels can't be empty");

            if (channels.Length == 1)
                return DoRead(channels[0]);

            return DoRead(channels);
        }

        public IRpcRequest Write(params IPlcChannel[] channels) {
            if (channels.Length == 0)
                throw new ArgumentException("read channels can't be empty");

            if (channels.Length == 1)
                return DoWrite(channels[0]);

            return DoWrite(channels);
        }

        protected abstract IRpcRequest DoRead(IPlcChannel channel);

        protected abstract IRpcRequest DoWrite(IPlcChannel channel);

        protected abstract IRpcRequest DoRead(IPlcChannel[] channels);

        protected abstract IRpcRequest DoWrite(IPlcChannel[] channels);
    }
    public class ModbusTcpClient : EthernetPlcClient {

        private int ResponseHeadLength = 6;

        public byte UnitCode { set; get; }
        private ushort Protocol = 0;

        protected override bool Available => Socket?.Available > ResponseHeadLength;

        public ModbusTcpClient(string resource, int timeout = 1500) {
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
        public ModbusTcpClient(string ip, int port, int unitCode = 1, int timeout = 1500) {
            this.Ip = ip;
            this.Port = port;
            this.Timeout = timeout;
            this.UnitCode = (byte)unitCode;
        }

        protected override IRpcRequest DoRead(IPlcChannel channel) {
            var request = new ModbusTcpReadRequest(channel.Mapping, channel.WordCount);
            request.UnitCode = this.UnitCode;
            request.Protocol = this.Protocol;
            var response = SendRequest(request);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            request.Response = response.Bytes;

            return request;
        }
        protected override IRpcRequest DoWrite(IPlcChannel channel) {
            var request = new ModbusTcpWriteRequest(channel.Mapping, channel.Bytes, channel.IsBit);
            request.UnitCode = this.UnitCode;
            request.Protocol = this.Protocol;
            SendRequest(request);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            return request;
        }
        protected override IRpcRequest DoRead(IPlcChannel[] channels) {
            ModbusTcpRquest request = null;
            foreach (IPlcChannel channel in channels) {
                request = new ModbusTcpReadRequest(channel.Mapping, channel.WordCount);
                request.UnitCode = this.UnitCode;
                request.Protocol = this.Protocol;
                var response = SendRequest(request);
                channel.Load(response.Bytes);
            }
            request.Message = string.Join(";", channels.Select(c => $"{c.Mapping}:{c.Value}"));
            return request;
        }
        protected override IRpcRequest DoWrite(IPlcChannel[] channels) {
            ModbusTcpRquest request = null;
            foreach (IPlcChannel channel in channels) {
                request = new ModbusTcpWriteRequest(channel.Mapping, channel.Bytes, channel.IsBit);
                request.UnitCode = this.UnitCode;
                request.Protocol = this.Protocol;
                SendRequest(request);
            }
            request.Message = string.Join(";", channels.Select(c => $"{c.Mapping}:{c.Value}"));
            return request;
        }
        protected override IRpcResponse ReadResponse(IRpcRequest plcRequest) {
            ModbusTcpRquest request = (ModbusTcpRquest)plcRequest;

            byte[] header = new byte[ResponseHeadLength];
            var readSize = Socket.Receive(header);
            request.Response = header;
            if (readSize < ResponseHeadLength) {
                request.Message = $"response Header read fail, expected {ResponseHeadLength}, actual {readSize}";
                throw new Exception(request.Message);
            }
            int contentLength = BitConverter.ToUInt16(new[] { header[5], header[4] }, 0);
            if (contentLength > 0) {
                byte[] content = new byte[contentLength];
                readSize = Socket.Receive(content);
                request.Response = header.Concat(content).ToArray();
                if (readSize < contentLength) {
                    request.Message = $"response body read fail, expected {contentLength}, actual {readSize}";
                    throw new Exception(request.Message);
                }
            }

            request.Success = true;
            var response = new ModbusTcpResponse(request.Response);
            if (response.TransCode != request.TransCode)
                throw new Exception($"Transist code mismatch, request {request.TransCode}, response {response.TransCode}");
            if (response.FunCode > 0x80)
                throw new Exception($"requst fail, request {request.FunCode}, response {response.FunCode}");

            return response;
        }

        public IRpcRequest SendRead(ModbusTcpReadRequest request) {
            request.UnitCode = this.UnitCode;
            request.Protocol = this.Protocol;
            var response = SendRequest(request);
            
            request.Message = $"{response.Bytes}";
            request.Response = response.Bytes;

            return request;
        }
        public IRpcRequest SendWrite(ModbusTcpWriteRequest request) {
            request.UnitCode = this.UnitCode;
            request.Protocol = this.Protocol;
            SendRequest(request);

            return request;
        }

        public IRpcRequest SendRead_1(ModbusTcpReadRequest request) {
            request.UnitCode = this.UnitCode;
            request.Protocol = this.Protocol;
            var response = SendRequest(request);

            request.Message = $"{response.Bytes}";
            request.Response = response.Bytes;

            return request;
        }
    }

}
