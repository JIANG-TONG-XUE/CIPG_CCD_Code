using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace EvtApp.Controller.Basic {

    public class loginfo {

        public string _time;
        public long _id;
        public int _level;
        public string _msg;

        public loginfo(string msg, long id,int level) {
            
            _time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            this._id = id;
            this._msg = msg;
            this._level = level;
        }
    }

    public class DLog {

        private string _logname;
        private LogMgr _log;
        private static long _id = 0;
        private List<loginfo> _logmsgs = new List<loginfo>();
        private object lockid= new object();
        private object locklog = new object();
        private Thread main;

        private void MianLog() {
            
            while (true) {

                try {
                    
                    if (_logmsgs.Count > 0) {

                        //将第一个插入数据库


                        //删除第一个
                        lock (locklog) {
                            _logmsgs.RemoveAt(0);
                        }
                    }
                } 
                catch (Exception e) {

                    this._log?.LogError($"日志记录异常：{e}");
                }

                Thread.Sleep(10);
            }
        }

        public long Debug(string msg, long id = 0) {
            
            try {

                //_id递增1
                lock (lockid) {
                    _id++;
                }

                //Step1:写入文本日志
                _log?.LogDebug(msg);

                //Step2:记录文件至数据库
                lock (locklog) {
                    _logmsgs.Add(new loginfo(msg, (id > 0) ? id : (id = _id), 0));
                }

                return id;
            } catch (Exception) {
                return -1;
            }
        }
        
        public long Info(string msg,long id = 0) {        
            try {

                //_id递增1
                lock (lockid) {
                    _id++;
                }

                //Step1:写入文本日志
                _log?.LogInfo(msg);

                //Step2:记录文件至数据库
                lock (locklog) {
                    _logmsgs.Add(new loginfo(msg, (id > 0) ? id : (id =_id), 1));
                }

                return id;
            } 
            catch (Exception) {
                return -1;
            }
        }
        
        public long Error(string msg, long id = 0) {
            try {

                //_id递增1
                lock (lockid) {
                    _id++;
                }

                //Step1:写入文本日志
                _log?.LogError(msg);

                //Step2:记录文件至数据库
                lock (locklog) {
                    _logmsgs.Add(new loginfo(msg, (id > 0) ? id : (id = _id), 2));
                }

                return id;
            } catch (Exception) {
                return -1;
            }
        }

        public DLog(string logname) {

            this.main = new Thread(MianLog);
            this.main.IsBackground = true;
            this.main.Start();

            this._logname = logname;
            this._log = new LogMgr(logname);
        }
    }
}
